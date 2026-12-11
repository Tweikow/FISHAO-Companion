using FishaoCompanion.Core;
using FishaoCompanion.Infrastructure;
using Xunit;

namespace FishaoCompanion.Tests;
public sealed class LegacyStockHistoryTests:IDisposable
{
    private readonly string root=Path.Combine(Path.GetTempPath(),"Fishao-stock-history-"+Guid.NewGuid());
    private Store Fixture(){var s=new Store(root);s.Import(new(1,[new("f","Fish",1,1,5,[],[],"https://www.fishao.net/wiki/fish")],[],[],[]));s.SaveSession(new("s",DateTimeOffset.UtcNow));return s;}
    private static void Add(Store s,string id,Variant variant=Variant.Normal){var at=DateTimeOffset.UtcNow;s.AddCatch(new(id,"s","f",variant,null,"Lake","Dough",at,null,0,null),new("attempt/"+id,"s","Lake","Dough",true,0,0,0,at,id));}
    private static InventorySnapshot Snapshot(string id,int quantity)=>new(id,DateTimeOffset.UtcNow,[new(1,1,quantity==0?[]:[new("f",Variant.Normal,quantity)])]);
    [Fact]public void SyncDecreaseIsNotSaleAndSurvivesReopening(){var s=Fixture();Add(s,"a");Add(s,"b");var snap=Snapshot("sync",1);s.ReplaceInventory(snap);s.ReplaceInventory(snap);s=new Store(root);var movement=Assert.Single(s.LegacyStockMovements(kind:"Sync"));Assert.Equal(-1,movement.Delta);Assert.Null(movement.Amount);Assert.Empty(s.Read<Sale>("Sales"));Assert.Single(s.Synchronizations());var diff=Assert.Single(s.SynchronizationDifferences("sync"));Assert.Equal(2,diff.Before);Assert.Equal(1,diff.Observed);Assert.Equal(-1,diff.Delta);Assert.False(s.HasJournal);}
    [Fact]public void RemovalAndUndoAreNotSales(){var s=Fixture();Add(s,"a",Variant.Shiny);s.RemoveInventory(["a"]);s.UndoInventoryRemoval();Assert.Equal(-1,Assert.Single(s.LegacyStockMovements(kind:"Removal")).Delta);Assert.Equal(1,Assert.Single(s.LegacyStockMovements(kind:"Compensation")).Delta);Assert.Empty(s.Read<Sale>("Sales"));Assert.True(s.Read<Catch>("Catches").Single().Held);}
    [Fact]public void HistoricalSalesRemainReadableWithoutInventingNewSales(){var s=Fixture();Add(s,"a");Add(s,"b");HistoricalSaleFixture.Seed(s,["a"],12);var prior=s.Read<Sale>("Sales");s.ReplaceInventory(Snapshot("empty",0));Assert.Equal(prior,s.Read<Sale>("Sales"));Assert.Equal(12,Assert.Single(s.LegacyStockMovements(kind:"Sale")).Amount);Assert.Null(Assert.Single(s.LegacyStockMovements(kind:"Sync")).Amount);}
    [Fact]public void InvalidRemovalRollsBackStockAndHistory(){var s=Fixture();Add(s,"a");Assert.Throws<InvalidOperationException>(()=>s.RemoveInventory(["a","missing"]));Assert.Empty(s.LegacyStockMovements(kind:"Removal"));Assert.True(s.Read<Catch>("Catches").Single().Held);}
    [Fact]public void InvalidScanDoesNotWriteHistoryOrStock(){var s=Fixture();Add(s,"a");Assert.Throws<InvalidDataException>(()=>s.ReplaceInventory(new("bad",DateTimeOffset.UtcNow,[new(2,2,[])])));Assert.Empty(s.Synchronizations());Assert.Empty(s.LegacyStockMovements(kind:"Sync"));Assert.True(s.Read<Catch>("Catches").Single().Held);}
    [Fact]public void UnchangedScanIsStillInSyncHistoryWithoutFakeMovement(){var s=Fixture();Add(s,"a");s.ReplaceInventory(Snapshot("same",1));Assert.Single(s.Synchronizations());Assert.Empty(s.SynchronizationDifferences("same"));Assert.Empty(s.LegacyStockMovements(kind:"Sync"));Assert.Empty(s.Read<Sale>("Sales"));}
    [Fact]public void NewV1CaptureMovementSurvivesReopen(){var s=Fixture();Add(s,"a");var movement=Assert.Single(new Store(root).LegacyStockMovements(kind:"Catch"));Assert.Equal(1,movement.Delta);Assert.Null(movement.Amount);Assert.Empty(s.LegacyStockMovements(variant:Variant.Shiny));}
    [Fact]public void RetiredProductionSaleWritersAreAbsent(){foreach(string name in new[]{"RecordObservedSale","DisposeCatch","DisposeInventory","DisposeInventoryAtPrices","SaveUnresolvedSale","UndoObservedSale"})Assert.Null(typeof(Store).GetMethod(name));}
    [Fact]public void ManualFinancialSaleIsRejected(){var s=Fixture().MigrateIsolatedCopy(root+"-v2");try{Assert.Throws<InvalidDataException>(()=>s.RecordManualFinancial(new("retired",DateTimeOffset.UtcNow,"FB","In","Sale",10)));Assert.Empty(s.FinancialLedger());}finally{Directory.Delete(s.Root,true);}}
    public void Dispose(){if(Directory.Exists(root))Directory.Delete(root,true);}
}
