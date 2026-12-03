namespace FishaoCompanion.Core;

public sealed record CatchClickCalibration(double OffsetX,double OffsetY,int ReferenceWidth,int ReferenceHeight,double ReferenceDpi,bool Manual=false,int Version=1)
{
    public bool IsValid=>Version==1&&ReferenceWidth>0&&ReferenceHeight>0&&ReferenceDpi is >=48 and <=768&&double.IsFinite(OffsetX)&&double.IsFinite(OffsetY)&&Math.Abs(OffsetX)<10000&&Math.Abs(OffsetY)<10000;
    public static CatchClickCalibration FromClientPoint(int x,int y,int width,int height,double dpi,bool manual=false)
    {
        if(width<=0||height<=0||dpi<=0||x<0||y<0||x>=width||y>=height)throw new ArgumentException("Point hors du jeu.");
        double scale=dpi/96d;return new((x-width/2d)/scale,(y-height/2d)/scale,width,height,dpi,manual);
    }
    public (int X,int Y)? ClientPoint(int width,int height,double dpi)
    {
        if(!IsValid||width<=0||height<=0||dpi<=0)return null;
        int x=(int)Math.Round(width/2d+OffsetX*dpi/96d,MidpointRounding.AwayFromZero),y=(int)Math.Round(height/2d+OffsetY*dpi/96d,MidpointRounding.AwayFromZero);
        return x>=0&&y>=0&&x<width&&y<height?(x,y):null;
    }
}

// Only the appearance clock controls closing. OCR, species, size, XP and saving are deliberately absent.
public sealed class PopupCloseSchedule
{
    private long epoch;
    private TimeSpan appeared;
    private bool active,sent;
    public void Start(TimeSpan now,long calibrationEpoch){appeared=now;epoch=calibrationEpoch;active=true;sent=false;}
    public bool Due(TimeSpan now,bool enabled,bool foreground,bool calibrated,long calibrationEpoch,double delaySeconds=.3)
        =>active&&!sent&&enabled&&foreground&&calibrated&&epoch==calibrationEpoch&&now-appeared>=TimeSpan.FromSeconds(double.IsFinite(delaySeconds)?Math.Clamp(delaySeconds,.1,5):.3);
    public void Sent()=>sent=true;
    public void Disappeared()=>active=false;
    public double ElapsedMs(TimeSpan now)=>(now-appeared).TotalMilliseconds;
}

public sealed record CatchCaptureFrame(byte[] Bgra,int Width,int Height,int ClientX=0,int ClientY=0,int ClientWidth=0,int ClientHeight=0,double Dpi=96);
public sealed record CatchCaptureBatch(string Id,DateTimeOffset ObservedUtc,CatchCaptureFrame[] Frames,string? ResumeSignature=null);
