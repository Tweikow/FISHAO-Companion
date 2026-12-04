using System.Threading.Channels;
using FishaoCompanion.Core;
using Windows.Media.Ocr;

namespace FishaoCompanion.App;

internal sealed class LiveManualSaleMonitor:IDisposable
{
    private sealed record Click(CapturedPixels Frame,double X,double Y,long Epoch,DateTimeOffset Utc);
    private readonly CancellationTokenSource cancellation=new();
    private readonly Channel<Click> clicks=Channel.CreateBounded<Click>(8);
    private ManualSaleClickObserver? observer;
    private Task? running;
    internal void Start(Func<Fish[]> catalogue,Action<ObservedManualSale,Func<bool>> accepted,Action<string> status,Action<string,object>? diagnostic=null)
    {
        if(running!=null)return;
        observer=new((frame,x,y,epoch)=>{if(!clicks.Writer.TryWrite(new(frame,x,y,epoch,DateTimeOffset.UtcNow)))observer?.Invalidate();},diagnostic==null?null:(flags,foreground)=>{_=Task.Run(()=>diagnostic("mouse",new{Flags=flags,Foreground=foreground}));});
        diagnostic?.Invoke("started",new{observer.Epoch});
        running=Task.Run(async()=>{
            var tracker=new ManualSaleTracker();CapturedPixels? context=null;long epoch=-1;
            OcrEngine engine;
            try{engine=InventoryVisualReader.Engine();diagnostic?.Invoke("ocr-ready",new{Language=engine.RecognizerLanguage.LanguageTag});}
            catch(Exception ex){diagnostic?.Invoke("error",new{Error=ex.ToString()});status("Ventes : lecture Windows indisponible · stock conservé");return;}
            bool Valid(long expected)=>!cancellation.IsCancellationRequested&&observer.Epoch==expected&&context!=null&&GameVisualCapture.IsForegroundGame(context.Window);
            bool Same(CapturedPixels f)=>context==null||(context.Window==f.Window&&context.ClientWidth==f.ClientWidth&&context.ClientHeight==f.ClientHeight&&context.Dpi==f.Dpi&&context.ClientX==f.ClientX&&context.ClientY==f.ClientY);
            try{while(!cancellation.IsCancellationRequested){
                try{
                    if(!Valid(epoch)){if(tracker.Pending){diagnostic?.Invoke("interrupted",new{Epoch=epoch,Actual=observer.Epoch});status("Vente interrompue · stock conservé");}tracker.Cancel();context=null;}
                    if(clicks.Reader.TryRead(out var click)){
                        if(observer.Epoch!=click.Epoch||DateTimeOffset.UtcNow-click.Utc>TimeSpan.FromSeconds(2)){diagnostic?.Invoke("stale-click",new{click.Epoch,Actual=observer.Epoch,AgeMs=(DateTimeOffset.UtcNow-click.Utc).TotalMilliseconds});tracker.Cancel();continue;}
                        if(!Same(click.Frame))tracker.Cancel();context=click.Frame;epoch=click.Epoch;
                        var screen=await ManualSaleVisualReader.Read(engine,click.Frame,catalogue(),diagnostic==null?null:(pass,words)=>diagnostic("ocr-"+pass,words));
                        diagnostic?.Invoke("click",new{click.X,click.Y,click.Epoch,Actual=observer.Epoch,Screen=screen,AgeMs=(DateTimeOffset.UtcNow-click.Utc).TotalMilliseconds});
                        if(!Valid(epoch)){tracker.Cancel();continue;}
                        tracker.Click(screen,click.X,click.Y,click.Utc);
                        diagnostic?.Invoke("state",new{tracker.Pending,tracker.Issue});
                    }else if(tracker.Pending){
                        var frame=GameVisualCapture.CaptureResultRegion(context!.Window);
                        if(frame==null||!Same(frame)){tracker.Cancel("Contexte modifié · stock conservé");continue;}
                        var screen=await ManualSaleVisualReader.Read(engine,frame,catalogue());
                        diagnostic?.Invoke("screen",new{Screen=screen,tracker.Pending,Valid=Valid(epoch)});
                        // Process any queued user gesture before interpreting the following screen.
                        if(!Valid(epoch)){tracker.Cancel();continue;}
                        if(!clicks.Reader.TryPeek(out _)&&tracker.Observe(screen,DateTimeOffset.UtcNow) is {} sale){
                            long observedEpoch=epoch;accepted(sale,()=>Valid(observedEpoch));
                        }
                    }
                    if(tracker.Issue is {} issue){status(issue);tracker.Cancel();}
                }catch(Exception ex){diagnostic?.Invoke("error",new{Error=ex.ToString()});tracker.Cancel();status("Vente non enregistrée · "+ex.Message);}
                await Task.Delay(150,cancellation.Token);
            }}catch(OperationCanceledException)when(cancellation.IsCancellationRequested){}
        });
    }
    public void Dispose(){cancellation.Cancel();observer?.Dispose();clicks.Writer.TryComplete();}
}
