using FishaoCompanion.Core;
using FishaoCompanion.Infrastructure;
using Xunit;

namespace FishaoCompanion.Tests;

public sealed class InventorySyncTests:IDisposable
{
    private readonly string root=Path.Combine(Path.GetTempPath(),"Fishao-inventory-"+Guid.NewGuid());
    private readonly Fish[] fish=Enumerable.Range(1,12).Select(i=>new Fish(i.ToString(),"Fish "+i,1,1,100,[],[],"https://www.fishao.net/wiki/fish/"+i)).ToArray();
    private InventorySnapshot Snapshot(params InventoryPage[] pages)=>new(Guid.NewGuid().ToString("N"),DateTimeOffset.UtcNow,pages);
    private Store Create(){var s=new Store(root);s.Import(new(1,fish,[],[],[]));return s;}
    [Fact]public void OnePageReplacesStockWithoutCreatingCatchesOrSales()
    {
        var store=Create();store.SaveSession(new("s",DateTimeOffset.UtcNow));
        var old=new Catch("old","s","1",Variant.Normal,20,"Lake","Dough",DateTimeOffset.UtcNow.AddMinutes(-1),5,0,1);
        store.AddCatch(old,new("a","s","Lake","Dough",true,0,1,0,old.Utc,old.Id));
        var snapshot=Snapshot(new InventoryPage(1,1,[new("2",Variant.Normal,9),new("3",Variant.Shiny,2)]));store.ReplaceInventory(snapshot);
        var all=store.Read<Catch>("Catches");Assert.Equal(11,all.Count(c=>c.Held));Assert.False(all.Single(c=>c.Id=="old").Held);
        Assert.Single(all,c=>c.Origin!=InventorySnapshot.Origin);Assert.Single(store.Read<Attempt>("Attempts"));Assert.Empty(store.Read<Sale>("Sales"));
        Assert.All(all.Where(c=>c.Held),c=>{Assert.Null(c.SizeCm);Assert.Null(c.Xp);Assert.Null(c.ValueAtCatch);});
        store.ReplaceInventory(snapshot);Assert.Equal(12,store.Read<Catch>("Catches").Length);
        Assert.NotEmpty(Directory.GetFiles(Path.Combine(root,"backups"),"*.db"));
    }
    [Fact]public void MultiPageSnapshotAccumulatesEverySpecies()
    {
        var store=Create();var page1=Enumerable.Range(1,10).Select(i=>new InventoryStack(i.ToString(),Variant.Normal,i)).ToArray();
        store.ReplaceInventory(Snapshot(new InventoryPage(1,2,page1),new(2,2,[new("11",Variant.Normal,5),new("12",Variant.Normal,7)])));
        Assert.Equal(67,store.Read<Catch>("Catches").Count(c=>c.Held));
    }
    [Fact]public void IncompletePagesNeverClearStock()
    {
        var store=Create();store.ReplaceInventory(Snapshot(new InventoryPage(1,1,[new("1",Variant.Normal,4)])));
        Assert.Throws<InvalidDataException>(()=>store.ReplaceInventory(Snapshot(new InventoryPage(1,2,[new("2",Variant.Normal,1)]))));
        Assert.Equal(4,store.Read<Catch>("Catches").Count(c=>c.Held));
    }
    [Fact]public void UnknownSpeciesNeverClearsStock()
    {
        var store=Create();store.ReplaceInventory(Snapshot(new InventoryPage(1,1,[new("1",Variant.Normal,4)])));
        Assert.Throws<InvalidDataException>(()=>store.ReplaceInventory(Snapshot(new InventoryPage(1,1,[new("unknown",Variant.Normal,1)]))));
        Assert.Equal(4,store.Read<Catch>("Catches").Count(c=>c.Held));
    }
    [Fact]public void DuplicateSpeciesAcrossPagesAreRejected()
    {
        var rows=Enumerable.Range(1,10).Select(i=>new InventoryStack(i.ToString(),Variant.Normal,1)).ToArray();
        Assert.Throws<InvalidDataException>(()=>Snapshot(new InventoryPage(1,2,rows),new(2,2,[rows[0]])).Validate(fish));
    }
    [Fact]public void NewCatchDuringReviewPreventsReplacement()
    {
        var store=Create();var snapshot=Snapshot(new InventoryPage(1,1,[new("1",Variant.Normal,4)]));store.SaveSession(new("s",DateTimeOffset.UtcNow));
        var item=new Catch("new","s","1",Variant.Normal,20,"Lake","Dough",snapshot.ObservedUtc.AddSeconds(1),5,0,1);
        store.AddCatch(item,new("a","s","Lake","Dough",true,0,1,0,item.Utc,item.Id));
        Assert.Throws<InvalidOperationException>(()=>store.ReplaceInventory(snapshot));Assert.True(store.Read<Catch>("Catches").Single().Held);
    }
    [Fact]public void RepeatedSyncDoesNotAccumulateStockOrRestoreOldRemoval()
    {
        var store=Create();store.ReplaceInventory(Snapshot(new InventoryPage(1,1,[new("1",Variant.Normal,4)])));
        store.RemoveInventory(store.Read<Catch>("Catches").Where(c=>c.Held).Select(c=>c.Id));
        store.ReplaceInventory(Snapshot(new InventoryPage(1,1,[new("2",Variant.Normal,3)])));Assert.Equal(0,store.UndoInventoryRemoval());
        Assert.Equal(3,store.Read<Catch>("Catches").Count(c=>c.Held));
    }
    [Fact]public void InvalidQuantitiesAndUnfilledMiddlePageAreRejected()
    {
        foreach(int count in new[]{0,-1,100001})Assert.Throws<InvalidDataException>(()=>Snapshot(new InventoryPage(1,1,[new("1",Variant.Normal,count)])).Validate(fish));
        Assert.Throws<InvalidDataException>(()=>Snapshot(new InventoryPage(1,2,[new("1",Variant.Normal,1)]),new(2,2,[new("2",Variant.Normal,1)])).Validate(fish));
    }
    [Fact]public void OlderSnapshotCannotOverwriteNewerStock()
    {
        var store=Create();var fresh=Snapshot(new InventoryPage(1,1,[new("1",Variant.Normal,4)]));store.ReplaceInventory(fresh);
        var old=Snapshot(new InventoryPage(1,1,[new("2",Variant.Normal,1)])) with{ObservedUtc=fresh.ObservedUtc.AddMinutes(-1)};
        Assert.Throws<InvalidOperationException>(()=>store.ReplaceInventory(old));Assert.Equal(4,store.Read<Catch>("Catches").Count(c=>c.Held));
    }
    public void Dispose(){if(Directory.Exists(root))Directory.Delete(root,true);}
}
