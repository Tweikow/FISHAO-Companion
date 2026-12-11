using FishaoCompanion.Core;
using Xunit;
namespace FishaoCompanion.Tests;

public class FarmBoostPolicyTests
{
    private static readonly DateTimeOffset Now=new(2026,12,10,8,0,0,TimeSpan.Zero);
    private static Fish F(string id,int stars)=>new(id,id,stars,10,20,["a"],["Insects"],"source");
    private static Price P(string id,long value)=>new(id,Variant.Normal,new(2026,12,10),value,null,Now,"source");
    private static FarmFishEntry Entry(string id,int stars,double odds)=>new(F(id,stars),P(id,10),odds,"");
    private static readonly Area Area=new("a","Area",1,"",false,"source");
    private static readonly FarmRod Bamboo=new("Bamboo rod",40,-1,1,0,0,false,"source");
    private static FarmBait B(string name,string category,int fb,int fc,int level=1,int uses=20)=>new(name,category,uses,level,fb,fc,true,"source");
    private static FarmPlan[] Rank(FarmBait[] baits,bool coins=true,string category="insects",int level=20,string? imposed=null,long budget=1000,FarmBoostScenario? boosts=null,bool raw=false)
    {
        var data=new FarmPlanData(Now,[new("common",[],[],"source"),new("rare",[],[],"source")],
            [new("common","a","a","Area",category,.5,"source"),new("rare","a","a","Area",category,.1,"source")],[Bamboo],baits);
        return FarmPlanner.Rank([F("common",1),F("rare",5)],[P("common",20),P("rare",100)],[Area],data,new(level),Now,imposed,coins,100,100,budget:new(MaxFishcoins:budget),rarities:[1,5],retainCandidates:raw,boosts:boosts);
    }
    [Theory]
    [InlineData("insects","Worms","Grasshoppers")]
    [InlineData("vegetal","Cherry","Corn")]
    [InlineData("lures","Streamer","Premium lure")]
    public void SameCategoryPrefersFbAndShowsCoinAlternative(string category,string fb,string fc)
    {
        var baits=new[]{B(fb,category,150,1),B(fc,category,0,2,uses:40)};
        var p=Rank(baits,category:category).Single();Assert.Equal(fb,p.Bait.Name);Assert.Equal(750,p.BaitCostFb);Assert.Equal(0,p.BaitCostFc);
        Assert.NotNull(p.CoinBaitAlternative);Assert.Equal(fc,p.CoinBaitAlternative!.Name);Assert.Equal(6,p.CoinBaitAlternative.CostFc);
        Assert.Equal(p.Net+750,p.CoinBaitAlternative.Net,8);
        Assert.Equal(fb,Rank(baits,false,category).Single().Bait.Name);
        Assert.Null(Rank(baits,false,category).Single().CoinBaitAlternative);
        Assert.Equal(2,Rank(baits,category:category,raw:true).Length);
    }
    [Fact]public void CoinOnlyWithoutAccessibleFbEquivalentAndBudget()
    {
        var baits=new[]{B("Worms","insects",150,1,level:30),B("Grasshoppers","insects",0,2,uses:40)};
        Assert.Equal("Grasshoppers",Rank(baits).Single().Bait.Name);
        Assert.Empty(Rank(baits,false));Assert.Empty(Rank(baits,budget:5));
        Assert.Equal("Worms",Rank(baits,level:30).Single().Bait.Name);
    }
    [Fact]public void ExplicitBaitChoiceRemainsPossibleOnlyWithPermission()
    {
        var baits=new[]{B("Worms","insects",150,1),B("Grasshoppers","insects",0,2,uses:40)};
        Assert.Equal("Grasshoppers",Rank(baits,imposed:"Grasshoppers").Single().Bait.Name);Assert.Empty(Rank(baits,false,imposed:"Grasshoppers"));
    }
    [Fact]public void CheapestFbPackWins()
    {
        var baits=new[]{B("Cherry","vegetal",79,1,uses:40),B("Vegetabball","vegetal",89,1,uses:40),B("Corn","vegetal",0,5,uses:200)};
        Assert.Equal("Cherry",Rank(baits,category:"vegetal").Single().Bait.Name);
    }
    [Fact]public void LuckChangesOnlyFourAndFiveWhenThereIsRoomAndCoverageIsWeighted()
    {
        var e=new[]{Entry("a",1,.4),Entry("b",3,.1),Entry("c",4,.05),Entry("d",5,.01)};
        var full=new FarmBoostScenario(LuckII:true).Apply(e,100);
        Assert.Equal(.4,full[0].Probability,10);Assert.Equal(.1,full[1].Probability,10);Assert.Equal(.1,full[2].Probability,10);Assert.Equal(.02,full[3].Probability,10);
        var partial=new FarmBoostScenario(LuckII:true,CoveredCasts:25).Apply(e,100);Assert.Equal(.0625,partial[2].Probability,10);
        Assert.Same(e,new FarmBoostScenario(LuckII:true,CoveredCasts:0).Apply(e,100));
    }
    [Fact]public void FullPoolIsBoundedAndOtherFishLoseOnlyNecessaryMass()
    {
        var e=new[]{Entry("a",1,.8),Entry("b",5,.2)};var full=new FarmBoostScenario(LuckII:true).Apply(e,100);
        Assert.Equal(.6,full[0].Probability,10);Assert.Equal(.4,full[1].Probability,10);Assert.Equal(1,full.Sum(x=>x.Probability),10);
        var rounded=new FarmBoostScenario(LuckII:true,CoveredCasts:10).Apply([Entry("a",1,.9),Entry("b",5,.12)],100);Assert.InRange(rounded.Sum(x=>x.Probability),0,1.000000001);
    }
    [Fact]public void RadarOnlyUsesDeclaredFactorAndDoesNotInventRarityBonus()
    {
        var e=new[]{Entry("a",1,.3),Entry("b",5,.1)};
        Assert.Same(e,new FarmBoostScenario(BlueRadar:true).Apply(e,100));
        var boosted=new FarmBoostScenario(BlueRadar:true,RadarBiteFactor:1.2).Apply(e,100);
        Assert.Equal(.36,boosted[0].Probability,10);Assert.Equal(.12,boosted[1].Probability,10);
        var bounded=new FarmBoostScenario(BlueRadar:true,RadarBiteFactor:10).Apply(e,100);Assert.Equal(1,bounded.Sum(x=>x.Probability),10);
    }
    [Fact]public void WatchDoesNotChangeOddsAndOnlyHalvesWaitingTime()
    {
        var e=new[]{Entry("a",1,.3),Entry("b",5,.1)};
        var watch=new FarmBoostScenario(MagicWatch:true,CoveredCasts:50,BaseWaitSeconds:8,OtherSeconds:4);
        Assert.Same(e,watch.Apply(e,100));Assert.Equal(1000d,watch.DurationSeconds(100)!.Value,10);
        Assert.Equal(1200d,(watch with{MagicWatch=false}).DurationSeconds(100)!.Value,10);
        Assert.Equal(900d,(watch with{BlueRadar=true,RadarWaitSeconds=4}).DurationSeconds(100)!.Value,10);
        Assert.Null((watch with{BlueRadar=true}).DurationSeconds(100));Assert.Null(new FarmBoostScenario(MagicWatch:true).DurationSeconds(100));
    }
    [Fact]public void RankingUsesBoostedOddsButSamePurchaseCosts()
    {
        var baits=new[]{B("Worms","insects",150,1)};var before=Rank(baits).Single();var after=Rank(baits,boosts:new(LuckII:true)).Single();
        Assert.Equal(before.CostFb,after.CostFb);Assert.Equal(before.CostFc,after.CostFc);Assert.Equal(before.Gross+1000,after.Gross,8);Assert.Equal(.2,after.Zone.Fish.Single(x=>x.Fish.Id=="rare").Probability,10);
    }
    [Fact]public void InvalidCalibrationIsRejected()
    {
        Assert.Throws<ArgumentException>(()=>new FarmBoostScenario(RadarBiteFactor:double.NaN).Validate());Assert.Throws<ArgumentException>(()=>new FarmBoostScenario(BaseWaitSeconds:-1).Validate());Assert.Throws<ArgumentException>(()=>new FarmBoostScenario(CoveredCasts:10001).Validate());
    }
    [Theory]
    [InlineData(0,false)]
    [InlineData(5,false)]
    [InlineData(6,true)]
    [InlineData(15,true)]
    public void ImposedCoinBaitRespectsSessionBudget(long budget,bool allowed)
    {
        var baits=new[]{B("Worms","insects",150,1),B("Grasshoppers","insects",0,2,uses:40)};
        Assert.Equal(allowed,Rank(baits,imposed:"Grasshoppers",budget:budget).Any());
        Assert.Equal("Worms",Rank(baits,budget:budget).Single().Bait.Name);
    }
    [Fact]public void AlternativeReportsWholePlanCostsAndRespectsCap()
    {
        var baits=new[]{B("Worms","insects",150,1),B("Grasshoppers","insects",0,2,uses:40)};
        var alt=Rank(baits,budget:6).Single().CoinBaitAlternative!;
        Assert.Equal(6L,alt.TotalCostFc);Assert.Equal(0L,alt.TotalCostFb);
        Assert.Null(Rank(baits,budget:5).Single().CoinBaitAlternative);
    }
}
