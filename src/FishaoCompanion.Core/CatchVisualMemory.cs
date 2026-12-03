using System.Security.Cryptography;
namespace FishaoCompanion.Core;

public sealed record CatchVisualKey(string Title,double[] Portrait);
public sealed record CatchVisualConfirmation(string FishId,Variant Variant,CatchVisualKey Key,DateTimeOffset ConfirmedUtc);
public static class CatchVisualMemory
{
    public static CatchVisualKey? From(byte[] pixels,int width,int height,CatchCloseTarget target)
    {
        if(width<=0||height<=0||pixels.Length!=(long)width*height*4)return null;
        double scale=target.Radius/16d;
        bool Gold(int x,int y){int i=(y*width+x)*4;int b=pixels[i],g=pixels[i+1],r=pixels[i+2];return r>=150&&g>=100&&b<=190&&r-g>=18&&g-b>=35;}
        int left=Math.Max(0,target.X-(int)(720*scale)),right=Math.Min(width,target.X-(int)(40*scale)),top=Math.Max(0,target.Y+(int)(2*scale)),bottom=Math.Min(height,target.Y+(int)(48*scale));
        int minX=right,maxX=left,minY=bottom,maxY=top,count=0;
        for(int y=top;y<bottom;y++)for(int x=left;x<right;x++)if(Gold(x,y)){minX=Math.Min(minX,x);maxX=Math.Max(maxX,x);minY=Math.Min(minY,y);maxY=Math.Max(maxY,y);count++;}
        if(count<30||maxX-minX<20||maxY-minY<5)return null;
        // Normalize the actual gold title glyphs, not an OCR spelling or the size/XP fields.
        var title=new byte[128*16];
        for(int row=0;row<16;row++)for(int col=0;col<128;col++){int x=minX+col*(maxX-minX)/127,y=minY+row*(maxY-minY)/15;title[row*128+col]=Gold(x,y)?(byte)1:(byte)0;}
        var histogram=new double[64];int samples=0;
        int px=Math.Max(0,target.X-(int)(600*scale)),py=Math.Max(0,target.Y+(int)(80*scale));
        int endX=Math.Min(width,target.X-(int)(70*scale)),endY=Math.Min(height,target.Y+(int)(300*scale));
        for(int y=py;y<endY;y+=2)for(int x=px;x<endX;x+=2){
            int i=(y*width+x)*4,b=pixels[i],g=pixels[i+1],r=pixels[i+2];
            // Remove blue/turquoise moving water and near-black outlines from the portrait signature.
            if((b>r*1.05&&g>r*.9)||(r<45&&g<60&&b<60))continue;
            histogram[(r/64)*16+(g/64)*4+b/64]++;samples++;
        }
        if(samples<20)return null;for(int i=0;i<histogram.Length;i++)histogram[i]/=samples;
        return new(Convert.ToHexString(SHA256.HashData(title)),histogram);
    }
    private static bool Same(CatchVisualKey a,CatchVisualKey b)=>a.Title.Length==64&&a.Title==b.Title&&a.Portrait.Length==64&&b.Portrait.Length==64&&a.Portrait.Zip(b.Portrait,(x,y)=>Math.Abs(x-y)).Sum()<=.15;
    public static CatchVisualConfirmation? Match(IEnumerable<CatchVisualConfirmation> memory,CatchVisualKey? key)
    {
        if(key==null)return null;var matches=memory.Where(m=>Same(m.Key,key)).ToArray();
        return matches.Select(m=>(m.FishId,m.Variant)).Distinct().Count()==1?matches.OrderByDescending(m=>m.ConfirmedUtc).First():null;
    }
    public static Fish? Resolve(IEnumerable<CatchVisualConfirmation> memory,CatchVisualKey? key,Variant variant,IEnumerable<Fish> catalogue)
    {
        if(key==null)return null;var ids=memory.Where(m=>m.Variant==variant&&Same(m.Key,key)).Select(m=>m.FishId).Distinct().ToArray();
        return ids.Length==1?catalogue.SingleOrDefault(f=>f.Id==ids[0]):null;
    }
    public static CatchVisualConfirmation[] Remember(IEnumerable<CatchVisualConfirmation> memory,CatchVisualKey key,string fishId,Variant variant,DateTimeOffset now)
        =>memory.Where(m=>m.Variant!=variant||!Same(m.Key,key)).Append(new(fishId,variant,key,now)).TakeLast(2048).ToArray();
}
