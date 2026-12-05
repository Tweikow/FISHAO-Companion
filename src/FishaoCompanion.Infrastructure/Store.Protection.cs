using System.Collections.Concurrent;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using FishaoCompanion.Core;
using Microsoft.Data.Sqlite;

namespace FishaoCompanion.Infrastructure;

public sealed partial class Store
{
    public const int SupportedSchemaVersion=1;
    private sealed class ProfileState { internal readonly object Gate=new();internal int Generation; }
    private static readonly ConcurrentDictionary<string,ProfileState> profiles=new(StringComparer.OrdinalIgnoreCase);
    private ProfileState State=>profiles.GetOrAdd(Path.GetFullPath(Root),_=>new());
    private bool restoring;
    private string RestoreMarkerPath=>Path.Combine(Root,"restore-in-progress.json");
    internal Action<string>? ProtectionFault;
    internal Func<long>? AvailableSpace;
    private void Fault(string stage)=>ProtectionFault?.Invoke(stage);
    private sealed class Operation:IDisposable
    {
        private object? gate;private Mutex? mutex;
        internal Operation(object gate,string root){Monitor.Enter(gate);this.gate=gate;try{mutex=new Mutex(false,"Local\\FishaoStore-"+Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(root.ToUpperInvariant()))));try{if(!mutex.WaitOne(TimeSpan.FromSeconds(30)))throw new IOException("Profil occupé par une autre opération.");}catch(AbandonedMutexException){/* Recovery marker is checked before any DB access. */}}catch{Dispose();throw;}}
        public void Dispose(){var g=Interlocked.Exchange(ref gate,null);if(g==null)return;var m=Interlocked.Exchange(ref mutex,null);try{if(m!=null){try{m.ReleaseMutex();}catch(ApplicationException){}m.Dispose();}}finally{Monitor.Exit(g);}}
    }
    private IDisposable EnterProfile()=>new Operation(State.Gate,Path.GetFullPath(Root));
    private static SqliteConnection ReadOnly(string path){var c=new SqliteConnection(new SqliteConnectionStringBuilder{DataSource=Path.GetFullPath(path),Mode=SqliteOpenMode.ReadOnly,Pooling=false}.ToString());try{c.Open();return c;}catch{c.Dispose();throw;}}
    private static object? Scalar(SqliteConnection c,string sql){using var q=c.CreateCommand();q.CommandText=sql;return q.ExecuteScalar();}
    private static void CheckVersion(SqliteConnection c)
    {
        if(Convert.ToInt32(Scalar(c,"SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name='DatabaseMigrations'"))!=1)throw new InvalidDataException("Version de base absente : fichier préservé, aucune migration exécutée.");
        using var q=c.CreateCommand();q.CommandText="SELECT Version,AppliedUtc FROM DatabaseMigrations ORDER BY Version";using var r=q.ExecuteReader();var versions=new List<long>();
        while(r.Read()){if(r.GetFieldType(0)!=typeof(long)||!DateTimeOffset.TryParse(r.GetString(1),out _))throw new InvalidDataException("Métadonnées de version invalides.");versions.Add(r.GetInt64(0));}
        if(!versions.SequenceEqual(new long[]{1})&&!versions.SequenceEqual(new long[]{1,2}))throw new InvalidDataException("Base incompatible : fichier préservé.");
        int tables=Convert.ToInt32(Scalar(c,"SELECT COUNT(*) FROM sqlite_master WHERE type='table' AND name IN ('EvidenceSources','SessionDetails','BackupArtifacts','BackupRetentionPolicy','BusinessEvents','InventoryRevision','SyncOperations','SyncPages','SyncObservations','StockMovements','FinancialTransactions','FinancialAllocations')"));
        if(tables!=(versions.Count==2?12:0))throw new InvalidDataException("Structures et version incompatibles : base préservée.");
    }
    private static readonly Lazy<Dictionary<string,string>> expectedSchema=new(()=>{
        using var c=new SqliteConnection("Data Source=:memory:");c.Open();using(var q=c.CreateCommand()){q.CommandText=SchemaSql;q.ExecuteNonQuery();}return Schema(c);
    });
    private static string CanonicalSql(string sql){var text=new StringBuilder();bool quoted=false;for(int i=0;i<sql.Length;i++){char value=sql[i];if(value=='\''){text.Append(value);if(quoted&&i+1<sql.Length&&sql[i+1]=='\''){text.Append(sql[++i]);}else quoted=!quoted;}else if(quoted||!char.IsWhiteSpace(value))text.Append(quoted?value:char.ToUpperInvariant(value));}return text.ToString();}
    private static Dictionary<string,string> Schema(SqliteConnection c){using var q=c.CreateCommand();q.CommandText="SELECT name,sql FROM sqlite_master WHERE type IN ('table','index','trigger') AND sql IS NOT NULL AND name NOT LIKE 'sqlite_%'";using var r=q.ExecuteReader();var map=new Dictionary<string,string>();while(r.Read())map.Add(r.GetString(0),CanonicalSql(r.GetString(1)));return map;}
    private static void ValidateSchema(SqliteConnection c){CheckVersion(c);var actual=Schema(c);bool v2=IsJournal(c);var expected=v2?expectedJournalSchema.Value:expectedSchema.Value;foreach(var (name,sql) in expected)if(!actual.TryGetValue(name,out var found)||found!=sql)throw new InvalidDataException("Structure ou contraintes SQLite incompatibles : "+name+". Fichier préservé.");if((v2&&actual.Keys.Except(expected.Keys).Any())||(!v2&&Convert.ToInt32(Scalar(c,"SELECT COUNT(*) FROM sqlite_master WHERE type='trigger'"))!=0))throw new InvalidDataException("Structures SQLite supplémentaires non prises en charge.");}

    public sealed record DatabaseVerification(int SchemaVersion,long Bytes,string Sha256,string Scope="SQLite uniquement · fichiers annexes non inclus");
    public static DatabaseVerification VerifyDatabase(string path)
    {
        int version;
        using(var c=ReadOnly(path)){
            ValidateSchema(c);version=IsJournal(c)?2:1;
            using(var q=c.CreateCommand()){q.CommandText="PRAGMA integrity_check";using var r=q.ExecuteReader();if(!r.Read()||r.GetString(0)!="ok"||r.Read())throw new InvalidDataException("Intégrité SQLite invalide.");}
            using(var q=c.CreateCommand()){q.CommandText="PRAGMA foreign_key_check";using var r=q.ExecuteReader();if(r.Read())throw new InvalidDataException("Références SQLite invalides (clés étrangères).");}
            ValidateJson(c);
            if(IsJournal(c))ValidateJournal(c);
        }
        using var stream=File.OpenRead(path);return new(version,stream.Length,Convert.ToHexString(SHA256.HashData(stream)));
    }
    private static void ValidateJson(SqliteConnection c)
    {
        foreach(var table in new[]{"Fish","Areas","Gear","Prices","Sessions","Catches","Attempts","Sales","Settings","Alerts","Notifications"}){
            using var q=c.CreateCommand();q.CommandText=$"SELECT * FROM {table}";using var r=q.ExecuteReader();
            while(r.Read())try{
                string json=r.GetString(r.GetOrdinal("Json"));using var document=JsonDocument.Parse(json);var node=document.RootElement;
                void Need(bool condition){if(!condition)throw new InvalidDataException("Donnée métier incohérente : "+table);}
                T Data<T>()=>JsonSerializer.Deserialize<T>(json,Json)??throw new InvalidDataException("Donnée JSON absente : "+table);
                string Text(string name)=>r.GetString(r.GetOrdinal(name));
                if(table=="Settings"){
                    string key=Text("Key");
                    if(key=="profile"){var profile=Data<Profile>();Need(profile.Level>=1);if(!string.IsNullOrWhiteSpace(profile.ServerTimeZone))try{_ = TimeZoneInfo.FindSystemTimeZoneById(profile.ServerTimeZone);}catch(TimeZoneNotFoundException e){throw new InvalidDataException("Fuseau du profil incompatible.",e);}catch(InvalidTimeZoneException e){throw new InvalidDataException("Fuseau du profil invalide.",e);}}
                    if(key is "overlay-bounds" or "overlay-banner-bounds" or "overlay-position-pixels") {var values=Data<double[]>();Need(values.Length==(key=="overlay-position-pixels"?2:4)&&values.All(double.IsFinite));}
                    if(key=="catch-close-delay")Need(node.ValueKind==JsonValueKind.Number&&node.GetDouble() is >=0 and <=5);
                    if(key is "catch-auto-close" or "fishing-auto-qte")Need(node.ValueKind is JsonValueKind.Null or JsonValueKind.True or JsonValueKind.False);
                    if(key=="catch-close-calibration-v1"&&node.ValueKind!=JsonValueKind.Null)Need(Data<CatchClickCalibration>().IsValid);
                    if(key.StartsWith("fishdex-proof-v1/",StringComparison.Ordinal)){var d=Data<FishDexProof>();Need(!string.IsNullOrWhiteSpace(d.Reference)&&key=="fishdex-proof-v1/"+d.Reference&&!string.IsNullOrWhiteSpace(d.FishId)&&Enum.IsDefined(d.Variant)&&(!d.Active||d.Variant is Variant.Normal or Variant.Shiny));}
                    continue;
                }
                Need(node.ValueKind==JsonValueKind.Object);
                if(table=="Prices"){var d=Data<Price>();Need(d.FishId==Text("FishId")&&d.Variant.ToString()==Text("Variant")&&d.Day.ToString("yyyy-MM-dd")==Text("Day")&&d.Value==r.GetInt64(r.GetOrdinal("Value"))&&d.Value>=0);continue;}
                Need(node.GetProperty("Id").GetString()==Text("Id"));
                switch(table){
                    case "Fish":var f=Data<Fish>();Need(!string.IsNullOrWhiteSpace(f.Name)&&f.Stars is >=1 and <=5&&f.Areas!=null&&f.Baits!=null&&f.Areas.All(a=>!string.IsNullOrWhiteSpace(a))&&f.Baits.All(b=>!string.IsNullOrWhiteSpace(b)));break;
                    case "Areas":_ = Data<Area>();break;
                    case "Gear":_ = Data<Gear>();break;
                    case "Sessions":var s=Data<Session>();Need(s.Start!=default&&(s.End==null||s.End>=s.Start));break;
                    case "Catches":var item=Data<Catch>();Need(r.GetInt64(r.GetOrdinal("Held")) is 0 or 1&&item.SessionId==Text("SessionId")&&item.FishId==Text("FishId")&&item.Held==(r.GetInt64(r.GetOrdinal("Held"))==1)&&Enum.IsDefined(item.Variant)&&item.Utc!=default&&item.Cost>=0&&(item.SizeCm==null||double.IsFinite(item.SizeCm.Value)&&item.SizeCm>0)&&item.Xp is null or >=0);break;
                    case "Attempts":var a=Data<Attempt>();Need(a.SessionId==Text("SessionId")&&a.Cost>=0&&a.Energy>=0&&double.IsFinite(a.Seconds)&&a.Seconds>=0&&a.CatchId==(r.IsDBNull(r.GetOrdinal("CatchId"))?null:Text("CatchId"))&&a.Success==(a.CatchId!=null));break;
                    case "Sales":var sale=Data<Sale>();Need(sale.CatchId==Text("CatchId")&&sale.Revenue>=0&&sale.Utc!=default);break;
                    case "Alerts":_ = Data<AlertRule>();break;
                    case "Notifications":_ = Data<Notification>();break;
                }
            }catch(JsonException e){throw new InvalidDataException("JSON métier invalide : "+table,e);}catch(KeyNotFoundException e){throw new InvalidDataException("Champs métier absents : "+table,e);}
        }
        using(var q=c.CreateCommand()){q.CommandText="SELECT FishId,Day,OldJson,NewJson FROM PriceCorrections";using var rows=q.ExecuteReader();while(rows.Read())for(int i=2;i<=3;i++)try{var price=JsonSerializer.Deserialize<Price>(rows.GetString(i),Json);if(price==null||price.FishId!=rows.GetString(0)||price.Day.ToString("yyyy-MM-dd")!=rows.GetString(1)||price.Value<0)throw new InvalidDataException("Correction de prix JSON incohérente.");}catch(JsonException e){throw new InvalidDataException("Correction de prix JSON invalide.",e);}}
        // References embedded only in JSON need their own checks in addition to SQLite FKs.
        foreach(string sql in new[]{"SELECT COUNT(*) FROM Settings s WHERE s.Key GLOB 'fishdex-proof-v1/*' AND COALESCE(json_extract(s.Json,'$.Active'),1)=1 AND NOT EXISTS(SELECT 1 FROM Fish f WHERE f.Id=json_extract(s.Json,'$.FishId'))","SELECT COUNT(*) FROM Attempts a JOIN Catches c ON c.Id=a.CatchId WHERE a.SessionId<>c.SessionId"})if(Convert.ToInt64(Scalar(c,sql))!=0)throw new InvalidDataException("Références métier JSON invalides.");
    }
    private void RequireSpace(string destination,long bytes){var drive=new DriveInfo(Path.GetPathRoot(Path.GetFullPath(destination))!);if((AvailableSpace?.Invoke()??drive.AvailableFreeSpace)<checked(bytes+16L*1024*1024))throw new IOException("Espace disque insuffisant ; aucun fichier publié.");}
    private void CopyDatabase(string source,string destination){using var from=ReadOnly(source);CheckVersion(from);using var to=new SqliteConnection(new SqliteConnectionStringBuilder{DataSource=destination,Pooling=false}.ToString());to.Open();from.BackupDatabase(to);}
    public string Backup(string? destination=null,string reason="Sauvegarde SQLite")
    {
        using var operation=EnterProfile();
        destination=Path.GetFullPath(destination??Path.Combine(Root,"backups",$"companion-{Guid.NewGuid():N}.db"));
        if(destination.Equals(DatabasePath,StringComparison.OrdinalIgnoreCase))throw new InvalidOperationException("Choisissez un autre fichier que la base active.");
        Directory.CreateDirectory(Path.GetDirectoryName(destination)!);RequireSpace(destination,new FileInfo(DatabasePath).Length);
        if(File.Exists(destination))throw new IOException("Une sauvegarde existe déjà à cet emplacement ; choisissez un nouveau nom pour la conserver.");
        string temporary=Path.Combine(Path.GetDirectoryName(destination)!,Guid.NewGuid().ToString("N")+".pending");
        Fault("backup-before-copy");CopyDatabase(DatabasePath,temporary);Fault("backup-after-copy");
        var verified=VerifyDatabase(temporary);Fault("backup-before-publish");File.Move(temporary,destination,false);
        // The SQLite file is already valid if a later manifest write fails; do not remove it.
        File.WriteAllText(destination+".verification.json",JsonSerializer.Serialize(verified,Json));
        RegisterBackup(destination,verified,reason);return destination;
    }
    private sealed record RestoreManifest(string SafetyBackup,string Prepared,string Rollback);
    public void Restore(string path)=>RestoreCore(path,null);
    private void RestoreCore(string path,string? recoveryBackup)
    {
        path=Path.GetFullPath(path);if(path.Equals(DatabasePath,StringComparison.OrdinalIgnoreCase))throw new InvalidOperationException("La base choisie est déjà active.");
        var input=VerifyDatabase(path);
        if(File.Exists(path+".verification.json")){var declared=JsonSerializer.Deserialize<DatabaseVerification>(File.ReadAllText(path+".verification.json"),Json);if(declared==null||declared.Sha256!=input.Sha256||declared.Bytes!=input.Bytes||declared.SchemaVersion!=input.SchemaVersion)throw new InvalidDataException("Empreinte de sauvegarde différente du manifeste ; restauration refusée.");}
        using var operation=EnterProfile();restoring=true;
        string? rollback=null;bool replaced=false;
        try{
            if(File.Exists(RestoreMarkerPath)&&recoveryBackup==null)throw new InvalidDataException("Récupérez d’abord la restauration interrompue ; fichiers conservés.");
            RequireSpace(DatabasePath,checked(new FileInfo(path).Length*3+new FileInfo(DatabasePath).Length));
            string safety=recoveryBackup??Backup();Fault("restore-after-safety");
            string token=Guid.NewGuid().ToString("N"),prepared=Path.Combine(Root,"restore-"+token+".prepared.db");rollback=Path.Combine(Root,"restore-"+token+".previous.db");
            CopyDatabase(path,prepared);_ = VerifyDatabase(prepared);Fault("restore-after-prepare");
            // A live raw SQLite connection is not a supported maintenance session. Fail closed.
            using(var c=ReadOnly(DatabasePath))CheckVersion(c);
            using(var c=new SqliteConnection(new SqliteConnectionStringBuilder{DataSource=DatabasePath,Pooling=false}.ToString())){c.Open();using var q=c.CreateCommand();q.CommandText="PRAGMA wal_checkpoint(TRUNCATE)";using var r=q.ExecuteReader();if(r.Read()&&r.GetInt64(0)!=0)throw new IOException("Écrivain SQLite externe actif ; restauration refusée.");}
            using(var exclusive=new FileStream(DatabasePath,FileMode.Open,FileAccess.ReadWrite,FileShare.None)){}
            if(File.Exists(DatabasePath+"-wal")||File.Exists(DatabasePath+"-shm"))throw new IOException("Connexions SQLite encore ouvertes (WAL/SHM) ; restauration refusée.");
            var manifest=new RestoreManifest(safety,prepared,rollback);
            using(var file=new FileStream(RestoreMarkerPath,FileMode.Create,FileAccess.Write,FileShare.None)){JsonSerializer.Serialize(file,manifest,Json);file.Flush(true);}
            Fault("restore-before-replace");File.Replace(prepared,DatabasePath,rollback);replaced=true;Fault("restore-after-replace");
            using(var epoch=Open()){if(IsJournal(epoch))Execute(epoch,null,"UPDATE InventoryRevision SET Epoch=lower(hex(randomblob(16))) WHERE Id=1");}
            _=VerifyDatabase(DatabasePath);Fault("restore-after-verify");File.Delete(RestoreMarkerPath);Interlocked.Increment(ref State.Generation);
        }catch{
            if(replaced&&rollback!=null&&File.Exists(rollback)){
                try{File.Replace(rollback,DatabasePath,rollback+".failed-restoration.db");_ = VerifyDatabase(DatabasePath);File.Delete(RestoreMarkerPath);}catch{/* Marker and all recovery files remain. No automatic writes on next startup. */}
            }
            throw;
        }finally{restoring=false;}
    }
    // Explicit recovery only; never called automatically at startup or on a personal profile by diagnostics.
    public static void RecoverInterruptedRestore(string root)
    {
        root=Path.GetFullPath(root);string marker=Path.Combine(root,"restore-in-progress.json");
        var manifest=JsonSerializer.Deserialize<RestoreManifest>(File.ReadAllText(marker),Json)??throw new InvalidDataException("Marqueur de récupération invalide.");
        string backup=Path.GetFullPath(manifest.SafetyBackup);
        if(!backup.StartsWith(root+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase))throw new InvalidDataException("Sauvegarde de récupération hors du profil.");
        var store=new Store(root,true);store.RestoreCore(backup,backup);
    }
    private Store(string root,bool recovery){Root=root;if(!recovery)throw new ArgumentException();}
}
