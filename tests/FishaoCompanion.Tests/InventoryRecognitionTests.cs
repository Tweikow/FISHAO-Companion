using FishaoCompanion.Core;
using Xunit;
namespace FishaoCompanion.Tests;
public sealed class InventoryRecognitionTests
{
    private static Fish F(string id,string name)=>new(id,name,1,null,null,[],[],"https://www.fishao.net/wiki/fish/"+id);
    private static readonly Fish[] Fish=[F("17","Bitterling"),F("20","Bluegill"),F("16","Barbel"),F("64","Bream"),F("1121","Common Nase")];
    [Theory]
    [InlineData("LARGEMOUTH BASS (Herb)")]
    [InlineData("(Herb) LARGEMOUTH BASS")]
    [InlineData("LARGEMOUTH (Herb) BASS (Autre PNJ)")]
    [InlineData("LARGEMOUTH BASS (Herb (quête))")]
    [InlineData("LARGEMOUTH BASS （Herb）")]
    [InlineData("LARGEMOUTH BASS (Herb")]
    public void QuestAnnotationsAreNotPartOfTheSpecies(string title){var fish=F("bass","Largemouth Bass");Assert.Equal(fish,InventoryRecognition.ResolveName([title],"",[fish,F("other","Harlequin Bass")]));}
    [Fact]public void EveryCatalogueFishIgnoresParentheticalQuestContent(){var catalogue=FishaoCompanion.Infrastructure.Exchange.ReadJson(Path.Combine(AppContext.BaseDirectory,"seed.json")).Fish;foreach(var fish in catalogue){var found=InventoryRecognition.ResolveName([fish.Name+" (Herb) (Bluegill)"],"",catalogue);Assert.Equal(fish.Id,found?.Id);}}
    [Fact]public void IgnoringQuestAnnotationsDoesNotSuppressContradictions(){var result=InventoryRecognition.Analyze(["BARBEL (Bluegill)"],["THE BLUEGILL IS A FISH."],Fish);Assert.Null(result.Fish);Assert.True(result.Conflict);}
    [Fact]public void ANameOnlyInsideParenthesesCannotIdentifyAFish()=>Assert.Null(InventoryRecognition.ResolveName(["(BARBEL)"],"",Fish));
    [Fact]public void ActualMisreadBitterlingRequiresDescriptionCorroboration()=>Assert.Equal("17",InventoryRecognition.ResolveName(["BITTERUIbEI"],"BITTERLING FISH CAN BECOME A MAXIMUM OF 5 YEARS OLD.",Fish)?.Id);
    [Fact]public void GarbledNameWithoutDescriptionCannotBeImported()=>Assert.Null(InventoryRecognition.ResolveName(["BITTERUIbEI"],"A SMALL FISH",Fish));
    [Fact]public void OriginalHeaderCanRescueDamagedGoldMask()=>Assert.Equal("17",InventoryRecognition.ResolveName(["BITTERLING","BITTERUIbEI"],"",Fish)?.Id);
    [Fact]public void ConflictingExactHeadersAreRejected()=>Assert.Null(InventoryRecognition.ResolveName(["BARBEL","BLUEGILL"],"BARBEL",Fish));
    [Fact]public void AnotherFishInDescriptionCannotOverrideTitle()=>Assert.Null(InventoryRecognition.ResolveName(["BITTERUIbEI"],"BLUEGILL FISH IS SMALL",Fish));
    [Fact]public void FullWordsAreRequiredInDescription()=>Assert.Null(InventoryRecognition.ResolveName(["BREArn"],"BREAMLIKE FISH",Fish));
    [Fact]public void MultiWordDescriptionPreservesIdentity()=>Assert.Equal("1121",InventoryRecognition.ResolveName(["COMMON NA5E"],"THE COMMON NASE IS A POTAMODROMOUS FISH",Fish)?.Id);
    [Fact]public void ActualBluegillOutlineErrorsRequireIndependentAgreement()=>Assert.Equal("20",InventoryRecognition.ResolveName(["]LUEGIL","BLUEGIUL"],"",Fish)?.Id);
    [Fact]public void ActualBluegillMissingFirstLetterCanUseDescription()=>Assert.Equal("20",InventoryRecognition.ResolveName(["}LUEGIL","BLLŒGIUL"],"THE BLUEGILL FISH IS A POPULAR FISH IN REAL WORLD SPORT FISHING.",Fish)?.Id);
    [Fact]public void MissingHeaderCanUseExplicitLeadingDescriptionName()=>Assert.Equal("1121",InventoryRecognition.ResolveName([],"THE COMMON NASE IS A POTAMODROMOUS FISH",Fish)?.Id);
    [Fact]public void MissingHeaderCannotUseIncidentalMention()=>Assert.Null(InventoryRecognition.ResolveName([],"A FISH THAT LIVES NEAR BLUEGILL",Fish));
    [Fact]public void MissingLongTitleCanUseExplicitDescriptionSubject()
    {
        var catalogue=Fish.Append(F("74","Honeycomb Cowfish")).ToArray();
        Assert.Equal("74",InventoryRecognition.ResolveName([],"DID YOU KNOW THAT THE SKIN OF THE HONEYCOMB COWFISH SERVES AS A CHEMICAL DEFENSE SYSTEM?",catalogue)?.Id);
    }
    [Fact]public void MultipleDescriptionSubjectsRemainAmbiguous()=>Assert.Null(InventoryRecognition.ResolveName([],"IN THIS AREA, THE BLUEGILL IS SMALL AND THE BARBEL IS LARGE.",Fish));
    [Fact]public void EveryUniqueCatalogueNameResolvesToItsOwnIdentity()
    {
        var catalogue=FishaoCompanion.Infrastructure.Exchange.ReadJson(Path.Combine(AppContext.BaseDirectory,"seed.json")).Fish;
        foreach(var entry in catalogue){var matches=catalogue.Count(f=>Search.Normalize(f.Name)==Search.Normalize(entry.Name));var found=InventoryRecognition.ResolveName([entry.Name],"",catalogue);if(matches==1)Assert.Equal(entry.Id,found?.Id);else Assert.Null(found);}
    }
    [Fact]public void OneApproximateNameWithoutCorroborationIsRejected()=>Assert.Null(InventoryRecognition.ResolveName(["BLUEGIUL"],"",Fish));
    [Fact]public void DuplicatedMisreadIsNotIndependentAgreement()=>Assert.Null(InventoryRecognition.ResolveName(["BLUEGIUL","BLUEGIUL"],"",Fish));
    [Fact]public void ConflictingApproximateNamesAreRejected()=>Assert.Null(InventoryRecognition.ResolveName(["BLUEGIUL","BARBEI"],"",Fish));
    [Fact]public void TemporaryUnrecognisedFramesCanRecover()
    {
        var g=new InventoryReadingGate();var item=new InventoryStack("17",Variant.Normal,11);
        Assert.False(g.Observe(null));Assert.False(g.Observe(item));Assert.False(g.Observe(null));Assert.False(g.Observe(item));Assert.True(g.Observe(item));
    }
    [Fact]public void ImmediateVerificationRequiresTheSameSpeciesAndVariant()
    {
        var gate=new InventoryReadingGate();var first=new InventoryStack("17",Variant.Normal,11);
        Assert.False(gate.Observe(first));
        Assert.False(gate.Observe(first with{FishId="20"}));
        Assert.False(gate.Observe(first));
        Assert.False(gate.Observe(first with{Variant=Variant.Shiny}));
        Assert.True(gate.Observe(first with{Variant=Variant.Shiny}));
    }
    [Fact]public void ChangingQuantityMustStabilizeBeforeAcceptance()
    {
        var g=new InventoryReadingGate();var a=new InventoryStack("17",Variant.Normal,11);var b=a with{Quantity=12};
        Assert.False(g.Observe(a));Assert.False(g.Observe(b));Assert.False(g.Observe(a));Assert.True(g.Observe(a));
    }
}
