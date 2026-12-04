using FishaoCompanion.Core;
namespace FishaoCompanion.Tests;

// Frozen 1.0.38 controller for identical-input comparisons, not production code.
// Host serializes calls; no timers, OS access or capture/inventory writes in this engine.
internal sealed class QteBaselineController(IQteArrowEmitter emitter)
{
    public QteDirection? Held {get;private set;}
    private FishingQteReading? previous;
    private long previousMs;
    private int stable;
    public void Update(FishingQteReading? reading,bool enabled,bool foreground,long nowMs,long sampledMs)
    {
        if(!enabled||!foreground||reading==null||!double.IsFinite(reading.Position)||reading.Position is <0 or >1||!double.IsFinite(reading.GreenLeft)||!double.IsFinite(reading.GreenRight)||reading.GreenLeft<0||reading.GreenRight>1||reading.GreenRight-reading.GreenLeft<.015||nowMs-sampledMs is <0 or >100){Stop();return;}
        bool same=previous!=null&&Math.Abs(previous.X-reading.X)<=4&&Math.Abs(previous.Y-reading.Y)<=4&&Math.Abs(previous.Width-reading.Width)<=3&&nowMs-previousMs is >0 and <=150;
        if(!same){Stop();previous=reading;previousMs=nowMs;stable=1;return;}
        double velocity=(reading.Position-previous!.Position)/Math.Max(1,nowMs-previousMs);
        double halfGreen=(reading.GreenRight-reading.GreenLeft)/2,center=(reading.GreenLeft+reading.GreenRight)/2;
        double predicted=reading.Position+Math.Clamp(velocity*65,-Math.Clamp(halfGreen,.02,.12),Math.Clamp(halfGreen,.02,.12));
        previous=reading;previousMs=nowMs;stable++;
        double deadband=Math.Clamp(halfGreen*.2,.004,.04);
        QteDirection? desired=predicted<center-deadband?QteDirection.Right:predicted>center+deadband?QteDirection.Left:null;
        if(stable<2)return;
        if(desired==Held){try{emitter.Synchronize(desired);}catch{Stop();throw;}return;}
        Release();
        if(desired is {} direction){
            // Mark before sending: even an emitter throwing after key-down gets a release.
            Held=direction;
            try{emitter.Press(direction);}catch{Stop();throw;}
        }else{try{emitter.Synchronize(null);}catch{Stop();throw;}}
    }
    private void Release(){if(Held is {} direction){emitter.Release(direction);Held=null;}}
    public void Stop(){try{Release();}finally{previous=null;stable=0;}}
}
