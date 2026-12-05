using FishaoCompanion.Core;
using FishaoCompanion.Infrastructure;
using Microsoft.Data.Sqlite;
using Xunit;

namespace FishaoCompanion.Tests;

public sealed class BackupProtectionTests : IDisposable
{
    private readonly string root=Path.Combine(Path.GetTempPath(),"Fishao-backup-audit-"+Guid.NewGuid());
    private SqliteConnection Open(string path){var c=new SqliteConnection(new SqliteConnectionStringBuilder{DataSource=path,Pooling=false}.ToString());c.Open();return c;}
    private static void Execute(SqliteConnection c,string sql){using var q=c.CreateCommand();q.CommandText=sql;q.ExecuteNonQuery();}
    private static object? Scalar(SqliteConnection c,string sql){using var q=c.CreateCommand();q.CommandText=sql;return q.ExecuteScalar();}
    [Theory]
    [InlineData(1)] [InlineData(14)] [InlineData(365)] [InlineData(-1)]
    public void LegacyRetentionNeverDeletesExistingBackups(int count)
    {
        var s=new Store(root);var folder=Path.Combine(root,"backups");Directory.CreateDirectory(folder);
        for(int i=0;i<20;i++)File.WriteAllText(Path.Combine(folder,$"companion-{i:D3}.db"),"important "+i);
        File.WriteAllText(Path.Combine(folder,"manual-important.db"),"protected");
        var before=Directory.GetFiles(folder).ToDictionary(p=>Path.GetFileName(p)!,p=>File.ReadAllText(p));
        s.Set("backup-retention",count);s.Set("backup-retention-enabled",true); // Neither old nor speculative settings grant deletion permission.
        s.RetainBackups(count);
        Assert.Equal(before.Count,Directory.GetFiles(folder).Length);
        foreach(var entry in before)Assert.Equal(entry.Value,File.ReadAllText(Path.Combine(folder,entry.Key!)));
    }
    [Fact] public void RetentionOnMissingDirectoryIsHarmless()=>new Store(root).RetainBackups();
    [Fact] public void OnlineBackupContainsCommittedWalAndExcludesUncommittedChanges()
    {
        var s=new Store(root);using var writer=Open(s.DatabasePath);
        Execute(writer,"PRAGMA journal_mode=WAL; PRAGMA wal_autocheckpoint=0; INSERT INTO Settings VALUES('calibration','[10,20]');");
        using var tx=writer.BeginTransaction();using(var q=writer.CreateCommand()){q.Transaction=tx;q.CommandText="UPDATE Settings SET Json='[30,40]' WHERE Key='calibration'";q.ExecuteNonQuery();}
        string path=s.Backup();using var saved=Open(path);
        Assert.Equal("ok",Scalar(saved,"PRAGMA integrity_check"));
        Assert.Null(Scalar(saved,"PRAGMA foreign_key_check"));
        Assert.Equal("[10,20]",Scalar(saved,"SELECT Json FROM Settings WHERE Key='calibration'"));
        tx.Rollback();
    }
    [Fact] public async Task BackupWithConcurrentWriterRemainsAnAtomicSnapshot()
    {
        var s=new Store(root);using var writer=Open(s.DatabasePath);Execute(writer,"PRAGMA journal_mode=WAL; CREATE TABLE AuditPair(Id INTEGER PRIMARY KEY,Value INTEGER); INSERT INTO AuditPair VALUES(1,0),(2,0);");
        using var started=new ManualResetEventSlim();
        var task=Task.Run(()=>{using var other=Open(s.DatabasePath);started.Set();for(int i=1;i<=30;i++)Execute(other,$"BEGIN IMMEDIATE; UPDATE AuditPair SET Value={i}; COMMIT;");});
        Assert.True(started.Wait(TimeSpan.FromSeconds(5)));
        var backups=Enumerable.Range(0,5).Select(_=>s.Backup()).ToArray();await task;
        foreach(string backup in backups){using var copy=Open(backup);Assert.Equal("ok",Scalar(copy,"PRAGMA integrity_check"));Assert.Equal(1L,Scalar(copy,"SELECT COUNT(DISTINCT Value) FROM AuditPair"));}
    }
    [Fact] public void BackupRestoreRetainsExactPrivateSettingsAndCollection()
    {
        var s=new Store(root);s.Import(Exchange.ReadJson(Path.Combine(AppContext.BaseDirectory,"seed.json")));
        s.Set("profile",new Profile(40));s.Set("catch-close-point",new[]{12.25,88.5});s.Set("overlay-home-v4-test",new[]{926,173,10,20});s.Set("fishing-auto-qte",true);s.SetFishDexManual(s.Read<Fish>("Fish")[0].Id,Variant.Shiny,true);
        string backup=s.Backup();var expected=File.ReadAllBytes(backup);s.Set("profile",new Profile(1));s.Set("catch-close-point",new[]{0d,0d});s.Restore(backup);
        Assert.Equal(40,s.Get("profile",new Profile()).Level);Assert.Equal(new[]{12.25,88.5},s.Get("catch-close-point",Array.Empty<double>()));Assert.True(s.Get("fishing-auto-qte",false));Assert.True(Assert.Single(s.ReadFishDex()).Active);Assert.Equal(expected,File.ReadAllBytes(backup));
    }
    [Fact] public void InvalidAndFutureBackupLeaveCurrentDataUntouched()
    {
        var s=new Store(root);s.Set("sentinel",42);string future=s.Backup();using(var db=Open(future))Execute(db,"INSERT INTO DatabaseMigrations VALUES(999,'future')");
        Assert.Throws<InvalidDataException>(()=>s.Restore(future));Assert.Equal(42,s.Get("sentinel",0));
        string bad=Path.Combine(root,"truncated.db");File.WriteAllBytes(bad,[1,2,3]);Assert.ThrowsAny<Exception>(()=>s.Restore(bad));Assert.Equal(42,s.Get("sentinel",0));
    }
    [Fact] public void FailedBackupDoesNotChangeTheSource()
    {
        var s=new Store(root);s.Set("sentinel",42);string blocked=Path.Combine(root,"not-a-directory");File.WriteAllText(blocked,"keep");
        Assert.ThrowsAny<Exception>(()=>s.Backup(Path.Combine(blocked,"backup.db")));Assert.Equal(42,s.Get("sentinel",0));Assert.Equal("keep",File.ReadAllText(blocked));
        Assert.Throws<InvalidOperationException>(()=>s.Backup(s.DatabasePath));
    }
    public void Dispose(){if(Directory.Exists(root))Directory.Delete(root,true);}
}
