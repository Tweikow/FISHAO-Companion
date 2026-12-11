using FishaoCompanion.Core;
using FishaoCompanion.Infrastructure;
using Xunit;

namespace FishaoCompanion.Tests;
public sealed class InventorySafeMemoryTests
{
    private static readonly Fish[] Catalogue=[new("1","Marine Betta",1,1,100,[],[],"source"),new("2","Betta Brownorum",1,1,100,[],[],"source")];
    private static readonly string Thumb=new('A',64),Title=new('B',64);
    private static InventoryVisualConfirmation Entry(string id="1")=>new(id,Variant.Normal,Thumb,Title,DateTimeOffset.UtcNow);
    private static InventoryStack? Recall(string[] headers,string[] descriptions,int? quantity=8,Variant variant=Variant.Normal)=>InventorySafeMemory.Recall([Entry()],[(Thumb,Title)],headers,descriptions,Catalogue,variant,quantity);
    [Fact] public void UnreadableOcrCanRecallExactPair()=>Assert.Equal(new InventoryStack("1",Variant.Normal,8),Recall([],[]));
    [Fact] public void QuantityIsFresh()=>Assert.Equal(new InventoryStack("1",Variant.Normal,3),Recall([],[],3));
    [Fact] public void ContradictoryTitleRejected()=>Assert.Null(Recall(["Betta Brownorum"],[]));
    [Fact] public void ContradictoryDescriptionRejected()=>Assert.Null(Recall([], ["Betta Brownorum is a fish."]));
    [Fact] public void ApproximateOtherTitleRejected()=>Assert.Null(Recall(["Betta Brownorun"],[]));
    [Fact] public void ConflictingOcrRejected()=>Assert.Null(Recall(["Marine Betta","Betta Brownorum"],[]));
    [Fact] public void ShinyNotRecalledFromNormal()=>Assert.Null(Recall([],[],8,Variant.Shiny));
    [Theory][InlineData(0)][InlineData(-1)][InlineData(100001)] public void InvalidQuantityRejected(int count)=>Assert.Null(Recall([],[],count));
    [Fact] public void MissingQuantityRejected()=>Assert.Null(Recall([],[],null));
    [Fact] public void ChangedFingerprintRejected()=>Assert.Null(InventorySafeMemory.Recall([Entry()],[(Thumb,new string('C',64))],[],[],Catalogue,Variant.Normal,8));
    [Fact] public void AmbiguousAlignedKeysRejected()=>Assert.Null(InventorySafeMemory.Recall([Entry(),Entry("2") with{Title=new string('C',64)}],[(Thumb,Title),(Thumb,new string('C',64))],[],[],Catalogue,Variant.Normal,8));
    [Fact] public void ExplicitCorrectionReplacesExactKey()=>Assert.Equal("2",Assert.Single(InventorySafeMemory.Merge([Entry()],[Entry("2")])).FishId);
    [Fact] public void NewMemorySeparateAndPersistent(){string root=Path.Combine(Path.GetTempPath(),"Fishao-safe-visual-"+Guid.NewGuid());try{var store=new Store(root);store.Set("inventory-confirmed-visuals-v1",new[]{Entry("2")});Assert.Empty(store.Get(InventorySafeMemory.StoreKey,Array.Empty<InventoryVisualConfirmation>()));store.Set(InventorySafeMemory.StoreKey,new[]{Entry()});Assert.Equal("1",Assert.Single(new Store(root).Get(InventorySafeMemory.StoreKey,Array.Empty<InventoryVisualConfirmation>())).FishId);}finally{Directory.Delete(root,true);}}
    [Theory]
    [InlineData("BETTA", "BETTA")]
    [InlineData("BETTA", "BEIUBROWNORIMI")]
    public void SharedWordCannotIdentifyMarineBetta(string first,string second)
    {
        var result=InventoryRecognition.Analyze([first,second,"BETTA"],[],Catalogue);
        Assert.Null(result.Fish);
        Assert.False(result.Conflict);
    }
    [Fact] public void ActualBrownorumReadingsRecallConfirmedIdentity()
    {
        Assert.Equal(new InventoryStack("2",Variant.Normal,8),InventorySafeMemory.Recall([Entry("2")],[(Thumb,Title)],["BEIUBROWNORIMI","BETTA","BETTA"],["THIS SMALL FISH CAN BE FOUND IN MANY DIFFERENT LOCATIONS IN INDONESIA AND MALAYSIA."],Catalogue,Variant.Normal,8));
    }
    [Fact] public void CompleteMarineBettaStillBlocksBrownorumMemory()=>Assert.Null(InventorySafeMemory.Recall([Entry("2")],[(Thumb,Title)],["MARINE BETTA","BETTA","BETTA"],[],Catalogue,Variant.Normal,8));
    [Theory][InlineData("BETTA BROWNORUM","2")][InlineData("MARINE BETTA","1")]
    public void FullNamesStillResolve(string name,string id)=>Assert.Equal(id,InventoryRecognition.ResolveName([name],"",Catalogue)?.Id);
    [Fact] public void UniqueTerminalWordStillWorks()
    {
        Fish[] fish=[new("a","European Anchovy",1,1,100,[],[],"source"),new("b","Marine Betta",1,1,100,[],[],"source")];
        Assert.Equal("a",InventoryRecognition.Analyze(["ANCHOVY","ANCHOVY"],[],fish).Fish?.Id);
    }
}
