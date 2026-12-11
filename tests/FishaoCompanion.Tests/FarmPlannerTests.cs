using System.Text.Json;
using FishaoCompanion.Core;
using FishaoCompanion.Infrastructure;
using Xunit;
namespace FishaoCompanion.Tests;

public class FarmPlannerTests
{
    private static readonly DateTimeOffset Now=new(2026,12,2,12,0,0,TimeSpan.Zero);
    private static Fish F(string id="1",double max=50)=>new(id,"Fish "+id,1,10,max,["Area"],["Dough","Insects"],"source");
    private static Price P(string id="1",long value=20)=>new(id,Variant.Normal,new(2026,12,2),value,null,Now,"source");
    private static Area A=>new("a","Area",1,"",false,"source");
    private static FarmBait B(string name="Dough",string category="dough",int fb=0,int fc=0,int uses=50)=>new(name,category,uses,1,fb,fc,true,"source");
    private static FarmRod R(int fb=99,int fc=1,int uses=100,int level=1,double power=60)=>new("Simple rod",power,uses,level,fc,fb,true,"source");
    private static FarmPlanData D(FarmBait[]? baits=null,FarmRod[]? rods=null)=>new(Now,[new("1",[],[],"source")],[new("1","a","a","Area","dough",.5,"source"),new("1","a","a","Area","insects",.5,"source")],rods??[R()],baits??[B(),B("Worms","insects",150,1,20)]);
    [Theory][InlineData(100,100,99,99)][InlineData(101,100,99,198)][InlineData(1,100,99,99)][InlineData(100,-1,1500,1500)]
    public void FullPacksAndUnlimitedEquipmentHavePurchaseCost(int casts,int uses,long price,long expected)=>Assert.Equal(expected,FarmPlanner.PacksCost(casts,uses,price));
    [Fact]public void BaitAndRodCostsAreBothDeducted(){var plan=FarmPlanner.Rank([F()],[P()],[A],D(),new(17),Now,"Worms").Single();Assert.Equal(849,plan.CostFb);Assert.Equal(151,plan.Net);Assert.Equal(1000,plan.Gross);}
    [Fact]public void DefaultDoesNotSpendCoinsOrTreatThemAsFree(){var plan=FarmPlanner.Rank([F()],[P()],[A],D(),new(17),Now).First();Assert.Equal("Dough",plan.Bait.Name);Assert.Equal(901,plan.Net);Assert.Equal(0,plan.CostFc);}
    [Fact]public void CoinOnlyBaitRequiresExplicitBudget(){var data=D([B("Fish","dough",0,2,15)]);Assert.Empty(FarmPlanner.Rank([F()],[P()],[A],data,new(17),Now));var plan=FarmPlanner.Rank([F()],[P()],[A],data,new(17),Now,allowFishcoins:true).Single();Assert.True(plan.CostFc>=14);Assert.True(plan.CostFb>=0);}
    [Fact]public void UnlimitedCoinRodIsNotFree(){var data=D([B()],[new("FISHAO rod",1000,-1,15,1500,0,true,"source")]);Assert.Empty(FarmPlanner.Rank([F()],[P()],[A],data,new(17),Now));Assert.Equal(1500,FarmPlanner.Rank([F()],[P()],[A],data,new(17),Now,allowFishcoins:true).Single().CostFc);}
    [Fact]public void UnknownCostCannotWin(){var data=D([B() with{CostKnown=false}]);Assert.Empty(FarmPlanner.Rank([F()],[P()],[A],data,new(17),Now));}
    [Fact]public void PlayerLevelFiltersAreaBaitAndRod(){Assert.Empty(FarmPlanner.Rank([F()],[P()],[A with{Level=20}],D(),new(17),Now));Assert.Empty(FarmPlanner.Rank([F()],[P()],[A],D([B() with{Level=20}]),new(17),Now));Assert.Empty(FarmPlanner.Rank([F()],[P()],[A],D(rods:[R(level:20)]),new(17),Now));}
    [Fact]public void ActualLineChangesComfortRequirement(){Assert.Empty(FarmPlanner.Rank([F(max:100)],[P()],[A],D(rods:[R(power:100)]),new(17),Now,lineCm:40));Assert.NotEmpty(FarmPlanner.Rank([F(max:100)],[P()],[A],D(rods:[R(power:100)]),new(17),Now,lineCm:100));}
    [Fact]public void MissingPriceAndInvalidPoolCannotLookProfitable(){Assert.Empty(FarmPlanner.Rank([F()],[],[A],D(),new(17),Now));Assert.Throws<InvalidDataException>(()=>FarmPlanner.Rank([F()],[P()],[A],D() with{Chances=[new("1","a","a","Area","dough",double.NaN,"source")]},new(17),Now));}
    [Fact]public void PublicSnapshotContainsAll615SpeciesAnd52Baits(){var data=JsonSerializer.Deserialize<FarmPlanData>(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"farm-plans.json")),Store.Json)!;var seed=Exchange.ReadJson(Path.Combine(AppContext.BaseDirectory,"seed.json"));Assert.Equal(615,data.Fish.Length);Assert.Equal(52,data.Baits.Length);Assert.Equal(seed.Fish.Select(f=>f.Id).Order(),data.Fish.Select(f=>f.FishId).Order());Assert.All(data.Chances,c=>{Assert.Contains(seed.Areas,a=>a.Id==c.AreaId);Assert.Contains(data.Baits,b=>b.Category==c.Category);});Assert.NotEmpty(FarmPlanner.Rank(seed.Fish,seed.Prices,seed.Areas,data,new(17),Now));}
    [Theory][InlineData(39,40)][InlineData(40,41)]
    public void LevelUpRebuildsAllPlansAndUnlocksMoreProfitableArea(int before,int after)
    {
        var areas=new[]{A,A with{Id="new",Name="New",Level=after}};
        var data=D() with{Chances=[new("1","a","a","Area","dough",.1,"source"),new("1","new","new","New","dough",.8,"source")]};
        FarmPlan[] Rank(int level)=>FarmPlanner.Rank([F()],[P()],areas,data,new(level),Now,rarities:[1,4,5]);
        var old=Rank(before);var updated=Rank(after);
        Assert.DoesNotContain(old,p=>p.Zone.Area.Id=="new");Assert.Equal("new",updated.First().Zone.Area.Id);
        Assert.True(updated.First().Net>old.First().Net);Assert.All(updated,p=>Assert.All(p.Zone.Fish,f=>Assert.Contains(f.Fish.Stars,new[]{1,4,5})));
    }
    [Theory][InlineData(false)][InlineData(true)]
    public void DualCurrencyBaitAlwaysUsesFishbucks(bool allowCoins)
    {
        var data=D([B("Worms","insects",150,1,20)],[R(fc:0)]);
        var plan=FarmPlanner.Rank([F()],[P()],[A],data,new(40),Now,allowFishcoins:allowCoins).Single();
        Assert.Equal(750,plan.BaitCostFb);Assert.Equal(0,plan.BaitCostFc);Assert.Equal(849,plan.CostFb);Assert.Equal(151,plan.Net);Assert.Equal(0,plan.CostFc);
    }
    [Fact]public void DualCurrencyRodAlsoPrefersFishbucks()
    {
        var plan=FarmPlanner.Rank([F()],[P()],[A],D([B()],[R(fb:99,fc:1)]),new(40),Now,allowFishcoins:true).Single();
        Assert.Equal(99,plan.RodCostFb);Assert.Equal(0,plan.RodCostFc);Assert.Equal(901,plan.Net);
    }
    [Fact]public void CoinOnlyBaitStillRespectsBudget()
    {
        var data=D([B("Fish","dough",0,2,15)],[R(fc:0)]);
        Assert.Empty(FarmPlanner.Rank([F()],[P()],[A],data,new(40),Now,allowFishcoins:true,budget:new(MaxFishcoins:13)));
        var plan=FarmPlanner.Rank([F()],[P()],[A],data,new(40),Now,allowFishcoins:true,budget:new(MaxFishcoins:14)).Single();
        Assert.Equal(14,plan.BaitCostFc);Assert.Equal(0,plan.BaitCostFb);
    }
    [Fact]public void AllowingCoinsCannotEvadeFishbuckBaitCostInRanking()
    {
        var plans=FarmPlanner.Rank([F()],[P()],[A],D(),new(40),Now,allowFishcoins:true);
        Assert.Equal("Dough",plans.First().Bait.Name);Assert.All(plans,p=>Assert.Equal(0,p.CostFc));
        Assert.Equal(151,plans.Single(p=>p.Bait.Name=="Worms").Net);
    }
    [Fact]public void PublishedCatalogueWithCoinsEnabledUsesBillsForEveryDualPrice()
    {
        var data=JsonSerializer.Deserialize<FarmPlanData>(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"farm-plans.json")),Store.Json)!;
        var seed=Exchange.ReadJson(Path.Combine(AppContext.BaseDirectory,"seed.json"));
        var plans=FarmPlanner.Rank(seed.Fish,seed.Prices,seed.Areas,data,new(40),Now,allowFishcoins:true,lineCm:90,nowOnly:false,rarities:[1,2,3,4,5]);
        Assert.NotEmpty(plans);
        Assert.All(plans,p=>{if(p.Bait.Fishbucks>0)Assert.Equal(0,p.BaitCostFc);if(p.Rod.Fishbucks>0)Assert.Equal(0,p.RodCostFc);});
        var cherry=data.Baits.Single(b=>b.Name=="Cherry");
        Assert.Equal(79,cherry.Fishbucks);Assert.Equal(1,cherry.Fishcoins);
    }
    [Fact]
    public void SessionLengthRecalculatesBestBaitAndWholePackCosts()
    {
        var data=D() with {Chances=[new("1","a","a","Area","dough",.1,"source"),new("1","a","a","Area","insects",.9,"source")]};
        FarmPlan[] Rank(int casts)=>FarmPlanner.Rank([F()],[P()],[A],data,new(17),Now,casts:casts);
        var shortSession=Rank(1).First();var longSession=Rank(20).First();
        Assert.Equal("Dough",shortSession.Bait.Name);
        Assert.Equal("Worms",longSession.Bait.Name);
        Assert.Equal(150,longSession.BaitCostFb);
        Assert.Equal(300,Rank(21).Single(p=>p.Bait.Name=="Worms").BaitCostFb);
        Assert.Equal(20,longSession.Casts);
        Assert.Equal(111,longSession.Net,8);
    }
}
