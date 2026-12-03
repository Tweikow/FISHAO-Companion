namespace FishaoCompanion.Core;

public enum ForegroundReadState { Waiting, Ready, TimedOut }

// A transient activation change pauses observation. Only a settled foreground permits reading.
public sealed class GameForegroundGate
{
    private TimeSpan? focusedSince;
    private readonly TimeSpan timeout,settle;
    public GameForegroundGate(TimeSpan? timeout=null,TimeSpan? settle=null)
    {
        this.timeout=timeout??TimeSpan.FromSeconds(30);this.settle=settle??TimeSpan.FromMilliseconds(250);
        if(this.timeout<=TimeSpan.Zero||this.settle<TimeSpan.Zero||this.settle>=this.timeout)throw new ArgumentOutOfRangeException(nameof(timeout));
    }
    public ForegroundReadState Observe(bool foreground,TimeSpan elapsed)
    {
        if(elapsed>=timeout)return ForegroundReadState.TimedOut;
        if(!foreground){focusedSince=null;return ForegroundReadState.Waiting;}
        focusedSince??=elapsed;
        return elapsed-focusedSince>=settle?ForegroundReadState.Ready:ForegroundReadState.Waiting;
    }
}
