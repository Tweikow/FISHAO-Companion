using System.Diagnostics;
using System.IO;
using System.Text.Json;
using System.Threading.Channels;
using FishaoCompanion.Core;
using FishaoCompanion.Infrastructure;

namespace FishaoCompanion.App;

public partial class App
{
    private sealed class TransitionSample
    {
        public int Rate {get;init;}
        public double AcquiredMs {get;init;}
        public double CaptureMs {get;init;}
        public double AnalysisMs {get;set;}
        public bool Present {get;set;}
        public bool Duplicate {get;set;}
        public bool Dropped {get;set;}
        public string? ImageId {get;set;}
        public double? SavedMs {get;set;}
        public long? FileBytes {get;set;}
        public byte[] Anchors {get;set;}=[];
    }
    private sealed class TransitionPixels(CatchCaptureFrame frame,Action release)
    {
        private int references=2; // Last comparison image and persistence work item.
        internal CatchCaptureFrame Frame=>frame;
        internal void Release(){if(Interlocked.Decrement(ref references)==0)release();}
    }
    // Passive private recording only: never starts a Store, monitor, OCR or input.
    // Exact duplicate pixels share an image id. Both raw ownership and disk are bounded.
    private async Task CaptureTransitionStudy(string[] args)
    {
        ShutdownMode=System.Windows.ShutdownMode.OnExplicitShutdown;
        string report=Path.GetFullPath(args[Array.IndexOf(args,"--report")+1]);
        string root=Path.Combine(Environment.CurrentDirectory,".tools","capture-transitions-"+Guid.NewGuid().ToString("N"));
        var samples=new List<TransitionSample>();var issues=new List<string>();long rawBytes=0,peakRaw=0,diskBytes=0;
        const long rawLimit=32L*1024*1024,diskLimit=512L*1024*1024;
        bool metadataOnly=args.Contains("--metadata-only");
        var clock=Stopwatch.StartNew();var process=Process.GetCurrentProcess();var cpu=process.TotalProcessorTime;
        double originMonotonicMs=Stopwatch.GetTimestamp()*1000d/Stopwatch.Frequency-clock.Elapsed.TotalMilliseconds;
        var queue=Channel.CreateBounded<(TransitionPixels Pixels,TransitionSample Sample)>(new BoundedChannelOptions(4){SingleReader=true,SingleWriter=true});
        var inbox=new CatchCaptureInbox(root);
        var writer=Task.Run(async()=>{
            await foreach(var work in queue.Reader.ReadAllAsync())try{
                if(Interlocked.Read(ref diskBytes)>=diskLimit){work.Sample.Dropped=true;continue;}
                inbox.Save(new(work.Sample.ImageId!,DateTimeOffset.UtcNow,[work.Pixels.Frame]));
                work.Sample.SavedMs=clock.Elapsed.TotalMilliseconds;
                long length=new FileInfo(Path.Combine(root,work.Sample.ImageId+".fcp")).Length;
                work.Sample.FileBytes=length;Interlocked.Add(ref diskBytes,length);
            }catch(Exception ex){work.Sample.Dropped=true;lock(issues)issues.Add(ex.Message);}
            finally{work.Pixels.Release();}
        });
        try{
            int secondsIndex=Array.IndexOf(args,"--seconds-per-rate"),ratesIndex=Array.IndexOf(args,"--rates");
            int seconds=secondsIndex<0?12:Math.Clamp(int.Parse(args[secondsIndex+1]),1,60);
            int[] rates=ratesIndex<0?[30,60,120,144,240]:args[ratesIndex+1].Split(',').Select(int.Parse).ToArray();
            if(rates.Length>10||rates.Any(r=>r is <10 or >240))throw new ArgumentException("Cadences hors limites.");
            await Task.Factory.StartNew(()=>{
                using var capture=new GameVisualCapture.ResultCapture();using var stop=new CancellationTokenSource();using var cadence=new QteFrameWaiter(stop.Token);
                TransitionPixels? previous=null;string? previousId=null;bool previousPresent=false;nint game=0;double refresh=0;
                try{
                    foreach(int rate in rates){
                        double end=clock.Elapsed.TotalMilliseconds+seconds*1000d;
                        File.WriteAllText(report+".progress.json",JsonSerializer.Serialize(new{Ready=true,Rate=rate,SecondsPerRate=seconds,Root=root,Passive=true},Store.Json));
                        while(clock.Elapsed.TotalMilliseconds<end){
                            double cycle=clock.Elapsed.TotalMilliseconds;
                            if(cycle>=refresh){game=GameVisualCapture.FindGame();refresh=cycle+500;}
                            double requested=clock.Elapsed.TotalMilliseconds;long start=Stopwatch.GetTimestamp();var frame=capture.Read(game);
                            if(frame==null){cadence.Wait(50);continue;}
                            var row=new TransitionSample{Rate=rate,AcquiredMs=requested,CaptureMs=Stopwatch.GetElapsedTime(start).TotalMilliseconds};
                            long analysis=Stopwatch.GetTimestamp();
                            bool duplicate=previous!=null&&previous.Frame.Width==frame.Width&&previous.Frame.Height==frame.Height&&previous.Frame.Bgra.AsSpan().SequenceEqual(frame.Bgra);
                            row.Present=duplicate?previousPresent:ResultPanelVisual.IsCaptureResult(frame.Bgra,frame.Width,frame.Height);
                            row.Duplicate=duplicate;row.AnalysisMs=Stopwatch.GetElapsedTime(analysis).TotalMilliseconds;
                            row.Anchors=CaptureAppearanceAnchors.Read(frame.Bgra,frame.Width,frame.Height);
                            if(duplicate)row.ImageId=previousId;
                            else if(frame.Bgra.LongLength>rawLimit-Interlocked.Read(ref rawBytes))row.Dropped=true;
                            else{
                                long size=frame.Bgra.LongLength;Interlocked.Add(ref rawBytes,size);peakRaw=Math.Max(peakRaw,Interlocked.Read(ref rawBytes));
                                // Keep GDI bytes unchanged for exact comparison. Offline OCR
                                // normalizes alpha on its own copy; RGB data is lossless here.
                                var bytes=(byte[])frame.Bgra.Clone();
                                var pixels=new TransitionPixels(new(bytes,frame.Width,frame.Height,frame.ClientX,frame.ClientY,frame.ClientWidth,frame.ClientHeight,frame.Dpi),()=>Interlocked.Add(ref rawBytes,-size));
                                row.ImageId=Guid.NewGuid().ToString("N");
                                bool persist=!metadataOnly&&Interlocked.Read(ref diskBytes)<diskLimit&&queue.Writer.TryWrite((pixels,row));
                                if(!persist){pixels.Release();row.Dropped=!metadataOnly;row.ImageId=null;}
                                previous?.Release();previous=pixels;previousId=row.ImageId;previousPresent=row.Present;
                            }
                            samples.Add(row);cadence.Wait(Math.Max(.1,1000d/rate-(clock.Elapsed.TotalMilliseconds-cycle)));
                        }
                    }
                }finally{previous?.Release();queue.Writer.TryComplete();}
            },CancellationToken.None,TaskCreationOptions.LongRunning,TaskScheduler.Default);
            await writer;
            File.WriteAllText(report,JsonSerializer.Serialize(new{Success=issues.Count==0,Passive=true,RealGameInputSent=false,MetadataOnly=metadataOnly,OriginMonotonicMs=originMonotonicMs,Root=root,
                ElapsedMs=clock.Elapsed.TotalMilliseconds,CpuMs=(process.TotalProcessorTime-cpu).TotalMilliseconds,PeakWorkingSetBytes=process.PeakWorkingSet64,
                PeakOwnedRawBytes=peakRaw,RemainingOwnedRawBytes=Interlocked.Read(ref rawBytes),DiskBytes=diskBytes,Issues=issues,Samples=samples},Store.Json));Shutdown();
        }catch(Exception ex){queue.Writer.TryComplete();await writer;File.WriteAllText(report,JsonSerializer.Serialize(new{Success=false,Error=ex.ToString(),Root=root,Issues=issues},Store.Json));Shutdown(1);}
    }
}
