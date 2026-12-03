using System.Text.Json;
using FishaoCompanion.Core;
using FishaoCompanion.Infrastructure;
using Xunit;
namespace FishaoCompanion.Tests;

public class PlayerProgressTests
{
    private static readonly DateTimeOffset Now=new(2026,12,2,12,0,0,TimeSpan.Zero);
    private static LevelObservation V(int level=17,int percent=75,int seconds=0)=>new(level,percent,Now.AddSeconds(seconds));
    [Fact]public void OneOrTwoImagesNeverChangeLevel(){var g=new LevelObservationGate();Assert.Null(g.Observe(V()));Assert.Null(g.Observe(V(seconds:1)));Assert.Equal(17,g.Observe(V(seconds:3))?.Level);}
    [Fact]public void PercentageIsNotALevel(){var g=new LevelObservationGate();g.Observe(V());g.Observe(V(percent:76,seconds:1));var result=g.Observe(V(percent:77,seconds:3));Assert.Equal(17,result?.Level);Assert.Equal(77,result?.Percent);}
    [Fact]public void ConflictingLevelsResetConsensus(){var g=new LevelObservationGate();g.Observe(V());g.Observe(V(level:77,seconds:1));Assert.Null(g.Observe(V(seconds:3)));Assert.Null(g.Observe(V(seconds:4)));Assert.Equal(17,g.Observe(V(seconds:5))?.Level);}
    [Fact]public void LevelUpNeedsItsOwnConsensus(){var g=new LevelObservationGate();g.Observe(V());g.Observe(V(seconds:1));g.Observe(V(seconds:3));Assert.Null(g.Observe(V(18,0,4)));Assert.Null(g.Observe(V(18,1,5)));Assert.Equal(18,g.Observe(V(18,1,7))?.Level);}
    [Fact]public void AbsenceAndLongPauseResetConsensus(){var g=new LevelObservationGate();g.Observe(V());g.Observe(V(seconds:1));g.Observe(null);Assert.Null(g.Observe(V(seconds:3)));g.Observe(V(seconds:4));Assert.Null(g.Observe(V(seconds:20)));}
    [Fact]public void DuplicateFrameCannotBuildConsensus(){var g=new LevelObservationGate();for(int i=0;i<5;i++)Assert.Null(g.Observe(V()));}
    [Theory][InlineData(0,75)][InlineData(10001,75)][InlineData(17,-1)][InlineData(17,101)]
    public void InvalidReadingNeverAccepted(int level,int percent){var g=new LevelObservationGate();for(int i=0;i<5;i++)Assert.Null(g.Observe(V(level,percent,i)));}
    [Fact]public void OldProfilesRemainCompatible(){var p=JsonSerializer.Deserialize<Profile>("{\"Level\":17}",Store.Json)!;Assert.Equal(17,p.Level);Assert.Equal(0,p.CurrentXp);Assert.Null(p.RequiredXp);}
    [Fact]public void ManualProgressPreservesOtherProfileFields(){var old=new Profile(10,["club-area"],Goal:"Collection",Fishbucks:500);var p=PlayerProgress.Set(old,17,75,100);Assert.Equal(500,p.Fishbucks);Assert.Equal(old.UnlockedAreas,p.UnlockedAreas);Assert.Equal(75,PlayerProgress.Percent(p));}
    [Theory][InlineData(0,0,100)][InlineData(17,-1,100)][InlineData(17,101,100)][InlineData(17,0,0)]
    public void InvalidManualValuesRejected(int level,long xp,long required)=>Assert.Throws<ArgumentException>(()=>PlayerProgress.Set(new(),level,xp,required));
    [Fact]public void MissingXpThresholdIsNotInvented(){var p=PlayerProgress.Set(new(),17,0,null);Assert.Null(p.RequiredXp);Assert.Null(PlayerProgress.Percent(p));}
    [Fact]public void FarmUsesLevelAndConfirmedSpecialAccess()
    {
        var standard=new Area("mountain","Mountain",10,"Level 10",false,"source");var special=standard with{Id="club-area",Level=null,RequiresConfirmation=true};
        Assert.False(PlayerProgress.CanFarm(standard,new(9)));Assert.True(PlayerProgress.CanFarm(standard,new(10)));
        Assert.False(PlayerProgress.CanFarm(special,new(100)));Assert.True(PlayerProgress.CanFarm(special,new(17,["club-area"])));
        Assert.False(PlayerProgress.CanFarm(standard with{Id="race-tournament",Level=null},new(4)));
    }
    [Fact]public void RodRecommendationRespectsPlayerLevel()
    {
        var f=new Fish("1","Fish",1,20,90,[],["Dough"],"source");var zone=new FarmZoneScore(new("a","Area",1,"",false,"source"),"a","Area",[new(f,null,.5,"")],false);
        var rod=new FarmRod("Big rod",100,100,2,5,500,true,"source");Assert.Null(FarmRanking.RecommendRod(zone,[rod],1));Assert.Equal(rod,FarmRanking.RecommendRod(zone,[rod],2));
    }
}
