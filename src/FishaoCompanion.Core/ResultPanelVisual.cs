namespace FishaoCompanion.Core;

public static class ResultPanelVisual
{
    // Calibrated cream corners of the actual result panel, independent from the moving fish illustration.
    // This cheap pixel check runs before OCR and keeps short-lived panels in the bounded queue.
    public static bool IsPresent(byte[] bgra,int width,int height)=>Probe(bgra,width,height,false);
    // Result-popup appearance only: settings/inventory cream panels do not contain this water banner.
    // This does not inspect a species, title, size, XP or close button.
    public static bool IsCaptureResult(byte[] bgra,int width,int height)=>Probe(bgra,width,height,true);
    private static bool Probe(byte[] bgra,int width,int height,bool resultOnly)
    {
        if(width<=0||height<=0||bgra.Length!=(long)width*height*4)return false;
        double scale=Math.Min(width/1000d,height/700d);
        // The game shifts its result panel when switching between windowed and maximized.
        // Search a bounded neighbourhood; sample cream corners outside the animated artwork.
        foreach(double factor in new[]{1d,.85,1.15})
        for(int oy=-96;oy<=96;oy+=12)for(int ox=-48;ox<=48;ox+=16){
            int matches=0;
            foreach(var (dx,dy) in new[]{(-310,-210),(310,-210),(-310,210),(310,210)}){
                int x=(int)(width/2d+(dx*factor+ox)*scale),y=(int)(height/2d+(dy*factor+oy)*scale);
                if(x<1||y<1||x>=width-1||y>=height-1)continue;
                int cream=0;
                for(int yy=y-1;yy<=y+1;yy++)for(int xx=x-1;xx<=x+1;xx++){
                    int i=(yy*width+xx)*4,b=bgra[i],g=bgra[i+1],r=bgra[i+2];
                    if(r>=175&&g>=155&&b>=80&&r-g is >=0 and <=65&&g-b>=15)cream++;
                }
                if(cream>=7)matches++;
            }
            if(matches==4){
                if(!resultOnly)return true;
                bool Sample(double dx,double dy,bool water){
                    int x=(int)(width/2d+(dx*factor+ox)*scale),y=(int)(height/2d+(dy*factor+oy)*scale);if(x<1||y<1||x>=width-1||y>=height-1)return false;
                    int count=0;for(int yy=y-1;yy<=y+1;yy++)for(int xx=x-1;xx<=x+1;xx++){
                        int i=(yy*width+xx)*4,b=bgra[i],g=bgra[i+1],r=bgra[i+2];
                        if(water?b>=70&&b>=r+10&&g>=r-10:r>=175&&g>=155&&b>=80&&r-g is >=0 and <=65&&g-b>=15)count++;
                    }
                    return count>=(water?3:7);
                }
                int banner=new[]{-280d,-190,-100,0,100,190,280}.Count(x=>Sample(x,-228,false));
                int water=new[]{-290d,-250,0,250,290}.Count(x=>Sample(x,-165,true));
                if(banner>=5&&water>=3)return true;
            }
        }
        return false;
    }
}
