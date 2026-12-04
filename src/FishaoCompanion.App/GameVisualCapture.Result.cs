using FishaoCompanion.Core;

namespace FishaoCompanion.App;

internal static partial class GameVisualCapture
{
    // Same calibrated ROI as CaptureResultRegion, reusable GDI surface and pixels.
    // The buffer copies admitted frames before the next Read; OCR never owns this array.
    internal sealed class ResultCapture:IDisposable
    {
        private readonly QteCapture surface=new();
        internal CapturedPixels? Read(nint window)
        {
            if(ClientGeometry(window) is not {} g)return null;
            double scale=Math.Max(1,g.Dpi/96d);
            int w=Math.Min(g.Width,(int)(1000*scale)),h=Math.Min(g.Height,(int)(700*scale));
            if(w<300||h<200)return null;
            int x=Math.Clamp((g.Width-w)/2-(int)(26*scale),0,g.Width-w),y=Math.Max(0,(g.Height-h)/2);
            return surface.Read(window,new FishingQteRegion(x,y,w,h));
        }
        public void Dispose()=>surface.Dispose();
    }
}
