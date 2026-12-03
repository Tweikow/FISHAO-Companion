using FishaoCompanion.Core;
using Windows.Media.Ocr;
namespace FishaoCompanion.App;

internal sealed class LiveLevelMonitor:IDisposable
{
    private readonly CancellationTokenSource cancellation=new();
    private Task? running;
    internal void Start(Action<LevelObservation> observed,Action<string> log)
    {
        if(running!=null)return;
        running=Task.Run(async()=>{
            var engine=OcrEngine.TryCreateFromLanguage(new Windows.Globalization.Language("en-US"))??OcrEngine.TryCreateFromUserProfileLanguages();if(engine==null)return;
            var gate=new LevelObservationGate();
            try{while(!cancellation.IsCancellationRequested){
                try{
                    var frame=GameVisualCapture.CaptureHudRegion(GameVisualCapture.FindGame());
                    var reading=frame==null?null:await LevelVisualReader.Read(engine,frame);
                    cancellation.Token.ThrowIfCancellationRequested();
                    if(gate.Observe(reading) is LevelObservation value)observed(value);
                }catch(OperationCanceledException){throw;}catch(Exception ex){log(ex.Message);}
                await Task.Delay(1500,cancellation.Token);
            }}catch(OperationCanceledException)when(cancellation.IsCancellationRequested){}
        },cancellation.Token);
    }
    public void Dispose()=>cancellation.Cancel();
}
