using System.Collections.Concurrent;
using System.Diagnostics;
using System.IO;
using System.Text.Json;
using FishaoCompanion.Infrastructure;
using FishaoCompanion.Core;

namespace FishaoCompanion.App;

public partial class App
{
    // Explicit diagnostic entry point for authorized manual casts. Records real
    // catches in the requested profile; casts remain manual. Existing QTE
    // assistance is retained only with the explicit --keep-auto-qte test flag.
    private async Task CaptureLiveCheck(string[] args)
    {
        ShutdownMode=System.Windows.ShutdownMode.OnExplicitShutdown;
        string report=args[Array.IndexOf(args,"--report")+1];var events=new ConcurrentQueue<object>();
        OverlayWindow? qteHelper=null;long qteInputs=0;string? qteIssue=null;
        void StopHelper(){var helper=qteHelper;qteHelper=null;if(helper!=null){helper.StopQteTrial();helper.Close();}}
        try{
            if(Process.GetProcessesByName("FishaoCompanion").Any(p=>p.Id!=Environment.ProcessId))throw new InvalidOperationException("Fermez l’autre Companion avant la mesure pour éviter deux moniteurs.");
            string root=Path.GetFullPath(args[Array.IndexOf(args,"--data-dir")+1]);
            var store=new Store(root);using var model=new Workspace(store);using var monitor=new LiveCatchMonitor();
            bool keepQte=args.Contains("--keep-auto-qte")&&store.Get("fishing-auto-qte",false);
            if(keepQte){
                string helperRoot=Path.Combine(Environment.CurrentDirectory,".tools","capture-qte-support-"+Guid.NewGuid().ToString("N"));
                qteHelper=new OverlayWindow(new Workspace(new Store(helperRoot)),false);qteHelper.Show();
                qteHelper.StartQteTrial(value=>{if(value is not QteMonitorSample)Interlocked.Increment(ref qteInputs);},message=>Volatile.Write(ref qteIssue,message));qteHelper.Hide();
            }
            bool matrix=args.Contains("--matrix");
            int policyIndex=Array.IndexOf(args,"--policy"),methodIndex=Array.IndexOf(args,"--close-method"),rateIndex=Array.IndexOf(args,"--fps");
            var policy=policyIndex<0?CaptureAcquisitionPolicy.FirstValidated:Enum.Parse<CaptureAcquisitionPolicy>(args[policyIndex+1],true);
            if(policy==CaptureAcquisitionPolicy.AdaptiveStudy)throw new InvalidOperationException("Seuil précoce écarté : données incomplètes au rejeu. Étude hors ligne uniquement.");
            string method=methodIndex<0?"escape":args[methodIndex+1];if(method is not ("escape" or "click" or "manual"))throw new ArgumentException("Méthode inconnue.");
            monitor.ConfigureStudy(policy,rateIndex<0?60:int.Parse(args[rateIndex+1]));
            monitor.SetCloseDelay(0);monitor.SetUseEscape(method!="click");
            using var gestures=matrix||method=="manual"?new ResultCloseGestureObserver(store.Get<CatchClickCalibration?>("catch-close-calibration-v1",null)??throw new InvalidOperationException("Point manuel absent."),(phase,at)=>events.Enqueue(new{Kind="NativeInput",Phase=phase,AtMs=at})):null;
            long droppedEvents=0;
            monitor.Diagnostics=sample=>{if(events.Count<50000)events.Enqueue(sample);else Interlocked.Increment(ref droppedEvents);};
            int durationIndex=Array.IndexOf(args,"--seconds");int seconds=durationIndex<0?120:Math.Clamp(int.Parse(args[durationIndex+1]),1,matrix?1800:300);
            int targetIndex=Array.IndexOf(args,"--target-catches"),target=targetIndex<0?int.MaxValue:Math.Clamp(int.Parse(args[targetIndex+1]),1,100);
            var process=Process.GetCurrentProcess();var cpu=process.TotalProcessorTime;long start=Stopwatch.GetTimestamp();int recorded=0;string status="";
            (CaptureAcquisitionPolicy Policy,string Method)[] plan=matrix?
                [(CaptureAcquisitionPolicy.FirstValidated,"escape"),(CaptureAcquisitionPolicy.ConfirmAdditional,"escape"),(CaptureAcquisitionPolicy.FirstValidated,"click"),(CaptureAcquisitionPolicy.FirstValidated,"manual")]:[(policy,method)];
            var cohorts=new List<object>();var session=Stopwatch.StartNew();int historical=0;var sessionUtc=DateTimeOffset.UtcNow;
            monitor.Start(()=>model.Fish.ToArray(),store.Get<string?>("ocr-last-panel",null),item=>{model.RecordAutomatic(item);if(item.ObservedUtc>=sessionUtc)Interlocked.Increment(ref recorded);else Interlocked.Increment(ref historical);return true;},s=>Volatile.Write(ref status,s),()=>Volatile.Read(ref method)!="manual",store);
            foreach(var step in plan){
                policy=step.Policy;Volatile.Write(ref method,step.Method);monitor.SetUseEscape(method!="click");monitor.ConfigureStudy(policy,rateIndex<0?60:int.Parse(args[rateIndex+1]));
                int before=Volatile.Read(ref recorded);double phaseStart=LiveCatchMonitor.MonotonicMs;
                events.Enqueue(new{Kind="CohortStarted",AtMs=phaseStart,Policy=policy.ToString(),Method=method,Target=target});
                while(session.Elapsed.TotalSeconds<seconds&&Volatile.Read(ref recorded)-before<target){
                    File.WriteAllText(report+".progress.json",JsonSerializer.Serialize(new{Ready=true,ElapsedSeconds=session.Elapsed.TotalSeconds,Recorded=Volatile.Read(ref recorded),CohortRecorded=Volatile.Read(ref recorded)-before,Policy=policy.ToString(),Method=method,Status=Volatile.Read(ref status),Events=events.Count,AutoQte=keepQte,QteInputs=Interlocked.Read(ref qteInputs),QteIssue=Volatile.Read(ref qteIssue)},Store.Json));
                    await Task.Delay(500);if(qteHelper?.QteTrialState().Stopped==true)break;
                }
                // Boundaries never stop the QTE helper or delay a close. A shared
                // capture monitor preserves generation/idempotence between cohorts.
                var boundary=Stopwatch.StartNew();while(monitor.VisiblePanel&&boundary.Elapsed.TotalSeconds<8)await Task.Delay(50);
                await Task.Delay(550);
                double phaseEnd=LiveCatchMonitor.MonotonicMs;
                cohorts.Add(new{Policy=policy.ToString(),Method=method,StartMs=phaseStart,EndMs=phaseEnd,Recorded=Volatile.Read(ref recorded)-before,PanelAbsent=!monitor.VisiblePanel});
                events.Enqueue(new{Kind="CohortEnded",AtMs=phaseEnd,Policy=policy.ToString(),Method=method});
                if(monitor.VisiblePanel||session.Elapsed.TotalSeconds>=seconds||qteHelper?.QteTrialState().Stopped==true)break;
            }
            monitor.Dispose();await monitor.Completion.WaitAsync(TimeSpan.FromSeconds(10));
            StopHelper();
            File.WriteAllText(report,JsonSerializer.Serialize(new{Success=true,ManualCastsOnly=true,RealEscapeEnabled=method=="escape",Method=matrix?"matrix":method,Policy=matrix?"matrix":policy.ToString(),Cohorts=cohorts,HistoricalProcessed=historical,DiagnosticEventsDropped=Interlocked.Read(ref droppedEvents),Clock="Stopwatch milliseconds",
                Seconds=Stopwatch.GetElapsedTime(start).TotalSeconds,Recorded=recorded,CpuMs=(process.TotalProcessorTime-cpu).TotalMilliseconds,
                AutoQteKept=keepQte,QteInputMessages=Interlocked.Read(ref qteInputs),QteIssue=Volatile.Read(ref qteIssue),PeakWorkingSetBytes=process.PeakWorkingSet64,Pending=new CatchCaptureInbox(Path.Combine(root,"capture-pending")).Pending().Length,Events=events.ToArray()},Store.Json));Shutdown();
        }catch(Exception ex){StopHelper();File.WriteAllText(report,JsonSerializer.Serialize(new{Success=false,Error=ex.ToString(),Events=events.ToArray()},Store.Json));Shutdown(1);}
    }
}
