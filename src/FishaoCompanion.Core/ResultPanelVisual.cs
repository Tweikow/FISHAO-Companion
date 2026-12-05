namespace FishaoCompanion.Core;

public readonly record struct ResultPanelLayout(double CenterX,double CenterY,double Scale);

public static class ResultPanelVisual
{
    private static readonly double[] Factors=[1,.85,1.15];
    private static readonly (int X,int Y)[] Corners=[(-310,-210),(310,-210),(-310,210),(310,210)];
    private static readonly double[] Banner=[-280,-190,-100,0,100,190,280],Water=[-290,-250,0,250,290];
    private static readonly double[] Strip=[-280,-240,-200,-160,-120,-80,-40,0,40,80,120,160,200,240,280],Rows=[-174,-165,-156];
    // Calibrated cream corners of the actual result panel, independent from the moving fish illustration.
    // This cheap pixel check runs before OCR and keeps short-lived panels in the bounded queue.
    public static ResultPanelLayout? LocatePanel(byte[] bgra,int width,int height)=>Probe(bgra,width,height,false);
    public static bool IsPresent(byte[] bgra,int width,int height)=>Probe(bgra,width,height,false)!=null;
    // Result-popup appearance only: settings/inventory cream panels do not contain this water banner.
    // This does not inspect a species, title, size, XP or close button.
    public static bool IsCaptureResult(byte[] bgra,int width,int height)=>Probe(bgra,width,height,true)!=null;
    public static ResultPanelLayout? LocateCaptureResult(byte[] bgra,int width,int height,bool studyFaded=false)=>Probe(bgra,width,height,true,studyFaded?145:175);
    private static ResultPanelLayout? Probe(byte[] bgra,int width,int height,bool resultOnly,int redFloor=175)
    {
        if(width<=0||height<=0||bgra.Length!=(long)width*height*4)return null;
        double scale=Math.Min(width/1000d,height/700d);
        // The game shifts its result panel when switching between windowed and maximized.
        // Search a bounded neighbourhood; sample cream corners outside the animated artwork.
        foreach(double factor in Factors)
        for(int oy=-96;oy<=96;oy+=12)for(int ox=-48;ox<=48;ox+=16){
            int matches=0;
            foreach(var (dx,dy) in Corners){
                int x=(int)(width/2d+(dx*factor+ox)*scale),y=(int)(height/2d+(dy*factor+oy)*scale);
                if(x<1||y<1||x>=width-1||y>=height-1)continue;
                int cream=0;
                for(int yy=y-1;yy<=y+1;yy++)for(int xx=x-1;xx<=x+1;xx++){
                    int i=(yy*width+xx)*4,b=bgra[i],g=bgra[i+1],r=bgra[i+2];
                    if(r>=redFloor&&g>=redFloor-20&&b>=Math.Max(40,redFloor-95)&&r-g>=(redFloor<175?-45:0)&&r-g<=65&&g-b>=(redFloor<175?0:15))cream++;
                }
                if(cream>=7)matches++;
            }
            if(matches==4){
                var layout=new ResultPanelLayout(width/2d+ox*scale,height/2d+oy*scale,scale*factor);
                if(!resultOnly)return layout;
                bool Sample(double dx,double dy,bool water){
                    int x=(int)(width/2d+(dx*factor+ox)*scale),y=(int)(height/2d+(dy*factor+oy)*scale);if(x<1||y<1||x>=width-1||y>=height-1)return false;
                    int count=0;for(int yy=y-1;yy<=y+1;yy++)for(int xx=x-1;xx<=x+1;xx++){
                        int i=(yy*width+xx)*4,b=bgra[i],g=bgra[i+1],r=bgra[i+2];
                        if(water?b>=70&&b>=r+10&&g>=r-10:r>=redFloor&&g>=redFloor-20&&b>=Math.Max(40,redFloor-95)&&r-g>=(redFloor<175?-45:0)&&r-g<=65&&g-b>=(redFloor<175?0:15))count++;
                    }
                    return count>=(water?3:7);
                }
                int banner=Banner.Count(x=>Sample(x,-228,false));
                int water=Water.Count(x=>Sample(x,-165,true));
                // A calendar has isolated blue doors among red/green gifts. A result has
                // a continuous water strip, including both sides of the fish portrait.
                int continuous=0;
                foreach(double dx in Strip)
                    if(Rows.Count(dy=>Sample(dx,dy,true))>=2)continuous++;
                if(banner>=5&&water>=3&&continuous>=13)return layout;
            }
        }
        return null;
    }
}
