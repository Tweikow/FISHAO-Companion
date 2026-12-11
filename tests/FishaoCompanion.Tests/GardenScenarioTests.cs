using FishaoCompanion.Core;
using Xunit;
namespace FishaoCompanion.Tests;
public class GardenScenarioTests
{
    private static Fish F(string id,string area)=>new(id,id,1,1,5,[area],["Dough"],"test");
    [Fact] public void MembershipIsUniqueAndRestricted()
    {
        var fish=new[]{F("a","Home backyard"),F("b","Laketown")};
        Assert.Equal(new[]{"a"},GardenScenario.Members(fish,["a","a","b","unknown"]).Select(f=>f.Id));
    }
    [Fact] public void FilterPreservesPublishedProbabilitiesAndOtherZones()
    {
        var a=new FarmCatchChance("a",GardenScenario.AreaId,"garden","Garden","dough",.2,"test");
        var b=a with{FishId="b",Probability=.3};var other=a with{AreaId="lake",SpotId="lake"};
        var data=new FarmPlanData(DateTimeOffset.UtcNow,[],[a,b,other],[],[]);
        var members=new[]{F("a","Home backyard")};
        Assert.Equal(new[]{a,other},GardenScenario.Filter(data,members,true).Chances);
        Assert.Equal(new[]{a},GardenScenario.Filter(data,members,true,true).Chances);
        Assert.Equal(new[]{other},GardenScenario.Filter(data,members,false).Chances);
        Assert.Equal(new[]{other},GardenScenario.Filter(data,[],true).Chances);
        Assert.Equal(3,data.Chances.Length);
    }
    [Fact] public void AccessIsOnlyAScenarioCopy()
    {
        var p=new Profile(10,["lake"]);var result=GardenScenario.ConfirmAccess(p);
        Assert.Equal(new[]{"lake"},p.UnlockedAreas);Assert.Contains(GardenScenario.AreaId,result.UnlockedAreas!);
    }
}
