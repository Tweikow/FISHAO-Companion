using System.IO;
using System.Text.Json;
using System.Windows;
using FishaoCompanion.Core;
using FishaoCompanion.Infrastructure;

namespace FishaoCompanion.App;

public partial class App
{
    private async Task QteSeries(string[] args)
    {
        ShutdownMode=ShutdownMode.OnExplicitShutdown;
        string report=args[Array.IndexOf(args,"--report")+1];
        int Value(string key,int fallback){int i=Array.IndexOf(args,key);return i>=0?int.Parse(args[i+1]):fallback;}
        int target=Math.Clamp(Value("--trials",20),1,50),seconds=Math.Clamp(Value("--seconds",600),60,1800);
        string root=Path.Combine(Environment.CurrentDirectory,".tools","qte-series-"+Guid.NewGuid().ToString("N"));
        var tracker=new QteTrialTracker();var events=new List<object>();var issues=new List<string>();
        var overlay=new OverlayWindow(new Workspace(new Store(root)),false);overlay.Show();
        var timer=System.Diagnostics.Stopwatch.StartNew();long lastSample=-1;
        void Save(bool finished){lock(events){
            string temp=report+".tmp";File.WriteAllText(temp,JsonSerializer.Serialize(new{Finished=finished,TargetTrials=target,ElapsedSeconds=timer.Elapsed.TotalSeconds,Statistics=QteTrialStatistics.From(tracker.Results),Trials=tracker.Results,Issues=issues,Events=events,AutomaticCast=false,Root=root},Store.Json));File.Move(temp,report,true);
        }}
        try{
            overlay.StartQteTrial(value=>{lock(events)events.Add(value);},message=>{lock(issues)issues.Add(message);});overlay.Hide();Save(false);
            File.WriteAllText(report+".ready",$"Série de {target} QTE sur lancers manuels. Arrêt Ctrl+Alt+F9.");
            while(timer.Elapsed.TotalSeconds<seconds&&tracker.Results.Count<target&&!overlay.QteTrialState().Stopped){
                await Task.Delay(40);
                var sample=overlay.LatestQteSample;if(sample==null||sample.Ms==lastSample)continue;lastSample=sample.Ms;
                bool result=false,escape=false;
                if(tracker.Active&&sample.Reading==null&&sample.Foreground){
                    var frame=GameVisualCapture.CaptureResultRegion(GameVisualCapture.FindGame());
                    result=frame!=null&&ResultPanelVisual.IsCaptureResult(frame.Bgra,frame.Width,frame.Height);
                    if(!result&&frame!=null)escape=QteOutcomeEvidence.IsEscape(await LiveCatchMonitor.RecognizePixels(InventoryVisualReader.Engine(),frame));
                }
                if(tracker.Observe(sample.Reading,sample.Foreground,result,sample.Ms,escape)!=null)Save(false);
            }
        }catch(Exception ex){issues.Add(ex.ToString());}
        finally{
            overlay.StopQteTrial();tracker.Finish(Environment.TickCount64,stopped:true);Save(true);overlay.Close();Shutdown();
        }
    }
}
