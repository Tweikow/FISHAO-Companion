using System.Diagnostics;
using System.IO;
using System.Text.Json;
using FishaoCompanion.Core;
using FishaoCompanion.Infrastructure;

namespace FishaoCompanion.App;

public partial class App
{
    // Offline replay only. Never discovers a game, starts a monitor or sends input.
    private async Task CapturePerformance(string[] args)
    {
        ShutdownMode=System.Windows.ShutdownMode.OnExplicitShutdown;
        string report=args[Array.IndexOf(args,"--report")+1];
        try{
            string path=Path.GetFullPath(args[Array.IndexOf(args,"--batch")+1]);
            var source=new CatchCaptureInbox(Path.GetDirectoryName(path)!);
            var input=source.Load(Path.GetFileNameWithoutExtension(path));
            bool qualified=args.Contains("--qualified"),rapidFirst=args.Contains("--rapid-first");
            if(qualified){
                input=source.Pending().Select(source.Load).First(batch=>batch.Frames.Any(f=>CaptureFrameQuality.Read(f.Bgra,f.Width,f.Height).TextAvailable));
            }
            var inbox=new CatchCaptureInbox(Path.Combine(Environment.CurrentDirectory,".tools","capture-perf-"+Guid.NewGuid().ToString("N")));
            var frame=qualified?input.Frames.First(f=>CaptureFrameQuality.Read(f.Bgra,f.Width,f.Height).TextAvailable):input.Frames.Last();var samples=new List<object>();var engine=InventoryVisualReader.Engine();
            if(args.Contains("--native")){await CaptureNativePerformance(report,frame);return;}
            var catalogue=Exchange.ReadJson(Path.Combine(AppContext.BaseDirectory,"assets","seed.json")).Fish;
            var process=Process.GetCurrentProcess();var cpu=process.TotalProcessorTime;long started=Stopwatch.GetTimestamp();
            for(int i=0;i<30;i++){
                long begin=Stopwatch.GetTimestamp();bool evidence=ResultPanelVisual.IsCaptureResult(frame.Bgra,frame.Width,frame.Height);
                long detected=Stopwatch.GetTimestamp();var pixels=(byte[])frame.Bgra.Clone();
                long copied=Stopwatch.GetTimestamp();var batch=input with{Id=Guid.NewGuid().ToString("N"),Frames=[frame with{Bgra=pixels}]};
                inbox.Save(batch);long saved=Stopwatch.GetTimestamp();
                // Reproduce the four synchronous rewrites in the original acquisition loop.
                for(int count=2;count<=4;count++)inbox.Save(batch with{Frames=Enumerable.Repeat(frame,count).ToArray()});
                long burstSaved=Stopwatch.GetTimestamp();inbox.Complete(batch.Id);
                var buffered=new BufferedCatchInbox(inbox,rapidFirst:rapidFirst);long admitted=Stopwatch.GetTimestamp();
                var burst=buffered.TryBegin(frame,input.ObservedUtc)??throw new InvalidOperationException("Admission refusée.");
                long retained=Stopwatch.GetTimestamp();
                var deadline=Stopwatch.StartNew();while(!burst.Durable){if(deadline.Elapsed>TimeSpan.FromSeconds(10))throw new TimeoutException("Durabilité non obtenue dans le banc isolé.");await Task.Delay(1);}
                long durable=Stopwatch.GetTimestamp();burst.Seal();await buffered.CompleteAsync();
                long ready=Stopwatch.GetTimestamp();inbox.Complete(burst.Id);
                double? ocr=null,validation=null;bool? recognized=null;
                if(i<10){
                    long o=Stopwatch.GetTimestamp();string text=await LiveCatchMonitor.RecognizePixels(engine,new(pixels,frame.Width,frame.Height));
                    long v=Stopwatch.GetTimestamp();var reading=CatchRecognition.Parse(text,catalogue,allowUnknownSize:true,ignoreXp:true);
                    ocr=Stopwatch.GetElapsedTime(o,v).TotalMilliseconds;validation=Stopwatch.GetElapsedTime(v).TotalMilliseconds;recognized=reading.Catch!=null;
                }
                samples.Add(new{Evidence=evidence,DetectionMs=Stopwatch.GetElapsedTime(begin,detected).TotalMilliseconds,
                    CopyMs=Stopwatch.GetElapsedTime(detected,copied).TotalMilliseconds,FirstSaveMs=Stopwatch.GetElapsedTime(copied,saved).TotalMilliseconds,
                    FourSavesMs=Stopwatch.GetElapsedTime(copied,burstSaved).TotalMilliseconds,
                    AdmissionMs=Stopwatch.GetElapsedTime(admitted,retained).TotalMilliseconds,DurabilityMs=Stopwatch.GetElapsedTime(admitted,durable).TotalMilliseconds,
                    SealedReadyMs=Stopwatch.GetElapsedTime(admitted,ready).TotalMilliseconds,OcrMs=ocr,ValidationMs=validation,Recognized=recognized});
            }
            File.WriteAllText(report,JsonSerializer.Serialize(new{Success=true,OfflineReplay=true,RealGameInputSent=false,Qualified=qualified,RapidFirst=rapidFirst,frame.Width,frame.Height,
                ElapsedMs=Stopwatch.GetElapsedTime(started).TotalMilliseconds,CpuMs=(process.TotalProcessorTime-cpu).TotalMilliseconds,
                PeakWorkingSetBytes=process.PeakWorkingSet64,Samples=samples},Store.Json));Shutdown();
        }catch(Exception ex){File.WriteAllText(report,JsonSerializer.Serialize(new{Success=false,Error=ex.ToString()},Store.Json));Shutdown(1);}
    }
    private async Task CaptureNativePerformance(string report,CatchCaptureFrame input)
    {
        var bitmap=System.Windows.Media.Imaging.BitmapSource.Create(input.Width,input.Height,96,96,System.Windows.Media.PixelFormats.Bgra32,null,input.Bgra,input.Width*4);
        var picture=new System.Windows.Controls.Image{Source=bitmap,Stretch=System.Windows.Media.Stretch.None,HorizontalAlignment=System.Windows.HorizontalAlignment.Left};
        var grid=new System.Windows.Controls.Grid{Width=1052,Height=700,Background=System.Windows.Media.Brushes.Black};grid.Children.Add(picture);
        var window=new System.Windows.Window{Title="FISHAO Companion — capture isolée",Content=grid,SizeToContent=System.Windows.SizeToContent.WidthAndHeight,WindowStyle=System.Windows.WindowStyle.None};
        var samples=new List<object>();
        try{
            window.Show();window.Activate();await Task.Delay(150);
            nint handle=new System.Windows.Interop.WindowInteropHelper(window).Handle;
            File.WriteAllText(report+".ready","Fenêtre de capture isolée prête, aucun jeu ciblé.");
            for(int wait=0;!GameVisualCapture.IsForegroundGame(handle)&&wait<400;wait++)await Task.Delay(50);
            using var capture=new GameVisualCapture.ResultCapture();
            await Task.Run(()=>{
                for(int i=0;i<60;i++){
                    long start=Stopwatch.GetTimestamp();var old=GameVisualCapture.CaptureResultRegion(handle)??throw new InvalidOperationException("Premier plan isolé perdu.");
                    long original=Stopwatch.GetTimestamp();var current=capture.Read(handle)??throw new InvalidOperationException("Premier plan isolé perdu.");
                    long reused=Stopwatch.GetTimestamp();
                    bool oldPresent=ResultPanelVisual.IsCaptureResult(old.Bgra,old.Width,old.Height),newPresent=ResultPanelVisual.IsCaptureResult(current.Bgra,current.Width,current.Height);
                    if(!oldPresent||!newPresent)throw new InvalidOperationException("Repères de la fixture non reconnus.");
                    samples.Add(new{OldCaptureMs=Stopwatch.GetElapsedTime(start,original).TotalMilliseconds,ReusedCaptureMs=Stopwatch.GetElapsedTime(original,reused).TotalMilliseconds,OldPresent=oldPresent,NewPresent=newPresent});
                }
            });
            File.WriteAllText(report,JsonSerializer.Serialize(new{Success=true,NativeGdiFixture=true,RealGameInputSent=false,Samples=samples},Store.Json));
        }finally{window.Close();}
        Shutdown();
    }
}
