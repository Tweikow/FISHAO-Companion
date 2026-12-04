using FishaoCompanion.Core;
using FishaoCompanion.Infrastructure;
using Xunit;
namespace FishaoCompanion.Tests;
public class CatchCaptureInboxTests
{
    [Fact]public void UncompressedFirstImageUsesTheSameRecoverableFormat(){var inbox=Inbox();var batch=Batch();inbox.Save(batch,true);Assert.Equal(batch.Frames[0].Bgra,inbox.Load(batch.Id).Frames[0].Bgra);}
    private static CatchCaptureInbox Inbox()=>new(Path.Combine(Path.GetTempPath(),"FishaoInboxTest-"+Guid.NewGuid().ToString("N")));
    private static CatchCaptureBatch Batch(int value=1){var bytes=Enumerable.Repeat((byte)value,8*6*4).ToArray();return new(Guid.NewGuid().ToString("N"),DateTimeOffset.UtcNow,[new(bytes,8,6,12,15,1920,1080,120)]);}
    [Fact]public void SnapshotKeepsPixelsCoordinatesAndObservedTimeAcrossReopen(){var inbox=Inbox();var batch=Batch();inbox.Save(batch);var loaded=new CatchCaptureInbox(inbox.Root).Load(batch.Id);Assert.Equal(batch.ObservedUtc,loaded.ObservedUtc);Assert.Equal(batch.Frames[0].Bgra,loaded.Frames[0].Bgra);Assert.Equal(120,loaded.Frames[0].Dpi);Assert.Equal(1920,loaded.Frames[0].ClientWidth);}
    [Fact]public void BurstCanBeReplacedAtomicallyBeforeReading(){var inbox=Inbox();var batch=Batch();inbox.Save(batch);batch=batch with{Frames=[batch.Frames[0],Batch(2).Frames[0],Batch(3).Frames[0],Batch(4).Frames[0]]};inbox.Save(batch);Assert.Equal(4,inbox.Load(batch.Id).Frames.Length);Assert.Single(inbox.Pending());}
    [Fact]public void TwentyQueuedCatchesAreNeverEvictedBySlowRecognition(){var inbox=Inbox();var batches=Enumerable.Range(1,20).Select(Batch).ToArray();foreach(var batch in batches)inbox.Save(batch);Assert.Equal(20,new CatchCaptureInbox(inbox.Root).Pending().Length);foreach(var batch in batches)Assert.Equal(batch.Frames[0].Bgra,inbox.Load(batch.Id).Frames[0].Bgra);}
    [Fact]public void CompletingOneCaptureKeepsTheOtherPendingImages(){var inbox=Inbox();var a=Batch();var b=Batch(2);inbox.Save(a);inbox.Save(b);inbox.Complete(a.Id);Assert.Equal([b.Id],inbox.Pending());}
    [Fact]public void MalformedFramesAndPathsCannotEnterTheInbox(){var inbox=Inbox();Assert.Throws<ArgumentException>(()=>inbox.Load("../other"));var batch=Batch() with{Frames=[new([],8,6)]};Assert.Throws<ArgumentException>(()=>inbox.Save(batch));Assert.Empty(inbox.Pending());}
    [Fact]public void ACorruptCaptureIsPreservedForRecovery(){var inbox=Inbox();var batch=Batch();inbox.Save(batch);File.WriteAllText(Path.Combine(inbox.Root,batch.Id+".fcp"),"broken");Assert.ThrowsAny<Exception>(()=>inbox.Load(batch.Id));Assert.Equal([batch.Id],inbox.Pending());}
}
