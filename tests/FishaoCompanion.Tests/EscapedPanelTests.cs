using FishaoCompanion.Core;
using Xunit;
namespace FishaoCompanion.Tests;
public class EscapedPanelTests
{
    [Theory]
    [InlineData(0,0,true)]
    [InlineData(300,299,false)]
    [InlineData(300,300,true)]
    [InlineData(700,300,false)]
    [InlineData(-1,300,false)]
    public void ConfiguredDelayRequiresFreshEvidence(int delay,int elapsed,bool expected)
    {
        var gate=new EscapedResultGate();var t=DateTimeOffset.UtcNow;
        EscapedReading Read(int ms)=>new("isolated",t.AddMilliseconds(ms),"THE FISH ESCAPED!",true,true,true);
        gate.Observe(Read(-10));var id=gate.Observe(Read(0))!;int sends=0;
        Assert.Equal(expected,gate.TryEscapeAfterDelay(id,Read(0),Read(Math.Max(1,elapsed)),t,t.AddMilliseconds(Math.Max(1,elapsed)),true,true,_=>{sends++;return true;},TimeSpan.FromMilliseconds(delay)));
        Assert.Equal(expected?1:0,sends);
    }
    [Theory]
    [InlineData("absent")][InlineData("focus")][InlineData("geometry")]
    [InlineData("stale")][InlineData("disabled")][InlineData("capture")][InlineData("menu")]
    public void PendingCloseIsRejectedWhenContextChanges(string change)
    {
        var gate=new EscapedResultGate();var t=DateTimeOffset.UtcNow;
        var confirmed=new EscapedReading("isolated",t,"THE FISH ESCAPED!",true,true,true);
        gate.Observe(confirmed with{Utc=t.AddMilliseconds(-10)});var id=gate.Observe(confirmed)!;
        var fresh=confirmed with{Utc=t.AddMilliseconds(300)};
        if(change=="absent")gate.Observe(fresh with{Panel=false});
        if(change=="focus")fresh=fresh with{Foreground=false};
        if(change=="geometry")fresh=fresh with{Context="changed"};
        if(change=="stale")fresh=fresh with{Utc=t.AddMilliseconds(100)};
        if(change=="capture")fresh=fresh with{IsCapture=true};
        if(change=="menu")fresh=fresh with{NoOtherMenu=false};
        int sends=0;
        Assert.False(gate.TryEscapeAfterDelay(id,confirmed,fresh,t,t.AddMilliseconds(300),change!="disabled",true,_=>{sends++;return true;}));
        Assert.Equal(0,sends);
    }
    [Fact]public void CreamMenuWithoutCrossNeverQualifies()
    {
        var pixels=new byte[600*400*4];for(int i=0;i<pixels.Length;i+=4){pixels[i]=190;pixels[i+1]=230;pixels[i+2]=240;pixels[i+3]=255;}
        Assert.Null(EscapedPanelVisual.Locate(pixels,600,400));
        Assert.Null(EscapedPanelVisual.Locate([],600,400));
    }
    [Theory]
    [InlineData("Maybe you need to improve your fishing skills?",true)]
    [InlineData("Uh-oh, that fish was really strong! It escaped! Maybe time to get another rod?",true)]
    [InlineData("THE FISH ESCAPED!",false)]
    [InlineData("YOU CAUGHT A FISH!",false)]
    [InlineData("Inventory Sell Ok",false)]
    [InlineData("Advent Calendar",false)]
    public void ExplanationIsSeparateFromTitle(string text,bool expected)=>Assert.Equal(expected,EscapedPanelVisual.IsExplanation(text));
    [Fact]public void DisappearanceRearmsOnlyAfterTwoAbsentFrames()
    {
        var gate=new EscapedResultGate();var t=DateTimeOffset.UtcNow;
        EscapedReading Read(int ms,bool panel=true)=>new("isolated-window",t.AddMilliseconds(ms),"THE FISH ESCAPED!",panel,true,true);
        Assert.Null(gate.Observe(Read(0)));var id=gate.Observe(Read(10))!;Assert.NotNull(id);
        int sent=0;Assert.True(gate.TryEscape(id,Read(10),Read(20),t.AddMilliseconds(25),true,_=>{sent++;return true;}));
        Assert.False(gate.TryEscape(id,Read(10),Read(30),t.AddMilliseconds(35),true,_=>{sent++;return true;}));
        Assert.Null(gate.Observe(Read(40,false)));Assert.Null(gate.Observe(Read(50)));
        Assert.Null(gate.Observe(Read(60,false)));Assert.Null(gate.Observe(Read(70,false)));
        Assert.Null(gate.Observe(Read(80)));Assert.NotNull(gate.Observe(Read(90)));Assert.Equal(1,sent);
    }
}

