namespace FishaoCompanion.Core;

public readonly record struct CatchCloseTarget(int X,int Y,int Radius);

// Locate the cream badge, brown X and outline in pixels; never use desktop coordinates.
public static class CatchCloseVisual
{
    public static CatchCloseTarget? Locate(byte[] pixels,int width,int height)
    {
        if(!ResultPanelVisual.IsPresent(pixels,width,height))return null;
        bool Brown(int x,int y){int i=(y*width+x)*4;int b=pixels[i],g=pixels[i+1],r=pixels[i+2];return r is >=45 and <=165&&g is >=25 and <=135&&b<=110&&r-g>=10;}
        bool Cream(int x,int y){int i=(y*width+x)*4;int b=pixels[i],g=pixels[i+1],r=pixels[i+2];return r>=185&&g>=165&&b>=85&&r-g is >=0 and <=60&&g-b>=15;}
        var hits=new List<CatchCloseTarget>();
        for(int y=26;y<height/2;y++)for(int x=width/2;x<width-26;x++){
            if(!Brown(x,y))continue;
            for(int radius=12;radius<=24;radius++){
                int d=(int)Math.Round(radius*.28),a=(int)Math.Round(radius*.55);
                if(!Brown(x-d,y-d)||!Brown(x+d,y-d)||!Brown(x-d,y+d)||!Brown(x+d,y+d))continue;
                if(!Cream(x-a,y)||!Cream(x+a,y)||!Cream(x,y-a)||!Cream(x,y+a))continue;
                int border=0;foreach(var (dx,dy) in new[]{(-radius,0),(radius,0),(0,-radius),(0,radius)})if(Brown(x+dx,y+dy))border++;
                if(border<3)continue;
                hits.Add(new(x,y,radius));break;
            }
        }
        if(hits.Count==0)return null;
        var first=hits[0];if(hits.Any(h=>Math.Abs(h.X-first.X)>12||Math.Abs(h.Y-first.Y)>12))return null;
        return hits.OrderBy(h=>Math.Abs(h.X-hits.Average(p=>p.X))+Math.Abs(h.Y-hits.Average(p=>p.Y))).First();
    }
    // Badge hit-test radius is not the game's scale: it can vary by one pixel inside the same X.
    // Register the title bands locally before comparing; never sample the moving portrait or XP.
    public static double HeaderSimilarity(byte[] a,int aw,int ah,CatchCloseTarget first,byte[] b,int bw,int bh,CatchCloseTarget second)
    {
        if(aw<=0||ah<=0||bw<=0||bh<=0||a.Length!=(long)aw*ah*4||b.Length!=(long)bw*bh*4)return 0;
        double sa=Math.Min(aw/1000d,ah/700d),sb=Math.Min(bw/1000d,bh/700d),best=0;
        int jitter=Math.Max(3,(int)Math.Ceiling(3*sb));
        for(int oy=-jitter;oy<=jitter;oy++)for(int ox=-jitter;ox<=jitter;ox++){
            int total=0,same=0;bool inside=true;
            for(int dy=6;dy<30&&inside;dy+=2)for(int dx=-560;dx<-100;dx+=3){
                int ax=first.X+(int)(dx*sa),ay=first.Y+(int)(dy*sa),bx=second.X+(int)(dx*sb)+ox,by=second.Y+(int)(dy*sb)+oy;
                if(ax<0||ax>=aw||ay<0||ay>=ah||bx<0||bx>=bw||by<0||by>=bh){inside=false;break;}
                int ai=(ay*aw+ax)*4,bi=(by*bw+bx)*4;total++;
                if(Math.Abs(a[ai]-b[bi])<=12&&Math.Abs(a[ai+1]-b[bi+1])<=12&&Math.Abs(a[ai+2]-b[bi+2])<=12)same++;
            }
            if(inside&&total>0)best=Math.Max(best,same/(double)total);
            if(best>=.995)return best;
        }
        return best;
    }
    public static bool SameHeader(byte[] a,int aw,int ah,CatchCloseTarget first,byte[] b,int bw,int bh,CatchCloseTarget second)
        =>HeaderSimilarity(a,aw,ah,first,b,bw,bh,second)>=.995;
}
