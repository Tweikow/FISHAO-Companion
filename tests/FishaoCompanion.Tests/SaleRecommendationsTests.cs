using FishaoCompanion.Core;
using Xunit;
namespace FishaoCompanion.Tests;
public class SaleRecommendationsTests
{
    private static readonly DateTimeOffset Now=new(2026,12,5,12,0,0,TimeSpan.Zero);
    private static Price P(long value,int days=0,Variant variant=Variant.Normal)=>new("fish",variant,DateOnly.FromDateTime(Now.AddDays(-days).UtcDateTime),value,null,Now.AddDays(-days),"fixture");
    private static SaleRecommendation R(long price=95,int threshold=95,int quantity=2,Variant variant=Variant.Normal,Price[]? history=null,bool identified=true)=>SaleRecommendations.Evaluate("fish",variant,quantity,identified,history??[P(100,2),P(80,1),P(price)],threshold,Now);
    [Theory][InlineData(80)][InlineData(90)][InlineData(95)][InlineData(100)]
    public void ExactThresholdIsIncludedWithoutRounding(int threshold){Assert.True(R(threshold,threshold).Recommended);Assert.False(R(threshold*10-1,threshold,history:[P(1000,2),P(800,1),P(threshold*10-1)]).Recommended);}
    [Fact]public void SingleObservationCannotRecommend()=>Assert.False(R(history:[P(100)]).Recommended);
    [Fact]public void TwoDaysAreInsufficient()=>Assert.False(R(history:[P(100,1),P(100)]).Recommended);
    [Fact]public void SameDayDuplicatesCannotCreateCoverage()=>Assert.False(R(history:[P(100),P(99),P(98)]).Recommended);
    [Theory][InlineData(0)][InlineData(-1)]public void ZeroOrNegativeMaximumIsNotAnOpportunity(int price)=>Assert.False(R(history:[P(price,2),P(price,1),P(price)]).Recommended);
    [Fact]public void MissingPriceIsUnknown(){var r=R(history:[]);Assert.Null(r.Percent);Assert.Null(r.Value);Assert.False(r.Recommended);}
    [Fact]public void StalePriceIsExcluded(){var h=new[]{P(100,3),P(80,2),P(95,1)};Assert.Equal("Prix ancien (> 6 h)",R(history:h).Status);}
    [Fact]public void SixHourBoundaryIsInclusive(){var h=new[]{P(100,2),P(80,1),P(95) with{ObservedUtc=Now.AddHours(-6)}};Assert.True(R(history:h).Recommended);h[2]=h[2] with{ObservedUtc=h[2].ObservedUtc.AddTicks(-1)};Assert.False(R(history:h).Recommended);}
    [Fact]public void VariantsNeverShareHistory(){Assert.False(R(variant:Variant.Shiny).Recommended);Assert.True(R(variant:Variant.Shiny,history:[P(100,2,Variant.Shiny),P(80,1,Variant.Shiny),P(95,0,Variant.Shiny),P(999)]).Recommended);}
    [Fact]public void UnidentifiedOrUnknownVariantCannotRecommend(){Assert.False(R(identified:false).Recommended);Assert.False(R(variant:Variant.Unknown).Recommended);}
    [Fact]public void NoStockIsExcluded()=>Assert.False(R(quantity:0).Recommended);
    [Fact]public void ValuesArePerIndividual(){var r=R(quantity:8);Assert.Equal(760m,r.Value);Assert.Equal(800m,r.MaximumValue);Assert.Equal(40m,r.PotentialGain);}
    [Fact]public void FutureEvidenceDoesNotQualify()=>Assert.False(R(history:[P(100,-1),P(99,-2),P(98,-3)]).Recommended);
    [Fact]public void HistoricalGapsAreNotFilled(){var r=R(history:[P(100,20),P(80,10),P(95)]);Assert.Equal(3,r.History.Points.Length);Assert.True(r.Recommended);}
    [Fact]public void ThresholdIsBounded(){Assert.Equal(80,SaleRecommendations.Threshold(-1));Assert.Equal(100,SaleRecommendations.Threshold(999));}
}
