using System.Text.Json;
using FishaoCompanion.Core;
using FishaoCompanion.Infrastructure;
using Xunit;

namespace FishaoCompanion.Tests;

public class FarmEconomicsTests
{
    private static readonly DateTimeOffset Now=new(2026,12,2,12,0,0,TimeSpan.Zero);
    private static Fish F(string id,double size=40,int stars=1)=>new(id,id,stars,10,size,["a"],["Dough"],"source");
    private static Price P(string id,long price)=>new(id,Variant.Normal,new(2026,12,2),price,null,Now,"source");
    private static readonly Area Area=new("a","a",1,"",false,"source");
    private static readonly FarmRod Bamboo=new("Bamboo rod",40,-1,1,0,0,false,"source");
    private static readonly FarmBait Dough=new("Dough","dough",50,1,0,0,true,"source");
    private static FarmPlanData Data(params FarmCatchChance[] chances)=>new(Now,chances.Select(c=>c.FishId).Distinct().Select(id=>new FarmFishRule(id,[],[],"source")).ToArray(),chances,[Bamboo],[Dough]);
    private static FarmCatchChance C(string fish,string spot="a",double probability=.5)=>new(fish,"a",spot,spot,"dough",probability,"source");

    [Theory][InlineData(0,0)][InlineData(1,35)][InlineData(5,35)][InlineData(6,70)][InlineData(15,100)][InlineData(30,185)][InlineData(60,340)][InlineData(100,525)][InlineData(101,560)]
    public void WholeEnergyPacks(int required,long expected)=>Assert.Equal(expected,FarmCosts.Energy(required));

    [Fact]public void SmallTargetsRemainViableWithoutPretendingLargeFishAreEasy()
    {
        var plan=FarmPlanner.Rank([F("small"),F("large",200)],[P("small",20),P("large",1000)],[Area],Data(C("small",probability:.4),C("large",probability:.1)),new(),Now).Single();
        Assert.Equal(800,plan.Gross);Assert.Equal(1,plan.OmittedSpecies);Assert.Single(plan.Zone.Fish);Assert.Equal(40,plan.LineCm);
    }
    [Fact]public void FuturePricesAndShinyNeverInflateCurrentProfit()
    {
        var prices=new[]{P("1",20),P("1",1000) with{ObservedUtc=Now.AddSeconds(1)},P("1",500) with{Variant=Variant.Shiny}};
        Assert.Equal(1000,FarmPlanner.Rank([F("1")],prices,[Area],Data(C("1")),new(),Now).Single().Gross);
    }
    [Fact]public void SuccessAndEnergyDeductFromExpectedRevenue()
    {
        var plan=FarmPlanner.Rank([F("1")],[P("1",20)],[Area],Data(C("1")),new(),Now,budget:new(.5,true,0)).Single();
        Assert.Equal(500,plan.Gross);Assert.Equal(525,plan.EnergyCostFb);Assert.Equal(-25,plan.Net);Assert.Equal(.525,plan.BreakEvenRate,8);
    }
    [Theory][InlineData("palm-island","palm-island",50)][InlineData("trout-farm","trout-farm",3)][InlineData("pyramid","pyramid",5)][InlineData("a","a/EFPT_COOL_MOUNTAIN_RAFT",1)][InlineData("a","a/EFPT_SEAGULL_HARBOR_BOAT",5)]
    public void PaidAccessIsNeverFree(string area,string spot,long coins)
    {
        var data=Data(C("1",spot) with{AreaId=area});var location=Area with{Id=area};
        Assert.Empty(FarmPlanner.Rank([F("1")],[P("1",20)],[location],data,new(),Now));
        var plan=FarmPlanner.Rank([F("1")],[P("1",20)],[location],data,new(),Now,allowFishcoins:true).Single();Assert.Equal(coins,plan.CostFc);Assert.Equal(1000,plan.Net);
        Assert.Empty(FarmPlanner.Rank([F("1")],[P("1",20)],[location],data,new(),Now,allowFishcoins:true,budget:new(MaxFishcoins:coins-1)));
    }
    [Fact]public void PalmExpiresExactlyAtBoundary()
    {
        var data=Data(C("1","palm") with{AreaId="palm-island"});var area=Area with{Id="palm-island",RequiresConfirmation=true};var profile=new Profile(UnlockedAreas:["palm-island"]);
        Assert.NotEmpty(FarmPlanner.Rank([F("1")],[P("1",20)],[area],data,profile,Now,budget:new(PalmPassUntil:Now.AddSeconds(1))));
        Assert.Empty(FarmPlanner.Rank([F("1")],[P("1",20)],[area],data,profile,Now,budget:new(PalmPassUntil:Now)));
        Assert.Empty(FarmPlanner.Rank([F("1")],[P("1",20)],[area],data,new(),Now,allowFishcoins:true));
    }
    [Fact]public void RepeatVisitsAndFreePyramidAreExplicit()
    {
        Assert.Equal(10,FarmCosts.Access("pyramid","pyramid",Now,new(Visits:3,FreePyramidVisit:true)).Coins);
        Assert.Equal(15,FarmCosts.Access("pyramid","pyramid",Now,new(Visits:3)).Coins);
    }
    [Fact]public void FreeItemNameCannotErasePublishedPrice()
    {
        var data=Data(C("1")) with{Baits=[Dough with{Fishbucks=15}]};
        Assert.Equal(30,FarmPlanner.Rank([F("1")],[P("1",20)],[Area],data,new(),Now).Single().CostFb);
    }
    [Theory][InlineData("oops","",false)][InlineData("25:00-26:00","",false)][InlineData("00:00-24:00","",true)][InlineData("","13.01-14.01",false)][InlineData("","11.01-02.28",true)]
    public void AvailabilityRejectsMalformedConditions(string hours,string season,bool expected)=>Assert.Equal(expected,FarmRanking.Available(new("1",hours==""?[]:[hours],season==""?[]:[season],"source"),Now,true));

