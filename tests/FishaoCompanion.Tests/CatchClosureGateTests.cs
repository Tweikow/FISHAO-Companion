using FishaoCompanion.Core;
using Xunit;
namespace FishaoCompanion.Tests;
public class CatchClosureGateTests
{
    private static readonly DateTimeOffset Now=DateTimeOffset.UtcNow;
    [Fact]public void NoClickBeforeSuccessfulSave(){var gate=new CatchClosureGate();Assert.False(gate.CanAttempt(1,true,Now));}
    [Fact]public void SavedFishIsEligibleImmediately(){var gate=new CatchClosureGate();gate.Saved(1,"fish/Normal/11");Assert.True(gate.CanAttempt(1,true,Now));}
    [Fact]public void DisabledClosingCanResumeOnTheSameSavedFish(){var gate=new CatchClosureGate();gate.Saved(1,"fish/Normal/11");Assert.False(gate.CanAttempt(1,false,Now));Assert.True(gate.CanAttempt(1,true,Now));}
    [Fact]public void AnotherPanelCannotUseThePreviousSave(){var gate=new CatchClosureGate();gate.Saved(1,"fish/Normal/11");Assert.False(gate.CanAttempt(2,true,Now));}
    [Fact]public void SentClickIsRetriedOnlyAfterTheDelay(){var gate=new CatchClosureGate();gate.Saved(1,"fish/Normal/11");gate.Sent(Now);Assert.False(gate.CanAttempt(1,true,Now.AddMilliseconds(100)));Assert.True(gate.CanAttempt(1,true,Now.AddMilliseconds(300)));}
    [Fact]public void ConfirmationNeedsAnActualClick(){var gate=new CatchClosureGate();gate.Saved(1,"fish/Normal/11");Assert.False(gate.ConfirmAbsent(1));gate.Sent(Now);Assert.True(gate.ConfirmAbsent(1));Assert.False(gate.CanAttempt(1,true,Now.AddSeconds(1)));}
    [Fact]public void ReobservingSavedFishDoesNotResetAttemptLimit(){var gate=new CatchClosureGate();gate.Saved(1,"fish/Normal/11");for(int i=0;i<3;i++){gate.Sent(Now.AddSeconds(i));gate.Saved(1,"fish/Normal/11");}Assert.False(gate.CanAttempt(1,true,Now.AddSeconds(4)));}
    [Fact]public void IdenticalNextCaptureGetsItsOwnClosing(){var gate=new CatchClosureGate();gate.Saved(1,"fish/Normal/11");gate.Sent(Now);gate.ConfirmAbsent(1);gate.Saved(2,"fish/Normal/11");Assert.True(gate.CanAttempt(2,true,Now.AddSeconds(1)));}
}
