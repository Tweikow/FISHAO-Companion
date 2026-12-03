using System.Text.Json;
using FishaoCompanion.Core;
using FishaoCompanion.Infrastructure;
using Xunit;
namespace FishaoCompanion.Tests;

public class FarmTests
{
    private static readonly DateTimeOffset Now=new(2026,12,1,12,0,0,TimeSpan.Zero);
    private static Fish F(string id,int stars=1,string bait="Dough")=>new(id,"Fish "+id,stars,10,90,["Area"],[bait],"https://www.fishao.net/wiki/fish/"+id);
    private static Price P(string id,long value,Variant variant=Variant.Normal)=>new(id,variant,new(2026,12,1),value,null,Now,"https://www.fishao.net/wiki/market");
    private static Area A(string id="a")=>new(id,"Area",1,"",false,"https://www.fishao.net/wiki/areas");
    private static FarmProbability C(string id,double chance,string spot="a")=>new(id,"a",spot,spot,chance,"https://www.fishao.net/wiki/fish/"+id,Now);
    private static FarmOddsData D(params FarmProbability[] chances)=>new(Now,chances.Select(c=>c.FishId).Distinct().Select(id=>new FarmFishRule(id,[],[],"source")).ToArray(),chances,[]);
    [Theory][InlineData(0,"Dough",false)][InlineData(1,"Dough",true)][InlineData(2,"dough",true)][InlineData(3,"Dough",true)][InlineData(4,"Dough",false)][InlineData(5,"Dough",false)][InlineData(2,"Fish",false)]
    public void EligibleIsRestrictedToRequestedStarsAndBait(int stars,string bait,bool expected)=>Assert.Equal(expected,FarmRanking.Eligible(F("1",stars,bait)));
    [Fact]public void WeightedScoreDoesNotUseAveragePriceOrRenormalizeSubset()
    {
        var ranks=FarmRanking.Rank([F("1"),F("2")],[P("1",100),P("2",20)],[A()],D(C("1",.01,"rare"),C("2",.5,"common")),Now);
        Assert.Equal("common",ranks[0].SpotId);Assert.Equal(10,ranks[0].Score);Assert.Equal(1,ranks[1].Score);
    }
    [Fact]public void ShinyAndOlderPricesCannotInflateRanking()
    {
        var prices=new[]{P("1",20),P("1",10000,Variant.Shiny),P("1",500) with{Day=new(2026,11,30)}};
        Assert.Equal(10,FarmRanking.Rank([F("1")],prices,[A()],D(C("1",.5)),Now).Single().Score);
    }
    [Fact]public void LatestCorrectionWins()=>Assert.Equal(15,FarmRanking.Rank([F("1")],[P("1",20),P("1",30) with{ObservedUtc=Now.AddMinutes(1)}],[A()],D(C("1",.5)),Now).Single().Score);
    [Fact]public void UnknownPriceNeverWins()
    {
        var ranks=FarmRanking.Rank([F("1"),F("2")],[P("2",1)],[A()],D(C("1",.9,"unknown"),C("2",.1,"known")),Now);
        Assert.Equal("known",ranks[0].SpotId);Assert.Null(ranks[1].Score);Assert.False(ranks[1].Complete);
    }
    [Fact]public void SeparatePondsAreNeverSummed()=>Assert.Equal(2,FarmRanking.Rank([F("1"),F("2")],[P("1",1),P("2",1)],[A()],D(C("1",.9,"fresh"),C("2",.9,"salt")),Now).Length);
    [Theory][InlineData(-.1)][InlineData(0)][InlineData(1.1)][InlineData(double.NaN)][InlineData(double.PositiveInfinity)]
    public void InvalidProbabilitiesAreRejected(double p)=>Assert.Throws<InvalidDataException>(()=>FarmRanking.Rank([F("1")],[P("1",1)],[A()],D(C("1",p)),Now));
    [Fact]public void DuplicateSpeciesInOnePoolAreRejected()=>Assert.Throws<InvalidDataException>(()=>FarmRanking.Rank([F("1")],[P("1",1)],[A()],D(C("1",.2),C("1",.2)),Now));
    [Fact]public void OverfullPoolIsNotRankedAsComplete()=>Assert.Null(FarmRanking.Rank([F("1"),F("2")],[P("1",1),P("2",1)],[A()],D(C("1",.8),C("2",.8)),Now).Single().Score);
    [Theory][InlineData(22,true)][InlineData(4,true)][InlineData(5,false)][InlineData(12,false)]
    public void OvernightHoursUseUtc(int hour,bool available)=>Assert.Equal(available,FarmRanking.Available(new("1",["22:00-05:00"],[],"source"),new(2026,12,1,hour,0,0,TimeSpan.Zero),true));
    [Fact]public void WholeDayIgnoresHoursButNeverSeason()
    {
        Assert.True(FarmRanking.Available(new("1",["22:00-05:00"],[],"source"),Now,false));
        Assert.False(FarmRanking.Available(new("1",[],["07.01-08.31"],"source"),Now,false));
        Assert.True(FarmRanking.Available(new("1",[],["11.01-02.28"],"source"),Now,true));
    }
    [Fact]public void RecommendedRodCoversLargestTargetAndPrioritizesCost()
    {
        var zone=FarmRanking.Rank([F("1")],[P("1",1)],[A()],D(C("1",.5)),Now).Single();
        FarmRod Rod(string name,double power,int fc,bool shop=true)=>new(name,power,100,2,fc,500,shop,"https://www.fishao.net/wiki/gear");
        Assert.Equal("Big",FarmRanking.RecommendRod(zone,[Rod("weak",60,0),Rod("Power",200,12),Rod("Big",100,5),Rod("unavailable",100,0,false)])?.Name);
        Assert.Null(FarmRanking.RecommendRod(zone,[Rod("weak",60,0)]));
        Assert.Null(FarmRanking.RecommendRod(zone with{Fish=[zone.Fish[0] with{Fish=F("1") with{MaxCm=null}}]},[Rod("big",100,5)]));
    }
    [Fact]public void PublicSnapshotCoversAllEligibleSpeciesAndValidPools()
    {
        var seed=Exchange.ReadJson(Path.Combine(AppContext.BaseDirectory,"seed.json"));
        var data=JsonSerializer.Deserialize<FarmOddsData>(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"farm-odds.json")),Store.Json)!;
        Assert.Equal(82,data.Fish.Length);Assert.Equal(16,data.Rods.Length);
        Assert.Equal(seed.Fish.Where(FarmRanking.Eligible).Select(f=>f.Id).Order(),data.Fish.Select(f=>f.FishId).Order());
        Assert.All(data.Chances,c=>{Assert.Contains(seed.Areas,a=>a.Id==c.AreaId);Assert.InRange(c.Probability,double.Epsilon,1);Assert.Equal("https://www.fishao.net/wiki/fish/"+c.FishId,c.Source);});
        Assert.All(data.Chances.GroupBy(c=>c.SpotId),g=>{Assert.True(g.Sum(c=>c.Probability)<=1.025);Assert.Equal(g.Count(),g.Select(c=>c.FishId).Distinct().Count());});
        foreach(var day in new[]{Now,Now.AddMonths(-5)})Assert.NotEmpty(FarmRanking.Rank(seed.Fish,seed.Prices,seed.Areas,data,day));
        Assert.Equal(100,data.Rods.Single(r=>r.Name=="Big rod").Power);
    }
}

