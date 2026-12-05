using FishaoCompanion.Core;
using Xunit;
namespace FishaoCompanion.Tests;
public class FarmTargetTests
{
    private static readonly DateTimeOffset Now=new(2026,12,4,12,0,0,TimeSpan.Zero);
    private static Fish F(int stars)=>new(stars.ToString(),"Fish "+stars,stars,1,20,["Area"],["Dough"],"source");
    private static Price P(int stars)=>new(stars.ToString(),Variant.Normal,new(2026,12,4),stars*10,null,Now,"source");
    private static readonly Area Area=new("a","Area",1,"",false,"source");
    private static FarmPlanData Data=>new(Now,Enumerable.Range(1,5).Select(i=>new FarmFishRule(i.ToString(),[],[],"source")).ToArray(),Enumerable.Range(1,5).Select(i=>new FarmCatchChance(i.ToString(),"a","a","Area","dough",.02,"source")).ToArray(),[new("Bamboo rod",100,-1,1,0,0,true,"source")],[new("Dough","dough",100,1,100,0,true,"source")]);
    private static FarmPlan[] Rank(int[] selected,FarmPlanData? data=null,Fish[]? fish=null,Price[]? prices=null,int level=1,int casts=1000,FarmBudget? budget=null)=>FarmPlanner.Rank(fish??Enumerable.Range(1,5).Select(F).ToArray(),prices??Enumerable.Range(1,5).Select(P).ToArray(),[Area],data??Data,new(level),Now,casts:casts,lineCm:40,budget:budget,rarities:selected);
    [Theory][InlineData(1)][InlineData(2)][InlineData(3)][InlineData(4)][InlineData(5)]
    public void SingleRarityKeepsOriginalProbabilityAndPaysForEveryCast(int stars)
    {
        var plan=Assert.Single(Rank([stars]));Assert.Equal(.02,plan.TargetProbability,8);Assert.Equal(20,plan.ExpectedTargets,8);Assert.Equal(80,plan.ExpectedOthers,8);Assert.Equal(1000,plan.CostFb);Assert.Equal(200*stars-1000,plan.Net,8);Assert.Equal(2000,plan.PotentialNet!.Value,8);Assert.Equal(50,plan.CostPerTarget!.Value,8);
    }
    [Fact]public void MultipleAndAllRaritiesDoNotRenormalize(){Assert.Equal(40,Rank([4,5]).Single().ExpectedTargets,8);var all=Rank([1,2,3,4,5]).Single();Assert.Equal(100,all.ExpectedTargets,8);Assert.Empty(all.OtherFish);Assert.Equal(2000,all.Net,8);}
    [Fact]public void EmptySelectionProducesNoRecommendation()=>Assert.Empty(Rank([]));
    [Fact]public void InvalidRarityIsRejected()=>Assert.Throws<ArgumentException>(()=>Rank([6]));
    [Fact]public void InaccessibleBaitAndRodCannotBeRecommended(){Assert.Empty(Rank([5],Data with{Baits=[Data.Baits[0] with{Level=2}]}));Assert.Empty(Rank([5],Data with{Rods=[Data.Rods[0] with{Level=2}]}));Assert.NotEmpty(Rank([5],Data with{Rods=[Data.Rods[0] with{Level=2}]},level:2));}
    [Fact]public void OversizedTargetCannotBeRecommended()=>Assert.Empty(Rank([5],fish:Enumerable.Range(1,5).Select(i=>i==5?F(i) with{MaxCm=500}:F(i)).ToArray()));
    [Fact]public void MissingTargetPriceIsIncompleteNotZero()=>Assert.Empty(Rank([5],prices:Enumerable.Range(1,4).Select(P).ToArray()));
    [Fact]public void MissingOtherPriceDoesNotEraseKnownTargetNet(){var plan=Rank([5],prices:[P(5)]).Single();Assert.Equal(0,plan.Net);Assert.Null(plan.OtherGross);Assert.Null(plan.PotentialNet);}
    [Fact]public void SuccessAssumptionAffectsBothCaptureGroups(){var plan=Rank([5],budget:new(SuccessRate:.5)).Single();Assert.Equal(10,plan.ExpectedTargets);Assert.Equal(40,plan.ExpectedOthers);Assert.Equal(-500,plan.Net);Assert.Equal(1000,plan.CostFb);}
    [Fact]public void PriceChangesRecalculateNetWithoutChangingOdds(){var before=Rank([5]).Single();var after=Rank([5],prices:Enumerable.Range(1,5).Select(i=>P(i) with{Value=100}).ToArray()).Single();Assert.Equal(1000,after.Net);Assert.Equal(before.TargetProbability,after.TargetProbability);}
    [Fact]public void UnknownCostCannotLookFree()=>Assert.Empty(Rank([5],Data with{Baits=[Data.Baits[0] with{CostKnown=false}]}));
    [Fact]public void CoinCostStaysSeparate()=>Assert.Equal(0,Rank([5]).Single().CostFc);
    [Fact]public void UnlimitedRodBoughtOnce(){var data=Data with{Rods=[Data.Rods[0] with{Fishbucks=500}]};Assert.Equal(500,Rank([5],data).Single().RodCostFb);Assert.Equal(500,Rank([5],data,casts:1).Single().RodCostFb);}
    [Fact]public void RankingUsesTargetNetEvenWhenOtherFishSellForMore()
    {
        var data=Data with{Chances=Data.Chances.Concat(Data.Chances.Select(c=>c with{SpotId="b",SpotName="Other",Probability=c.FishId=="5"?.01:.2})).ToArray()};
        var plans=Rank([5],data);Assert.Equal("a",plans[0].Zone.SpotId);Assert.True(plans[1].PotentialNet>plans[0].PotentialNet);Assert.True(plans[1].Net<plans[0].Net);
    }
    [Fact]public void VeryRareChanceMustNotDisplayZero(){var entry=new FarmFishEntry(F(5),P(5),.00024,"");Assert.Contains((.024).ToString("N3"),entry.ChanceLabel);Assert.NotEqual((0d).ToString("P3"),entry.ChanceLabel);}
    [Fact]public void DisplayedRevenueAppliesSuccessWithoutChangingPublishedOdds(){var entry=new FarmFishEntry(F(5),P(5),.02,""){RevenueScale=.5};Assert.Equal(.02,entry.Probability);Assert.Equal(1,entry.Contribution);Assert.Equal(.5,entry.ExpectedContribution);}
}
