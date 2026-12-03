using FishaoCompanion.Core;
using FishaoCompanion.Infrastructure;
using Xunit;

namespace FishaoCompanion.Tests;
public sealed class InventoryIdentityCorpusTests
{
    private static readonly Lazy<Fish[]> Catalogue=new(()=>Exchange.ReadJson(Path.Combine(AppContext.BaseDirectory,"seed.json")).Fish);
    public static IEnumerable<object[]> Species()=>Catalogue.Value.Select(f=>new object[]{f.Id,f.Name});
    [Theory][MemberData(nameof(Species))]
    public void SevenReadingsPerSpeciesNeverChangeIdentity(string id,string name)
    {
        var fish=Catalogue.Value;
        if(fish.Count(f=>Search.Normalize(f.Name)==Search.Normalize(name))!=1){Assert.Null(InventoryRecognition.ResolveName([name],"",fish));return;}
        string description=$"THE {name.ToUpperInvariant()} IS A FISH.";
        Assert.Equal(id,InventoryRecognition.ResolveName([name],"",fish)?.Id);
        Assert.Equal(id,InventoryRecognition.ResolveName([name.ToUpperInvariant()],"",fish)?.Id);
        Assert.Equal(id,InventoryRecognition.ResolveName([name+"I",name+"L"],"",fish)?.Id);
        Assert.Equal(id,InventoryRecognition.ResolveName([name+"1"],description,fish)?.Id);
        Assert.Equal(id,InventoryRecognition.ResolveName([],description,fish)?.Id);
        var other=fish.First(f=>f.Id!=id&&!Search.Normalize(f.Name).Contains(Search.Normalize(name))&&!Search.Normalize(name).Contains(Search.Normalize(f.Name)));
        Assert.Null(InventoryRecognition.ResolveName([name],$"THE {other.Name} IS A FISH.",fish));
        Assert.Null(InventoryRecognition.Analyze([name],[description,$"THE {other.Name} IS A FISH."],fish).Fish);
    }
    private static Fish F(string id,string name)=>new(id,name,1,null,null,[],[],"https://www.fishao.net/wiki/fish/"+id);
    [Theory][MemberData(nameof(Species))]
    public void DamagedTitleCannotOverrideItsExplicitSpeciesDescription(string id,string name)
    {
        foreach(int position in new[]{0,name.Length/2,name.Length-1}.Distinct()){
            string damaged=name.Remove(position,1);
            var result=InventoryRecognition.ResolveName([damaged],$"THE {name} IS A FISH.",Catalogue.Value);
            Assert.True(result==null||result.Id==id,$"Titre {damaged} associé à tort à {result?.Name} au lieu de {name}.");
        }
    }
    [Theory][MemberData(nameof(Species))]
    public void TerminalWordCannotSelectAnotherSpecies(string id,string name)
    {
        string tail=name.Split(' ',StringSplitOptions.RemoveEmptyEntries)[^1];
        var result=InventoryRecognition.ResolveName([tail],$"THE {name} IS A FISH.",Catalogue.Value);
        Assert.True(result==null||result.Id==id,$"Titre tronqué {tail} mal associé à {result?.Name}.");
    }
    [Fact]public void RealShortNaseTitleIsIdentifiedByItsFullDescription(){Fish[] fish=[F("1","Common Nase"),F("2","Common Dace")];Assert.Equal("1",InventoryRecognition.ResolveName(["NASE"],"THE COMMON NASE IS A POTAMODROMOUS FISH.",fish)?.Id);Assert.Null(InventoryRecognition.ResolveName(["NASE"],"A POTAMODROMOUS FISH.",fish));}
    [Theory][InlineData("DABI")][InlineData("DABL")][InlineData("DAB1")]
    public void ShortDabUsesDescriptionWithoutConfusingDace(string raw){Fish[] fish=[F("1","Dab"),F("2","Dace"),F("3","Gar")];Assert.Equal("1",InventoryRecognition.ResolveName([raw],"THE DAB IS A FLATFISH.",fish)?.Id);}
    [Fact]public void CorrectedTitleAloneNeedsCorroboration(){Fish[] fish=[F("1","Dab"),F("2","Dace")];Assert.Null(InventoryRecognition.ResolveName(["DABI"],"",fish));Assert.Equal("1",InventoryRecognition.ResolveName(["DABI","DABL"],"",fish)?.Id);}
    [Fact]public void ExactWrongTitleCannotOverrideDescription(){Fish[] fish=[F("1","Dab"),F("2","Dace")];var result=InventoryRecognition.Analyze(["DACE"],["THE DAB IS A FLATFISH."],fish);Assert.Null(result.Fish);Assert.True(result.Conflict);}
    [Fact]public void NestedSpeciesNameIsNotASecondFish(){Fish[] fish=[F("1","Gar"),F("2","Alligator Gar")];Assert.Equal("2",InventoryRecognition.ResolveName([],"THE ALLIGATOR GAR IS A LARGE FISH.",fish)?.Id);}
    [Fact]public void ComparisonDoesNotOverrideExplicitSubject(){Fish[] fish=[F("1","Dab"),F("2","Dace")];Assert.Equal("1",InventoryRecognition.ResolveName(["DABI"],"THE DAB IS A FLATFISH, UNLIKE THE DACE.",fish)?.Id);}
    [Theory][InlineData("D")][InlineData("A")][InlineData("???")][InlineData("123456789")]
    public void IncompleteTitlesNeverInventSpecies(string raw){Fish[] fish=[F("1","Dab"),F("2","Dace"),F("3","Gar")];Assert.Null(InventoryRecognition.ResolveName([raw],"A SMALL FISH.",fish));}
    [Fact]public void DuplicateNamesNeedAnExplicitIdentityBeyondText(){Fish[] fish=[F("1","Dab"),F("2","Dab")];Assert.Null(InventoryRecognition.ResolveName(["DAB"],"THE DAB IS A FISH.",fish));}
    [Fact]public void RepeatedIdenticalWrongRenderingIsNotNewEvidence(){Fish[] fish=[F("1","Dab"),F("2","Dace")];Assert.Null(InventoryRecognition.Analyze(["DABI","DABI","DABI"],[],fish).Fish);}
    [Fact]public void BreamSegmentationCanConverge(){Fish[] fish=[F("1","Bream"),F("2","Breamlike Fish")];Assert.Equal("1",InventoryRecognition.ResolveName(["BREARN","BREAMI"],"",fish)?.Id);}
    [Fact]public void RealTruncatedCowfishTitleUsesTwoDescriptionRenderings(){
        Fish[] fish=[F("1","Honeycomb Cowfish"),F("2","Goldfish"),F("3","Longhorn Cowfish")];
        string[] descriptions=["DID YOU KNOW THAT THE SKIN OF THE HONEYCOMB COWFISH SERVES AS A CHEMICAL DEFENSE SYSTEM?","DID YOU KNOW THE SKIN OF THE HONEYCOMB COWFISH SERVES AS A CHEMICAL DEFENSE SYSTEM?"];
        Assert.Equal("1",InventoryRecognition.Analyze(["G@WFISH"],descriptions,fish).Fish?.Id);
        Assert.Equal("1",InventoryRecognition.Analyze(["G@WFISH"],[descriptions[0]],fish).Fish?.Id);
        Assert.Null(InventoryRecognition.Analyze(["GOLDFISH"],descriptions,fish).Fish);
    }
    [Fact]public void RealSmoothTrunkfishNeedsItsFullDescriptionNotAForcedNearestName(){
        Fish[] fish=[F("1","Smooth Trunkfish"),F("2","Spotted Trunkfish")];
        Assert.Equal("1",InventoryRecognition.Analyze(["tRUNKFlSH","TRUNKFISH"],["THE SMOOTH TRUNKFISH HAS AN ODD SHAPE.","THE TRUNKFISH HAS AN ODD SHAPE."],fish).Fish?.Id);
        Assert.Null(InventoryRecognition.ResolveName(["TRUNKFISH"],"THE TRUNKFISH HAS AN ODD SHAPE.",fish));
        Assert.Null(InventoryRecognition.Analyze(["TRUNKFISH"],["THE SMOOTH TRUNKFISH HAS AN ODD SHAPE.","THE SPOTTED TRUNKFISH HAS AN ODD SHAPE."],fish).Fish);
    }
    [Fact]public void RealMirrorCarpComparisonDoesNotIdentifyCommonCarp(){
        Fish[] fish=[F("1","Mirror Carp"),F("2","Common Carp")];
        string description="THE MIRROR CARP IS VERY SIMILAR TO COMMON CARP. COMMON CARP HAVE AN EVEN SCALE PATTERN, MIRROR CARP HAVE ONLY A LARGE ROW OF MIRROR LIKE SCALES.";
        Assert.Equal("1",InventoryRecognition.ResolveName(["IFmROR CARP","MIRROR CARP","MIRR@R CARP"],description,fish)?.Id);
        Assert.Equal("1",InventoryRecognition.ResolveName([],description,fish)?.Id);
        Assert.Null(InventoryRecognition.ResolveName(["COMMON CARP"],description,fish));
    }
}