public class MarketScheduleTests
{
    [Theory]
    [InlineData("2026-12-01T23:59:59Z","2026-12-01")]
    [InlineData("2026-12-02T00:00:00Z","2026-12-02")]
    [InlineData("2026-06-01T22:59:59Z","2026-06-01")]
    [InlineData("2026-06-01T23:00:00Z","2026-06-02")]
    public void CycleChangesAtOneInParis(string utc,string cycle)=>Assert.Equal(DateOnly.Parse(cycle),MarketSchedule.Cycle(DateTimeOffset.Parse(utc)));
    [Theory]
    [InlineData("2026-03-29T00:00:00Z","2026-03-29T23:00:00Z")]
    [InlineData("2026-10-24T23:00:00Z","2026-10-26T00:00:00Z")]
    [InlineData("2026-12-01T23:30:00Z","2026-12-02T00:00:00Z")]
    public void ResetHandlesDaylightSaving(string utc,string reset)=>Assert.Equal(DateTimeOffset.Parse(reset),MarketSchedule.NextReset(DateTimeOffset.Parse(utc)));
    [Fact]public void ResetOverridesRecentFailedAttempt()
    {
        var now=DateTimeOffset.Parse("2026-12-02T00:00:00Z");var previous=now.AddMinutes(-5);
        Assert.True(MarketSchedule.ShouldAttempt(previous,previous,now));
        Assert.False(MarketSchedule.ShouldAttempt(null,now,now.AddMinutes(1)));
        Assert.True(MarketSchedule.ShouldAttempt(null,null,now));
        Assert.True(MarketSchedule.ShouldAttempt(null,now.AddMinutes(-16),now));
        Assert.False(MarketSchedule.Due(now,now.AddMinutes(1)));
        Assert.True(MarketSchedule.Due(now,now.AddHours(6)));
    }
}
