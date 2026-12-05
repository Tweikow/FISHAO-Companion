using System.Runtime.InteropServices.WindowsRuntime;
using System.Diagnostics;
using FishaoCompanion.Core;
using FishaoCompanion.Infrastructure;
using Windows.Graphics.Imaging;
using Windows.Media.Ocr;
using System.Text.RegularExpressions;
using System.Text.Json;

namespace FishaoCompanion.App;
internal sealed class LiveCatchMonitor:IDisposable
{
    internal readonly EscapedResultObserver Failures=new();
    private readonly CancellationTokenSource cancel=new();
    private Task? running;
    private CatchSupplementRequest? pendingSupplement;
    private async Task<BufferedCatchInbox.FrameLease?> Supplement(string id,CancellationToken cancellation)
    {
        var request=new CatchSupplementRequest(id);Interlocked.Exchange(ref pendingSupplement,request)?.Reject();
        try{return await request.Receive(TimeSpan.FromMilliseconds(180),cancellation);}
        finally{Interlocked.CompareExchange(ref pendingSupplement,null,request);}
    }
    private volatile CaptureAcquisitionPolicy acquisitionPolicy=CaptureAcquisitionPolicy.FirstValidated;
    private int panelVisible;
    internal bool VisiblePanel=>Volatile.Read(ref panelVisible)!=0;
    private double framePeriodMs=1000d/60;
    internal static double MonotonicMs=>Stopwatch.GetTimestamp()*1000d/Stopwatch.Frequency;
    internal void ConfigureStudy(CaptureAcquisitionPolicy policy,int rate=60){if(rate is not (30 or 60 or 120 or 144 or 240))throw new ArgumentOutOfRangeException(nameof(rate));acquisitionPolicy=policy;framePeriodMs=policy==CaptureAcquisitionPolicy.Legacy140?16:1000d/rate;}
    internal Task Completion=>running??Task.CompletedTask;
    internal Action<object>? Diagnostics;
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
    private bool useEscape=true;
    internal void SetUseEscape(bool value)=>Volatile.Write(ref useEscape,value);
    internal void SetCloseDelay(double seconds)=>Volatile.Write(ref closeDelaySeconds,double.IsFinite(seconds)?Math.Clamp(seconds,0,5):.3);
    internal double? LastCloseDelayMs {get;private set;}
    internal string? LastCloseIssue {get;private set;}
    internal string? LastClosedObservationId {get;private set;}
    internal string? LastSavedObservationId {get;private set;}
    internal void SuppressCurrentPopupClose()=>Interlocked.Increment(ref closingEpoch);
    public void Start(Func<Fish[]> catalogue,string? persistedSignature,Func<RecognizedCatch,bool> onCatch,Action<string> status,Func<bool> autoClose,Store? visualStore=null,Func<CatchNameQuestion,CancellationToken,Task<FishNameChoice?>>? resolve=null)
    {
        if(running!=null)return;
        running=Task.Run(async()=>{
            var inbox=new CatchCaptureInbox(System.IO.Path.Combine(visualStore?.Root??System.IO.Path.Combine(System.IO.Path.GetTempPath(),"FishaoCapture-"+Guid.NewGuid().ToString("N")),"capture-pending"));
            Failures.Enabled=visualStore?.Get("observe-escaped-results",true)!=false;
            calibrationPoint=visualStore?.Get<CatchClickCalibration?>("catch-close-calibration-v1",null);
            var buffer=new BufferedCatchInbox(inbox,status,acquisitionPolicy!=CaptureAcquisitionPolicy.Legacy140);
            var engine=OcrEngine.TryCreateFromLanguage(new Windows.Globalization.Language("en-US"))??OcrEngine.TryCreateFromUserProfileLanguages();
            var acquisition=Task.Factory.StartNew(()=>{
                nint game=0;var refresh=DateTimeOffset.MinValue;var lastImage=DateTimeOffset.MinValue;var clock=Stopwatch.StartNew();var schedule=new PopupCloseSchedule();
                CatchClickCalibration? cachedPoint=null;BufferedCatchInbox.Burst? batch=null;
                bool visible=false,clicked=false,closeAttempted=false,initialScene=true;int absent=0,requiredFrames=0,validatedImages=0;
                byte[]? lastValidation=null;string? resume=null;CaptureAcquisitionPolicy episodePolicy=acquisitionPolicy;
                (nint Window,int Width,int Height,double Dpi) capturedContext=default;
                using var capture=new GameVisualCapture.ResultCapture();using var cadence=new QteFrameWaiter(cancel.Token);
                try{
                    while(!cancel.IsCancellationRequested){
                        long cycle=Stopwatch.GetTimestamp();bool currentPresent=false;var policyForFrame=visible?episodePolicy:acquisitionPolicy;
                        if(DateTimeOffset.UtcNow>=refresh){game=GameVisualCapture.FindGame();refresh=DateTimeOffset.UtcNow.AddSeconds(1);}
                        if(game==0||!GameVisualCapture.IsForegroundGame(game)){
                            Failures.ContextLost();
                            Volatile.Read(ref pendingSupplement)?.Reject();
                            Diagnostics?.Invoke(new{Kind="ContextUnavailable",AtMs=MonotonicMs});
                            batch?.Seal();schedule.Disappeared();status(game==0?"En attente du jeu FISHAO…":"En veille · reprendra dès le retour au jeu");cadence.Wait(100);continue;
                        }
                        try{
                            long sample=Stopwatch.GetTimestamp();var frame=capture.Read(game);if(frame==null){cadence.Wait(framePeriodMs);continue;}
                            long acquired=Stopwatch.GetTimestamp();
                            var quality=CaptureFrameQuality.Read(frame.Bgra,frame.Width,frame.Height,policyForFrame==CaptureAcquisitionPolicy.AdaptiveStudy);
                            bool legacy=policyForFrame==CaptureAcquisitionPolicy.AdaptiveStudy?ResultPanelVisual.IsCaptureResult(frame.Bgra,frame.Width,frame.Height):quality.Layout!=null;
                            bool qualifies=CaptureAcquisition.Qualifies(quality,policyForFrame);
                            bool present=legacy||policyForFrame==CaptureAcquisitionPolicy.AdaptiveStudy&&qualifies;currentPresent=present;
                            Diagnostics?.Invoke(new{Kind="Frame",AtMs=MonotonicMs,Present=present,LegacyPresent=legacy,Width=frame.Width,Height=frame.Height,
                                Anchors=CaptureAppearanceAnchors.Read(frame.Bgra,frame.Width,frame.Height),Quality=quality,
                                CaptureMs=Stopwatch.GetElapsedTime(sample,acquired).TotalMilliseconds,DetectionMs=Stopwatch.GetElapsedTime(acquired).TotalMilliseconds});
                            if(present){
                                absent=0;var now=DateTimeOffset.UtcNow;
                                var pixels=new CatchCaptureFrame(frame.Bgra,frame.Width,frame.Height,frame.ClientX,frame.ClientY,frame.ClientWidth,frame.ClientHeight,frame.Dpi);
                                if(!visible){
                                    Failures.SuccessfulResult();
                                    visible=true;Volatile.Write(ref panelVisible,1);episodePolicy=policyForFrame;clicked=closeAttempted=false;requiredFrames=0;validatedImages=0;lastValidation=null;
                                    cachedPoint=Volatile.Read(ref calibrationPoint)??cachedPoint;lastImage=now;
                                    resume=initialScene?persistedSignature:null;initialScene=false;
                                    capturedContext=(frame.Window,frame.ClientWidth,frame.ClientHeight,frame.Dpi);schedule.Start(clock.Elapsed,Interlocked.Read(ref closingEpoch));
                                    Diagnostics?.Invoke(new{Kind="AppearanceDetected",AtMs=MonotonicMs,Legacy=legacy});
                                }
                                if(capturedContext!=(frame.Window,frame.ClientWidth,frame.ClientHeight,frame.Dpi)){Volatile.Read(ref pendingSupplement)?.Reject();batch?.Seal();schedule.Disappeared();cadence.Wait(framePeriodMs);continue;}
                                var requested=Volatile.Read(ref pendingSupplement);
                                if(requested?.IsPending==true){
                                    if(requested.Id==batch?.Id&&quality.TextAvailable)requested.TryDeliver(batch.Id,buffer.TryCopySupplement(pixels));
                                    else requested.Reject();
                                }
                                bool admittedNow=false;
                                if(batch==null){
                                    batch=buffer.TryBegin(pixels,now,resume,qualifies&&policyForFrame is CaptureAcquisitionPolicy.FirstValidated or CaptureAcquisitionPolicy.AdaptiveStudy?1:4);
                                    admittedNow=batch!=null;lastImage=now;
                                    if(batch==null)status("File de captures saturée · gardez la fiche ouverte, aucune ancienne image supprimée");
                                    else{
                                        Diagnostics?.Invoke(new{Kind="Acquired",Id=batch.Id,AtMs=MonotonicMs,Retained=true});
                                        if(policyForFrame==CaptureAcquisitionPolicy.Legacy140)requiredFrames=1;
                                    }
                                }
                                if(batch!=null&&policyForFrame!=CaptureAcquisitionPolicy.Legacy140&&qualifies&&requiredFrames==0){
                                    bool distinct=lastValidation==null||!CaptureAcquisition.SameRgb(lastValidation,frame.Bgra);
                                    if(distinct&&(admittedNow||batch.Add(pixels))){
                                        validatedImages++;lastValidation=batch.Snapshot().Frames.Last().Bgra;
                                        Diagnostics?.Invoke(new{Kind="ImageValidated",Id=batch.Id,AtMs=MonotonicMs,validatedImages,quality.GoldPixels,quality.SharpEdges});
                                        if(validatedImages>=CaptureAcquisition.RequiredImages(policyForFrame)){requiredFrames=batch.FrameCount;batch.Seal();}
                                    }
                                }else if(batch!=null&&requiredFrames==0&&now-lastImage>=TimeSpan.FromMilliseconds(70)){
                                    batch.Add(pixels);lastImage=now;
                                }else if(batch!=null&&policyForFrame==CaptureAcquisitionPolicy.Legacy140&&now-lastImage>=TimeSpan.FromMilliseconds(70)){
                                    batch.Add(pixels);lastImage=now;
                                }
                                if(schedule.ElapsedMs(clock.Elapsed)>=220)batch?.Seal();
                                var point=cachedPoint;bool escape=Volatile.Read(ref useEscape);
                                if(!escape&&point?.IsValid!=true&&CatchCloseVisual.Locate(frame.Bgra,frame.Width,frame.Height) is {} target&&GameVisualCapture.ClientGeometry(game) is {} geometry){
                                    point=CatchClickCalibration.FromClientPoint(frame.ClientX+target.X,frame.ClientY+target.Y,geometry.Width,geometry.Height,geometry.Dpi);
                                    var existing=Volatile.Read(ref calibrationPoint);
                                    if(existing?.Manual!=true&&ReferenceEquals(Interlocked.CompareExchange(ref calibrationPoint,point,existing),existing)){if(visualStore!=null)_=SaveAutomaticCalibration(point,visualStore);}
                                    point=cachedPoint=Volatile.Read(ref calibrationPoint);
                                }
                                if(batch!=null&&requiredFrames>0&&batch.DurableFrames>=requiredFrames&&schedule.Due(clock.Elapsed,autoClose(),true,escape||point?.IsValid==true,Interlocked.Read(ref closingEpoch),Volatile.Read(ref closeDelaySeconds))){
                                    schedule.Sent();closeAttempted=true;
                                    long secured=requiredFrames==1?batch.FirstSecuredTimestamp:batch.SecuredTimestamp;string issue;
                                    void Input(string phase,long at)=>Diagnostics?.Invoke(new{Kind="NativeInput",Id=batch.Id,AtMs=at*1000d/Stopwatch.Frequency,Phase=phase});
                                    bool sent=escape?CatchPanelCloser.TryEscape(game,frame,cancel.Token,out issue,Input):CatchPanelCloser.TryClick(game,point!,cancel.Token,out issue,frame,Input);
                                    if(sent){
                                        clicked=true;LastCloseIssue=null;LastCloseDelayMs=schedule.ElapsedMs(clock.Elapsed);
                                        Diagnostics?.Invoke(new{Kind="CloseSent",Id=batch.Id,AtMs=MonotonicMs,DelayMs=LastCloseDelayMs,Escape=escape,SecuredAtMs=secured*1000d/Stopwatch.Frequency,RequiredFrames=requiredFrames});
                                        Trace(visualStore,"catch-close-timed",JsonSerializer.Serialize(new{ObservationId="visual-"+batch.Id,DelayMs=LastCloseDelayMs,Method=escape?"Escape":"Click"}));
                                    }else{LastCloseIssue=issue;status("Fermeture en attente · "+issue);}
                                }
                            }else{
                                Failures.Offer(frame,false,cancel.Token);
                                if(initialScene){initialScene=false;if(visualStore!=null)_=Task.Run(()=>{try{visualStore.Set<string?>("ocr-last-panel",null);}catch{}});}
                                if(visible&&++absent>=3){
                                    visible=false;Volatile.Write(ref panelVisible,0);schedule.Disappeared();
                                    if(clicked){LastClosedObservationId="visual-"+batch!.Id;LastCloseIssue=null;Trace(visualStore,"catch-close-confirmed",LastClosedObservationId);status("✓ Fiche fermée · image conservée");}
                                    Diagnostics?.Invoke(new{Kind="Disappeared",Id=batch?.Id,AtMs=MonotonicMs,ClosedByMonitor=clicked});batch?.Seal();batch=null;
                                }
                            }
                        }catch(Exception ex){Trace(visualStore,"capture-visual-error",ex.ToString());status("Lecture visuelle en attente : "+ex.Message);}
                        double remaining=Math.Max(.1,framePeriodMs-Stopwatch.GetElapsedTime(cycle).TotalMilliseconds);
                        if(policyForFrame!=CaptureAcquisitionPolicy.Legacy140&&currentPresent&&batch!=null&&requiredFrames==1&&!closeAttempted&&autoClose()&&Volatile.Read(ref closeDelaySeconds)==0){
                            if(buffer.WaitForFirstSecured(batch,TimeSpan.FromMilliseconds(remaining),cancel.Token))continue;
                        }else cadence.Wait(remaining);
                    }
                }catch(OperationCanceledException)when(cancel.IsCancellationRequested){}
                finally{batch?.Seal();buffer.CompleteAsync().GetAwaiter().GetResult();}
            },CancellationToken.None,TaskCreationOptions.LongRunning,TaskScheduler.Default);
            try{
                var attempted=new HashSet<string>();
                while(!cancel.IsCancellationRequested){
                    var ready=buffer.Ready();attempted.IntersectWith(ready);
                    var work=ready.FirstOrDefault(id=>!attempted.Contains(id));
                    if(work==null){await buffer.WaitForChange(cancel.Token);continue;}
                    attempted.Add(work);
                    try{
                        var batch=inbox.Load(work);string observationId="visual-"+batch.Id;
                        long analysis=Stopwatch.GetTimestamp();double ocrMs=0,preprocessMs=0,validationMs=0;
                        if(visualStore?.CatchExists(observationId)==true){inbox.Complete(batch.Id);continue;}
                        var frames=batch.Frames.Reverse().Select(f=>new CapturedPixels(f.Bgra,f.Width,f.Height,f.ClientX,f.ClientY,0,f.ClientWidth,f.ClientHeight,f.Dpi)).ToArray();
                        var best=frames[0];var text="";bool recognized=false;CaptureReading reading=new(false,null);var identityGate=new CaptureEventGate(nameOnly:true);
                        CapturedPixels? previous=null;string previousText="";
                        bool captureEvidence=frames.Any(f=>ResultPanelVisual.IsCaptureResult(f.Bgra,f.Width,f.Height));
                        bool earlyEvidence=acquisitionPolicy==CaptureAcquisitionPolicy.AdaptiveStudy&&frames.Any(f=>CaptureAcquisition.Qualifies(CaptureFrameQuality.Read(f.Bgra,f.Width,f.Height,true),CaptureAcquisitionPolicy.AdaptiveStudy));
                        foreach(var frame in frames){
                            if(engine!=null){
                                string fresh=previous!=null&&previous.Width==frame.Width&&previous.Height==frame.Height&&previous.Bgra.AsSpan().SequenceEqual(frame.Bgra)
                                    ?previousText:await RecognizePixels(engine,frame,(stage,ms)=>{if(stage=="ocr")ocrMs+=ms;else preprocessMs+=ms;});
                                text+=Environment.NewLine+fresh;previous=frame;previousText=fresh;
                            }
                            long validating=Stopwatch.GetTimestamp();reading=CatchRecognition.Parse(text,catalogue(),allowUnknownSize:true,ignoreXp:true);validationMs+=Stopwatch.GetElapsedTime(validating).TotalMilliseconds;
                            captureEvidence|=earlyEvidence&&reading.PanelPresent;
                            if(CapturePanelEvidence.IsAdventCalendar(text)&&!reading.PanelPresent)break;
                            if(!captureEvidence)continue;
                            if(identityGate.Observe(reading,acceptExactSingleFrame:true)){recognized=true;break;}
                        }
                        // Do not demand multiple captures up front. Ask for a second,
                        // same-generation image only if the first OCR is uncertain.
                        bool previouslyRecognized=recognized;var firstIdentity=reading.Catch;
                        using var supplement=(!recognized||reading.Catch?.SizeCm==null)&&captureEvidence&&frames.Length==1?await Supplement(batch.Id,cancel.Token):null;
                        if(supplement!=null){
                            batch=batch with{Frames=batch.Frames.Append(supplement.Frame).ToArray()};inbox.Save(batch);
                            best=new(supplement.Frame.Bgra,supplement.Frame.Width,supplement.Frame.Height,supplement.Frame.ClientX,supplement.Frame.ClientY);
                            if(engine!=null)text+=Environment.NewLine+await RecognizePixels(engine,best,(stage,ms)=>{if(stage=="ocr")ocrMs+=ms;else preprocessMs+=ms;});
                            long validating=Stopwatch.GetTimestamp();reading=CatchRecognition.Parse(text,catalogue(),allowUnknownSize:true,ignoreXp:true);validationMs+=Stopwatch.GetElapsedTime(validating).TotalMilliseconds;
                            recognized=previouslyRecognized?reading.Catch is {} next&&firstIdentity!=null&&next.FishId==firstIdentity.FishId&&next.Variant==firstIdentity.Variant:identityGate.Observe(reading,acceptExactSingleFrame:true);
                            Diagnostics?.Invoke(new{Kind="SupplementUsed",Id=batch.Id,AtMs=MonotonicMs,Recognized=recognized});
                        }
                        if(CapturePanelEvidence.IsAdventCalendar(text)&&!reading.PanelPresent){
                            inbox.RejectPanel(batch.Id);Trace(visualStore,"capture-panel-rejected",observationId);status("Calendrier ignoré · aucune prise ajoutée");continue;
                        }
                        // Old queued panels must pass the same positive visual evidence as new ones.
                        // Unknown panels remain recoverable, without asking the user to invent a fish.
                        if(!captureEvidence){status("Panneau non reconnu · image conservée sans créer de prise");continue;}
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
                        long saving=Stopwatch.GetTimestamp();if(!onCatch(item))continue;
                        Diagnostics?.Invoke(new{Kind="Recorded",Id=batch.Id,AtMs=MonotonicMs,item.FishId,PreprocessMs=preprocessMs,OcrMs=ocrMs,ValidationMs=validationMs,OcrAndValidationMs=Stopwatch.GetElapsedTime(analysis,saving).TotalMilliseconds,RecordMs=Stopwatch.GetElapsedTime(saving).TotalMilliseconds,TotalMs=(DateTimeOffset.UtcNow-batch.ObservedUtc).TotalMilliseconds});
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
    internal static async Task<string> RecognizePixels(OcrEngine engine,CapturedPixels frame,Action<string,double>? measure=null)
    {
        long stage=Stopwatch.GetTimestamp();
        if(frame.Width>OcrEngine.MaxImageDimension||frame.Height>OcrEngine.MaxImageDimension){
            double ratio=OcrEngine.MaxImageDimension/(double)Math.Max(frame.Width,frame.Height);int w=(int)(frame.Width*ratio),h=(int)(frame.Height*ratio);var bytes=new byte[w*h*4];
            for(int y=0;y<h;y++)for(int x=0;x<w;x++)Buffer.BlockCopy(frame.Bgra,((int)(y/ratio)*frame.Width+(int)(x/ratio))*4,bytes,(y*w+x)*4,4);
            frame=new(bytes,w,h);
        }
        using var bitmap=SoftwareBitmap.CreateCopyFromBuffer(frame.Bgra.AsBuffer(),BitmapPixelFormat.Bgra8,frame.Width,frame.Height,BitmapAlphaMode.Premultiplied);
        measure?.Invoke("preprocess",Stopwatch.GetElapsedTime(stage).TotalMilliseconds);stage=Stopwatch.GetTimestamp();
        var recognized=await engine.RecognizeAsync(bitmap);string original=string.Join(Environment.NewLine,recognized.Lines.Select(l=>l.Text));
        measure?.Invoke("ocr",Stopwatch.GetElapsedTime(stage).TotalMilliseconds);stage=Stopwatch.GetTimestamp();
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
        measure?.Invoke("preprocess",Stopwatch.GetElapsedTime(stage).TotalMilliseconds);stage=Stopwatch.GetTimestamp();
        var gold=await engine.RecognizeAsync(processed);measure?.Invoke("ocr",Stopwatch.GetElapsedTime(stage).TotalMilliseconds);return original+Environment.NewLine+string.Join(Environment.NewLine,gold.Lines.Select(l=>l.Text));
    }
    public void Dispose(){Volatile.Read(ref pendingSupplement)?.Reject();cancel.Cancel();}
}
