namespace FishaoCompanion.Core;

public readonly record struct EscapedPanelBounds(int X,int Y,int Width,int Height);
public static class EscapedPanelVisual
{
    // A compact cream dialog is only a candidate. Exact title AND a known explanatory
    // sentence must subsequently be read by OCR; generic menus never qualify by colour.
    public static EscapedPanelBounds? Locate(byte[] pixels,int width,int height)
    {
        if(width<100||height<60||pixels.Length!=(long)width*height*4)return null;
        bool Cream(int x,int y){int i=(y*width+x)*4;return pixels[i+2]>=210&&pixels[i+1]>=190&&pixels[i]>=120&&pixels[i+2]-pixels[i+1] is >=0 and <=45&&pixels[i+1]-pixels[i]>=15;}
        int best=0,bx=0,by=0;
        for(int y=0;y<height;y+=3){int start=0;for(int x=0;x<=width;x++){if(x<width&&Cream(x,y))continue;int length=x-start;if(length>best){best=length;bx=start;by=y;}start=x+1;}}
        if(best<Math.Max(160,width*.20))return null;
        int top=by,bottom=by;
        bool Broad(int y){int count=0;for(int x=bx;x<bx+best;x+=3)if(Cream(x,y))count++;return count>=best/3d*.65;}
        // Text may interrupt individual rows, but never a whole band of the dialog.
        int gap=Math.Max(12,(int)(best*.04));int misses=0;for(int y=by;y>=0;y--){if(Broad(y)){top=y;misses=0;}else if(++misses>gap)break;}
        misses=0;for(int y=by;y<height;y++){if(Broad(y)){bottom=y;misses=0;}else if(++misses>gap)break;}
        int h=bottom-top+1;if(h<70||best/(double)h is <1.4 or >4.5)return null;
        bool Brown(int x,int y){if(x<0||y<0||x>=width||y>=height)return false;int i=(y*width+x)*4;return pixels[i+2] is >=45 and <=165&&pixels[i+1] is >=25 and <=135&&pixels[i]<=110&&pixels[i+2]-pixels[i+1]>=10;}
        bool badge=false;int arm=Math.Max(4,(int)(best*.013));
        for(int y=Math.Max(arm,top-(int)(best*.20));y<Math.Min(height-arm,top+(int)(best*.04));y++)
        for(int x=Math.Max(arm,bx+best-(int)(best*.08));x<Math.Min(width-arm,bx+best+(int)(best*.08));x++)
        for(int d=Math.Max(2,arm/3);d<=arm*2/3;d++)
            if(Brown(x,y)&&Brown(x-d,y-d)&&Brown(x+d,y-d)&&Brown(x-d,y+d)&&Brown(x+d,y+d)&&Cream(x-arm,y)&&Cream(x+arm,y)&&Cream(x,y+arm))badge=true;
        if(!badge)return null;
        return new(Math.Max(0,bx-8),Math.Max(0,top-(int)(best*.18)),Math.Min(width,bx+best+12)-Math.Max(0,bx-8),Math.Min(height,bottom+12)-Math.Max(0,top-(int)(best*.18)));
    }
    public static bool IsExplanation(string text)
    {
        string key=System.Text.RegularExpressions.Regex.Replace(text.ToUpperInvariant(),"[^A-Z]","");
        return key.Contains("MAYBEYOUNEEDTOIMPROVEYOURFISHINGSKILLS")||
            key.Contains("THATFISHWASREALLYSTRONGITESCAPED")&&key.Contains("MAYBETIMETOGETANOTHERROD");
    }
}
