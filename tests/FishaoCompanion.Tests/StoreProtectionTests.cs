using System.Security.Cryptography;
using FishaoCompanion.Core;
using FishaoCompanion.Infrastructure;
using Microsoft.Data.Sqlite;
using Xunit;

namespace FishaoCompanion.Tests;

public sealed class StoreProtectionTests:IDisposable
{
    private readonly string root=Path.Combine(Path.GetTempPath(),"Fishao-protection-"+Guid.NewGuid());
    private Store S(string folder="source"){var s=new Store(Path.Combine(root,folder));s.Set("sentinel",1);return s;}
    private void Sql(string path,string sql){using var c=new SqliteConnection(new SqliteConnectionStringBuilder{DataSource=path,Pooling=false}.ToString());c.Open();using var q=c.CreateCommand();q.CommandText=sql;q.ExecuteNonQuery();}
    private string Hash(string path)=>Convert.ToHexString(SHA256.HashData(File.ReadAllBytes(path)));
    private string InvalidCopy(Store s,string sql){string path=Path.Combine(root,Guid.NewGuid().ToString("N")+".db");File.Copy(s.DatabasePath,path);Sql(path,sql);return path;}
    [Theory]
    [InlineData("UPDATE DatabaseMigrations SET Version=2")]
    [InlineData("UPDATE DatabaseMigrations SET Version=999")]
    [InlineData("DELETE FROM DatabaseMigrations")]
    [InlineData("DROP TABLE DatabaseMigrations")]
    [InlineData("UPDATE DatabaseMigrations SET AppliedUtc='invalid'")]
    [InlineData("CREATE TABLE BusinessEvents(Id TEXT PRIMARY KEY)")]
    public void IncompatibleSchemaIsPreservedBeforeConstructorAndWrite(string sql)
    {
        var s=S();Sql(s.DatabasePath,sql);string hash=Hash(s.DatabasePath);
        Assert.Throws<InvalidDataException>(()=>new Store(s.Root));Assert.Equal(hash,Hash(s.DatabasePath));
        Assert.Throws<InvalidDataException>(()=>s.Set("sentinel",2));Assert.Equal(hash,Hash(s.DatabasePath));
    }
    [Theory]
    [InlineData("UPDATE Settings SET Json='broken' WHERE Key='sentinel'")]
    [InlineData("INSERT INTO Settings VALUES('profile','{\"Level\":0}')")]
    [InlineData("INSERT INTO Settings VALUES('profile','{\"Level\":40,\"ServerTimeZone\":\"invalid-zone\"}')")]
    [InlineData("INSERT INTO Settings VALUES('catch-close-calibration-v1','{}')")]
    [InlineData("DROP INDEX IX_Catches_Fish")]
    [InlineData("DROP TABLE Notifications")]
    [InlineData("CREATE TRIGGER unexpected AFTER INSERT ON Settings BEGIN DELETE FROM Catches; END")]
    [InlineData("PRAGMA writable_schema=ON;UPDATE sqlite_master SET sql=replace(sql,'Normal','normal') WHERE name='Prices';PRAGMA writable_schema=OFF;")]
    public void InvalidBackupCannotReplaceTarget(string sql)
    {
        var source=S();string bad=InvalidCopy(source,sql);var target=S("target");target.Set("sentinel",42);string before=Hash(target.DatabasePath);
        Assert.ThrowsAny<Exception>(()=>target.Restore(bad));Assert.Equal(before,Hash(target.DatabasePath));Assert.Equal(42,target.Get("sentinel",0));
    }
    [Fact] public void InvalidForeignKeysAreRejectedForBackupAndRestore()
    {
        var source=S();source.Import(new(1,[new("f","Fish",1,1,5,[],[],"https://www.fishao.net/wiki/fish")],[],[],[]));source.SaveSession(new("s",DateTimeOffset.UtcNow));
        var item=new Catch("c","s","f",Variant.Normal,2,"A","B",DateTimeOffset.UtcNow,null,0,null);source.AddCatch(item,new("a","s","A","B",true,0,0,0,item.Utc,"c"));
        Sql(source.DatabasePath,"PRAGMA foreign_keys=OFF;UPDATE Catches SET FishId='missing'");
        Assert.Throws<InvalidDataException>(()=>source.Backup());var target=S("target");Assert.Throws<InvalidDataException>(()=>target.Restore(source.DatabasePath));Assert.Empty(target.Read<Catch>("Catches"));
    }
    [Theory]
    [InlineData("backup-before-copy")][InlineData("backup-after-copy")][InlineData("backup-before-publish")]
    public void InterruptedBackupNeverPublishesAnInvalidFile(string stage)
    {
        var s=S();string destination=Path.Combine(root,"published.db");s.ProtectionFault=at=>{if(at==stage)throw new IOException("Simulated full disk or I/O error");};
        Assert.Throws<IOException>(()=>s.Backup(destination));Assert.False(File.Exists(destination));Assert.Equal(1,s.Get("sentinel",0));
    }
    [Fact] public void InsufficientSpaceIsRefusedBeforeCopy(){var s=S();s.AvailableSpace=()=>0;Assert.Throws<IOException>(()=>s.Backup());Assert.Empty(Directory.GetFiles(Path.Combine(s.Root,"backups"),"*.db"));}
    [Fact] public void InaccessibleDestinationPreservesExistingFile(){var s=S();string destination=Path.Combine(root,"existing.db");File.WriteAllText(destination,"keep");Assert.Throws<IOException>(()=>s.Backup(destination));Assert.Equal("keep",File.ReadAllText(destination));}
    [Fact] public async Task SimultaneousBackupsAreUniqueAndVerified()
    {
        var s=S();var paths=await Task.WhenAll(Enumerable.Range(0,12).Select(_=>Task.Run(()=>new Store(s.Root).Backup())));
        Assert.Equal(12,paths.Distinct().Count());foreach(var path in paths){var verified=Store.VerifyDatabase(path);Assert.Equal(Hash(path),verified.Sha256);Assert.True(File.Exists(path+".verification.json"));}
    }
    [Fact] public void ChangedHashIsRejectedEvenWithValidJson(){var s=S();string backup=s.Backup();Sql(backup,"UPDATE Settings SET Json='2' WHERE Key='sentinel'");Assert.Throws<InvalidDataException>(()=>s.Restore(backup));Assert.Equal(1,s.Get("sentinel",0));}
    [Fact] public void InactiveUncertainCollectionEvidenceIsPreserved(){var s=S();s.Set("fishdex-proof-v1/retired",new FishDexProof("retired","missing",Variant.Unknown,"Synthetic retired evidence",null,DateTimeOffset.UtcNow,false,Active:false));string backup=s.Backup();Assert.NotNull(Store.VerifyDatabase(backup));Assert.False(s.ReadFishDex().Single().Active);}
    [Fact] public void ActiveDanglingCollectionEvidenceIsRejected(){var s=S();s.Set("fishdex-proof-v1/active",new FishDexProof("active","missing",Variant.Normal,"Synthetic active evidence",null,DateTimeOffset.UtcNow,false));Assert.Throws<InvalidDataException>(()=>s.Backup());}
    [Theory]
    [InlineData("restore-after-safety")][InlineData("restore-after-prepare")][InlineData("restore-before-replace")][InlineData("restore-after-replace")][InlineData("restore-after-verify")]
    public void RestoreFailurePreservesCurrentStateOrBlocksUntilExplicitRecovery(string stage)
    {
        var s=S();string backup=s.Backup();s.Set("sentinel",42);s.ProtectionFault=at=>{if(at==stage)throw new IOException("Simulated replacement failure");};
        Assert.Throws<IOException>(()=>s.Restore(backup));s.ProtectionFault=null;
        if(File.Exists(Path.Combine(s.Root,"restore-in-progress.json"))){Assert.Throws<InvalidDataException>(()=>new Store(s.Root));Store.RecoverInterruptedRestore(s.Root);}
        Assert.Equal(42,new Store(s.Root).Get("sentinel",0));Assert.NotEmpty(Directory.GetFiles(Path.Combine(s.Root,"backups"),"*.db"));
    }
    [Fact] public void ExternalConnectionRefusesReplacementAndRetainsWal()
    {
        var s=S();string backup=s.Backup();using var external=new SqliteConnection("Pooling=False;Data Source="+s.DatabasePath);external.Open();using(var q=external.CreateCommand()){q.CommandText="PRAGMA journal_mode=WAL";q.ExecuteNonQuery();}s.Set("sentinel",42);
        Assert.ThrowsAny<Exception>(()=>s.Restore(backup));Assert.Equal(42,s.Get("sentinel",0));
    }
    [Fact] public async Task QueuedWritersWaitForRestoreAndResumeOnTheRestoredDatabase()
    {
        var s=S();string backup=s.Backup();s.Set("sentinel",42);using var entered=new ManualResetEventSlim();using var release=new ManualResetEventSlim();
        s.ProtectionFault=at=>{if(at=="restore-after-prepare"){entered.Set();Assert.True(release.Wait(TimeSpan.FromSeconds(10)));}};
        var restore=Task.Run(()=>s.Restore(backup));Assert.True(entered.Wait(TimeSpan.FromSeconds(10)));
        var writer=Task.Run(()=>new Store(s.Root).Set("after-restore",7));await Task.Delay(50);Assert.False(writer.IsCompleted);release.Set();await restore;await writer;
        Assert.Equal(1,s.Get("sentinel",0));Assert.Equal(7,s.Get("after-restore",0));Assert.Equal(1,s.RestoreGeneration);
    }
    public void Dispose(){if(Directory.Exists(root))Directory.Delete(root,true);}
}
