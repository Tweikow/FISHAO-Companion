using FishaoCompanion.Core;
using Xunit;

namespace FishaoCompanion.Tests;

public class ManualSaleInputGateTests
{
    private static readonly SalePointerContext Game=new(10,1280,720,96);
    [Fact]public void AlreadyActiveClickIsSampledOnPressOnly()
    {
        var gate=new ManualSaleInputGate(10);Assert.True(gate.Press(Game,10,600,400,false));Assert.False(gate.Release(Game,10,600,400,false));
    }
    [Fact]public void InventoryToGameClickWaitsForForegroundThenSamplesReleaseOnce()
    {
        var gate=new ManualSaleInputGate(20);Assert.False(gate.Press(Game,10,600,400,false));gate.ObserveForeground(10);
        Assert.True(gate.Release(Game,10,600,400,false));Assert.False(gate.Release(Game,10,600,400,false));
    }
    [Fact]public void DelayedDuplicateFocusEventDoesNotInvalidateActivationSample()
    {
        var gate=new ManualSaleInputGate(20);gate.Press(Game,10,600,400,false);gate.ObserveForeground(10);long epoch=gate.Epoch;
        Assert.True(gate.Release(Game,10,600,400,false));gate.ObserveForeground(10);Assert.Equal(epoch,gate.Epoch);
    }
    [Fact]public void ReleaseWhileGameStillInactiveCannotSample()
    {
        var gate=new ManualSaleInputGate(20);gate.Press(Game,10,600,400,false);Assert.False(gate.Release(Game,10,600,400,false));
    }
    [Fact]public void UnexpectedFocusLossAndReturnCannotReviveAnActivatingPress()
    {
        var gate=new ManualSaleInputGate(20);gate.Press(Game,10,600,400,false);gate.ObserveForeground(10);gate.ObserveForeground(30);gate.ObserveForeground(10);
        Assert.False(gate.Release(Game,10,600,400,false));Assert.Equal(3,gate.Epoch);
    }
    [Fact]public void CancelledGestureCannotReviveAfterFocusReturns()
    {
        var gate=new ManualSaleInputGate(20);gate.Press(Game,10,600,400,false);gate.Invalidate();gate.ObserveForeground(10);Assert.False(gate.Release(Game,10,600,400,false));
    }
    [Fact]public void DraggingAcrossTheGameCannotBecomeASaleClick()
    {
        var gate=new ManualSaleInputGate(20);gate.Press(Game,10,600,400,false);gate.ObserveForeground(10);Assert.False(gate.Release(Game,10,800,400,false));
    }
    [Fact]public void DifferentWindowAtReleaseIsRejected()
    {
        var gate=new ManualSaleInputGate(20);gate.Press(Game,10,600,400,false);gate.ObserveForeground(10);Assert.False(gate.Release(Game,20,600,400,false));
    }
    [Fact]public void ChangedGeometryOrDpiIsRejected()
    {
        foreach(var changed in new[]{Game with{Width=1400},Game with{Height=900},Game with{Dpi=144},Game with{Window=30}}){
            var gate=new ManualSaleInputGate(20);gate.Press(Game,10,600,400,false);gate.ObserveForeground(10);Assert.False(gate.Release(changed,10,600,400,false));
        }
    }
    [Fact]public void InjectedPressOrReleaseDoesNotBecomeAUserSale()
    {
        var gate=new ManualSaleInputGate(20);gate.Press(Game,10,600,400,true);gate.ObserveForeground(10);Assert.False(gate.Release(Game,10,600,400,false));
        gate.ObserveForeground(20);gate.Press(Game,10,600,400,false);gate.ObserveForeground(10);Assert.False(gate.Release(Game,10,600,400,true));
        Assert.False(gate.Press(Game,10,600,400,true));
    }
    [Fact]public void ClickOnOverlayCannotSelectGameBehindIt()
    {
        var gate=new ManualSaleInputGate(20);Assert.False(gate.Press(Game,20,600,400,false));gate.ObserveForeground(10);Assert.False(gate.Release(Game,10,600,400,false));
    }
}
