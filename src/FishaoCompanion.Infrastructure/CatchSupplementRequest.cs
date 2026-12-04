using System.Threading;

namespace FishaoCompanion.Infrastructure;

// One optional OCR rescue, bound to an already secured observation. Cancellation
// and late delivery release the same memory budget instead of orphaning a frame.
public sealed class CatchSupplementRequest(string id)
{
    private readonly object sync=new();
    private readonly TaskCompletionSource<bool> ready=new(TaskCreationOptions.RunContinuationsAsynchronously);
    private BufferedCatchInbox.FrameLease? held;
    private bool abandoned;
    public string Id=>id;
    public bool IsPending=>!ready.Task.IsCompleted;
    public bool TryDeliver(string observationId,BufferedCatchInbox.FrameLease? frame)
    {
        lock(sync){
            if(observationId!=Id||abandoned||ready.Task.IsCompleted){frame?.Dispose();return false;}
            held=frame;ready.TrySetResult(frame!=null);return true;
        }
    }
    public void Reject(){lock(sync){abandoned=true;held?.Dispose();held=null;ready.TrySetResult(false);}}
    public async Task<BufferedCatchInbox.FrameLease?> Receive(TimeSpan timeout,CancellationToken cancellation)
    {
        try{
            if(!await ready.Task.WaitAsync(timeout,cancellation))return null;
            lock(sync){var result=held;held=null;return result;}
        }catch(TimeoutException){return null;}
        finally{Reject();}
    }
}
