using FishaoCompanion.Core;
using FishaoCompanion.Infrastructure;
using Xunit;

namespace FishaoCompanion.Tests;

public class CatchSupplementRequestTests
{
    private static BufferedCatchInbox Buffer()=>new(new CatchCaptureInbox(Path.Combine(Path.GetTempPath(),"FishaoSupplement-"+Guid.NewGuid().ToString("N"))));
    private static CatchCaptureFrame Frame()=>new(new byte[64*48*4],64,48);
    [Fact]public async Task SameObservationTransfersOneIndependentBoundedFrame()
    {
        var buffer=Buffer();var request=new CatchSupplementRequest("one");var frame=Frame();var receiving=request.Receive(TimeSpan.FromSeconds(5),CancellationToken.None);
        Assert.True(request.TryDeliver("one",buffer.TryCopySupplement(frame)));using(var owned=await receiving){Assert.NotNull(owned);frame.Bgra[0]=42;Assert.Equal(0,owned.Frame.Bgra[0]);Assert.True(buffer.ReservedBytes>0);}
        Assert.Equal(0,buffer.ReservedBytes);await buffer.CompleteAsync();
    }
    [Fact]public async Task WrongGenerationIsNeverMixedWithThePendingFish()
    {
        var buffer=Buffer();var request=new CatchSupplementRequest("one");Assert.False(request.TryDeliver("other",buffer.TryCopySupplement(Frame())));
        Assert.Equal(0,buffer.ReservedBytes);request.Reject();Assert.Null(await request.Receive(TimeSpan.FromSeconds(1),CancellationToken.None));await buffer.CompleteAsync();
    }
    [Fact]public async Task LateImageAfterTimeoutReleasesItsReservation()
    {
        var buffer=Buffer();var request=new CatchSupplementRequest("one");Assert.Null(await request.Receive(TimeSpan.FromMilliseconds(1),CancellationToken.None));
        Assert.False(request.TryDeliver("one",buffer.TryCopySupplement(Frame())));Assert.Equal(0,buffer.ReservedBytes);await buffer.CompleteAsync();
    }
    [Fact]public async Task CancellationDisposesAnUnclaimedImage()
    {
        var buffer=Buffer();var request=new CatchSupplementRequest("one");Assert.True(request.TryDeliver("one",buffer.TryCopySupplement(Frame())));
        request.Reject();Assert.Equal(0,buffer.ReservedBytes);await buffer.CompleteAsync();
    }
    [Fact]public async Task WaitingCancellationCannotLeaveAStaleDeliverySlot()
    {
        var buffer=Buffer();var request=new CatchSupplementRequest("one");using var cancellation=new CancellationTokenSource();var receiving=request.Receive(TimeSpan.FromSeconds(5),cancellation.Token);
        cancellation.Cancel();await Assert.ThrowsAnyAsync<OperationCanceledException>(()=>receiving);
        Assert.False(request.TryDeliver("one",buffer.TryCopySupplement(Frame())));Assert.Equal(0,buffer.ReservedBytes);await buffer.CompleteAsync();
    }
}
