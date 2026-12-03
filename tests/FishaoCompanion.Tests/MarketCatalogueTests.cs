using FishaoCompanion.Core;
using FishaoCompanion.Infrastructure;
using Xunit;
namespace FishaoCompanion.Tests;
public class MarketCatalogueTests
{
    private static Fish F(string id="1",string name="Bluegill")=>new(id,name,1,10,41,["Laketown (river)","Marshville"],["Dough","Insects"],"https://www.fishao.net/wiki/fish/"+id);
    private static Price P(int day,long value,Variant variant=Variant.Normal,int hour=12)=>new("1",variant,new DateOnly(2026,11,day),value,null,new DateTimeOffset(2026,11,day,hour,0,0,TimeSpan.Zero),"https://www.fishao.net/wiki/market");
    [Fact]public void AllSpeciesRemainVisibleEvenWithoutPrice(){var rows=MarketCatalogue.Build([F(),F("2","Bream")],[P(30,5)],Variant.Normal);Assert.Equal(2,rows.Length);Assert.Null(rows[1].Current);Assert.Equal("—",rows[1].MinimumLabel);}
    [Fact]public void HistoricalExtremesUseAllRecordedDays(){var row=MarketCatalogue.Build([F()],[P(27,17),P(28,3),P(30,5)],Variant.Normal).Single();Assert.Equal(5,row.CurrentValue);Assert.Equal(3,row.Minimum);Assert.Equal(17,row.Maximum);Assert.Equal(3,row.Days);Assert.Equal(new DateOnly(2026,11,27),row.FirstDay);}
    [Fact]public void OneDayDoesNotInventOlderPrices(){var row=MarketCatalogue.Build([F()],[P(30,5)],Variant.Normal).Single();Assert.Equal(1,row.Days);Assert.Equal(5,row.Minimum);Assert.Equal(5,row.Maximum);Assert.Equal(row.FirstDay,row.LastDay);}
    [Fact]public void NormalAndShinyRangesStaySeparate(){var normal=MarketCatalogue.Build([F()],[P(29,5),P(30,500,Variant.Shiny)],Variant.Normal).Single();Assert.Equal(5,normal.Maximum);Assert.Equal(5,normal.CurrentValue);}
    [Fact]public void DailyCorrectionsUseLatestPublishedObservation(){var row=MarketCatalogue.Build([F()],[P(30,999,hour:8),P(30,5,hour:12)],Variant.Normal).Single();Assert.Equal(1,row.Days);Assert.Equal(5,row.Maximum);}
    [Fact]public void AreaFilterIncludesNamedFishingPlaces(){var rows=MarketCatalogue.Build([F()],[],Variant.Normal);Assert.Single(MarketCatalogue.Filter(rows,"","Laketown",null));Assert.Empty(MarketCatalogue.Filter(rows,"","Rio Tropical",null));}
    [Fact]public void AreaAndBaitFiltersAreCombined(){var rows=MarketCatalogue.Build([F()],[],Variant.Normal);Assert.Single(MarketCatalogue.Filter(rows,"blue","Marshville","dough"));Assert.Empty(MarketCatalogue.Filter(rows,"blue","Marshville","Meat"));}
    [Fact]public void SearchIgnoresAccentsAndCase(){var rows=MarketCatalogue.Build([F("1","Mérou")],[],Variant.Normal);Assert.Single(MarketCatalogue.Filter(rows,"MEROU",null,null));}
    [Fact]public void StarsNeverBecomeAnInventedDropPercentage(){var row=MarketCatalogue.Build([F() with{Stars=5,RarityMultiplier=10}],[],Variant.Normal).Single();Assert.Equal("Selon zone/appât",row.CatchRate);Assert.Contains("×10",row.RarityLabel);Assert.DoesNotContain("%",row.RarityLabel);}
    [Fact]public void PublicRarityMultiplierIsParsedWithoutProbability()
    {
        const string html="""
        <table><tbody><tr><td><a href='/wiki/fish/1'>Test</a></td><td><span aria-label='5 of 5 stars'></span><span title='10 times rarer than other 5 star fish'>×10</span></td><td></td><td>10 - 41 cm</td><td>Laketown</td><td><img alt='Dough'></td></tr></tbody></table>
        """;
        Assert.Equal(10,WikiParser.Fish(html).Single().RarityMultiplier);
    }
    [Fact]public void EnrichedPublicCatalogueContainsPublishedRarityMarkers(){var seed=Exchange.ReadJson(Path.Combine(AppContext.BaseDirectory,"seed.json"));Assert.Equal(47,seed.Fish.Count(f=>f.RarityMultiplier>1));}
    [Fact]public void AreaNamesNeverSplitCommaSeparatedFishingPlaces()=>Assert.Equal(new[]{"Laketown","Palm island (zone A, D, E, F, H)","Marshville"},WikiParser.FishingAreas("Laketown, Palm island (zone A, D, E, F, H), Marshville"));
    [Fact]public void EmptyOrRepeatedAreasDoNotBecomeFilters()=>Assert.Equal(new[]{"Laketown"},WikiParser.FishingAreas(" , Laketown, , Laketown, "));
}
