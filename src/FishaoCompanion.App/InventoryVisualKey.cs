namespace FishaoCompanion.App;

internal static class InventoryVisualKey
{
    internal static (string Thumbnail,string Title) From(CapturedPixels frame,InventoryLayout layout)=>(Hash(frame,layout,-195,62,60,60),Hash(frame,layout,-125,38,330,62));
    internal static IEnumerable<(string Thumbnail,string Title)> Positions(CapturedPixels frame,InventoryLayout layout)
    {
        // Same pixel translation for both regions tolerates small OCR-anchor jitter;
        // no image similarity threshold or separate best-match guesses are used.
        for(int dy=-2;dy<=2;dy++)for(int dx=-2;dx<=2;dx++)yield return From(frame,layout with{X=layout.X+dx/layout.Scale,Y=layout.Y+dy/layout.Scale});
    }
    private static string Hash(CapturedPixels frame,InventoryLayout layout,int left,int top,int width,int height)
    {
        int x=(int)(layout.X+left*layout.Scale),y=(int)(layout.Y+top*layout.Scale),w=(int)(width*layout.Scale),h=(int)(height*layout.Scale);
        if(w<=0||h<=0||x<0||y<0||x+w>frame.Width||y+h>frame.Height)throw new InvalidOperationException("Fiche hors de la région lisible.");
        var pixels=new byte[checked(w*h*3+8)];BitConverter.GetBytes(w).CopyTo(pixels,0);BitConverter.GetBytes(h).CopyTo(pixels,4);
        int target=8;
        for(int row=0;row<h;row++)for(int col=0;col<w;col++){
            int p=((y+row)*frame.Width+x+col)*4;
            pixels[target++]=(byte)(frame.Bgra[p]>>3);pixels[target++]=(byte)(frame.Bgra[p+1]>>3);pixels[target++]=(byte)(frame.Bgra[p+2]>>3);
        }
        return Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(pixels));
    }
}
