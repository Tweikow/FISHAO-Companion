using FishaoCompanion.Core;
namespace FishaoCompanion.Tests;
// Host serializes calls; no timers, OS access or capture/inventory writes in this engine.
public sealed class QteStabilityCandidateController(IQteArrowEmitter emitter)
{
    public QteDirection? Held {get;private set;}
    private FishingQteReading? previous;
    private long previousMs;
    private int stable;
    private double motionPosition;
    private long motionMs;
    private readonly List<(long Ms,QteDirection? Direction)> commands=[];
    private long clock;
    private double motionInput;
    public double VelocityPerMs {get;private set;}
    public double PredictedPosition {get;private set;}
    public long HoldUntilMs {get;private set;}
    public void Update(FishingQteReading? reading,bool enabled,bool foreground,long nowMs,long sampledMs)
    {
        clock=nowMs;
        if(!enabled||!foreground||reading==null||reading.Width is <110 or >=600||reading.X<0||reading.Y<0||!double.IsFinite(reading.Position)||reading.Position is <0 or >1||!double.IsFinite(reading.GreenLeft)||!double.IsFinite(reading.GreenRight)||reading.GreenLeft<0||reading.GreenRight>1||reading.GreenRight-reading.GreenLeft<.015||nowMs-sampledMs is <0 or >100){Stop();return;}
        bool same=previous!=null&&Math.Abs(previous.X-reading.X)<=4&&Math.Abs(previous.Y-reading.Y)<=4&&Math.Abs(previous.Width-reading.Width)<=3&&
            Math.Abs(previous.GreenLeft-reading.GreenLeft)<=3d/reading.Width&&Math.Abs(previous.GreenRight-reading.GreenRight)<=3d/reading.Width&&sampledMs-previousMs is >0 and <=150;
        if(!same){Stop();previous=reading;previousMs=sampledMs;motionMs=sampledMs;motionPosition=reading.Position;stable=1;return;}
        // Differentiate acquisition times, not completion times: variable processing
        // delay must not appear as a change of pointer speed.
        double interval=sampledMs-previousMs;
        if(interval<=0||interval>150){Stop();previous=reading;previousMs=sampledMs;stable=1;return;}
        // The installed client advances physics every 35ms. Reading the same
        // rendered position twice at a faster cadence is not proof of a stop.
        double delta=reading.Position-motionPosition;
        double velocity=VelocityPerMs;
        if(Math.Abs(delta)>=.5/reading.Width||sampledMs-motionMs>=35){
            velocity=delta/Math.Max(1,sampledMs-motionMs);
            motionInput=AverageInput(motionMs,sampledMs);
            motionPosition=reading.Position;motionMs=sampledMs;
        }
        VelocityPerMs=velocity;
        double halfGreen=(reading.GreenRight-reading.GreenLeft)/2,center=(reading.GreenLeft+reading.GreenRight)/2;
        // Compare neutral/left/right using position impulse plus damped drift.
        // Acquisition age and the observed interval set the prediction horizon.
        // Reference position impulse lies within the installed client's input
        // equation's observed range. It is an estimate, never fish identification.
        const double impulse=.0045,tick=35,damping=.8;
        double drift=velocity*tick-motionInput*impulse;
        double current=reading.Position;
        void Advance(QteDirection? d,double ms){
            double n=ms/tick,factor=Math.Pow(damping,n);
            current+=d==null?drift*n:drift*damping*(1-factor)/(1-damping)+Signed(d)*impulse*n;
            if(d!=null)drift*=factor;
        }
        // Account for our actual down/release history during image age. Otherwise
        // a delayed frame can project a direction that has already been reversed.
        QteDirection? applied=null;long cursor=sampledMs;
        foreach(var command in commands){
            if(command.Ms<=sampledMs){applied=command.Direction;continue;}
            if(command.Ms>nowMs)break;
            Advance(applied,command.Ms-cursor);cursor=command.Ms;applied=command.Direction;
        }
        Advance(applied,nowMs-cursor);
        double steps=Math.Max(2,interval/tick);
        double Forecast(QteDirection? d)=>current+(d==null?drift*steps:drift*damping*(1-Math.Pow(damping,steps))/(1-damping)+Signed(d)*impulse*steps);
        double predicted=Forecast(null);
        PredictedPosition=predicted;
        previous=reading;previousMs=sampledMs;stable++;
        double deadband=Math.Min(halfGreen*.4,Math.Max(1d/reading.Width,halfGreen*.2));
        QteDirection? desired=null;
        if(Math.Abs(predicted-center)>deadband){
            double cost=Math.Abs(predicted-center);
            foreach(var d in new[]{QteDirection.Left,QteDirection.Right}){
                double candidate=Math.Abs(Forecast(d)-center)+(Held!=null&&Held!=d ? .5/reading.Width : 0);
                if(candidate<cost){cost=candidate;desired=d;}
            }
        }
        // Offline candidate: retain a held direction for subpixel improvements,
        // only while its forecast remains strictly within the green interior.
        if(Held is {} held && desired!=held && Math.Abs(Forecast(held)-center)<halfGreen*.8 &&
            Math.Abs(Forecast(held)-center)<=Math.Abs(Forecast(desired)-center)+1d/reading.Width)desired=held;
        // Releasing is the only timed action. Another down always requires a new
        // recognised frame. Shorten corrections approaching the centre quickly.
        double lease=100;
        if(desired==Held&&velocity*(center-reading.Position)>0)
            lease=Math.Min(lease,Math.Max(35,Math.Abs((center-reading.Position)/velocity)));
        HoldUntilMs=nowMs+(long)Math.Ceiling(Math.Max(8,lease));
        if(stable<2)return;
        if(desired==Held){try{emitter.Synchronize(desired);}catch{Stop();throw;}return;}
        Release();
        if(desired is {} direction){
            // Mark before sending: even an emitter throwing after key-down gets a release.
            Held=direction;
            RecordCommand(direction);
            try{emitter.Press(direction);}catch{Stop();throw;}
        }else{try{emitter.Synchronize(null);}catch{Stop();throw;}}
    }
    public void ReleaseIfDue(long nowMs){clock=nowMs;if(Held!=null&&nowMs>=HoldUntilMs)Release();}
    private static int Signed(QteDirection? d)=>d==QteDirection.Right?1:d==QteDirection.Left?-1:0;
    private double AverageInput(long from,long to)
    {
        double integral=0;long cursor=from;QteDirection? direction=null;
        foreach(var c in commands){if(c.Ms<=from){direction=c.Direction;continue;}if(c.Ms>=to)break;integral+=Signed(direction)*(c.Ms-cursor);cursor=c.Ms;direction=c.Direction;}
        return (integral+Signed(direction)*(to-cursor))/Math.Max(1,to-from);
    }
    private void RecordCommand(QteDirection? d){commands.Add((clock,d));if(commands.Count>128)commands.RemoveAt(0);}
    private void Release(){if(Held is {} direction){emitter.Release(direction);Held=null;RecordCommand(null);}}
    public void Stop(){try{Release();}finally{previous=null;stable=0;commands.Clear();motionInput=0;VelocityPerMs=0;PredictedPosition=0;HoldUntilMs=0;}}
}
