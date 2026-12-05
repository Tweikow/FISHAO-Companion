using FishaoCompanion.Core;
using Xunit;
namespace FishaoCompanion.Tests;
public sealed class FishDexFilterTests
{
    private static Fish F(string id="1")=>new(id,"Mérou "+id,3,2,30,["Beach","Lake"],["Dough"],"https://www.fishao.net/wiki/fish/1");
    private static FishDexCatalogue Dex(bool normal,bool shiny,bool hasShiny)
    {
        var proofs=new List<FishDexProof>();foreach(var v in new[]{Variant.Normal,Variant.Shiny})if(v==Variant.Normal?normal:shiny)proofs.Add(new(v.ToString(),"1",v,"Validation manuelle",null,DateTimeOffset.UtcNow,false));
        Price[] prices=hasShiny?[new("1",Variant.Shiny,new(2026,12,1),20,null,DateTimeOffset.UtcNow,F().Source)]:[];
        return new([F()],[],prices,proofs);
    }
    public static IEnumerable<object[]> Matrix()
    {
        // Nine expected cells per state: All/Unlocked/Missing × All/Normal/Shiny.
        var states=new[]{
            (false,false,true,new[]{true,true,true,false,false,false,true,true,true}),
            (true,false,true,new[]{true,true,true,true,true,false,true,false,true}),
            (false,true,true,new[]{true,true,true,true,false,true,true,true,false}),
            (true,true,true,new[]{true,true,true,true,true,true,false,false,false}),
            (false,false,false,new[]{true,true,false,false,false,false,true,true,false}),
            (true,false,false,new[]{true,true,false,true,true,false,false,false,false})};
        foreach(var (n,s,has,expected) in states)foreach(var collection in Enum.GetValues<FishDexCollectionFilter>())foreach(var variant in Enum.GetValues<FishDexVariantFilter>())yield return new object[]{n,s,has,collection,variant,expected[(int)collection*3+(int)variant]};
    }
    [Theory][MemberData(nameof(Matrix))]public void CollectionAndVariantMatrix(bool normal,bool shiny,bool hasShiny,FishDexCollectionFilter collection,FishDexVariantFilter variant,bool expected)=>Assert.Equal(expected,Dex(normal,shiny,hasShiny).Matches(F(),collection,variant));
    [Fact]public void SearchAndRarityCombineWithBothFilters(){var d=Dex(true,false,true);Assert.True(d.Matches(F(),FishDexCollectionFilter.Missing,FishDexVariantFilter.Shiny,3,"MEROU"));Assert.False(d.Matches(F(),FishDexCollectionFilter.Missing,FishDexVariantFilter.Normal,3,"MEROU"));Assert.False(d.Matches(F(),FishDexCollectionFilter.Missing,FishDexVariantFilter.Shiny,2,"MEROU"));Assert.False(d.Matches(F(),FishDexCollectionFilter.Missing,FishDexVariantFilter.Shiny,3,"absent"));}
    [Fact]public void SelectedProgressDoesNotChangeGlobalTotals(){var d=Dex(true,false,true);var global=d.Progress();var normal=d.Progress(variants:FishDexVariantFilter.Normal);var shiny=d.Progress(variants:FishDexVariantFilter.Shiny);Assert.Equal((1,2,1),(global.Unlocked,global.Total,global.Remaining));Assert.Equal((1,1,0),(normal.Unlocked,normal.Total,normal.Remaining));Assert.Equal((0,1,1),(shiny.Unlocked,shiny.Total,shiny.Remaining));Assert.Equal(global,d.Progress());}
    [Fact]public void UnavailableVariantHasNoMissingCount(){var d=Dex(false,false,false);Assert.Equal(0,d.Progress(variants:FishDexVariantFilter.Shiny).Total);Assert.Empty(d.MatchingVariants("1",FishDexCollectionFilter.Missing,FishDexVariantFilter.Shiny));Assert.Single(d.MatchingVariants("1",FishDexCollectionFilter.Missing,FishDexVariantFilter.All));}
    [Fact]public void MultipleZonesAndRepeatedSpeciesNeverDoubleCountSelectedVariants(){var d=Dex(true,false,true);Assert.Equal(2,d.Zones.Length);Assert.Equal(1,d.Progress([F(),F()],FishDexVariantFilter.Shiny).Remaining);Assert.All(d.Zones,z=>Assert.Equal(0,d.Progress(z.Fish,FishDexVariantFilter.Normal).Remaining));}
    [Fact]public void MissingVariantCountCountsVariantsRatherThanFish(){var d=Dex(false,false,true);Assert.Equal(2,d.MatchingVariants("1",FishDexCollectionFilter.Missing,FishDexVariantFilter.All).Count());Assert.Single(d.MatchingVariants("1",FishDexCollectionFilter.Missing,FishDexVariantFilter.Normal));}
}
