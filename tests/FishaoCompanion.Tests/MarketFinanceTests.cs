using FishaoCompanion.Core;
using Xunit;
namespace FishaoCompanion.Tests;
public class MarketFinanceTests
{
    private static readonly DateOnly Today=new(2026,12,4);
    private static Price P(int offset,long value)=>new("id",Variant.Normal,Today.AddDays(offset),value,null,DateTimeOffset.UtcNow,"https://www.fishao.net/wiki/market");
    [Fact]public void CurrentStockIsNotHistoricalCatches(){var f=MarketFinance.Build([P(-1,10),P(0,20)],3,Today,3,14);Assert.Equal(60m,f.StockValue);Assert.Equal(30m,f.StockPeriodChange);Assert.Equal(3,f.Quantity);Assert.Equal(14,f.RecordedCatches);}
    [Fact]public void UnknownPriceNeverBecomesZeroStockValue(){var f=MarketFinance.Build([],3,Today,3,0);Assert.Null(f.StockValue);Assert.Null(f.StockPeriodChange);Assert.Null(f.LastDifference);Assert.Null(f.Position);}
    [Fact]public void ZeroHoldingIsZeroEvenIfPriceUnknown(){Assert.Equal(0m,MarketFinance.Build([],3,Today,0,9).StockValue);}
    [Fact]public void OneDayHasNoObservedDifferenceOrPosition(){var f=MarketFinance.Build([P(0,12)],3,Today,2,3);Assert.Null(f.LastDifference);Assert.Null(f.StockPeriodChange);Assert.Null(f.Position);Assert.Equal(24m,f.StockValue);}
    [Fact]public void PeriodStatisticsFollowSelectedWindow(){var f=MarketFinance.Build([P(-20,100),P(-2,10),P(0,20)],0,Today,2,0);Assert.Equal(10,f.Trend.Minimum);Assert.Equal(20,f.Trend.Maximum);Assert.Equal(15,f.Trend.Mean);Assert.Equal(1d,f.Position);Assert.Equal(20m,f.StockPeriodChange);}
    [Fact]public void EmptyRecentWindowKeepsLastKnownStockValue(){var f=MarketFinance.Build([P(-10,12)],0,Today,2,0);Assert.Equal(24m,f.StockValue);Assert.Empty(f.Trend.Points);Assert.Null(f.StockPeriodChange);Assert.Null(f.Position);}
    [Fact]public void StablePricesHaveNeutralPosition(){var f=MarketFinance.Build([P(-1,12),P(0,12)],0,Today,3,0);Assert.Null(f.Position);Assert.Equal(0m,f.StockPeriodChange);Assert.Equal(0,f.LastDifference);}
    [Fact]public void FallingStockIsNegativeEstimate(){var f=MarketFinance.Build([P(-1,20),P(0,10)],0,Today,4,0);Assert.Equal(-40m,f.StockPeriodChange);Assert.Equal(-50,f.LastPercent);Assert.Equal(0d,f.Position);}
    [Fact]public void ZeroPreviousPriceHasNoPercent(){var f=MarketFinance.Build([P(-1,0),P(0,5)],0,Today,3,0);Assert.Equal(5,f.LastDifference);Assert.Null(f.LastPercent);}
    [Fact]public void LargeStockValuesDoNotOverflowLong(){var f=MarketFinance.Build([P(0,long.MaxValue)],0,Today,int.MaxValue,0);Assert.Equal((decimal)long.MaxValue*int.MaxValue,f.StockValue);}
    [Fact]public void LatestCorrectionSuppliesPreviousDistinctDay(){var p=P(0,8);var f=MarketFinance.Build([P(-1,6),p,p with{Value=9,ObservedUtc=p.ObservedUtc.AddMinutes(1)}],0,Today,1,1);Assert.Equal(3,f.LastDifference);Assert.Equal(2,f.Trend.Points.Length);}
    [Fact]public void PublishedPercentRemainsIndependent(){var f=MarketFinance.Build([P(-1,10),P(0,20) with{PublishedChange=-4}],0,Today,1,0);Assert.Equal(-4,f.Current!.PublishedChange);Assert.Equal(100,f.LastPercent);}
    private static Fish F()=>new("id","Test",2,1,20,["Laketown"],["Dough"],"https://www.fishao.net/wiki/fish/id");
    private static Catch C(string id,Variant variant,bool held=true)=>new(id,"session","id",variant,null,"","",DateTimeOffset.UtcNow,null,0,null,held);
    [Fact]public void CatalogueCountsOnlyHeldVariant(){var held=new[]{C("1",Variant.Normal),C("2",Variant.Shiny),C("3",Variant.Normal,false)};var n=MarketCatalogue.Build([F()],[P(0,10),P(0,30) with{Variant=Variant.Shiny}],Variant.Normal,held).Single();var s=MarketCatalogue.Build([F()],[P(0,10),P(0,30) with{Variant=Variant.Shiny}],Variant.Shiny,held).Single();Assert.Equal(1,n.OwnedQuantity);Assert.Equal(10m,n.StockValue);Assert.Equal(1,s.OwnedQuantity);Assert.Equal(30m,s.StockValue);}
    [Fact]public void CatalogueOwnedWithoutPriceIsUnknownValue(){var row=MarketCatalogue.Build([F()],[],Variant.Normal,[C("1",Variant.Normal)]).Single();Assert.Null(row.StockValue);Assert.Empty(row.Trend.Points);}
    [Fact]public void CatalogueAndDetailSharePeriodStatistics(){Price[] history=[P(-20,100),P(-2,10),P(0,20)];var row=MarketCatalogue.Build([F()],history,Variant.Normal,[],0,Today).Single();var detail=MarketFinance.Build(history,0,Today,0,0);Assert.Equal(detail.Trend.Minimum,row.Trend.Minimum);Assert.Equal(detail.Trend.Percent,row.Trend.Percent);Assert.Equal(detail.Current,row.Current);}
    [Fact]public void CatalogueNonFinitePublishedChangeIsUnavailable(){var row=MarketCatalogue.Build([F()],[P(0,10) with{PublishedChange=double.NaN}],Variant.Normal).Single();Assert.Null(row.PublishedChange);Assert.Equal("—",row.ChangeLabel);}
}
