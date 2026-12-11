using FishaoCompanion.Core;
using Xunit;

namespace FishaoCompanion.Tests;
public sealed class InventorySafeScanTests
{
    private static Fish F(string id,string name)=>new(id,name,1,1,100,[],[],"source");
    private static readonly Fish[] Fish=[F("1","Marine Betta"),F("2","Betta Brownorum"),F("3","Longnose Butterfly")];
    [Fact]public void ExactTitleAccepted()=>Assert.Equal(new InventoryStack("2",Variant.Normal,8),InventoryRecognition.StrictStack(["Betta Brownorum"],[],Fish,Variant.Normal,8));
    [Fact]public void ConflictingDescriptionRejected()=>Assert.Null(InventoryRecognition.StrictStack(["Marine Betta"],["Betta Brownorum is a fish."],Fish,Variant.Normal,8));
    [Fact]public void ConflictingTitlesRejected()=>Assert.Null(InventoryRecognition.StrictStack(["Marine Betta","Betta Brownorum"],[],Fish,Variant.Normal,8));
    [Fact]public void DescriptionOnlyNeedsConfirmation()=>Assert.Null(InventoryRecognition.StrictStack([],["Betta Brownorum is a fish."],Fish,Variant.Normal,8));
    [Fact]public void ApproximateTitleNeedsConfirmation()=>Assert.Null(InventoryRecognition.StrictStack(["Longnose Butterfiy"],["Longnose Butterfly is a fish."],Fish,Variant.Normal,7));
    [Theory][InlineData(0)][InlineData(-1)][InlineData(100001)]public void InvalidQuantityRejected(int count)=>Assert.Null(InventoryRecognition.StrictStack(["Marine Betta"],[],Fish,Variant.Normal,count));
    [Fact]public void UnknownVariantRejected()=>Assert.Null(InventoryRecognition.StrictStack(["Marine Betta"],[],Fish,Variant.Unknown,8));
    [Fact]public void ThreeConsecutiveReadingsRequired(){var g=new InventoryReadingGate(3);var row=new InventoryStack("2",Variant.Normal,8);Assert.False(g.Observe(row));Assert.False(g.Observe(row));Assert.False(g.Observe(null));Assert.False(g.Observe(row));Assert.False(g.Observe(row));Assert.True(g.Observe(row));}
    private static Catch Held(string id,string fish,Variant variant=Variant.Normal)=>new(id,"s",fish,variant,null,"","",DateTimeOffset.UtcNow,null,0,null);
    [Fact]public void ReviewShowsAdditionsRemovalsAndSeparateVariants(){var rows=InventorySyncReview.Compare([Held("a","1"),Held("b","1",Variant.Shiny),Held("c","3")],[new("2",Variant.Normal,8),new("1",Variant.Shiny,1)]);Assert.Contains(rows,x=>x.FishId=="1"&&x.Variant==Variant.Normal&&x.Delta==-1);Assert.Contains(rows,x=>x.FishId=="1"&&x.Variant==Variant.Shiny&&x.Delta==0);Assert.Contains(rows,x=>x.FishId=="2"&&x.Delta==8);Assert.Contains(rows,x=>x.FishId=="3"&&x.Delta==-1);}
    [Fact]public void StockChangeDuringReviewDetected(){var item=Held("a","1");Assert.True(InventorySyncReview.SameHeld([item],[item]));Assert.False(InventorySyncReview.SameHeld([item],[item with{Held=false}]));Assert.False(InventorySyncReview.SameHeld([item],[item with{Id="b"}]));}
}
