using FishaoCompanion.Core;
using FishaoCompanion.Infrastructure;
using System.Diagnostics;
namespace FishaoCompanion.App;
// Single bounded opportunistic worker on frames already obtained by LiveCatchMonitor.
// No capture loop, no native input, no change to the successful-capture branch.
internal sealed class EscapedResultObserver
{
    private readonly EscapedResultGate gate=new();private int busy;private long next;private long epoch,seenEpoch,successEpoch,seenSuccess;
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
            string title="";var layout=ResultPanelVisual.LocatePanel(owned.Bgra,owned.Width,owned.Height);bool panel=layout!=null&&CatchCloseVisual.Locate(owned.Bgra,owned.Width,owned.Height)!=null;
            if(panel&&layout is {} found){
                int x=Math.Max(0,(int)(found.CenterX-310*found.Scale)),y=Math.Max(0,(int)(found.CenterY-255*found.Scale));int width=Math.Min(owned.Width-x,(int)(620*found.Scale)),height=Math.Min(owned.Height-y,(int)(68*found.Scale));
                if(width>0&&height>0){var pixels=new byte[width*height*4];for(int row=0;row<height;row++)Buffer.BlockCopy(owned.Bgra,((y+row)*owned.Width+x)*4,pixels,row*width*4,width*4);var engine=InventoryVisualReader.Engine();string text=await LiveCatchMonitor.RecognizePixels(engine,owned with{Bgra=pixels,Width=width,Height=height});title=text.Split(['\r','\n'],StringSplitOptions.RemoveEmptyEntries).FirstOrDefault(EscapedResultGate.IsTitle)??"";}
            }
            var reading=new EscapedReading(context,DateTimeOffset.UtcNow,title,panel,foreground,panel,success);
            if(Enabled&&generation==Interlocked.Read(ref epoch)&&gate.Observe(reading) is {} id&&!cancel.IsCancellationRequested&&GameVisualCapture.IsForegroundGame(owned.Window))Accepted?.Invoke(id,reading.Utc,title,context);
        }catch{/* An uncertain result never becomes a failure. */}finally{Volatile.Write(ref busy,0);}},cancel);
    }
}
