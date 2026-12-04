using System.Runtime.InteropServices;
using System.Numerics;

namespace FishaoCompanion.Core;

public enum CaptureAcquisitionPolicy { FirstValidated, ConfirmAdditional, AdaptiveStudy, Legacy140 }

public static class CaptureAcquisition
{
    public static bool Qualifies(CaptureFrameQuality quality,CaptureAcquisitionPolicy policy)
        =>quality.TextAvailable&&(policy!=CaptureAcquisitionPolicy.AdaptiveStudy||quality.GoldPixels>=1200*Math.Pow(quality.Layout!.Value.Scale,2)&&quality.SharpEdges>=250*quality.Layout.Value.Scale);
    public static int RequiredImages(CaptureAcquisitionPolicy policy)=>policy==CaptureAcquisitionPolicy.ConfirmAdditional?2:1;

    // GDI's alpha byte is not content. Stored OCR frames have normalized alpha.
    public static bool SameRgb(byte[] a,byte[] b)
    {
        if(a.Length!=b.Length||a.Length%4!=0)return false;
        var left=MemoryMarshal.Cast<byte,uint>(a.AsSpan());var right=MemoryMarshal.Cast<byte,uint>(b.AsSpan());
        int i=0;var mask=new Vector<uint>(0x00ffffff);
        for(;i<=left.Length-Vector<uint>.Count;i+=Vector<uint>.Count)
            if(!Vector.EqualsAll(new Vector<uint>(left.Slice(i,Vector<uint>.Count))&mask,new Vector<uint>(right.Slice(i,Vector<uint>.Count))&mask))return false;
        for(;i<left.Length;i++)if((left[i]&0x00ffffff)!=(right[i]&0x00ffffff))return false;
        return true;
    }
}
