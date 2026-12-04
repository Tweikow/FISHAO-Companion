using FishaoCompanion.Core;
using Xunit;

namespace FishaoCompanion.Tests;

public class FishingQteTests
{
    private sealed class Emitter:IQteArrowEmitter
    {
        public readonly List<string> Sent=[];
        public bool Fail;
        public int Synchronizations;
        public int ReleaseFailures;
        public void Press(QteDirection direction){Sent.Add("down:"+direction);if(Fail)throw new IOException("simulated send failure");}
        public void Release(QteDirection direction){Sent.Add("up:"+direction);if(ReleaseFailures>0){ReleaseFailures--;throw new IOException("simulated release failure");}}
        public void Synchronize(QteDirection? direction)=>Synchronizations++;
    }
    private static FishingQteReading R(double position=.3,int x=100)=>new(position,x,40,188);
    [Fact]public void ManualKeyUpCannotLeaveTheAutomaticallyHeldDirectionReleased()
    {
        var state=new Dictionary<QteDirection,bool>();var emitter=new WindowQteArrowEmitter(()=>123,_=>true,(_,d,up)=>state[d]=!up){Window=123};var c=new FishingQteController(emitter);
        c.Update(R(),true,true,10,10);c.Update(R(),true,true,50,50);Assert.True(state[QteDirection.Right]);
        state[QteDirection.Right]=false; // Physical key-up processed by the game.
        c.Update(R(),true,true,90,90);Assert.True(state[QteDirection.Right]);Assert.Equal(QteDirection.Right,c.Held);
        state[QteDirection.Left]=true; // Opposite physical key-down.
        c.Update(R(),true,true,130,130);Assert.False(state[QteDirection.Left]);Assert.True(state[QteDirection.Right]);
    }
    [Fact]public void NeutralDecisionClearsManualDirectionsWithoutDisablingTheController()
    {
        var state=new Dictionary<QteDirection,bool>();var emitter=new WindowQteArrowEmitter(()=>123,_=>true,(_,d,up)=>state[d]=!up){Window=123};var c=new FishingQteController(emitter);
        c.Update(R(.5),true,true,10,10);state[QteDirection.Left]=true;state[QteDirection.Right]=true;
        c.Update(R(.5),true,true,50,50);Assert.False(state[QteDirection.Left]);Assert.False(state[QteDirection.Right]);
        c.Update(R(),true,true,90,90);Assert.True(state[QteDirection.Right]);
    }
    [Fact]public void AForegroundRaceCanResumeFromTwoFreshFrames()
    {
        bool focus=true;var state=new Dictionary<QteDirection,bool>();var emitter=new WindowQteArrowEmitter(()=>123,_=>focus,(_,d,up)=>state[d]=!up){Window=123};var c=new FishingQteController(emitter);
        c.Update(R(),true,true,10,10);c.Update(R(),true,true,50,50);focus=false;
        Assert.Throws<QteContextChangedException>(()=>c.Update(R(),true,true,90,90));Assert.Null(c.Held);Assert.False(state[QteDirection.Right]);
        focus=true;c.Update(R(),true,true,130,130);Assert.Null(c.Held);c.Update(R(),true,true,170,170);Assert.True(state[QteDirection.Right]);
    }
    [Fact]public void NarrowGreenZoneTightensCorrectionWithoutChangingDirectionMapping()
    {
        var wide=new Emitter();var narrow=new Emitter();var a=new FishingQteController(wide);var b=new FishingQteController(narrow);
        for(int i=0;i<2;i++){a.Update(R(.52),true,true,10+i*40,10+i*40);b.Update(R(.52) with{GreenLeft=.48,GreenRight=.52},true,true,10+i*40,10+i*40);}
        Assert.Empty(wide.Sent);Assert.Equal(["down:Left"],narrow.Sent);
    }
    [Fact]public void HoldingDirectionRefreshesGameStateWithoutReleasingTheHeldDirection()
    {
        var e=new Emitter();var c=new FishingQteController(e);for(int i=0;i<15;i++)c.Update(R(.35),true,true,10+i*40,10+i*40);
        Assert.Equal(QteDirection.Right,c.Held);Assert.Single(e.Sent);Assert.Equal(13,e.Synchronizations);c.Stop();Assert.Equal(["down:Right","up:Right"],e.Sent);
    }
    [Fact]public void DisabledNeverSendsAnyDirection(){var e=new Emitter();var c=new FishingQteController(e);for(int i=1;i<20;i++)c.Update(R(),false,true,i*40,i*40);Assert.Empty(e.Sent);Assert.Equal(0,e.Synchronizations);}
    [Theory][InlineData(.3,QteDirection.Right)][InlineData(.7,QteDirection.Left)]
    public void VerifiedClientDirectionsBringPointerTowardsCenter(double p,QteDirection expected){var e=new Emitter();var c=new FishingQteController(e);c.Update(R(p),true,true,10,10);Assert.Empty(e.Sent);c.Update(R(p),true,true,50,50);Assert.Equal(expected,c.Held);Assert.Equal(["down:"+expected],e.Sent);}
    [Fact]public void CenterReleasesAndSameDirectionDoesNotRepeatDown(){var e=new Emitter();var c=new FishingQteController(e);c.Update(R(),true,true,10,10);c.Update(R(),true,true,50,50);c.Update(R(),true,true,90,90);Assert.Single(e.Sent);c.Update(R(.5),true,true,130,130);c.Update(R(.5),true,true,170,170);Assert.Null(c.Held);Assert.Equal(["down:Right","up:Right","down:Left","up:Left"],e.Sent);}
    [Theory][InlineData("focus")][InlineData("missing")][InlineData("uncertain")][InlineData("disabled")][InlineData("stale")][InlineData("moved")][InlineData("stop")]
    public void EveryStopReleasesHeldInputAndRequiresFreshEvidence(string reason)
    {
        var e=new Emitter();var c=new FishingQteController(e);c.Update(R(),true,true,10,10);c.Update(R(),true,true,50,50);
        if(reason=="stop")c.Stop();
        else c.Update(reason=="missing"?null:reason=="uncertain"?R(double.NaN):reason=="moved"?R(x:140):R(),reason!="disabled",reason!="focus",90,reason=="stale"?-20:90);
        Assert.Null(c.Held);Assert.Equal(["down:Right","up:Right"],e.Sent);Assert.Equal(0,e.Synchronizations);
        c.Stop();Assert.Equal(2,e.Sent.Count);
    }
    [Fact]public void EmitterFailureAfterDownIsReleased(){var e=new Emitter{Fail=true};var c=new FishingQteController(e);c.Update(R(),true,true,10,10);Assert.Throws<IOException>(()=>c.Update(R(),true,true,50,50));Assert.Null(c.Held);Assert.Equal(["down:Right","up:Right"],e.Sent);}
    [Fact]public void VelocityAnticipatesMotionTowardCenter(){var e=new Emitter();var c=new FishingQteController(e);c.Update(R(.3),true,true,10,10);c.Update(R(.37),true,true,50,50);Assert.Empty(e.Sent);}
    [Fact]public void VariableAnalysisDelayDoesNotBecomePointerAcceleration()
    {
        var c=new FishingQteController(new Emitter());c.Update(R(.4),true,true,20,10);c.Update(R(.42),true,true,90,50);
        Assert.Equal(.0005,c.VelocityPerMs,8);Assert.Equal(.475,c.PredictedPosition,8);
    }
    [Fact]public void ConsecutiveFreshAcquisitionsAreNotRejectedBecauseBothAnalysesWereSlow()
    {
        var c=new FishingQteController(new Emitter());c.Update(R(.3),true,true,100,10);c.Update(R(.3),true,true,190,100);
        Assert.Equal(QteDirection.Right,c.Held);
    }
    [Fact]public void RepeatedRenderedPositionDoesNotInstantlyEraseTheVelocity()
    {
        var c=new FishingQteController(new Emitter());c.Update(R(.3),true,true,10,10);c.Update(R(.4),true,true,45,45);
        double moving=c.VelocityPerMs;c.Update(R(.4),true,true,61,61);Assert.Equal(moving,c.VelocityPerMs);
        c.Update(R(.4),true,true,96,96);Assert.Equal(0,c.VelocityPerMs);
    }
    [Fact]public void AChangedTargetRearmsTrackingWithoutCarryingOverTheOldFish()
    {
        var c=new FishingQteController(new Emitter());c.Update(R(),true,true,10,10);c.Update(R(),true,true,50,50);
        c.Update(R() with{GreenLeft=.45,GreenRight=.55},true,true,90,90);Assert.Null(c.Held);Assert.Equal(0,c.VelocityPerMs);
    }
    [Fact]public void ExpiredLeaseOnlyReleasesAndCannotGenerateAnotherDown()
    {
        var e=new Emitter();var c=new FishingQteController(e);c.Update(R(.3),true,true,10,10);c.Update(R(.3),true,true,30,30);
        c.ReleaseIfDue(c.HoldUntilMs-1);Assert.NotNull(c.Held);c.ReleaseIfDue(c.HoldUntilMs);Assert.Null(c.Held);
        for(int i=0;i<20;i++)c.ReleaseIfDue(100+i);Assert.Equal(["down:Right","up:Right"],e.Sent);
    }
    [Fact]public void FailedReleaseRemainsPendingForTheNextSafetyStop()
    {
        var e=new Emitter();var c=new FishingQteController(e);c.Update(R(),true,true,10,10);c.Update(R(),true,true,50,50);
        e.ReleaseFailures=1;Assert.Throws<IOException>(c.Stop);Assert.Equal(QteDirection.Right,c.Held);
        c.Stop();Assert.Null(c.Held);Assert.Equal(["down:Right","up:Right","up:Right"],e.Sent);
    }
    [Fact]public void ANewQteDoesNotInheritThePreviousFishVelocity()
    {
        var c=new FishingQteController(new Emitter());c.Update(R(.2),true,true,10,10);c.Update(R(.4),true,true,30,30);
        Assert.NotEqual(0,c.VelocityPerMs);c.Update(null,true,true,50,50);c.Update(R(.8),true,true,70,70);
        Assert.Null(c.Held);Assert.Equal(0,c.VelocityPerMs);c.Update(R(.8),true,true,90,90);Assert.Equal(QteDirection.Left,c.Held);
    }
    [Fact]public void EmptyOrMalformedImageCannotBecomeAQte(){Assert.Null(FishingQteVisual.Read([],1000,700));Assert.Null(FishingQteVisual.Read(new byte[219*121*4],219,121));}
    [Fact]public void FocusLossReleasesOnlyTheOriginalGameAndRejectsFurtherDowns()
    {
        bool focus=true;var sent=new List<(nint Window,bool Up)>();var e=new WindowQteArrowEmitter(()=>123,_=>focus,(w,_,up)=>sent.Add((w,up))){Window=123};
        e.Press(QteDirection.Left);focus=false;e.Release(QteDirection.Left);
        Assert.Throws<QteContextChangedException>(()=>e.Press(QteDirection.Right));Assert.Equal(new[]{((nint)123,true),((nint)123,false),((nint)123,true)},sent);
    }
    [Fact]public void ReplacedGameNeverReceivesOldRelease()
    {
        nint current=123;var sent=new List<nint>();var e=new WindowQteArrowEmitter(()=>current,_=>true,(w,_,_)=>sent.Add(w)){Window=123};
        e.Press(QteDirection.Left);current=456;e.Release(QteDirection.Left);Assert.Equal(2,sent.Count);Assert.Throws<QteContextChangedException>(()=>e.Press(QteDirection.Left));
    }
    [Fact]public void ASecondGameCannotPreventReleasingTheOriginalGame()
    {
        nint unique=123;var sent=new List<(nint,bool)>();var e=new WindowQteArrowEmitter(()=>unique,_=>true,(w,_,up)=>sent.Add((w,up)),w=>w==123){Window=123};
        e.Press(QteDirection.Left);unique=0;e.Release(QteDirection.Left);Assert.Throws<QteContextChangedException>(()=>e.Press(QteDirection.Right));
        Assert.Equal(new[]{((nint)123,true),((nint)123,false),((nint)123,true)},sent);
    }
}
