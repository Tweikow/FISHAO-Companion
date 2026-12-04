using System.Runtime.InteropServices;
using System.Diagnostics;
using FishaoCompanion.Core;

namespace FishaoCompanion.App;

internal sealed record QteMonitorSample(string Kind,long Ms,long AgeMs,bool Foreground,FishingQteReading? Reading,string? Held,
    double CaptureMs=0,double AnalysisMs=0,double CommandMs=0,double FrameAgeMs=0,double IntervalMs=0,
    int CapturePixels=0,bool Region=false,double VelocityPerSecond=0,long HoldUntilMs=0,bool HighResolution=false);

internal sealed class LiveFishingQteMonitor:IDisposable
{
    private readonly object sync=new();
    private readonly CancellationTokenSource cancellation=new();
    private readonly WindowQteArrowEmitter emitter;
    internal Action<object>? Diagnostics;
    private readonly FishingQteController controller;
    private readonly FocusProc focusProc;
    private nint focusHook;
    private Task? running;
    private bool enabled,disposed;
    private long lastFrame;
    private Timer? watchdog;
    private long commandDeadline;
    private (int Width,int Height,double Dpi)? commandGeometry;
    private static long ClockMs=>(long)(Stopwatch.GetTimestamp()*1000d/Stopwatch.Frequency);
    internal LiveFishingQteMonitor(){emitter=new(GameVisualCapture.FindGame,GameVisualCapture.IsForegroundGame,SendArrow,GameVisualCapture.IsGameWindow,SynchronizeArrows);controller=new(emitter);focusProc=(_,_,_,_,_,_,_)=>{lock(sync){if(emitter.Window!=0&&!GameVisualCapture.IsForegroundGame(emitter.Window))try{controller.Stop();}catch{enabled=false;}}};}
    internal void SetEnabled(bool value){lock(sync){enabled=value&&!disposed;if(!enabled)controller.Stop();}}
    internal void Start(Action<string> issue)
    {
        if(running!=null)return;
        focusHook=SetWinEventHook(3,3,0,focusProc,0,0,0);
        if(focusHook==0)throw new InvalidOperationException("Observation du premier plan indisponible.");
        watchdog=new Timer(_=>{lock(sync){try{if(ClockMs-lastFrame>100)controller.Stop();else controller.ReleaseIfDue(ClockMs);}catch{enabled=false;}}},null,10,10);
        running=Task.Factory.StartNew(()=>{
            using var capture=new GameVisualCapture.QteCapture();
            using var cadence=new QteFrameWaiter(cancellation.Token);
            FishingQteRegion? region=null;
            (int Width,int Height,double Dpi)? geometry=null;
            nint trackedGame=0;
            long previousStart=0;
            try{
                while(!cancellation.IsCancellationRequested){
                    long cycle=Stopwatch.GetTimestamp();bool fastPolling=false;
                    bool read;lock(sync)read=enabled&&!disposed;
                    if(read)try{
                        nint game=GameVisualCapture.FindGame();var currentGeometry=GameVisualCapture.ClientGeometry(game);
                        if(trackedGame!=game||currentGeometry!=geometry){
                            lock(sync)controller.Stop();region=null;trackedGame=game;geometry=currentGeometry;
                        }
                        long acquired=Stopwatch.GetTimestamp(),sampled=ClockMs;
                        var frame=capture.Read(game,region);
                        long captured=Stopwatch.GetTimestamp();
                        var reading=frame==null?null:FishingQteVisual.Read(frame.Bgra,frame.Width,frame.Height);
                        if(reading!=null&&frame!=null)reading=reading with{X=reading.X+frame.ClientX,Y=reading.Y+frame.ClientY};
                        long analysed=Stopwatch.GetTimestamp();bool usedRegion=region!=null;
                        // Failed tracking never sends using an old location; the next
                        // acquisition discovers the entire client again.
                        region=reading!=null&&frame!=null?FishingQteRegion.Around(reading,frame.ClientWidth,frame.ClientHeight):null;
                        // One immediate full rediscovery after ROI loss. Continued
                        // uncertainty then returns to the bounded idle search rate.
                        fastPolling=reading!=null||usedRegion;
                        lock(sync){
                            if(emitter.Window!=game){controller.Stop();emitter.Window=game;}
                            lastFrame=ClockMs;
                            commandDeadline=sampled+100;commandGeometry=currentGeometry;
                            controller.Update(reading,enabled&&!disposed,GameVisualCapture.IsForegroundGame(game),lastFrame,sampled);
                            long sent=Stopwatch.GetTimestamp();
                            Diagnostics?.Invoke(new QteMonitorSample("Sample",Environment.TickCount64,lastFrame-sampled,GameVisualCapture.IsForegroundGame(game),reading,controller.Held?.ToString(),
                                Stopwatch.GetElapsedTime(acquired,captured).TotalMilliseconds,Stopwatch.GetElapsedTime(captured,analysed).TotalMilliseconds,
                                Stopwatch.GetElapsedTime(analysed,sent).TotalMilliseconds,Stopwatch.GetElapsedTime(acquired,sent).TotalMilliseconds,
                                previousStart==0?0:Stopwatch.GetElapsedTime(previousStart,acquired).TotalMilliseconds,
                                (frame?.Width??0)*(frame?.Height??0),usedRegion,controller.VelocityPerMs*1000,controller.HoldUntilMs,cadence.HighResolution));
                            previousStart=acquired;
                        }
                    }catch(QteContextChangedException){region=null;lock(sync){controller.Stop();}}
                    catch(Exception ex){region=null;lock(sync){enabled=false;try{controller.Stop();}catch{}}issue("Auto-QTE arrêté : "+ex.Message);}
                    else{region=null;geometry=null;previousStart=0;}
                    // Budget includes capture/analysis/send; no queue and no catch-up
                    // command burst if Windows misses a deadline.
                    double delay=(fastPolling?16:100)-Stopwatch.GetElapsedTime(cycle).TotalMilliseconds;
                    cadence.Wait(Math.Max(1,delay));
                }
            }catch(OperationCanceledException)when(cancellation.IsCancellationRequested){}
            catch(Exception ex){lock(sync)enabled=false;issue("Auto-QTE arrêté : "+ex.Message);}
            finally{lock(sync){controller.Stop();}}
        },CancellationToken.None,TaskCreationOptions.LongRunning,TaskScheduler.Default);
    }
    public void Dispose()
    {
        try{lock(sync){disposed=true;enabled=false;controller.Stop();}}
        finally{cancellation.Cancel();watchdog?.Dispose();if(focusHook!=0){UnhookWinEvent(focusHook);focusHook=0;}}
    }
    // Directed messages keep releases addressed to the original game after focus
    // loss. Unlike global SendInput, no OS-wide key state can remain pressed.
    private void SynchronizeArrows(nint window,QteDirection? direction)
    {
        // AIR also accepts A/D. Physical key-up or auto-repeat may overwrite its
        // game-local state, so restore all four direction slots on each valid frame.
        SendKey(window,0x41,0x1e,false,true,"A");SendKey(window,0x44,0x20,false,true,"D");
        if(direction!=QteDirection.Left)SendArrow(window,QteDirection.Left,true);
        if(direction!=QteDirection.Right)SendArrow(window,QteDirection.Right,true);
        if(direction is {} selected)SendArrow(window,selected,false);
    }
    private void SendArrow(nint window,QteDirection direction,bool up)
    {
        uint key=direction==QteDirection.Left?0x25u:0x27u,scan=direction==QteDirection.Left?0x4bu:0x4du;
        SendKey(window,key,scan,true,up,direction.ToString());
    }
    private void SendKey(nint window,uint key,uint scan,bool extended,bool up,string label)
    {
        if(!up&&(GameVisualCapture.FindGame()!=window||!GameVisualCapture.IsForegroundGame(window)||
            GameVisualCapture.ClientGeometry(window)!=commandGeometry||ClockMs>commandDeadline))throw new QteContextChangedException();
        nint flags=unchecked((nint)(1u|(scan<<16)|(extended?0x01000000u:0)|(up?0xC0000000u:0)));
        if(!PostMessage(window,up?0x101u:0x100u,(nint)key,flags)){
            if(!GameVisualCapture.IsGameWindow(window)||!GameVisualCapture.IsForegroundGame(window))throw new QteContextChangedException();
            throw new InvalidOperationException("Commande directionnelle non acheminée.");
        }
        Diagnostics?.Invoke(new{Kind="Key",Ms=Environment.TickCount64,EnqueuedAtMs=Stopwatch.GetTimestamp()*1000d/Stopwatch.Frequency,Window=(long)window,Direction=label,Up=up});
    }
    private delegate void FocusProc(nint hook,uint ev,nint window,int obj,int child,uint thread,uint time);
    [DllImport("user32.dll")]private static extern nint SetWinEventHook(uint min,uint max,nint module,FocusProc callback,uint process,uint thread,uint flags);
    [DllImport("user32.dll")]private static extern bool UnhookWinEvent(nint hook);
    [DllImport("user32.dll",EntryPoint="PostMessageW",SetLastError=true)]private static extern bool PostMessage(nint window,uint message,nint wParam,nint lParam);
}
