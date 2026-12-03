using FishaoCompanion.Core;
using FishaoCompanion.Infrastructure;
using Xunit;

namespace FishaoCompanion.Tests;
public sealed class InventoryVisualMemoryTests
{
    private static readonly Fish[] Fish=[new("1","European Anchovy",1,null,null,[],[],"source"),new("2","European Chub",1,null,null,[],[],"source")];
    private static readonly string Thumb=new('A',64),Title=new('B',64);
    private static InventoryVisualConfirmation Entry(string id="1")=>new(id,Variant.Normal,Thumb,Title,DateTimeOffset.UtcNow);
    [Fact]public void SameTitleAndThumbnailRecallCanonicalIdentity()=>Assert.Equal("1",InventoryVisualMemory.Resolve([Entry()],Thumb,Title,Variant.Normal,Fish)?.Id);
    [Fact]public void ChangedTitleDoesNotRecallAnotherEuropeanFish()=>Assert.Null(InventoryVisualMemory.Resolve([Entry()],Thumb,new string('C',64),Variant.Normal,Fish));
    [Fact]public void ChangedThumbnailDoesNotRecallIdentity()=>Assert.Null(InventoryVisualMemory.Resolve([Entry()],new string('C',64),Title,Variant.Normal,Fish));
    [Fact]public void ShinyAndNormalRemainSeparate()=>Assert.Null(InventoryVisualMemory.Resolve([Entry()],Thumb,Title,Variant.Shiny,Fish));
    [Fact]public void CompetingAlignedSignaturesDoNotChooseTheFirstSpecies(){var other=Entry("2") with{Title=new string('C',64)};Assert.Null(InventoryVisualMemory.ResolvePositions([Entry(),other],[(Thumb,Title),(Thumb,other.Title)],Variant.Normal,Fish));}
    [Fact]public void RemovedSpeciesAndConflictingConfirmationsAreNotGuessed(){Assert.Null(InventoryVisualMemory.Resolve([Entry("missing")],Thumb,Title,Variant.Normal,Fish));Assert.Null(InventoryVisualMemory.Resolve([Entry(),Entry("2")],Thumb,Title,Variant.Normal,Fish));}
    [Fact]public void ConfirmationSurvivesProfileReloadWithoutStoringQuantity(){string root=Path.Combine(Path.GetTempPath(),"Fishao-visual-"+Guid.NewGuid());try{new Store(root).Set("inventory-confirmed-visuals-v1",new[]{Entry()});var restored=new Store(root).Get("inventory-confirmed-visuals-v1",Array.Empty<InventoryVisualConfirmation>());Assert.Equal("1",InventoryVisualMemory.Resolve(restored,Thumb,Title,Variant.Normal,Fish)?.Id);}finally{Directory.Delete(root,true);}}
    [Fact]public void TwoCompleteAnchovyReadingsResolveWithoutDescription()=>Assert.Equal("1",InventoryRecognition.ResolveName(["ANCHOVY","ANCHOVY"],"AN ABUNDANT MARINE SPECIES.",Fish)?.Id);
    [Fact]public void EuropeanPrefixAndSharedSuffixRemainUnresolved(){Assert.Null(InventoryRecognition.ResolveName(["EUROPEAN","EUROPEAN"],"AN ABUNDANT MARINE SPECIES.",Fish));Assert.Null(InventoryRecognition.ResolveName(["ANCHOVY","ANCHOVY"],"",Fish.Append(Fish[0] with{Id="3",Name="Japanese Anchovy"})));}
}
