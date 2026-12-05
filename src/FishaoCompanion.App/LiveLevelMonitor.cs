using FishaoCompanion.Core;
using Windows.Media.Ocr;
namespace FishaoCompanion.App;

internal sealed class LiveLevelMonitor:IDisposable
{
    private readonly CancellationTokenSource cancellation=new();
    private Task? running;
    private OcrEngine? engine;
    private bool engineInitialized;
    private readonly SemaphoreSlim reader=new(1,1);
    internal async Task<LevelObservation?> Read(nint overlay,CancellationToken token)
    {
        await reader.WaitAsync(token);
        try{
            token.ThrowIfCancellationRequested();
            if(!engineInitialized){engine=OcrEngine.TryCreateFromLanguage(new Windows.Globalization.Language("en-US"))??OcrEngine.TryCreateFromUserProfileLanguages();engineInitialized=true;}
            var frame=GameVisualCapture.CaptureLevelHud(GameVisualCapture.FindGame(),overlay);
            if(engine==null||frame==null)return null;
            var reading=await LevelVisualReader.Read(engine,frame);token.ThrowIfCancellationRequested();
            return reading!=null&&GameVisualCapture.LevelHudContext(frame,overlay)?reading with {Utc=DateTimeOffset.UtcNow-System.Diagnostics.Stopwatch.GetElapsedTime(frame.AcquiredAt)}:null;
        }finally{reader.Release();}
    }
    internal Task<LevelObservation?> Verify(nint overlay,CancellationToken token,Func<bool> valid)=>
        Task.Run(()=>LevelVerification.Run(async t=>{
            if(!valid())return null;
            var value=await Read(overlay,t);
            return valid()?value:null;
        },token),token);
    internal void Start(Action<LevelObservation> observed,Action<string> log,nint overlay=0)
    {
        if(running!=null)return;
        running=Task.Run(async()=>{
            var gate=new LevelObservationGate();
            try{while(!cancellation.IsCancellationRequested){
                try{
                    var reading=await Read(overlay,cancellation.Token);
                    cancellation.Token.ThrowIfCancellationRequested();
                    if(gate.Observe(reading) is LevelObservation value)observed(value);
                }catch(OperationCanceledException){throw;}catch(Exception ex){log(ex.Message);}
                await Task.Delay(1500,cancellation.Token);
            }}catch(OperationCanceledException)when(cancellation.IsCancellationRequested){}
        },cancellation.Token);
    }
    public void Dispose()=>cancellation.Cancel();
}
