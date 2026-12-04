namespace FishaoCompanion.Core;

// Small observations of the static border, retained only by explicit diagnostics.
// They permit before/after opacity fitting without recording whole-screen video.
public static class CaptureAppearanceAnchors
{
    private static readonly (int X,int Y)[] Points=Create();
    private static (int,int)[] Create()
    {
        var points=new List<(int,int)>();
        foreach(int x in new[]{-324,324})foreach(int y in new[]{-170,-120,-70,-20,30,80,130,180,220})points.Add((x,y));
        foreach(int y in new[]{-228,220})foreach(int x in new[]{-250,-150,-50,50,150,250})points.Add((x,y));
        return points.ToArray();
    }
    public static byte[] Read(byte[] pixels,int width,int height)
    {
        if(width<=0||height<=0||pixels.Length!=(long)width*height*4)return [];
        double scale=Math.Min(width/1000d,height/700d);var samples=new byte[Points.Length*3];int at=0;
        foreach(var (dx,dy) in Points){
            int x=(int)(width/2d+dx*scale),y=(int)(height/2d+dy*scale);if(x<1||y<1||x>=width-1||y>=height-1)return [];
            for(int c=0;c<3;c++){int sum=0;for(int yy=y-1;yy<=y+1;yy++)for(int xx=x-1;xx<=x+1;xx++)sum+=pixels[(yy*width+xx)*4+c];samples[at++]=(byte)(sum/9);}
        }
        return samples;
    }
}
