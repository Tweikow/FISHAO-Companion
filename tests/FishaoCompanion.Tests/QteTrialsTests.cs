using FishaoCompanion.Core;
using Xunit;

namespace FishaoCompanion.Tests;

public class QteTrialsTests
{
    private static FishingQteReading R()=>new(.5,100,100,188);
    [Fact]public void ExplicitEscapeIsALossAndNeverAWin(){var t=new QteTrialTracker();t.Observe(R(),true,false,0);t.Observe(null,true,false,700,escapeVisible:true);Assert.Equal(QteTrialOutcome.Loss,Assert.Single(t.Results).Outcome);Assert.Equal(1,QteTrialStatistics.From(t.Results).Losses);}
    [Fact]public void ContradictoryOutcomesStayUnknown(){var t=new QteTrialTracker();t.Observe(R(),true,false,0);t.Observe(null,true,true,700,escapeVisible:true);Assert.Equal(QteTrialOutcome.Unknown,Assert.Single(t.Results).Outcome);}
    [Theory][InlineData("THE FISH ESCAPED!")][InlineData("It escaped! Upgrade line")][InlineData("Common Nase CAUGHT!")]
    public void OneIsolatedPhraseCannotConfirmAnEscape(string text)=>Assert.False(QteOutcomeEvidence.IsEscape(text));
    [Fact]public void UserEscapeMessageRequiresTheHeadingAndCoherentBody()=>Assert.True(QteOutcomeEvidence.IsEscape("THE FISH ESCAPED! Uh-oh, that fish was really strong! It escaped! Maybe it's time to get another rod, or to upgrade your fishing line? GO TO SHOP UPGRADE LINE"));
    [Fact]public void ManyFramesAndRepeatedResultsProduceOneWin()
    {
        var t=new QteTrialTracker();for(int i=0;i<20;i++)t.Observe(R(),true,false,i*40);
        t.Observe(null,true,true,800);t.Observe(null,true,true,900);t.Observe(null,true,false,1400);t.Observe(null,true,true,1600);
        Assert.Equal(QteTrialOutcome.Win,Assert.Single(t.Results).Outcome);
    }
    [Fact]public void DisappearanceWithoutProofStaysUnknownAndInDenominator()
    {
        var t=new QteTrialTracker();t.Observe(R(),true,false,0);t.Observe(null,true,false,650);
        Assert.Equal(QteTrialOutcome.Unknown,Assert.Single(t.Results).Outcome);var s=QteTrialStatistics.From(t.Results);Assert.Equal(1,s.Attempts);Assert.Equal(0,s.ConservativeWinRate);
    }
    [Fact]public void OldResultBeforeTheQteCannotBecomeAWin(){var t=new QteTrialTracker();t.Observe(null,true,true,0);t.Observe(R(),true,false,100);t.Observe(null,true,false,800);Assert.Equal(QteTrialOutcome.Unknown,Assert.Single(t.Results).Outcome);}
    [Fact]public void FocusInterruptionIsKeptEvenIfACatchAppearsAfterReturn(){var t=new QteTrialTracker();t.Observe(R(),true,false,0);t.Observe(null,false,false,200);t.Observe(null,true,true,800);Assert.Equal(QteTrialOutcome.Interrupted,Assert.Single(t.Results).Outcome);}
    [Fact]public void BriefMissingReadDoesNotSplitTheTrial(){var t=new QteTrialTracker();t.Observe(R(),true,false,0);t.Observe(null,true,false,200);t.Observe(R(),true,false,400);t.Observe(null,true,true,500);t.Observe(null,true,false,1100);Assert.Single(t.Results);}
    [Fact]public void SmallPerfectSampleNeverEstablishesTheTarget(){var t=new QteTrialResult(1,0,100,2,.1,.1,QteTrialOutcome.Win);var s=QteTrialStatistics.From([t]);Assert.Equal(1,s.ConservativeWinRate);Assert.False(s.ObservedTargetMet);Assert.False(s.LowerBoundMeetsTarget);}
    [Fact]public void EightyPercentObservedIsDistinctFromConfidenceInEightyPercent(){var trials=Enumerable.Range(1,20).Select(i=>new QteTrialResult(i,0,100,2,.1,.1,i<=16?QteTrialOutcome.Win:QteTrialOutcome.Unknown));var s=QteTrialStatistics.From(trials);Assert.Equal(.8,s.ConservativeWinRate);Assert.True(s.ObservedTargetMet);Assert.False(s.LowerBoundMeetsTarget);}
    [Fact]public void TwentyConsecutiveWinsHaveALowerBoundAboveTarget(){var trials=Enumerable.Range(1,20).Select(i=>new QteTrialResult(i,0,100,2,.1,.1,QteTrialOutcome.Win));Assert.True(QteTrialStatistics.From(trials).LowerBoundMeetsTarget);}
}
