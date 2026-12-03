using FishaoCompanion.Core;
using Xunit;
namespace FishaoCompanion.Tests;
public class GameForegroundTests
{
    private static TimeSpan Ms(int n)=>TimeSpan.FromMilliseconds(n);
    [Fact]public void ClickingSynchronizeDoesNotImmediatelyCancelOutsideGame(){var gate=new GameForegroundGate();Assert.Equal(ForegroundReadState.Waiting,gate.Observe(false,Ms(0)));Assert.Equal(ForegroundReadState.Waiting,gate.Observe(false,Ms(2500)));}
    [Fact]public void ForegroundMustSettleBeforeReading(){var gate=new GameForegroundGate();Assert.Equal(ForegroundReadState.Waiting,gate.Observe(true,Ms(100)));Assert.Equal(ForegroundReadState.Waiting,gate.Observe(true,Ms(349)));Assert.Equal(ForegroundReadState.Ready,gate.Observe(true,Ms(350)));}
    [Fact]public void BriefActivationRaceWaitsThenResumes(){var gate=new GameForegroundGate();gate.Observe(true,Ms(0));Assert.Equal(ForegroundReadState.Ready,gate.Observe(true,Ms(250)));Assert.Equal(ForegroundReadState.Waiting,gate.Observe(false,Ms(260)));Assert.Equal(ForegroundReadState.Waiting,gate.Observe(true,Ms(270)));Assert.Equal(ForegroundReadState.Ready,gate.Observe(true,Ms(520)));}
    [Fact]public void LossDuringCaptureRequiresNewSettledForeground(){var gate=new GameForegroundGate();gate.Observe(true,Ms(0));gate.Observe(true,Ms(250));gate.Observe(false,Ms(251));Assert.Equal(ForegroundReadState.Waiting,gate.Observe(true,Ms(252)));Assert.Equal(ForegroundReadState.Ready,gate.Observe(true,Ms(502)));}
    [Fact]public void WaitingHasExplicitThirtySecondLimit(){var gate=new GameForegroundGate();Assert.Equal(ForegroundReadState.Waiting,gate.Observe(false,Ms(29999)));Assert.Equal(ForegroundReadState.TimedOut,gate.Observe(false,Ms(30000)));}
    [Fact]public void FocusFlappingCannotExtendWaitIndefinitely(){var gate=new GameForegroundGate();for(int n=0;n<30000;n+=100)Assert.Equal(ForegroundReadState.Waiting,gate.Observe(n%200==0,Ms(n)));Assert.Equal(ForegroundReadState.TimedOut,gate.Observe(true,Ms(30000)));}
}
