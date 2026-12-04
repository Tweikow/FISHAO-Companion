using FishaoCompanion.Core;
using Xunit;

namespace FishaoCompanion.Tests;

public class CaptureFrameQualityTests
{
    private static byte[] Frame(bool title=true)
    {
        var pixels=new byte[1000*700*4];
        void Paint(int x,int y,int r,int g,int b){int i=(y*1000+x)*4;pixels[i]=(byte)b;pixels[i+1]=(byte)g;pixels[i+2]=(byte)r;pixels[i+3]=255;}
        for(int y=115;y<585;y++)for(int x=165;x<835;x++)Paint(x,y,245,230,185);
        for(int y=166;y<415;y++)for(int x=181;x<820;x++)Paint(x,y,20,170,220);
        if(title)for(int x=280;x<700;x+=12)for(int y=130;y<152;y++)for(int dx=0;dx<4;dx++)Paint(x+dx,y,245,200,60);
        return pixels;
    }
    [Fact]public void EmptyTitleCannotBeDeclaredReadyEvenIfThePanelIsPresent(){var p=Frame(false);Assert.True(ResultPanelVisual.IsCaptureResult(p,1000,700));Assert.False(CaptureFrameQuality.Read(p,1000,700).TextAvailable);}
    [Fact]public void CompleteSharpTitleCanQualifyWithoutOcrOrAnotherFrame(){var q=CaptureFrameQuality.Read(Frame(),1000,700);Assert.True(q.TextAvailable);Assert.True(CaptureAcquisition.Qualifies(q,CaptureAcquisitionPolicy.FirstValidated));Assert.Equal(1,CaptureAcquisition.RequiredImages(CaptureAcquisitionPolicy.FirstValidated));}
    [Fact]public void ConfirmationPolicyRequiresAnotherImage(){Assert.Equal(2,CaptureAcquisition.RequiredImages(CaptureAcquisitionPolicy.ConfirmAdditional));}
    [Fact]public void SolidGoldRectangleCannotSubstituteForGlyphTexture()
    {
        var p=Frame(false);for(int y=130;y<152;y++)for(int x=280;x<700;x++){int i=(y*1000+x)*4;p[i]=60;p[i+1]=200;p[i+2]=245;}
        Assert.False(CaptureFrameQuality.Read(p,1000,700).TextAvailable);
    }
    [Fact]public void ClippedAndMalformedImagesAreRejected(){Assert.False(CaptureFrameQuality.Read([],1000,700).TextAvailable);Assert.False(CaptureFrameQuality.ReadAt(Frame(),1000,700,new(0,0,1)).TextAvailable);}
    [Fact]public void EarlyStudyDoesNotAcceptTheLowerQualityTitleUsedForTheFirstFramePolicy()
    {
        var q=new CaptureFrameQuality(new(500,350,1),false,982,200,22,174,.22);
        Assert.True(CaptureAcquisition.Qualifies(q,CaptureAcquisitionPolicy.FirstValidated));Assert.False(CaptureAcquisition.Qualifies(q,CaptureAcquisitionPolicy.AdaptiveStudy));
    }
    [Fact]public void DuplicateDetectionIgnoresAlphaButNeverRgb()
    {
        var a=Frame();var b=(byte[])a.Clone();for(int i=3;i<b.Length;i+=4)b[i]=0;Assert.True(CaptureAcquisition.SameRgb(a,b));b[100]+=1;Assert.False(CaptureAcquisition.SameRgb(a,b));Assert.False(CaptureAcquisition.SameRgb([1,2,3],[1,2,3]));
    }
    [Theory][InlineData(.75)][InlineData(1.5)][InlineData(2)]
    public void FullFrameQualityPreservesItsScale(double scale)
    {
        var source=Frame();int w=(int)(1000*scale),h=(int)(700*scale);var p=new byte[w*h*4];
        for(int y=0;y<h;y++)for(int x=0;x<w;x++)Buffer.BlockCopy(source,((int)(y/scale)*1000+(int)(x/scale))*4,p,(y*w+x)*4,4);
        Assert.True(CaptureFrameQuality.Read(p,w,h).TextAvailable);
    }
    [Fact]public void DiagnosticAnchorsHaveFixedBoundedSize(){Assert.Equal(90,CaptureAppearanceAnchors.Read(Frame(),1000,700).Length);Assert.Empty(CaptureAppearanceAnchors.Read([],1000,700));}
}
