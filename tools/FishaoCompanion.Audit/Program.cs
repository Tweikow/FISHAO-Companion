using System.Text.Json;
using FishaoCompanion.Infrastructure;
using Microsoft.Data.Sqlite;
using System.Diagnostics;
using System.Reflection;
using FishaoCompanion.Core;

// Diagnostic of existing failure modes, never a migration or a personal restoration.
if(args.Length>0&&args[0].StartsWith("--phase6",StringComparison.Ordinal)){Phase6Audit.Run(args);return;}
if(args.Length>0&&args[0]=="--read-parts"){
    using var data=new SqliteConnection(new SqliteConnectionStringBuilder{DataSource=Path.GetFullPath(args[1]),Mode=SqliteOpenMode.ReadOnly,Pooling=false}.ToString());data.Open();var measurements=new List<object>();
    foreach(var (table,type) in new Dictionary<string,Type>{{"Fish",typeof(Fish)},{"Prices",typeof(Price)},{"Catches",typeof(Catch)},{"Attempts",typeof(Attempt)},{"Sales",typeof(Sale)},{"Sessions",typeof(Session)},{"Settings",typeof(JsonElement)}}){
        for(int repeat=0;repeat<6;repeat++){var timer=Stopwatch.StartNew();var json=new List<string>();using(var query=data.CreateCommand()){query.CommandText="SELECT Json FROM "+table;using var reader=query.ExecuteReader();while(reader.Read())json.Add(reader.GetString(0));}timer.Stop();double sqliteMs=timer.Elapsed.TotalMilliseconds;timer.Restart();foreach(var value in json)_=JsonSerializer.Deserialize(value,type,Store.Json);timer.Stop();measurements.Add(new{Table=table,Repeat=repeat,Cold=repeat==0,Rows=json.Count,SqliteReadMs=sqliteMs,DeserializeMs=timer.Elapsed.TotalMilliseconds});}
    }
    Console.WriteLine(JsonSerializer.Serialize(new{Success=true,ReadOnly=true,Measurements=measurements},Store.Json));return;
}
if(args.Length>0&&args[0]=="--verify"){Console.WriteLine(JsonSerializer.Serialize(Store.VerifyDatabase(args[1]),Store.Json));return;}
if(args.Length>0&&args[0]=="--crash-restore"){
    string isolated=Path.GetFullPath(args[1]);if(!isolated.StartsWith(Path.GetFullPath(".tools")+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase))throw new ArgumentException("Isolated .tools directory required");
    var crashStore=new Store(isolated);crashStore.ProtectionFault=stage=>{if(stage==args[3])Environment.Exit(83);};crashStore.Restore(args[2]);return;
}
if(args.Length>0&&args[0]=="--crash-suite"){
    string isolated=Path.GetFullPath(args[2]);if(!isolated.StartsWith(Path.GetFullPath(".tools")+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase)||Directory.Exists(isolated))throw new ArgumentException("Fresh isolated .tools directory required");
    Directory.CreateDirectory(isolated);var cases=new List<object>();
    foreach(string stage in new[]{"restore-before-replace","restore-after-replace","restore-after-verify"}){
        string folder=Path.Combine(isolated,stage);Directory.CreateDirectory(folder);File.Copy(args[1],Path.Combine(folder,"companion.db"));var test=new Store(folder);test.Set("audit-crash-sentinel",1);string saved=test.Backup();test.Set("audit-crash-sentinel",42);
        var start=new ProcessStartInfo(Environment.ProcessPath!){UseShellExecute=false,CreateNoWindow=true};if(Path.GetFileNameWithoutExtension(Environment.ProcessPath).Equals("dotnet",StringComparison.OrdinalIgnoreCase))start.ArgumentList.Add(Assembly.GetExecutingAssembly().Location);
        foreach(string value in new[]{"--crash-restore",folder,saved,stage})start.ArgumentList.Add(value);
        using var child=Process.Start(start)!;if(!child.WaitForExit(30000)){child.Kill();throw new TimeoutException("Isolated crash probe timed out");}
        if(child.ExitCode!=83)throw new InvalidOperationException("Crash stage not reached: "+stage);
        bool blocked=false;try{_ = new Store(folder);}catch(InvalidDataException){blocked=true;}
        if(!blocked)throw new InvalidOperationException("Interrupted restore did not block writes");Store.RecoverInterruptedRestore(folder);
        if(new Store(folder).Get("audit-crash-sentinel",0)!=42)throw new InvalidOperationException("Pre-restore state not recovered");
        cases.Add(new{Stage=stage,ChildExitCode=child.ExitCode,StartupBlocked=blocked,PreRestoreStateRecovered=true,Verification=Store.VerifyDatabase(Path.Combine(folder,"companion.db"))});
    }
    File.WriteAllText(Path.Combine(isolated,"results.json"),JsonSerializer.Serialize(new{Success=true,IsolatedOnly=true,Cases=cases},Store.Json));Console.WriteLine("Three abrupt process exits recovered on isolated copies.");return;
}
if(args.Length!=2)throw new ArgumentException("Supply a verified snapshot and a NEW isolated output directory.");
string snapshot=Path.GetFullPath(args[0]),root=Path.GetFullPath(args[1]);
if(Directory.Exists(root))throw new IOException("Output already exists; preserve it and select a fresh directory.");
Directory.CreateDirectory(root);
Store Copy(string name){string folder=Path.Combine(root,name);Directory.CreateDirectory(folder);File.Copy(snapshot,Path.Combine(folder,"companion.db"));return new Store(folder);}
SqliteConnection Open(string path){var c=new SqliteConnection(new SqliteConnectionStringBuilder{DataSource=path,Pooling=false}.ToString());c.Open();return c;}
void Sql(SqliteConnection c,string sql){using var q=c.CreateCommand();q.CommandText=sql;q.ExecuteNonQuery();}
long ForeignKeys(string path){using var c=Open(path);using var q=c.CreateCommand();q.CommandText="SELECT COUNT(*) FROM pragma_foreign_key_check";return Convert.ToInt64(q.ExecuteScalar());}
var source=Copy("invalid-fk-source");
using(var db=Open(source.DatabasePath))Sql(db,"PRAGMA foreign_keys=OFF; UPDATE Catches SET FishId='audit-missing-fish' WHERE Id=(SELECT Id FROM Catches LIMIT 1);");
string invalid=Path.Combine(root,"invalid-source.db");File.Copy(source.DatabasePath,invalid);bool backupRejected=false;try{source.Backup();}catch(InvalidDataException){backupRejected=true;}
var target=Copy("invalid-fk-target");bool accepted=false;string? rejection=null;
try{target.Restore(invalid);accepted=true;}catch(Exception error){rejection=error.GetType().Name;}
var wal=Copy("wal-target");bool? walValueRestored=null;string? walError=null;
using(var active=Open(wal.DatabasePath)){
    Sql(active,"PRAGMA journal_mode=WAL; PRAGMA wal_autocheckpoint=0;");wal.Set("audit-wal-sentinel",1);string backup=wal.Backup();wal.Set("audit-wal-sentinel",2);
    try{wal.Restore(backup);walValueRestored=wal.Get("audit-wal-sentinel",0)==1;}catch(Exception error){walError=error.GetType().Name;}
}
var results=new{Success=backupRejected&&!accepted&&ForeignKeys(target.DatabasePath)==0,IsolatedOnly=true,BackupRejectedInvalidForeignKeys=backupRejected,RestoreAcceptedInvalidForeignKeys=accepted,RestoreRejection=rejection,
    ForeignKeyErrorsAfterRestore=ForeignKeys(target.DatabasePath),WalRestoredExpectedValue=walValueRestored,WalRestoreError=walError,
    Warning="Isolated probes only. WAL replacement is deliberately refused while an external connection remains open."};
File.WriteAllText(Path.Combine(root,"results.json"),JsonSerializer.Serialize(results,Store.Json));Console.WriteLine(JsonSerializer.Serialize(results,Store.Json));
