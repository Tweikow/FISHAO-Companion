using System.Collections.Concurrent;
using System.Threading.Channels;
using FishaoCompanion.Core;

namespace FishaoCompanion.Infrastructure;

// Acquisition owns the reusable source pixels. Only admitted frames are copied.
// Persistence has one writer; OCR sees only sealed, fully persisted observations.
public sealed class BufferedCatchInbox
{
    public sealed class FrameLease:IDisposable
    {
        public CatchCaptureFrame Frame{get;}
        private Action? release;
        internal FrameLease(CatchCaptureFrame frame,Action release){Frame=frame;this.release=release;}
        public void Dispose()=>Interlocked.Exchange(ref release,null)?.Invoke();
    }
    public sealed class Burst
    {
        private readonly object sync=new();
        private readonly List<CatchCaptureFrame> frames=[];
        private readonly TaskCompletionSource sealedSignal=new(TaskCreationOptions.RunContinuationsAsynchronously);
        private readonly CatchCaptureBatch header;
        private bool sealedBatch;
        private int durable;
        private readonly TaskCompletionSource firstSecured=new(TaskCreationOptions.RunContinuationsAsynchronously);
        private long securedTimestamp;
        private long firstSecuredTimestamp;
        internal readonly long Reservation;
        private readonly long frameBytes;
        internal Burst(CatchCaptureBatch header,long reservation,long frameBytes){this.header=header;Reservation=reservation;this.frameBytes=frameBytes;}
        public string Id=>header.Id;
        public bool Durable=>Volatile.Read(ref durable)!=0;
        public int DurableFrames=>Volatile.Read(ref durable);
        public long SecuredTimestamp=>Interlocked.Read(ref securedTimestamp);
        public long FirstSecuredTimestamp=>Interlocked.Read(ref firstSecuredTimestamp);
        public int FrameCount{get{lock(sync)return frames.Count;}}
        internal Task FirstSecured=>firstSecured.Task;
        internal void MarkDurable(int count){long now=System.Diagnostics.Stopwatch.GetTimestamp();Interlocked.CompareExchange(ref firstSecuredTimestamp,now,0);Interlocked.Exchange(ref securedTimestamp,now);Volatile.Write(ref durable,count);firstSecured.TrySetResult();}
        internal Task Sealed=>sealedSignal.Task;
        public bool Add(CatchCaptureFrame frame)
        {
            lock(sync){
                if(sealedBatch||frames.Count>=Reservation/frameBytes||frame.Bgra.LongLength!=frameBytes)return false;
                var bytes=(byte[])frame.Bgra.Clone();
                for(int i=3;i<bytes.Length;i+=4)bytes[i]=255;
                frames.Add(frame with{Bgra=bytes});return true;
            }
        }
        public CatchCaptureBatch Snapshot(){lock(sync)return header with{Frames=frames.ToArray()};}
        public void Seal(){lock(sync){sealedBatch=true;sealedSignal.TrySetResult();}}
    }
    private readonly CatchCaptureInbox inbox;
    private readonly Channel<Burst> queue=Channel.CreateBounded<Burst>(new BoundedChannelOptions(8){SingleReader=true,SingleWriter=true,FullMode=BoundedChannelFullMode.Wait});
    private readonly Channel<byte> changed=Channel.CreateBounded<byte>(1);
    private readonly ConcurrentDictionary<string,Burst> active=new();
    private readonly Task writer;
    private readonly Action<string>? error;
    private readonly bool rapidFirst;
    private readonly object admission=new();
    private long reserved;
    private int diskAvailable=1;
    private int completing;
    public const long MaxMemoryBytes=64L*1024*1024;
    public const long MaxDiskBytes=512L*1024*1024;
    public const int MaxPending=256;
    public long ReservedBytes{get{lock(admission)return reserved;}}
    public BufferedCatchInbox(CatchCaptureInbox inbox,Action<string>? error=null,bool rapidFirst=false)
    {
        this.inbox=inbox;this.error=error;this.rapidFirst=rapidFirst;RefreshDiskBudget();writer=Task.Run(Persist);
    }
    private void RefreshDiskBudget()
    {
        var files=new DirectoryInfo(inbox.Root).GetFiles("*.fcp");
        long bytes=0;foreach(var file in files){try{bytes+=file.Length;}catch(FileNotFoundException){/* OCR completed this file concurrently. */}}
        Volatile.Write(ref diskAvailable,files.Length<MaxPending&&bytes<MaxDiskBytes?1:0);
    }
    public Burst? TryBegin(CatchCaptureFrame frame,DateTimeOffset utc,string? resume=null,int maxFrames=4)
    {
        long length=frame.Bgra.LongLength;
        if(frame.Width<=0||frame.Height<=0||length>64_000_000||length!=(long)frame.Width*frame.Height*4)return null;
        // Large/high-DPI frames keep fewer alternatives rather than losing all
        // captures merely because four copies would exceed the memory budget.
        if(maxFrames is <1 or >4)throw new ArgumentOutOfRangeException(nameof(maxFrames));
        long reservation=length*Math.Min(maxFrames,MaxMemoryBytes/length);
        lock(admission){
            if(Volatile.Read(ref completing)!=0||Volatile.Read(ref diskAvailable)==0||active.Count>=8||reservation>MaxMemoryBytes-reserved)return null;
            var burst=new Burst(new(Guid.NewGuid().ToString("N"),utc,[],resume),reservation,length);
            if(!burst.Add(frame))return null;
            active[burst.Id]=burst;reserved+=reservation;
            if(queue.Writer.TryWrite(burst))return burst;
            active.TryRemove(burst.Id,out _);reserved-=reservation;return null;
        }
    }
    public string[] Ready(){RefreshDiskBudget();return inbox.Pending().Where(id=>!active.ContainsKey(id)).ToArray();}
    public FrameLease? TryCopySupplement(CatchCaptureFrame frame)
    {
        long length=frame.Bgra.LongLength;
        if(frame.Width<=0||frame.Height<=0||length>64_000_000||length!=(long)frame.Width*frame.Height*4)return null;
        lock(admission){
            if(Volatile.Read(ref completing)!=0||length>MaxMemoryBytes-reserved)return null;
            reserved+=length;
            try{
                var bytes=(byte[])frame.Bgra.Clone();for(int i=3;i<bytes.Length;i+=4)bytes[i]=255;
                return new(frame with{Bgra=bytes},()=>{lock(admission)reserved-=length;});
            }catch{reserved-=length;throw;}
        }
    }
    public async Task WaitForChange(CancellationToken cancellation)=>await changed.Reader.ReadAsync(cancellation);
    public bool WaitForFirstSecured(Burst burst,TimeSpan timeout,CancellationToken cancellation)=>burst.FirstSecured.Wait(timeout,cancellation);
    private async Task Persist()
    {
        await foreach(var burst in queue.Reader.ReadAllAsync()){
            while(true)try{
                var first=burst.Snapshot();inbox.Save(first,rapidFirst);burst.MarkDurable(first.Frames.Length);
                await burst.Sealed;
                var final=burst.Snapshot();if(rapidFirst||final.Frames.Length!=first.Frames.Length){inbox.Save(final);burst.MarkDurable(final.Frames.Length);}
                RefreshDiskBudget();
                active.TryRemove(burst.Id,out _);lock(admission)reserved-=burst.Reservation;
                changed.Writer.TryWrite(0);
                break;
            }catch(Exception ex){
                // Keep failed images in bounded memory, block further admission at capacity.
                // A failed final save must never expose an incomplete batch to OCR.
                error?.Invoke("Image conservée en mémoire · sauvegarde à reprendre : "+ex.Message);
                if(Volatile.Read(ref completing)!=0)break;
                await Task.Delay(250);
            }
        }
    }
    public async Task CompleteAsync(){Volatile.Write(ref completing,1);foreach(var burst in active.Values)burst.Seal();queue.Writer.TryComplete();await writer;}
}
