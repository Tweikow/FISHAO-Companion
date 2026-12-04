using System.Diagnostics;
using System.IO;
using System.Text.Json;
using FishaoCompanion.Core;
using FishaoCompanion.Infrastructure;

namespace FishaoCompanion.App;

public partial class App
{
    private async Task CaptureTransitionAnalyze(string[] args)
    {
        ShutdownMode=System.Windows.ShutdownMode.OnExplicitShutdown;
        string report=Path.GetFullPath(args[Array.IndexOf(args,"--report")+1]);
        try{
            string input=Path.GetFullPath(args[Array.IndexOf(args,"--input")+1]);
            using var index=JsonDocument.Parse(File.ReadAllText(input));var inbox=new CatchCaptureInbox(index.RootElement.GetProperty("Root").GetString()!);
            var samples=index.RootElement.GetProperty("Samples").EnumerateArray().ToArray();
            var starts=new List<double>();bool previous=false;
            foreach(var sample in samples){bool present=sample.GetProperty("Present").GetBoolean();if(present&&!previous)starts.Add(sample.GetProperty("AcquiredMs").GetDouble());previous=present;}
            var engine=InventoryVisualReader.Engine();var catalogue=Exchange.ReadJson(Path.Combine(AppContext.BaseDirectory,"assets","seed.json")).Fish;var rows=new List<object>();var seen=new HashSet<string>();
            foreach(var sample in samples){
                double at=sample.GetProperty("AcquiredMs").GetDouble();if(!starts.Any(t=>at>=t-500&&at<=t+900))continue;
                string? id=sample.GetProperty("ImageId").GetString();if(id==null||!seen.Add(id)||!File.Exists(Path.Combine(inbox.Root,id+".fcp")))continue;
                var frame=inbox.Load(id).Frames[0];for(int i=3;i<frame.Bgra.Length;i+=4)frame.Bgra[i]=255;
                long begin=Stopwatch.GetTimestamp();var quality=CaptureFrameQuality.Read(frame.Bgra,frame.Width,frame.Height);var faded=CaptureFrameQuality.Read(frame.Bgra,frame.Width,frame.Height,true);
                var fixedRegion=CaptureFrameQuality.ReadAt(frame.Bgra,frame.Width,frame.Height,new(frame.Width/2d,frame.Height/2d,Math.Min(frame.Width/1000d,frame.Height/700d)));
                double qualityMs=Stopwatch.GetElapsedTime(begin).TotalMilliseconds;
                string text="";CaptureReading? reading=null;double? ocrMs=null;
                if(quality.Layout!=null||faded.Layout!=null||fixedRegion.GoldPixels>30){long ocr=Stopwatch.GetTimestamp();text=await LiveCatchMonitor.RecognizePixels(engine,new(frame.Bgra,frame.Width,frame.Height));reading=CatchRecognition.Parse(text,catalogue,allowUnknownSize:true,ignoreXp:true);ocrMs=Stopwatch.GetElapsedTime(ocr).TotalMilliseconds;}
                rows.Add(new{Id=id,AtMs=at,quality,faded,fixedRegion,QualityMs=qualityMs,OcrMs=ocrMs,reading,Text=text});
            }
            File.WriteAllText(report,JsonSerializer.Serialize(new{Success=true,Offline=true,RealGameInputSent=false,Input=input,Events=starts,Rows=rows},Store.Json));Shutdown();
        }catch(Exception ex){File.WriteAllText(report,JsonSerializer.Serialize(new{Success=false,Error=ex.ToString()},Store.Json));Shutdown(1);}
    }
}
