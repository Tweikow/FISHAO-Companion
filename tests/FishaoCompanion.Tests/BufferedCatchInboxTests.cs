using FishaoCompanion.Core;
using FishaoCompanion.Infrastructure;
using Xunit;

namespace FishaoCompanion.Tests;

public class BufferedCatchInboxTests
{
    [Fact]public async Task RapidFirstSaveIsRecoverableBeforeCompressionAndClosingDoesNotWaitForCompaction()
    {
        var inbox=Inbox();var buffer=new BufferedCatchInbox(inbox,rapidFirst:true);var frame=Frame(42);var burst=buffer.TryBegin(frame,DateTimeOffset.UtcNow,maxFrames:1)!;
        var expected=(byte[])frame.Bgra.Clone();for(int i=3;i<expected.Length;i+=4)expected[i]=255;
        Assert.True(buffer.WaitForFirstSecured(burst,TimeSpan.FromSeconds(5),CancellationToken.None));
        Assert.Equal(1,burst.DurableFrames);Assert.True(burst.FirstSecuredTimestamp>0);Assert.Equal(expected,inbox.Load(burst.Id).Frames[0].Bgra);
        long first=burst.FirstSecuredTimestamp;burst.Seal();await buffer.CompleteAsync();Assert.Equal(first,burst.FirstSecuredTimestamp);Assert.Equal(expected,inbox.Load(burst.Id).Frames[0].Bgra);
    }
    [Fact]public async Task DurabilityCountsTheFramesActuallySavedRatherThanTheLatestMemoryRevision()
    {
        var buffer=new BufferedCatchInbox(Inbox(),rapidFirst:true);var burst=buffer.TryBegin(Frame(),DateTimeOffset.UtcNow)!;
        Assert.True(buffer.WaitForFirstSecured(burst,TimeSpan.FromSeconds(5),CancellationToken.None));Assert.True(burst.Add(Frame(2)));
        Assert.Equal(1,burst.DurableFrames);burst.Seal();await buffer.CompleteAsync();Assert.Equal(2,burst.DurableFrames);
    }
    [Fact]public async Task SealedPersistenceWakesRecognitionWithoutDiskPolling()
    {
        var buffer=new BufferedCatchInbox(Inbox());using var timeout=new CancellationTokenSource(5000);
        var waiting=buffer.WaitForChange(timeout.Token);Assert.False(waiting.IsCompleted);
        var burst=buffer.TryBegin(Frame(),DateTimeOffset.UtcNow)!;burst.Seal();await waiting;
        Assert.Contains(burst.Id,buffer.Ready());await buffer.CompleteAsync();
    }
    [Fact]public async Task IdleRecognitionWaitIsCancelledForShutdown()
    {
        var buffer=new BufferedCatchInbox(Inbox());using var cancel=new CancellationTokenSource();var waiting=buffer.WaitForChange(cancel.Token);
        cancel.Cancel();await Assert.ThrowsAnyAsync<OperationCanceledException>(()=>waiting);await buffer.CompleteAsync();
    }
    private static CatchCaptureInbox Inbox()=>new(Path.Combine(Path.GetTempPath(),"FishaoBuffered-"+Guid.NewGuid().ToString("N")));
    private static CatchCaptureFrame Frame(byte value=1)=>new(Enumerable.Repeat(value,64*48*4).ToArray(),64,48);
    private static async Task Wait(Func<bool> condition){using var timeout=new CancellationTokenSource(5000);while(!condition())await Task.Delay(5,timeout.Token);}

