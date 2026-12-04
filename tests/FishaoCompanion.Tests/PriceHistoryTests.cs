using FishaoCompanion.Core;
using Xunit;
namespace FishaoCompanion.Tests;
public class PriceHistoryTests
{
    private static readonly DateOnly Today=new(2026,12,4);
    private static Price P(int offset,long value)=>new("id",Variant.Normal,Today.AddDays(offset),value,null,DateTimeOffset.UtcNow,"https://www.fishao.net/wiki/market");
    [Theory]
    [InlineData(10,20,"↑ Hausse",100)]
    [InlineData(20,10,"↓ Baisse",-50)]
    [InlineData(10,10,"= Stable",0)]
    public void ChangesUseActualEndpoints(long first,long last,string label,double percent)
    {
        var result=PriceHistory.Describe([P(-1,first),P(0,last)],3,Today);
        Assert.Equal(label,result.Label);Assert.Equal(percent,result.Percent);Assert.Equal(last-first,result.Change);
    }
    [Fact]public void FluctuationsAreExplicit(){var t=PriceHistory.Describe([P(-2,10),P(-1,30),P(0,20)],3,Today);Assert.True(t.Fluctuating);Assert.Equal("Fluctuant",t.Label);Assert.Equal(10,t.Minimum);Assert.Equal(30,t.Maximum);Assert.Equal(20,t.Mean);}
    [Fact]public void NoHistoryDoesNotMeanZeroOrStable(){var t=PriceHistory.Describe([],0,Today);Assert.Null(t.Change);Assert.Null(t.Mean);Assert.Null(t.Percent);Assert.Equal("Aucun relevé",t.Label);}
    [Fact]public void SingleObservationHasNoVariation(){var t=PriceHistory.Describe([P(0,5)],0,Today);Assert.Null(t.Change);Assert.Null(t.Percent);Assert.Equal("Un seul relevé",t.Label);}
    [Fact]public void ZeroBaselineHasAbsoluteButNoPercentage(){var t=PriceHistory.Describe([P(-1,0),P(0,5)],0,Today);Assert.Equal(5,t.Change);Assert.Null(t.Percent);}
    [Fact]public void MissingDaysAreNeverFilled(){var t=PriceHistory.Describe([P(-5,5),P(0,10)],0,Today);Assert.Equal(2,t.Points.Length);Assert.Equal(5,t.Points[1].Day.DayNumber-t.Points[0].Day.DayNumber);}
    [Theory][InlineData(0,7)][InlineData(1,30)][InlineData(2,90)]
    public void PeriodBoundaryIncludesExactlyRequestedDays(int period,int days){var t=PriceHistory.Describe([P(-days,20),P(1-days,10),P(0,5)],period,Today);Assert.Equal(2,t.Points.Length);Assert.Equal(10,t.Points[0].Value);}
    [Fact]public void AllHistoryKeepsOldObservations(){Assert.Equal(2,PriceHistory.Describe([P(-1000,7),P(0,8)],3,Today).Points.Length);}
    [Fact]public void SameDayCorrectionUsesLatestObservation(){var p=P(0,10);var t=PriceHistory.Describe([p,p with{Value=20,ObservedUtc=p.ObservedUtc.AddMinutes(1)}],3,Today);Assert.Single(t.Points);Assert.Equal(20,t.Points[0].Value);}
    [Fact]public void PublishedChangeIsNotPeriodChange(){var t=PriceHistory.Describe([P(-1,10),P(0,20) with{PublishedChange=-7}],0,Today);Assert.Equal(100,t.Percent);Assert.Equal(-7,t.Points[^1].PublishedChange);}
    [Fact]public void PeriodWithoutRecentDataIsExplicit(){var t=PriceHistory.Describe([P(-30,20)],0,Today);Assert.Empty(t.Points);Assert.Null(t.Percent);}
}
