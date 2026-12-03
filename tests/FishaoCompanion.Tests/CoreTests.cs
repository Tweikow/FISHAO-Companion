using FishaoCompanion.Core;
using Xunit;

namespace FishaoCompanion.Tests;
public class CoreTests
{
    private static Price P(long value,int day=0,Variant variant=Variant.Normal)=>new("1",variant,new DateOnly(2026,11,1).AddDays(day),value,null,DateTimeOffset.UtcNow,"https://www.fishao.net/wiki/market");
    [Fact] public void EmptyHistoryIsUnknown()=>Assert.Null(MarketMath.Summarize([],10));
    [Fact] public void SummaryCalculatesMedianMeanAndDeviation(){var s=MarketMath.Summarize([P(10),P(20,1),P(30,2),P(40,3)],30)!;Assert.Equal(10,s.Min);Assert.Equal(40,s.Max);Assert.Equal(25,s.Mean);Assert.Equal(25,s.Median);Assert.Equal(Math.Sqrt(125),s.StandardDeviation,8);Assert.Equal(62.5,s.Percentile);Assert.Equal(4,s.Count);}
    [Fact] public void ConstantPricesAreNotExceptional(){var s=MarketMath.Summarize(Enumerable.Range(0,30).Select(i=>P(10,i)),10)!;Assert.Null(s.RangePosition);Assert.Equal(50,s.Percentile);Assert.Equal("Prix normal",s.Recommendation);Assert.Equal(0,s.StandardDeviation);}
    [Fact] public void InsufficientHistoryDoesNotRecommendSale()=>Assert.Equal("Données insuffisantes",MarketMath.Summarize([P(500)],500)!.Recommendation);
    [Fact] public void ClosedMarketOverridesOpportunity()=>Assert.Equal("Marché fermé",MarketMath.Summarize(Enumerable.Range(0,30).Select(i=>P(i,i)),99,true)!.Recommendation);
    [Fact] public void HighPercentileHasExplanation(){var s=MarketMath.Summarize(Enumerable.Range(0,30).Select(i=>P(i,i)),29)!;Assert.Equal("Opportunité de vente élevée",s.Recommendation);Assert.Contains("30 journées",s.Reason);}
    [Fact] public void RollingWindowsUseCalendarDaysNotNumberOfRows(){var s=MarketMath.Summarize([P(100),P(20,10)],20)!;Assert.Equal(20,s.Moving7);Assert.Equal(60,s.Moving30);}
    [Fact] public void MissingYesterdayDoesNotInventPreviousPrice()=>Assert.Null(MarketMath.DailyChange(P(20,3),[P(10,1)]));
    [Fact] public void DailyChangeKeepsVariantsSeparate()=>Assert.Null(MarketMath.DailyChange(P(20,3,Variant.Shiny),[P(10,2)]));
    [Fact] public void DailyChangeIsExactWhenObserved()=>Assert.Equal(100,MarketMath.DailyChange(P(20,3),[P(10,2)]));
    [Fact] public void ZeroPreviousPriceIsUnknown()=>Assert.Null(MarketMath.DailyChange(P(20,3),[P(0,2)]));
    [Theory][InlineData("Énergie !","energie")][InlineData("Giant Oarfish","giantoarfish")]public void SearchNormalizes(string input,string expected)=>Assert.Equal(expected,Search.Normalize(input));
    [Fact] public void FuzzySearchFindsTypo(){var f=new Fish("1","Giant Oarfish",5,null,null,[],[],"https://www.fishao.net/wiki/fish/1");Assert.Single(Search.Find([f],"Giant Oarfsh"));}
    [Fact] public void AmbiguousOcrNamesRequireConfirmation(){Fish F(string n)=>new(n,n,1,null,null,[],[],"https://www.fishao.net/wiki/fish/1");Assert.Null(Search.UnambiguousMatch([F("Cat"),F("Car")],"Cap"));}
    private static Fish Fish(bool verified=false,int[]? months=null,int? start=null,int? end=null)=>new("1","Fish",3,null,null,["Lake"],["Fish"],"https://www.fishao.net/wiki/fish/1",ConditionsVerified:verified,Months:months,StartHour:start,EndHour:end);
    private static Area Area(int? level=1,bool special=false)=>new("lake","Lake",level,"",special,"https://www.fishao.net/wiki/areas");
    [Fact] public void LocationAloneDoesNotProveAvailability()=>Assert.Equal(Availability.Unknown,AvailabilityRules.Evaluate(Fish(),Area(),new(),null));
    [Fact] public void LockedLevelExcluded()=>Assert.Equal(Availability.Unavailable,AvailabilityRules.Evaluate(Fish(true),Area(40),new(10),null));
    [Fact] public void SpecialUnlockNeedsConfirmation()=>Assert.Equal(Availability.Unavailable,AvailabilityRules.Evaluate(Fish(true),Area(special:true),new(),null));
    [Fact] public void ConfirmedSpecialUnlockWorks()=>Assert.Equal(Availability.Available,AvailabilityRules.Evaluate(Fish(true),Area(special:true),new(UnlockedAreas:["lake"]),null));
    [Fact] public void UnknownServerTimeDoesNotGuessSeason()=>Assert.Equal(Availability.Unknown,AvailabilityRules.Evaluate(Fish(true,[11,12,1]),Area(),new(),null));
    [Theory][InlineData(23,true)][InlineData(1,true)][InlineData(13,false)][InlineData(6,false)]
    public void OvernightIntervals(int hour,bool available){var time=new DateTimeOffset(2026,11,30,hour,0,0,TimeSpan.Zero);Assert.Equal(available?Availability.Available:Availability.Unavailable,AvailabilityRules.Evaluate(Fish(true,start:22,end:6),Area(),new(),time));}
    [Fact] public void SeasonalWindowCrossesYear(){var time=new DateTimeOffset(2027,1,1,0,0,0,TimeSpan.Zero);Assert.Equal(Availability.Available,AvailabilityRules.Evaluate(Fish(true,[11,12,1]),Area(),new(),time));}
    [Fact] public void SimulationCountsFixedCostsOnceAndKeepsCurrenciesSeparate(){var result=Simulator.Calculate(new(100,.5,10,2,1,1,1,1,1,100,60,12));Assert.Equal(500,result.Gross);Assert.Equal(600,result.Costs);Assert.Equal(-100,result.Net);Assert.Equal(12,result.Fishcoins);Assert.Equal(100,result.Xp);Assert.Equal(.6,result.BreakEvenRate);}
    [Fact] public void SimulationZeroPriceHasNoBreakeven()=>Assert.Null(Simulator.Calculate(new(10,0,0,0,0,0,0,0,0,0,10)).BreakEvenRate);
    [Fact] public void SimulationRejectsInvalidRate()=>Assert.Throws<ArgumentException>(()=>Simulator.Calculate(new(10,1.1,1,0,0,0,0,0,0,0,10)));
    [Fact] public void SimulationRejectsZeroDuration()=>Assert.Throws<ArgumentException>(()=>Simulator.Calculate(new(10,1,1,0,0,0,0,0,0,0,0)));
    [Fact] public void PersistentPanelIsRecordedOnceButIdenticalNextPanelIsAllowed(){var p=new PanelState();Assert.False(p.Observe(true,false,true));Assert.True(p.Observe(true,true,true));Assert.False(p.Observe(true,true,true));Assert.False(p.Observe(false,false,false));Assert.True(p.Observe(true,true,true));}
    [Fact] public void UnvalidatedPanelIsNeverRecorded()=>Assert.False(new PanelState().Observe(true,true,false));
    [Fact] public void AuthorizedVisualRecognitionNeverNeedsGameAutomation(){Assert.True(Compliance.LiveOcrAuthorized);Assert.True(Compliance.GameOverlayAuthorized);}
    [Fact] public void ClosedWindowGeometryCannotWriteNaNOrInfinity(){var bounds=WindowGeometry.ForPersistence(double.NaN,double.NegativeInfinity,double.PositiveInfinity,double.NaN);Assert.All(bounds,b=>Assert.True(double.IsFinite(b)));Assert.Equal(new double[]{1220,850,0,0},bounds);Assert.NotEmpty(System.Text.Json.JsonSerializer.Serialize(bounds));}
    [Fact] public void GeometryPreservesValidNegativeMonitorCoordinates()=>Assert.Equal(new double[]{760,850,-1920,-200},WindowGeometry.ForPersistence(760,850,-1920,-200));
    [Fact] public void OverlayGeometryKeepsSmallDimensionsAndRejectsNonFinite()=>Assert.Equal(new double[]{365,580,0,0},WindowGeometry.ForOverlayPersistence(365,580,double.NaN,double.PositiveInfinity));
}
