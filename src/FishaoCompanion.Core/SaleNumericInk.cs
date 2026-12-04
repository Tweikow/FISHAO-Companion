namespace FishaoCompanion.Core;

public static class SaleNumericInk
{
    // Remove only isolated, very thin and tall input carets from a binary numeric mask.
    // Digits, signs and connected/ambiguous strokes are preserved for strict OCR validation.
    public static void RemoveCarets(byte[] bgra,int width,int height,int pixelScale)
    {
        if(width<=0||height<=0||pixelScale<1||bgra.Length!=(long)width*height*4)throw new ArgumentException("Masque numérique invalide.");
        var seen=new bool[width*height];var queue=new Queue<int>();var component=new List<int>();
        for(int p=0;p<seen.Length;p++){
            if(seen[p]||bgra[p*4]!=0)continue;seen[p]=true;queue.Enqueue(p);component.Clear();int left=width,right=0,top=height,bottom=0;
            while(queue.TryDequeue(out int q)){
                component.Add(q);int x=q%width,y=q/width;left=Math.Min(left,x);right=Math.Max(right,x);top=Math.Min(top,y);bottom=Math.Max(bottom,y);
                void Add(int v){if(!seen[v]&&bgra[v*4]==0){seen[v]=true;queue.Enqueue(v);}}
                if(x>0)Add(q-1);if(x+1<width)Add(q+1);if(y>0)Add(q-width);if(y+1<height)Add(q+width);
            }
            int w=right-left+1,h=bottom-top+1;
            if(w<=2*pixelScale&&h>=Math.Max(12*pixelScale,height*.5)&&h>=w*6)
                foreach(int q in component)bgra[q*4]=bgra[q*4+1]=bgra[q*4+2]=255;
        }
    }
}
