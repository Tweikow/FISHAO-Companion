namespace FishaoCompanion.Core;

public enum QteDirection { Left, Right }
public sealed record FishingQteReading(double Position,int X,int Y,int Width,double GreenLeft=.3,double GreenRight=.7)
{
    public string Layout=>$"{X}/{Y}/{Width}";
}

public static class FishingQteVisual
{
    // Locate the rendered bar, never a fixed screen point. Ratios follow the installed
    // client's BitePanel: red/yellow/green/yellow/red, two blue pointer tips,
    // cream enclosure, two grey direction buttons and a separate progress slot.
    public static FishingQteReading? Read(byte[] pixels,int width,int height)
    {
        if(width<110||height<65||pixels.Length!=(long)width*height*4)return null;
        (int R,int G,int B) At(int x,int y){if(x<0||y<0||x>=width||y>=height)return (0,0,0);int p=(y*width+x)*4;return(pixels[p+2],pixels[p+1],pixels[p]);}
        bool Color(int x,int y){var c=At(x,y);return Math.Max(c.R,c.G)>180&&c.B<90&&c.R+c.G>210;}
        bool Red(int x,int y){var c=At(x,y);return c.R>180&&c.G<115&&c.B<70;}
        bool Cream(int x,int y){var c=At(x,y);return c.R>210&&c.G>200&&c.B>120&&c.R>c.B+20;}
        bool ButtonSurface(int x,int y){var c=At(x,y);return c.R>=65&&Math.Abs(c.R-c.G)<35&&Math.Abs(c.G-c.B)<35||c.R>160&&c.G>110&&c.B<90||c.R<150&&c.G>80&&c.B>130;}
        bool Blue(int x,int y){var c=At(x,y);return c.B>95&&c.B>c.R+35&&c.B>c.G+20;}
        FishingQteReading? found=null;
        for(int y=12;y<height-35;y+=2)for(int x=8;x<width-105;x+=2){
            if(!Red(x,y)||(Color(x-2,y)&&Color(x-1,y)))continue;
            int end=x;while(end<width&&Color(end,y)&&end-x<600)end++;
            int w=end-x;if(w<110||w>=600)continue;
            int X(double fraction)=>x+(int)Math.Round(w*fraction);
            int Y(double fraction)=>y+(int)Math.Round(w*fraction);
            if(!Red(X(.96),y))continue;
            var green=At(X(.5),y);
            if(green.G<200||green.R>125||green.B>80)continue;
            var greens=new List<int>();bool yellowLeft=false,yellowRight=false;
            for(int px=x;px<end;px++){
                var c=At(px,y);
                if(c.G>200&&c.R<125&&c.B<80)greens.Add(px);
                if(c.R>160&&c.G>160&&c.B<80){if(px<X(.5))yellowLeft=true;else yellowRight=true;}
            }
            if(!yellowLeft||!yellowRight||greens.Count<4||greens[^1]-greens[0]>w*.8||greens[^1]-greens[0]>greens.Count+w*.03)continue;
            if(!Cream(X(-.04),y)||!Cream(X(1.04),y)||!Cream(X(.5),Y(-.07))||!Cream(X(.5),Y(.08)))continue;
            bool Control(double center){int matches=0;foreach(double dx in new[]{-.012,0,.012})foreach(double dy in new[]{-.015,0,.015})if(ButtonSurface(X(center+dx),Y(.18+dy)))matches++;return matches>=4;}
            if(!Control(.025)||!Control(.975))continue;
            // Progress track must have its dark upper/lower frame in the correct place.
            int track=0;for(int a=40;a<=80;a+=5){var c=At(X(a/100d),Y(.36));if(c.R<180&&c.G<180&&c.B<180)track++;}
            if(track<6)continue;
            var tips=new List<int>();
            for(int px=x;px<end;px++){
                bool top=false,bottom=false;
                for(int dy=Math.Max(2,(int)(w*.02));dy<=(int)(w*.065);dy++){
                    top|=Blue(px,y-dy);bottom|=Blue(px,y+dy);
                }
                if(top&&bottom)tips.Add(px);
            }
            if(tips.Count<2||tips.Count>w*.09||tips[^1]-tips[0]>w*.1)continue;
            var reading=new FishingQteReading((tips.Average()-x)/w,x,y,w,(greens[0]-x)/(double)w,(greens[^1]-x)/(double)w);
            // Adjacent rows of the same bar are fine; two different panels are ambiguous.
            if(found!=null&&(Math.Abs(found.X-x)>4||Math.Abs(found.Y-y)>w*.13||Math.Abs(found.Width-w)>6))return null;
            found=reading;
        }
        return found;
    }
}

public interface IQteArrowEmitter
{
    void Press(QteDirection direction);
    void Release(QteDirection direction);
    void Synchronize(QteDirection? direction);
}

public sealed class QteContextChangedException():InvalidOperationException("Le jeu a perdu le premier plan ou n’est plus identifié sans ambiguïté.") { }

public sealed class WindowQteArrowEmitter(Func<nint> findGame,Func<nint,bool> foreground,Action<nint,QteDirection,bool> send,Func<nint,bool>? releaseTargetValid=null,Action<nint,QteDirection?>? synchronize=null):IQteArrowEmitter
{
    public nint Window {get;set;}
    public void Press(QteDirection direction)
    {
        Synchronize(direction);
    }
    public void Synchronize(QteDirection? direction)
    {
        if(Window==0||findGame()!=Window||!foreground(Window))throw new QteContextChangedException();
        if(synchronize!=null){synchronize(Window,direction);return;}
        if(direction!=QteDirection.Left)send(Window,QteDirection.Left,true);
        if(direction!=QteDirection.Right)send(Window,QteDirection.Right,true);
        if(direction is {} selected)send(Window,selected,false);
    }
    public void Release(QteDirection direction)
    {
        // A closed/replaced game must not send to a recycled handle owned by another app.
        if(Window!=0&&(releaseTargetValid?.Invoke(Window)??findGame()==Window))send(Window,direction,true);
    }
}

// Host serializes calls; no timers, OS access or capture/inventory writes in this engine.
public sealed class FishingQteController(IQteArrowEmitter emitter)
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
