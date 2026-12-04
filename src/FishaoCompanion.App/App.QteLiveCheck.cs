using System.IO;
using System.Text.Json;
using System.Windows;
using FishaoCompanion.Core;
using FishaoCompanion.Infrastructure;

namespace FishaoCompanion.App;

public partial class App
{
    // Explicit diagnostic entry point for the user-authorized trial. Never casts,
    // activates the game, closes a result, or starts capture/inventory services.
    private async Task QteLiveCheck(string[] args)
    {
        ShutdownMode=ShutdownMode.OnExplicitShutdown;
        string report=args[Array.IndexOf(args,"--report")+1];var events=new List<object>();var issues=new List<string>();
        string root=Path.Combine(Environment.CurrentDirectory,".tools","qte-trial-"+Guid.NewGuid().ToString("N"));
        var overlay=new OverlayWindow(new Workspace(new Store(root)),false);overlay.Show();
        bool seen=false,ended=false,result=false,safetyTriggered=false,foregroundLost=false;long lastSeen=0;var timer=System.Diagnostics.Stopwatch.StartNew();
        try{
            overlay.StartQteTrial(value=>{lock(events){events.Add(value);}
                if(value is not QteMonitorSample){var key=JsonSerializer.SerializeToElement(value);if(!key.GetProperty("Up").GetBoolean())File.WriteAllText(report+".held",key.GetRawText());}
            },message=>{lock(issues)issues.Add(message);});
            overlay.Hide();
            File.WriteAllText(report+".ready","Directions QTE uniquement. Ctrl+Alt+F9 : arrêt. Lancer manuel.");
            while(timer.Elapsed.TotalSeconds<90){
                await Task.Delay(60);
                var state=overlay.QteTrialState();
                if(seen&&overlay.LatestQteSample?.Foreground==false)foregroundLost=true;
                if(!safetyTriggered&&overlay.LatestQteSample?.Held!=null&&(args.Contains("--stop-on-hold")||args.Contains("--focus-on-hold"))){
                    safetyTriggered=true;
                    if(args.Contains("--focus-on-hold")){
                        overlay.Show();overlay.Activate();await Task.Delay(180);
                        foregroundLost=!GameVisualCapture.IsForegroundGame(GameVisualCapture.FindGame());
                    }
                    overlay.StopQteTrial();break;
                }
                if(state.Detected){seen=true;lastSeen=Environment.TickCount64;}
                if(seen&&!state.Detected){var frame=GameVisualCapture.CaptureResultRegion(GameVisualCapture.FindGame());if(frame!=null&&ResultPanelVisual.IsCaptureResult(frame.Bgra,frame.Width,frame.Height))result=true;}
                if(seen&&!state.Detected&&Environment.TickCount64-lastSeen>600){ended=true;break;}
                if(state.Stopped)break;
            }
            overlay.StopQteTrial();
            for(int i=0;i<8;i++){
                var frame=GameVisualCapture.CaptureResultRegion(GameVisualCapture.FindGame());
                if(frame!=null&&ResultPanelVisual.IsCaptureResult(frame.Bgra,frame.Width,frame.Height)){result=true;break;}
                await Task.Delay(50);
            }
            lock(events)File.WriteAllText(report,JsonSerializer.Serialize(new{ObservedQte=seen,PhaseEnded=ended,ResultPanelObserved=result,SafetyTriggered=safetyTriggered,ForegroundLost=foregroundLost,Issues=issues,Events=events,Root=root,AutomaticCast=false},Store.Json));
        }catch(Exception ex){overlay.StopQteTrial();lock(events)File.WriteAllText(report,JsonSerializer.Serialize(new{Error=ex.ToString(),Issues=issues,Events=events},Store.Json));}
        finally{overlay.Close();Shutdown();}
    }
}

public partial class OverlayWindow
{
    private volatile bool trialDetected;
    private QteMonitorSample? trialSample;
    internal QteMonitorSample? LatestQteSample=>Volatile.Read(ref trialSample);
    internal void StartQteTrial(Action<object> trace,Action<string> issue)
    {
        if(native?.QteStopShortcut!=true)throw new InvalidOperationException("Raccourci d’arrêt indisponible.");
        qteMonitor.Diagnostics=value=>{
            if(value is QteMonitorSample sample){Volatile.Write(ref trialSample,sample);trialDetected=sample.Reading!=null;}
            trace(value);
        };
        qteMonitor.Start(message=>{issue(message);Dispatcher.BeginInvoke(StopAutoQte);});AutoQteCheck.IsChecked=true;
    }
    internal (bool Detected,bool Stopped) QteTrialState()=>(trialDetected,AutoQteCheck.IsChecked!=true);
    internal void StopQteTrial()=>StopAutoQte();
}
