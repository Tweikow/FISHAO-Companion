using FishaoCompanion.Core;
using Xunit;
namespace FishaoCompanion.Tests;
public class CatchPopupAppearanceTests
{
    [Fact]public void MissingTopSectionDuringAnimationIsRejected(){var p=Frame(true);Array.Clear(p,0,1000*220*4);Assert.False(ResultPanelVisual.IsCaptureResult(p,1000,700));}
    [Fact]public void MissingBottomHalfDuringAnimationIsRejected(){var p=Frame(true);Array.Clear(p,1000*400*4,p.Length-1000*400*4);Assert.False(ResultPanelVisual.IsCaptureResult(p,1000,700));}
    [Fact]public void EmptyOrTruncatedPixelsAreNotAnExploitablePopup(){Assert.False(ResultPanelVisual.IsCaptureResult([],1000,700));Assert.False(ResultPanelVisual.IsCaptureResult(new byte[1000*700*4],1000,700));}
    private static byte[] Frame(bool water){var bytes=new byte[1000*700*4];for(int y=115;y<585;y++)for(int x=165;x<835;x++){int i=(y*1000+x)*4;bytes[i]=185;bytes[i+1]=230;bytes[i+2]=245;bytes[i+3]=255;if(water&&x>180&&x<820&&y>165&&y<415){bytes[i]=220;bytes[i+1]=170;bytes[i+2]=20;}}return bytes;}
    [Fact]public void CreamSettingsPanelDoesNotStartTheClosingTimer(){var p=Frame(false);Assert.True(ResultPanelVisual.IsPresent(p,1000,700));Assert.False(ResultPanelVisual.IsCaptureResult(p,1000,700));}
    [Fact]public void WaterPictureIdentifiesAResultWithoutReadingTheFishOrCloseButton(){Assert.True(ResultPanelVisual.IsCaptureResult(Frame(true),1000,700));}
    [Fact]public void IsolatedBlueCalendarDoorsCannotSubstituteForTheWaterStrip()
    {
        var p=Frame(false);
        foreach(int cx in new[]{210,250,500,750,790})for(int y=170;y<=194;y++)for(int x=cx-5;x<=cx+5;x++){int i=(y*1000+x)*4;p[i]=220;p[i+1]=170;p[i+2]=20;}
        Assert.True(ResultPanelVisual.IsPresent(p,1000,700));Assert.False(ResultPanelVisual.IsCaptureResult(p,1000,700));
    }
    [Theory][InlineData(0,0,0)][InlineData(180,120,70)][InlineData(230,220,170)]
    public void PortraitColorsDoNotControlTheAppearanceSignal(byte r,byte g,byte b){var p=Frame(true);for(int y=230;y<375;y++)for(int x=270;x<730;x++){int i=(y*1000+x)*4;p[i]=b;p[i+1]=g;p[i+2]=r;}Assert.True(ResultPanelVisual.IsCaptureResult(p,1000,700));}
}
