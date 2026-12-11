using FishaoCompanion.Core;
using Xunit;
namespace FishaoCompanion.Tests;
public sealed class InventoryScanRecoveryTests
{
    private static readonly Fish[] Catalogue=[new("pacu","Red Bellied Pacu",1,1,100,[],[],"source"),new("piranha","Piranha",1,1,100,[],[],"source")];
    [Theory][InlineData("1",1)][InlineData("100000",100000)]
    public void ValidQuantity(string text,int expected){Assert.True(InventoryScanRecovery.TryQuantity(text,out int actual));Assert.Equal(expected,actual);}
    [Theory][InlineData("")][InlineData("0")][InlineData("-1")][InlineData("100001")][InlineData("I")][InlineData("1.5")]
    public void InvalidQuantity(string text)=>Assert.False(InventoryScanRecovery.TryQuantity(text,out _));
    [Fact] public void DuplicateRejectedButOtherSpeciesAndVariantAllowed(){InventoryStack[] previous=[new("piranha",Variant.Normal,3)];Assert.False(InventoryScanRecovery.IsValid(new("piranha",Variant.Normal,1),previous,Catalogue));Assert.True(InventoryScanRecovery.IsValid(new("pacu",Variant.Normal,1),previous,Catalogue));Assert.True(InventoryScanRecovery.IsValid(new("piranha",Variant.Shiny,1),previous,Catalogue));}
    [Fact] public void UnknownFishAndInvalidQuantityRejected(){Assert.False(InventoryScanRecovery.IsValid(new("unknown",Variant.Normal,1),[],Catalogue));Assert.False(InventoryScanRecovery.IsValid(new("pacu",Variant.Normal,0),[],Catalogue));}
    [Fact] public void PacuTitleAndPiranhaMentionDoNotConflict(){var stack=InventoryRecognition.StrictStack(["RED BELLIED PACU"],["THE RED BELLIED PACU IS A FISH QUITE SIMILAR TO THE PIRANHA. BE CAREFUL OF ITS BITE, THIS FISH IS DANGEROUS FOR HUMANS!"],Catalogue,Variant.Normal,1);Assert.Equal(new InventoryStack("pacu",Variant.Normal,1),stack);}
    [Fact] public void FullSnapshotStillRejectsDuplicate(){var snapshot=new InventorySnapshot("test",DateTimeOffset.UtcNow,[new(1,1,[new("pacu",Variant.Normal,1),new("pacu",Variant.Normal,2)])]);Assert.Throws<InvalidDataException>(()=>snapshot.Validate(Catalogue));}
}