    [Theory][InlineData(0)][InlineData(50)][InlineData(100)][InlineData(150)][InlineData(200)][InlineData(300)][InlineData(500)]
    public async Task ClosingAfterAcquisitionKeepsIndependentPixels(int visibilityMs)
    {
        var inbox=Inbox();var buffer=new BufferedCatchInbox(inbox);var frame=Frame(42);
        var burst=buffer.TryBegin(frame,DateTimeOffset.UtcNow)!;
        // Source is a reusable capture surface, overwritten immediately by the next frame.
        Array.Fill(frame.Bgra,(byte)0);if(visibilityMs>0)await Task.Delay(visibilityMs);
        burst.Seal();await buffer.CompleteAsync();
        Assert.True(burst.Durable);Assert.Equal((byte)42,inbox.Load(burst.Id).Frames[0].Bgra[0]);Assert.Equal(0,buffer.ReservedBytes);
    }
    [Fact]public async Task DurableFirstFrameIsReadyForClosingBeforeBurstAndOcrFinish()
    {
        var inbox=Inbox();var buffer=new BufferedCatchInbox(inbox);var burst=buffer.TryBegin(Frame(),DateTimeOffset.UtcNow)!;
        await Wait(()=>burst.Durable);Assert.Empty(buffer.Ready());Assert.Single(inbox.Load(burst.Id).Frames);
        burst.Add(Frame(2));burst.Seal();await buffer.CompleteAsync();Assert.Equal(2,inbox.Load(burst.Id).Frames.Length);
    }
    [Fact]public async Task RecognitionCompletionCannotBeFollowedByALateFileRewrite()
    {
        var inbox=Inbox();var buffer=new BufferedCatchInbox(inbox);var burst=buffer.TryBegin(Frame(),DateTimeOffset.UtcNow)!;
        burst.Seal();await Wait(()=>buffer.Ready().Contains(burst.Id));inbox.Complete(burst.Id);
        Assert.False(burst.Add(Frame(2)));await buffer.CompleteAsync();Assert.Empty(inbox.Pending());
    }
    [Fact]public async Task IdenticalSuccessiveFishHaveDifferentPersistentObservationIds()
    {
        var inbox=Inbox();var buffer=new BufferedCatchInbox(inbox);var a=buffer.TryBegin(Frame(),DateTimeOffset.UtcNow)!;
        var b=buffer.TryBegin(Frame(),DateTimeOffset.UtcNow)!;a.Seal();b.Seal();await buffer.CompleteAsync();
        Assert.NotEqual(a.Id,b.Id);Assert.Equal(2,inbox.Pending().Length);
        Assert.Equal(inbox.Load(a.Id).Frames[0].Bgra,inbox.Load(b.Id).Frames[0].Bgra);
    }
    [Fact]public async Task SlowRecognitionAndFullMemoryNeverEvictPreviousCatches()
    {
        var inbox=Inbox();var buffer=new BufferedCatchInbox(inbox);var bursts=new List<BufferedCatchInbox.Burst>();
        for(int i=0;i<8;i++)bursts.Add(buffer.TryBegin(Frame((byte)i),DateTimeOffset.UtcNow)!);
        Assert.All(bursts,b=>Assert.NotNull(b));Assert.Null(buffer.TryBegin(Frame(),DateTimeOffset.UtcNow));
        Assert.InRange(buffer.ReservedBytes,1,BufferedCatchInbox.MaxMemoryBytes);
        await buffer.CompleteAsync();Assert.Equal(8,inbox.Pending().Length);
    }
    [Fact]public async Task DiskHighWatermarkPreservesExistingFilesAndRecoversAfterConsumption()
    {
        var inbox=Inbox();for(int i=0;i<BufferedCatchInbox.MaxPending;i++)inbox.Save(new(Guid.NewGuid().ToString("N"),DateTimeOffset.UtcNow,[Frame()]));
        var buffer=new BufferedCatchInbox(inbox);Assert.Null(buffer.TryBegin(Frame(),DateTimeOffset.UtcNow));
        inbox.Complete(inbox.Pending()[0]);buffer.Ready();var burst=buffer.TryBegin(Frame(3),DateTimeOffset.UtcNow);
        Assert.NotNull(burst);await buffer.CompleteAsync();Assert.Equal(BufferedCatchInbox.MaxPending,inbox.Pending().Length);
    }
    [Fact]public async Task OversizeFrameIsRefusedWithoutAllocatingCopies()
    {
        var buffer=new BufferedCatchInbox(Inbox());var frame=new CatchCaptureFrame(new byte[64_000_004],16_000_001,1);
        Assert.Null(buffer.TryBegin(frame,DateTimeOffset.UtcNow));Assert.Equal(0,buffer.ReservedBytes);await buffer.CompleteAsync();
    }
    [Fact]public async Task LargeSupportedFramesKeepFewerAlternativesWithinTheSameBudget()
    {
        var inbox=Inbox();var buffer=new BufferedCatchInbox(inbox);var frame=new CatchCaptureFrame(new byte[4200000*4],4200,1000);
        var burst=buffer.TryBegin(frame,DateTimeOffset.UtcNow);Assert.NotNull(burst);
        Assert.True(burst.Add(frame));Assert.True(burst.Add(frame));Assert.False(burst.Add(frame));
        Assert.InRange(buffer.ReservedBytes,1,BufferedCatchInbox.MaxMemoryBytes);await buffer.CompleteAsync();Assert.Equal(3,inbox.Load(burst.Id).Frames.Length);
    }
    [Fact]public async Task TemporarySaveFailureRetriesAndNeverExposesUnsealedWork()
    {
        var inbox=Inbox();int errors=0;var buffer=new BufferedCatchInbox(inbox,_=>Interlocked.Increment(ref errors));
        // Force File.Move to fail without deleting or corrupting any capture.
        var burst=buffer.TryBegin(Frame(),DateTimeOffset.UtcNow)!;
        // Keep the first snapshot valid; block the final replace with a locked destination.
        await Wait(()=>burst.Durable);
        using(var locked=new FileStream(Path.Combine(inbox.Root,burst.Id+".fcp"),FileMode.Open,FileAccess.Read,FileShare.None)){
            burst.Add(Frame(2));burst.Seal();await Wait(()=>Volatile.Read(ref errors)>0);Assert.Empty(buffer.Ready());
        }
        await Wait(()=>buffer.Ready().Contains(burst.Id));await buffer.CompleteAsync();Assert.Equal(2,inbox.Load(burst.Id).Frames.Length);
    }
    [Fact]public async Task LongBurstSequenceIsBoundedAndSurvivesReopeningWithoutOcr()
    {
        var inbox=Inbox();var buffer=new BufferedCatchInbox(inbox);
        for(int i=0;i<100;i++){
            BufferedCatchInbox.Burst? burst=null;await Wait(()=> (burst=buffer.TryBegin(Frame((byte)i),DateTimeOffset.UtcNow))!=null);
            burst!.Seal();await Wait(()=>buffer.Ready().Contains(burst.Id));Assert.InRange(buffer.ReservedBytes,0,BufferedCatchInbox.MaxMemoryBytes);
        }
        await buffer.CompleteAsync();Assert.Equal(100,new CatchCaptureInbox(inbox.Root).Pending().Length);
    }
}