    [Fact]public void IndependentPurchaseOracleChangesWinnerWithCostsAndSuccess()
    {
        // A: 0.5*20 FB, free bait. B: 0.2*100 FB, bait sold in packs of 20 for 150 FB.
        // Thus B gross=2000 but costs=750, and A gross=1000 costs=0 at 100 casts.
        var data=Data(C("1","A"),C("2","B",.2) with{Category="insects"}) with{Baits=[Dough,new("Worms","insects",20,1,150,0,true,"source")]};
        foreach(int casts in new[]{1,19,20,21,99,100,101,200})foreach(double success in new[]{.25,.5,.75,1d}){
            var plans=FarmPlanner.Rank([F("1"),F("2")],[P("1",20),P("2",100)],[Area],data,new(),Now,casts:casts,budget:new(success));
            double a=casts*10*success,b=casts*20*success-Math.Ceiling(casts/20d)*150;
            Assert.Equal(Math.Max(a,b),plans[0].Net,7);Assert.Equal(b>a?"B":"A",plans[0].Zone.SpotId);
        }
    }

    [Fact]public void PublicCatalogueMatrixRespectsAccessEquipmentAndArithmetic()
    {
        var seed=Exchange.ReadJson(Path.Combine(AppContext.BaseDirectory,"seed.json"));
        var data=JsonSerializer.Deserialize<FarmPlanData>(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"farm-plans.json")),Store.Json)!;
        int checkedPlans=0;
        foreach(int level in new[]{1,9,10,19,20,39,40,59,60,79,80,99,100,119,120,200})foreach(int length in new[]{40,100,500})foreach(bool fc in new[]{false,true}){
            var profile=new Profile(level,seed.Areas.Where(a=>a.RequiresConfirmation).Select(a=>a.Id).ToArray());
            var plans=FarmPlanner.Rank(seed.Fish,seed.Prices,seed.Areas,data,profile,Now,allowFishcoins:fc,lineCm:length,budget:new(MaxFishcoins:50));
            foreach(var p in plans){checkedPlans++;Assert.True(PlayerProgress.CanFarm(p.Zone.Area,profile));Assert.True(p.Rod.Level<=level&&p.Bait.Level<=level);Assert.All(p.Zone.Fish,f=>{Assert.InRange(f.Fish.Stars,1,3);Assert.True(f.Fish.MaxCm<=(p.Rod.Power+length)/2);Assert.DoesNotContain(f.Fish.Id,data.SpecialUnlockFish??[]);});
                Assert.InRange(p.CostFc,0,fc?50:0);Assert.Equal(p.Gross-p.CostFb,p.Net);Assert.Equal(p.BaitCostFb+p.RodCostFb+p.EnergyCostFb,p.CostFb);
                Assert.Equal(100*p.Zone.Fish.Sum(f=>f.Price!.Value*f.Probability),p.Gross,7);
            }
            Assert.Equal(plans.OrderByDescending(p=>p.Net).Select(p=>p.Net),plans.Select(p=>p.Net));
        }
        Assert.True(checkedPlans>1000);
    }
}
