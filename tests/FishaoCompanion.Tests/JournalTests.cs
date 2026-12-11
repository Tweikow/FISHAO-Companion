using FishaoCompanion.Core;
using FishaoCompanion.Infrastructure;
using Microsoft.Data.Sqlite;
using Xunit;

namespace FishaoCompanion.Tests;

public sealed class JournalTests:IDisposable
{
    private readonly string root=Path.Combine(Path.GetTempPath(),"Fishao-phase1-"+Guid.NewGuid());
    private static readonly DateTimeOffset Now=DateTimeOffset.UtcNow.AddMinutes(-2);
    private Store V1(int normal=3,int shiny=1){var s=new Store(Path.Combine(root,"v1"));s.Import(new(1,[new("f","Fish",1,1,5,[],[],"https://www.fishao.net/wiki/fish")],[],[],[]));s.SaveSession(new("s",Now));for(int i=0;i<normal+shiny;i++)Add(s,"initial"+i,i<normal?Variant.Normal:Variant.Shiny,Now);return s;}
    private Store V2(int normal=3,int shiny=1)=>V1(normal,shiny).MigrateIsolatedCopy(Path.Combine(root,"v2"));
    private static void Add(Store s,string id,Variant variant=Variant.Normal,DateTimeOffset? utc=null){var t=utc??DateTimeOffset.UtcNow;s.AddCatch(new(id,"s","f",variant,null,"a","b",t,null,0,null),new("attempt-"+id,"s","a","b",true,0,0,0,t,id));}
    private static InventorySnapshot Snapshot(int quantity,bool shiny=false)=>new(Guid.NewGuid().ToString("N"),DateTimeOffset.UtcNow,[new(1,1,[new("f",shiny?Variant.Shiny:Variant.Normal,quantity)])]);
    private static void Consistent(Store s){var held=s.Read<Catch>("Catches").Where(x=>x.Held).GroupBy(x=>(x.FishId,x.Variant)).ToDictionary(x=>x.Key,x=>x.Count());var ledger=s.Movements().GroupBy(x=>(x.FishId,x.Variant)).ToDictionary(x=>x.Key,x=>x.Sum(y=>y.Delta));foreach(var k in held.Keys.Union(ledger.Keys))Assert.Equal(held.GetValueOrDefault(k),ledger.GetValueOrDefault(k));Assert.Equal(2,Store.VerifyDatabase(s.DatabasePath).SchemaVersion);}
    [Fact] public void CopyMigrationPreservesV1AndDoesNotInventCatches(){var source=V1();var original=source.Read<Catch>("Catches");var target=source.MigrateIsolatedCopy(Path.Combine(root,"v2"));Assert.False(source.HasJournal);Assert.Equal(original,target.Read<Catch>("Catches"));Assert.All(target.Movements(),x=>Assert.Equal("OpeningBalance",x.Kind));Assert.Empty(target.Read<Sale>("Sales"));Consistent(target);}
    [Fact] public async Task MigrationSerializesConcurrentSourceWriterWithoutMixingSnapshots()
    {
        var source=V1();using var entered=new ManualResetEventSlim();using var release=new ManualResetEventSlim();
        source.ProtectionFault=stage=>{if(stage=="migration-after-ddl"){entered.Set();Assert.True(release.Wait(TimeSpan.FromSeconds(10)));}};
        var migration=Task.Run(()=>source.MigrateIsolatedCopy(Path.Combine(root,"v2")));
        Assert.True(entered.Wait(TimeSpan.FromSeconds(10)));
        var writer=Task.Run(()=>new Store(source.Root).Set("concurrent-setting",42));
        try{await Task.Delay(50);Assert.False(writer.IsCompleted);}finally{release.Set();}
        var destination=await migration;await writer;
        Assert.Equal(42,source.Get("concurrent-setting",0));Assert.Equal(0,destination.Get("concurrent-setting",0));
        Assert.False(source.HasJournal);Consistent(destination);
    }
    [Theory][InlineData("migration-after-ddl")][InlineData("migration-before-commit")]
    public void MigrationRollbackLeavesUsableV1Copy(string stage){var source=V1();source.ProtectionFault=x=>{if(x==stage)throw new IOException("fault");};string target=Path.Combine(root,"failed");Assert.Throws<IOException>(()=>source.MigrateIsolatedCopy(target));Assert.False(new Store(target).HasJournal);Assert.Equal(4,new Store(target).Read<Catch>("Catches").Length);}
    [Fact] public void CapturesAreIdempotentAndVariantsSeparate(){var s=V2();Add(s,"fresh",Variant.Shiny,Now);Add(s,"fresh",Variant.Shiny,Now);Assert.Single(s.Movements().Where(x=>x.Kind=="Catch"));Assert.Equal(Variant.Shiny,s.Movements().Single(x=>x.Kind=="Catch").Variant);Consistent(s);}
    [Fact] public void ManualRemovalAndUndoAreCompensations(){var s=V2();s.RemoveInventory(["initial0","initial1"]);Assert.Equal(2,s.UndoInventoryRemoval());Assert.Equal(0,s.UndoInventoryRemoval());Assert.Single(s.Movements().Where(x=>x.Kind=="Compensation"));Consistent(s);}
    [Theory][InlineData(Variant.Normal)][InlineData(Variant.Shiny)]
    public void SalesPreserveIdentityAndHistoryAfterUndo(Variant variant){var s=V2();HistoricalSaleFixture.Seed(s,[variant==Variant.Shiny?"initial3":"initial0"],12);var sale=s.Movements().Single(x=>x.Kind=="Sale");Assert.Equal(variant,sale.Variant);Assert.Equal(1,s.CompensateEvent(sale.EventId));Assert.Single(s.Read<Sale>("Sales"));Assert.Empty(s.EffectiveSales());Assert.Equal(12,sale.Amount);Assert.Equal(-12,s.Movements().Single(x=>x.Kind=="Compensation").Amount);Consistent(s);}
    [Fact] public void UnknownRevenueStaysUnknown(){var s=V2();var price=new Price("f",Variant.Normal,DateOnly.FromDateTime(DateTime.UtcNow),12,null,DateTimeOffset.UtcNow,"https://www.fishao.net/wiki/fish");s.Import(new(1,[],[],[],[price]));HistoricalSaleFixture.Seed(s,["initial0"],12,"Vente déclarée au prix wiki");Assert.Null(s.Movements().Single(x=>x.Kind=="Sale").Amount);Consistent(s);}
    [Fact] public void CompleteSyncAndCompensationHaveNoRevenue(){var s=V2();string id=s.ReconcileInventory(Snapshot(1),false,s.InventoryVersion());Assert.Equal(1,s.Read<Catch>("Catches").Count(x=>x.Held));Assert.Equal(2,s.Movements().Count(x=>x.Kind=="Sync"));Assert.All(s.Movements().Where(x=>x.Kind=="Sync"),x=>Assert.Null(x.Amount));Assert.Equal(3,s.CompensateEvent(id));Assert.Equal("Compensated",s.Synchronizations().Single().Status);Consistent(s);}
    [Fact] public void PartialSyncDoesNotInferMissingFishAsZero(){var s=V2();s.ReconcileInventory(Snapshot(1),true,s.InventoryVersion());Assert.Single(s.Read<Catch>("Catches").Where(x=>x.Held&&x.Variant==Variant.Shiny));Consistent(s);}
    [Fact] public void PartialMissingPageIsAcceptedWithoutErasingOtherStock(){var s=V2();var snap=new InventorySnapshot("partial",DateTimeOffset.UtcNow,[new(2,3,[new("f",Variant.Normal,2)])]);s.ReconcileInventory(snap,true,s.InventoryVersion());Assert.Equal(3,s.Read<Catch>("Catches").Count(x=>x.Held));Consistent(s);}
    [Fact] public void MissingCompletePageRejectsWithoutChangingStock(){var s=V2();Assert.Throws<InvalidDataException>(()=>s.ReconcileInventory(new("missing",DateTimeOffset.UtcNow,[new(2,3,[])]),false,s.InventoryVersion()));Consistent(s);Assert.Empty(s.Synchronizations());}
    [Fact] public void LaterCatchIsPreservedByRebase(){var s=V2();var basis=s.InventoryVersion();var snap=Snapshot(2);Add(s,"later");s.ReconcileInventory(snap,true,basis);Assert.Equal(3,s.Read<Catch>("Catches").Count(x=>x.Held&&x.Variant==Variant.Normal));Assert.True(s.Read<Catch>("Catches").Single(x=>x.Id=="later").Held);Consistent(s);}
    [Fact] public void LaterRemovalIsPreservedByRebase(){var s=V2();var basis=s.InventoryVersion();var snap=Snapshot(2);s.RemoveInventory(["initial0"]);s.ReconcileInventory(snap,true,basis);Assert.Single(s.Read<Catch>("Catches").Where(x=>x.Held&&x.Variant==Variant.Normal));Consistent(s);}
    [Fact] public void ChangesDuringObservationRequireNewScan(){var s=V2();var basis=s.InventoryVersion();Add(s,"during");Assert.Throws<InvalidOperationException>(()=>s.ReconcileInventory(Snapshot(2),true,basis));Assert.Empty(s.Synchronizations());Consistent(s);}
    [Fact] public void WrongEpochRejects(){var s=V2();Assert.Throws<InvalidOperationException>(()=>s.ReconcileInventory(Snapshot(1),true,new(0,"old")));Consistent(s);}
    [Fact] public void RepeatedSynchronizationIsIdempotent(){var s=V2();var snap=Snapshot(2);var basis=s.InventoryVersion();var id=s.ReconcileInventory(snap,true,basis);Assert.Equal(id,s.ReconcileInventory(snap,true,basis));Assert.Single(s.Synchronizations());Consistent(s);}
    [Fact] public void SyncFailureRollsBackStockJournalAndHistory(){var s=V2();s.ProtectionFault=x=>{if(x=="sync-before-commit")throw new IOException("fault");};Assert.Throws<IOException>(()=>s.ReconcileInventory(Snapshot(1),true,s.InventoryVersion()));Assert.Empty(s.Synchronizations());Assert.All(s.Movements(),x=>Assert.Equal("OpeningBalance",x.Kind));Consistent(s);}
    [Fact] public async Task WritersFromDifferentStoresSerialize(){var s=V2();var other=new Store(s.Root);await Task.WhenAll(Task.Run(()=>Add(s,"writer1")),Task.Run(()=>Add(other,"writer2")));Assert.Equal(2,s.InventoryVersion().Revision);Consistent(s);}
    [Fact] public void RestoreChangesEpochAndRejectsOldObservation(){var s=V2();var stamp=s.InventoryVersion();string backup=s.Backup();Add(s,"after-backup");s.Restore(backup);Assert.NotEqual(stamp.Epoch,s.InventoryVersion().Epoch);Assert.Throws<InvalidOperationException>(()=>s.ReconcileInventory(Snapshot(1),true,stamp));Consistent(s);}
    [Fact] public void HistoricalSaleAndCurrentRemovalAreJournaled(){var s=V2();HistoricalSaleFixture.Seed(s,["initial0"],7);s.RemoveInventory(["initial1"]);Assert.Single(s.Movements(),x=>x.Kind=="Sale");Assert.Single(s.Movements(),x=>x.Kind=="Removal");Assert.Null(s.Movements().Single(x=>x.Kind=="Removal").Amount);Consistent(s);}
    [Fact] public void QuotedPricesAreNotClaimedAsReceivedCash(){var s=V2();var price=new Price("f",Variant.Normal,DateOnly.FromDateTime(DateTime.UtcNow),12,null,DateTimeOffset.UtcNow,"https://www.fishao.net/wiki/fish");s.Import(new(1,[],[],[],[price]));HistoricalSaleFixture.Seed(s,["initial0"],12,"Vente déclarée au prix wiki");Assert.Null(s.Movements().Single(x=>x.Kind=="Sale").Amount);Consistent(s);}
    [Fact] public void LegacyReplaceUsesJournalInV2(){var s=V2();s.ReplaceInventory(Snapshot(2));Assert.Single(s.Synchronizations());Consistent(s);}
    [Fact] public void InvalidUnknownVariantRollsBackMigration(){var s=V1();Add(s,"ambiguous",Variant.Unknown);string target=Path.Combine(root,"v2");Assert.Throws<InvalidDataException>(()=>s.MigrateIsolatedCopy(target));Assert.False(new Store(target).HasJournal);}
    [Fact] public void DuplicateIdWithDifferentIdentityIsRejected(){var s=V2();Assert.Throws<InvalidDataException>(()=>Add(s,"initial0",Variant.Shiny,Now));Consistent(s);}
    [Fact] public void OverlappingNegativeCompensationRollsBackWhenStockUnavailable(){var s=V2();var snap=Snapshot(5);var id=s.ReconcileInventory(snap,true,s.InventoryVersion());s.RemoveInventory(s.Read<Catch>("Catches").Where(x=>x.Held).Select(x=>x.Id));Assert.Throws<InvalidOperationException>(()=>s.CompensateEvent(id));Consistent(s);}
    [Fact] public void RetentionPreviewNeverDeletesAndHonorsProtectionAgeAndNewest(){var s=V2();for(int i=0;i<3;i++)s.CreateManualBackup();var history=s.BackupHistory();Assert.Equal(3,history.Length);Assert.Empty(s.PreviewBackupRetention(new(1,1),DateTimeOffset.UtcNow.AddDays(40)));foreach(var entry in history)s.ProtectBackup(entry.File,false);Assert.Empty(s.PreviewBackupRetention(new(1,30)));Assert.Equal(2,s.PreviewBackupRetention(new(1,30),DateTimeOffset.UtcNow.AddDays(40)).Length);s.SaveRetentionPreviewPolicy(new(1,30,DateTimeOffset.UtcNow));s.RetainBackups(1);Assert.All(history,x=>Assert.True(File.Exists(x.File)));Consistent(s);}
    [Fact] public void JournalFiltersPeriodFishVariantAndKind(){var s=V2();Add(s,"filter",Variant.Shiny);Assert.Single(s.Movements(DateTimeOffset.UtcNow.AddMinutes(-1),"f",Variant.Shiny,"Catch"));Assert.Empty(s.Movements(fishId:"absent"));Assert.Empty(s.Movements(kind:"Sale"));Consistent(s);}
    public void Dispose(){SqliteConnection.ClearAllPools();if(Directory.Exists(root))Directory.Delete(root,true);}
}
