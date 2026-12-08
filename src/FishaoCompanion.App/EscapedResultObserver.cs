using FishaoCompanion.Core;
using FishaoCompanion.Infrastructure;
using System.Diagnostics;
namespace FishaoCompanion.App;
// Single bounded opportunistic worker on frames already obtained by LiveCatchMonitor.
// No capture loop, no native input, no change to the successful-capture branch.
internal sealed class EscapedResultObserver
{
    private readonly EscapedResultGate gate=new();private int busy;private long next;private long epoch,seenEpoch,successEpoch,seenSuccess;
    internal readonly EscapedDiagnostics Diagnostics=new();
    internal volatile bool Enabled=true;
    internal void SuccessfulResult(){Interlocked.Increment(ref successEpoch);ContextLost();}
    internal void ContextLost()=>Interlocked.Increment(ref epoch);
    internal Action<string,DateTimeOffset,string,string>? Accepted;
    internal void Offer(CapturedPixels frame,bool success,CancellationToken cancel)
    {
        if(!Enabled||Accepted==null||success||Stopwatch.GetTimestamp()<Interlocked.Read(ref next)||Interlocked.CompareExchange(ref busy,1,0)!=0)return;
        Interlocked.Exchange(ref next,Stopwatch.GetTimestamp()+Stopwatch.Frequency/2);
        long generation=Interlocked.Read(ref epoch);var owned=frame with{Bgra=(byte[])frame.Bgra.Clone()};
        _=Task.Run(async()=>{try{
            if(cancel.IsCancellationRequested)return;
            if(seenSuccess!=Interlocked.Read(ref successEpoch)){gate.SuccessfulResult();seenSuccess=Interlocked.Read(ref successEpoch);}
            string context=$"{owned.Window}/{owned.ClientWidth}/{owned.ClientHeight}/{owned.Dpi}";
            bool foreground=GameVisualCapture.IsForegroundGame(owned.Window)&&GameVisualCapture.ClientGeometry(owned.Window)==(owned.ClientWidth,owned.ClientHeight,owned.Dpi);
            if(seenEpoch!=generation){gate.Observe(new(context,DateTimeOffset.UtcNow,"",false,false,false));seenEpoch=generation;}
            var evidence=await ReadPanel(owned);
            string title=evidence.Title;bool panel=evidence.Panel;
            foreground=foreground&&GameVisualCapture.IsForegroundGame(owned.Window)&&GameVisualCapture.ClientGeometry(owned.Window)==(owned.ClientWidth,owned.ClientHeight,owned.Dpi);
            if(Enabled&&foreground&&generation==Interlocked.Read(ref epoch)&&!cancel.IsCancellationRequested)Diagnostics.Read(DateTimeOffset.UtcNow,evidence.Candidate,title.Length>0,evidence.Explanation);
            var reading=new EscapedReading(context,DateTimeOffset.UtcNow,title,evidence.Candidate,foreground,panel,success);
            if(Enabled&&generation==Interlocked.Read(ref epoch)&&gate.Observe(reading) is {} id&&!cancel.IsCancellationRequested&&GameVisualCapture.IsForegroundGame(owned.Window))Accepted?.Invoke(id,reading.Utc,title,context);
        }catch{/* An uncertain result never becomes a failure. */}finally{Volatile.Write(ref busy,0);}});
    }
    internal static async Task<(bool Panel,bool Candidate,string Title,string Text,bool Explanation)> ReadPanel(CapturedPixels frame)
    {
        var bounds=EscapedPanelVisual.Locate(frame.Bgra,frame.Width,frame.Height);
        if(bounds is not {} b)return(false,false,"","",false);
        var pixels=new byte[b.Width*b.Height*4];
        for(int row=0;row<b.Height;row++)Buffer.BlockCopy(frame.Bgra,((b.Y+row)*frame.Width+b.X)*4,pixels,row*b.Width*4,b.Width*4);
        string text=await LiveCatchMonitor.RecognizePixels(InventoryVisualReader.Engine(),frame with{Bgra=pixels,Width=b.Width,Height=b.Height});
        string title=text.Split(['\r','\n'],StringSplitOptions.RemoveEmptyEntries).FirstOrDefault(EscapedResultGate.IsTitle)??"";
        bool explanation=EscapedPanelVisual.IsExplanation(text);
        return(title.Length>0&&explanation,true,title,text,explanation);
    }

}

