namespace FishaoCompanion.Core;

public readonly record struct FishingQteRegion(int X,int Y,int Width,int Height)
{
    // Include all recognition anchors, not just the coloured bar or pointer.
    public static FishingQteRegion Around(FishingQteReading reading,int clientWidth,int clientHeight)
    {
        int margin=(int)Math.Ceiling(reading.Width*.12);
        // Read scans every other pixel from the client origin. Preserve that
        // phase when cropping or a static pointer appears to move by one pixel.
        int x=Math.Max(0,reading.X-margin)&~1,y=Math.Max(0,reading.Y-margin)&~1;
        int right=Math.Min(clientWidth,reading.X+reading.Width+margin);
        int bottom=Math.Min(clientHeight,reading.Y+(int)Math.Ceiling(reading.Width*.5));
        return new(x,y,Math.Max(0,right-x),Math.Max(0,bottom-y));
    }
}
