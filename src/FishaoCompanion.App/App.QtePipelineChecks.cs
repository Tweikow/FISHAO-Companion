using System.Diagnostics;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using FishaoCompanion.Core;

namespace FishaoCompanion.App;

public partial class App
{
    private sealed class PipelineEmitter:IQteArrowEmitter
    {
        internal int Commands;
        public void Press(QteDirection d)=>Commands++;
        public void Release(QteDirection d)=>Commands++;
        public void Synchronize(QteDirection? d)=>Commands++;
    }
    // Isolated fixture: actual GDI acquisition, actual perception/controller,
    // fake emitter only. No Store, monitor, game handle discovery or PostMessage.
    private async Task QtePipelineChecks(string[] args)
    {
        ShutdownMode=ShutdownMode.OnExplicitShutdown;
        string report=args[Array.IndexOf(args,"--report")+1];
        var image=new Image{Stretch=Stretch.None,HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center};
        var window=new Window{Title="FISHAO Companion — test visuel QTE isolé",Width=1100,Height=700,Content=image,Background=Brushes.Black};
        var samples=new List<object>();var loopSamples=new List<object>();var intervals=new List<double>();bool highResolution=false;double cancellationMs=0;
        var issues=new List<string>();var emitter=new PipelineEmitter();var controller=new FishingQteController(emitter);
        long Ms()=>(long)(Stopwatch.GetTimestamp()*1000d/Stopwatch.Frequency);
        try{
            window.Show();window.Activate();await Task.Delay(150);
            nint handle=new WindowInteropHelper(window).Handle;
            File.WriteAllText(report+".ready","Fenêtre de test isolée ouverte ; attente de son premier plan, aucun jeu ciblé.");
            for(int wait=0;!GameVisualCapture.IsForegroundGame(handle)&&wait<600;wait++)await Task.Delay(50);
            using var capture=new GameVisualCapture.QteCapture();
            foreach(double scale in new[]{.75,1,1.25,2}){
                FishingQteRegion? region=null;
                image.LayoutTransform=new ScaleTransform(scale,scale);controller.Stop();
                foreach(double p in new[]{.15,.22,.38,.49,.5,.75,.9,.65,.51,.5}){
                    image.Source=PipelinePanel(p);await Dispatcher.Yield(DispatcherPriority.ApplicationIdle);await Task.Delay(20);
                    await Task.Run(()=>{
                        if(!GameVisualCapture.IsForegroundGame(handle))throw new InvalidOperationException("La fenêtre de test a perdu le premier plan.");
                        long started=Stopwatch.GetTimestamp(),acquired=Ms();var frame=capture.Read(handle,region);
                        long captured=Stopwatch.GetTimestamp();
                        var reading=frame==null?null:FishingQteVisual.Read(frame.Bgra,frame.Width,frame.Height);
                        if(reading==null||frame==null)throw new InvalidOperationException($"Repères synthétiques non reconnus à l’échelle {scale}.");
                        reading=reading with{X=reading.X+frame.ClientX,Y=reading.Y+frame.ClientY};long analysed=Stopwatch.GetTimestamp();
                        if(Math.Abs(reading.Position-p)>.025)throw new InvalidOperationException("Position synthétique incorrecte.");
                        controller.Update(reading,true,true,Ms(),acquired);long sent=Stopwatch.GetTimestamp();
                        samples.Add(new{Scale=scale,Region=region!=null,Pixels=frame.Width*frame.Height,CaptureMs=Stopwatch.GetElapsedTime(started,captured).TotalMilliseconds,
                            AnalysisMs=Stopwatch.GetElapsedTime(captured,analysed).TotalMilliseconds,FakeCommandMs=Stopwatch.GetElapsedTime(analysed,sent).TotalMilliseconds,
                            AgeMs=Stopwatch.GetElapsedTime(started,sent).TotalMilliseconds,Reading=reading,Held=controller.Held?.ToString()});
                        region=FishingQteRegion.Around(reading,frame.ClientWidth,frame.ClientHeight);
                    });
                }
            }
            await Task.Run(()=>{
                using var token=new CancellationTokenSource();using var waiter=new QteFrameWaiter(token.Token);highResolution=waiter.HighResolution;
                for(int i=0;i<40;i++){long start=Stopwatch.GetTimestamp();waiter.Wait(16);intervals.Add(Stopwatch.GetElapsedTime(start).TotalMilliseconds);}
                var discovery=capture.Read(handle,null)??throw new InvalidOperationException("Capture de découverte perdue.");
                var location=FishingQteVisual.Read(discovery.Bgra,discovery.Width,discovery.Height)??throw new InvalidOperationException("Repère de découverte perdu.");
                var roi=FishingQteRegion.Around(location,discovery.ClientWidth,discovery.ClientHeight);long previousCycle=0;
                for(int i=0;i<40;i++){
                    long cycle=Stopwatch.GetTimestamp(),acquired=Ms();var frame=capture.Read(handle,roi)??throw new InvalidOperationException("Premier plan perdu pendant la mesure de cadence.");
                    long captured=Stopwatch.GetTimestamp();var reading=FishingQteVisual.Read(frame.Bgra,frame.Width,frame.Height)??throw new InvalidOperationException("Suivi perdu pendant la mesure de cadence.");
                    reading=reading with{X=reading.X+frame.ClientX,Y=reading.Y+frame.ClientY};long analysed=Stopwatch.GetTimestamp();controller.Update(reading,true,true,Ms(),acquired);long sent=Stopwatch.GetTimestamp();
                    loopSamples.Add(new{IntervalMs=previousCycle==0?0:Stopwatch.GetElapsedTime(previousCycle,cycle).TotalMilliseconds,
                        CaptureMs=Stopwatch.GetElapsedTime(cycle,captured).TotalMilliseconds,AnalysisMs=Stopwatch.GetElapsedTime(captured,analysed).TotalMilliseconds,
                        FakeCommandMs=Stopwatch.GetElapsedTime(analysed,sent).TotalMilliseconds,AgeMs=Stopwatch.GetElapsedTime(cycle,sent).TotalMilliseconds});
                    previousCycle=cycle;waiter.Wait(Math.Max(1,16-Stopwatch.GetElapsedTime(cycle).TotalMilliseconds));
                }
                long requested=0;using var completed=new ManualResetEventSlim();
                using var trigger=new Timer(_=>{try{Interlocked.Exchange(ref requested,Stopwatch.GetTimestamp());token.Cancel();}finally{completed.Set();}},null,20,Timeout.Infinite);
                try{waiter.Wait(1000);throw new InvalidOperationException("Attente non interrompue.");}catch(OperationCanceledException){}
                cancellationMs=Stopwatch.GetElapsedTime(Interlocked.Read(ref requested)).TotalMilliseconds;
                if(!completed.Wait(1000))throw new InvalidOperationException("Annulation non terminée.");
            });
        }catch(Exception ex){issues.Add(ex.ToString());}
        finally{
            controller.Stop();window.Close();
            File.WriteAllText(report,JsonSerializer.Serialize(new{Passed=issues.Count==0&&samples.Count==40&&loopSamples.Count==40,SyntheticFixture=true,RealGameInputSent=false,NativeTransportMeasured=false,
                FakeCommands=emitter.Commands,Samples=samples,LoopSamples=loopSamples,HighResolution=highResolution,Wait16Ms=intervals,CancellationMs=cancellationMs,Issues=issues},new JsonSerializerOptions{WriteIndented=true}));Shutdown();
        }
    }
    private static BitmapSource PipelinePanel(double position)
    {
        const int w=219,h=121;var pixels=new byte[w*h*4];
        void Paint(int x,int y,int r,int g,int b){int i=(y*w+x)*4;pixels[i]=(byte)b;pixels[i+1]=(byte)g;pixels[i+2]=(byte)r;pixels[i+3]=255;}
        for(int y=0;y<h;y++)for(int x=0;x<w;x++)Paint(x,y,241,234,187);
        for(int y=34;y<=46;y++)for(int x=14;x<=200;x++){
            double distance=Math.Abs((x-14)/187d-.5),ramp=Math.Clamp((distance-.05)/.45,0,1);
            Paint(x,y,distance<=.05?20:255,distance<=.05?255:(int)(255*(1-ramp)),0);
        }
        for(int y=60;y<89;y++)for(int x=10;x<35;x++){Paint(x,y,240,240,240);Paint(x+170,y,240,240,240);}
        for(int y=100;y<=110;y++)for(int x=80;x<=171;x++)Paint(x,y,80,100,120);
        int cx=14+(int)(position*187);
        for(int y=30;y<=35;y++)for(int x=cx-2;x<=cx+2;x++)Paint(x,y,10,90,200);
        for(int y=45;y<=50;y++)for(int x=cx-2;x<=cx+2;x++)Paint(x,y,10,90,200);
        var source=BitmapSource.Create(w,h,96,96,PixelFormats.Bgra32,null,pixels,w*4);source.Freeze();return source;
    }
}
