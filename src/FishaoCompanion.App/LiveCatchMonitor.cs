using System.Runtime.InteropServices.WindowsRuntime;
using System.Threading.Channels;
using FishaoCompanion.Core;
using FishaoCompanion.Infrastructure;
using Windows.Graphics.Imaging;
using Windows.Media.Ocr;
using System.Text.RegularExpressions;
using System.Text.Json;

namespace FishaoCompanion.App;
internal sealed class LiveCatchMonitor:IDisposable
{
    private readonly CancellationTokenSource cancel=new();
    private Task? running;
    private long closingEpoch;
    private CatchClickCalibration? calibrationPoint;
    internal void SetCalibration(CatchClickCalibration point)=>Volatile.Write(ref calibrationPoint,point);
    private readonly SemaphoreSlim calibrationWrite=new(1,1);
    internal async Task SaveManualCalibration(CatchClickCalibration point,Store store)
    {
        SetCalibration(point);await calibrationWrite.WaitAsync();
        try{await Task.Run(()=>store.Set("catch-close-calibration-v1",point));}finally{calibrationWrite.Release();}
    }
    private async Task SaveAutomaticCalibration(CatchClickCalibration point,Store store)
    {
        await calibrationWrite.WaitAsync();
        try{if(ReferenceEquals(Volatile.Read(ref calibrationPoint),point))await Task.Run(()=>store.Set("catch-close-calibration-v1",point));}
        catch(Exception ex){Trace(store,"catch-calibration-save-error",ex.Message);}
        finally{calibrationWrite.Release();}
    }
    private static void Trace(Store? store,string code,string detail){if(store!=null)_=Task.Run(()=>{try{store.Log(code,detail);}catch{/* Diagnostics cannot block capture. */}}); }
    private double closeDelaySeconds=.3;
    internal void SetCloseDelay(double seconds)=>Volatile.Write(ref closeDelaySeconds,double.IsFinite(seconds)?Math.Clamp(seconds,.1,5):.3);
    internal double? LastCloseDelayMs {get;private set;}
    internal string? LastCloseIssue {get;private set;}
    internal string? LastClosedObservationId {get;private set;}
    internal string? LastSavedObservationId {get;private set;}
    internal void SuppressCurrentPopupClose()=>Interlocked.Increment(ref closingEpoch);
    private sealed record Work(string Id,DateTimeOffset ReadyUtc);
    public void Start(Func<Fish[]> catalogue,string? persistedSignature,Func<RecognizedCatch,bool> onCatch,Action<string> status,Func<bool> autoClose,Store? visualStore=null,Func<CatchNameQuestion,CancellationToken,Task<FishNameChoice?>>? resolve=null)
    {
        if(running!=null)return;
        running=Task.Run(async()=>{
            var inbox=new CatchCaptureInbox(System.IO.Path.Combine(visualStore?.Root??System.IO.Path.Combine(System.IO.Path.GetTempPath(),"FishaoCapture-"+Guid.NewGuid().ToString("N")),"capture-pending"));
            calibrationPoint=visualStore?.Get<CatchClickCalibration?>("catch-close-calibration-v1",null);
            var queue=Channel.CreateUnbounded<Work>(new UnboundedChannelOptions{SingleReader=true,SingleWriter=false});
            foreach(var id in inbox.Pending())queue.Writer.TryWrite(new(id,DateTimeOffset.MinValue));
            var engine=OcrEngine.TryCreateFromLanguage(new Windows.Globalization.Language("en-US"))??OcrEngine.TryCreateFromUserProfileLanguages();
            var acquisition=Task.Run(async()=>{
                nint game=0;var refresh=DateTimeOffset.MinValue;var lastImage=DateTimeOffset.MinValue;var clock=System.Diagnostics.Stopwatch.StartNew();var schedule=new PopupCloseSchedule();
                CatchClickCalibration? cachedPoint=null;CatchCaptureBatch? batch=null;var images=new List<CatchCaptureFrame>();bool visible=false,durable=false,clicked=false,initialScene=true;int absent=0;
                try{
                    while(!cancel.IsCancellationRequested){
                        if(DateTimeOffset.UtcNow>=refresh){game=GameVisualCapture.FindGame();refresh=DateTimeOffset.UtcNow.AddSeconds(1);}
                        if(game==0||!GameVisualCapture.IsForegroundGame(game)){status(game==0?"En attente du jeu FISHAO…":"En veille · reprendra dès le retour au jeu");await Task.Delay(100,cancel.Token);continue;}
                        try{
                            var frame=GameVisualCapture.CaptureResultRegion(game);if(frame==null){await Task.Delay(40,cancel.Token);continue;}
                            bool present=ResultPanelVisual.IsCaptureResult(frame.Bgra,frame.Width,frame.Height);
                            if(present){
                                absent=0;var now=DateTimeOffset.UtcNow;
                                if(!visible){
                                    visible=true;durable=false;clicked=false;cachedPoint=Volatile.Read(ref calibrationPoint)??cachedPoint;images.Clear();lastImage=DateTimeOffset.MinValue;
                                    batch=new(Guid.NewGuid().ToString("N"),now,[],initialScene?persistedSignature:null);initialScene=false;
                                    schedule.Start(clock.Elapsed,Interlocked.Read(ref closingEpoch));
                                }
                                if(images.Count<4&&now-lastImage>=TimeSpan.FromMilliseconds(70)){
                                    images.Add(new(frame.Bgra,frame.Width,frame.Height,frame.ClientX,frame.ClientY,frame.ClientWidth,frame.ClientHeight,frame.Dpi));lastImage=now;
                                    batch=batch! with{Frames=images.ToArray()};
                                    try{inbox.Save(batch);if(!durable){durable=true;queue.Writer.TryWrite(new(batch.Id,batch.ObservedUtc.AddMilliseconds(350)));}}
                                    catch(Exception ex){Trace(visualStore,"capture-inbox-error",ex.ToString());status("Image conservée en mémoire · enregistrement local indisponible");}
                                }
                                if(!durable&&batch!.Frames.Length>0){try{inbox.Save(batch);durable=true;queue.Writer.TryWrite(new(batch.Id,batch.ObservedUtc.AddMilliseconds(350)));}catch(Exception ex){status("Capture locale en attente : "+ex.Message);}}
                                var point=cachedPoint;
                                // Initialize a default point once. A manual calibration always takes precedence.
                                if(point?.IsValid!=true&&CatchCloseVisual.Locate(frame.Bgra,frame.Width,frame.Height) is {} target&&GameVisualCapture.ClientGeometry(game) is {} geometry){
                                    point=CatchClickCalibration.FromClientPoint(frame.ClientX+target.X,frame.ClientY+target.Y,geometry.Width,geometry.Height,geometry.Dpi);
                                    var existing=Volatile.Read(ref calibrationPoint);
                                    if(existing?.Manual!=true&&ReferenceEquals(Interlocked.CompareExchange(ref calibrationPoint,point,existing),existing)){if(visualStore!=null)_=SaveAutomaticCalibration(point,visualStore);}
                                    point=cachedPoint=Volatile.Read(ref calibrationPoint);
                                }
                                if(durable&&schedule.Due(clock.Elapsed,autoClose(),true,point?.IsValid==true,Interlocked.Read(ref closingEpoch),Volatile.Read(ref closeDelaySeconds))){
                                    if(CatchPanelCloser.TryClick(game,point!,cancel.Token,out var issue)){
                                        schedule.Sent();clicked=true;LastCloseIssue=null;LastCloseDelayMs=schedule.ElapsedMs(clock.Elapsed);
                                        Trace(visualStore,"catch-close-timed",JsonSerializer.Serialize(new{ObservationId="visual-"+batch!.Id,DelayMs=LastCloseDelayMs,point!.Manual}));
                                    }else{LastCloseIssue=issue;status("Fermeture en attente · "+issue);}
                                }else if(autoClose()&&point?.IsValid!=true)status("Fermer la fiche : définissez le point avec Calibrer");
                            }else{
                                if(initialScene){initialScene=false;if(visualStore!=null)_=Task.Run(()=>{try{visualStore.Set<string?>("ocr-last-panel",null);}catch{}}); }
                                if(visible&&++absent>=3){
                                    visible=false;schedule.Disappeared();
                                    if(clicked){LastClosedObservationId="visual-"+batch!.Id;LastCloseIssue=null;Trace(visualStore,"catch-close-confirmed",LastClosedObservationId);status("✓ Fiche fermée · image conservée");}
                                    batch=null;images.Clear();
                                }
                            }
                        }catch(Exception ex){Trace(visualStore,"capture-visual-error",ex.ToString());status("Lecture visuelle en attente : "+ex.Message);}
                        await Task.Delay(40,cancel.Token);
                    }
                }catch(OperationCanceledException)when(cancel.IsCancellationRequested){}
                finally{queue.Writer.TryComplete();}
            },cancel.Token);
            try{
                await foreach(var work in queue.Reader.ReadAllAsync(cancel.Token)){
                    try{
                        var delay=work.ReadyUtc-DateTimeOffset.UtcNow;if(delay>TimeSpan.Zero)await Task.Delay(delay,cancel.Token);
                        var batch=inbox.Load(work.Id);string observationId="visual-"+batch.Id;
                        if(visualStore?.CatchExists(observationId)==true){inbox.Complete(batch.Id);continue;}
                        var frames=batch.Frames.Reverse().Select(f=>new CapturedPixels(f.Bgra,f.Width,f.Height,f.ClientX,f.ClientY,GameVisualCapture.FindGame(),f.ClientWidth,f.ClientHeight,f.Dpi)).ToArray();
                        var best=frames[0];var text="";bool recognized=false;CaptureReading reading=new(true,null);var identityGate=new CaptureEventGate(nameOnly:true);
                        foreach(var frame in frames){
                            if(engine!=null)text+=Environment.NewLine+await RecognizePixels(engine,frame);
                            reading=CatchRecognition.Parse(text,catalogue(),allowUnknownSize:true,ignoreXp:true);
                            if(identityGate.Observe(reading,acceptExactSingleFrame:true)){recognized=true;break;}
                        }
                        if(!recognized){
                            var target=CatchCloseVisual.Locate(best.Bgra,best.Width,best.Height)??new CatchCloseTarget(best.Width/2+(int)(328*best.Width/1000d),best.Height/2-(int)(224*best.Height/700d),Math.Max(8,(int)(16*best.Width/1000d)));
                            var key=CatchVisualMemory.From(best.Bgra,best.Width,best.Height,target);var memory=visualStore?.Get("catch-confirmed-visuals-v1",Array.Empty<CatchVisualConfirmation>())??[];
                            var confirmed=CatchVisualMemory.Match(memory,key);var remembered=confirmed==null?null:catalogue().SingleOrDefault(f=>f.Id==confirmed.FishId);
                            if(remembered!=null)reading=new(true,new(remembered.Id,remembered.Name,confirmed!.Variant,null,null),ExactName:true);
                            else if(resolve!=null){
                                status("Poisson à confirmer · capture conservée");var variant=Regex.IsMatch(text,@"\bshiny\b",RegexOptions.IgnoreCase)?Variant.Shiny:Variant.Normal;
                                var choice=await resolve(new(best,target,text,variant),cancel.Token);cancel.Token.ThrowIfCancellationRequested();
                                if(choice==null){inbox.Complete(batch.Id);continue;}
                                if(!catalogue().Any(f=>f.Id==choice.Fish.Id))throw new InvalidOperationException("Poisson hors catalogue.");
                                if(key!=null&&visualStore!=null)visualStore.Set("catch-confirmed-visuals-v1",CatchVisualMemory.Remember(memory,key,choice.Fish.Id,choice.Variant,DateTimeOffset.UtcNow));
                                reading=new(true,new(choice.Fish.Id,choice.Fish.Name,choice.Variant,null,null),ExactName:true);
                            }else{status("Capture conservée · poisson à confirmer");continue;}
                        }
                        if(reading.Catch is not {} item)continue;
                        // The first popup may already have been registered by the preceding app version.
                        if(batch.ResumeSignature!=null&&new CaptureEventGate(batch.ResumeSignature,nameOnly:true).IsRecorded(item)){inbox.Complete(batch.Id);continue;}
                        cancel.Token.ThrowIfCancellationRequested();
                        item=item with{ObservationId=observationId,ObservedUtc=batch.ObservedUtc};
                        if(!onCatch(item))continue;
                        LastSavedObservationId=observationId;visualStore?.Set<string?>("ocr-last-panel",null);
                        visualStore?.Log("catch-recorded",JsonSerializer.Serialize(new{item.ObservationId,item.FishId,item.Name,item.ObservedUtc}));
                        inbox.Complete(batch.Id);status($"✓ {item.Name} enregistré automatiquement");
                    }catch(OperationCanceledException){throw;}
                    catch(Exception ex){visualStore?.Log("capture-read-error",ex.ToString());status("Capture conservée · lecture à reprendre : "+ex.Message);}
                }
            }catch(OperationCanceledException)when(cancel.IsCancellationRequested){}
            finally{await acquisition;}
        },cancel.Token);
    }
    internal static async Task<string> RecognizePixels(OcrEngine engine,CapturedPixels frame)
    {
        if(frame.Width>OcrEngine.MaxImageDimension||frame.Height>OcrEngine.MaxImageDimension){
            double ratio=OcrEngine.MaxImageDimension/(double)Math.Max(frame.Width,frame.Height);int w=(int)(frame.Width*ratio),h=(int)(frame.Height*ratio);var bytes=new byte[w*h*4];
            for(int y=0;y<h;y++)for(int x=0;x<w;x++)Buffer.BlockCopy(frame.Bgra,((int)(y/ratio)*frame.Width+(int)(x/ratio))*4,bytes,(y*w+x)*4,4);
            frame=new(bytes,w,h);
        }
        using var bitmap=SoftwareBitmap.CreateCopyFromBuffer(frame.Bgra.AsBuffer(),BitmapPixelFormat.Bgra8,frame.Width,frame.Height,BitmapAlphaMode.Premultiplied);
        var recognized=await engine.RecognizeAsync(bitmap);string original=string.Join(Environment.NewLine,recognized.Lines.Select(l=>l.Text));
        // Always try the gold rendering, even when the first OCR missed the title entirely.
        // Real client uses outlined gold letters; OCR on the original loses the size and XP.
        // Isolate their gold fill and enlarge it, with no external image-processing dependency.
        int factor=Math.Max(frame.Width*2,frame.Height*2)<=OcrEngine.MaxImageDimension?2:1;
        int width=frame.Width*factor,height=frame.Height*factor;var mask=new byte[checked(width*height*4)];
        for(int y=0;y<height;y++)for(int x=0;x<width;x++){
            int p=((y/factor)*frame.Width+x/factor)*4;byte b=frame.Bgra[p],g=frame.Bgra[p+1],r=frame.Bgra[p+2];
            byte value=r>=150&&g>=100&&b<=190&&r-g>=18&&g-b>=35?(byte)0:(byte)255;int target=(y*width+x)*4;mask[target]=mask[target+1]=mask[target+2]=value;mask[target+3]=255;
        }
        using var processed=SoftwareBitmap.CreateCopyFromBuffer(mask.AsBuffer(),BitmapPixelFormat.Bgra8,width,height,BitmapAlphaMode.Premultiplied);
        var gold=await engine.RecognizeAsync(processed);return original+Environment.NewLine+string.Join(Environment.NewLine,gold.Lines.Select(l=>l.Text));
    }
    public void Dispose()=>cancel.Cancel();
}
