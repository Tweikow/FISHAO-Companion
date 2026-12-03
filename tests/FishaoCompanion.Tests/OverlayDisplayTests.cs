using FishaoCompanion.Core;
using Xunit;
namespace FishaoCompanion.Tests;
public class OverlayDisplayTests
{
    [Theory][InlineData(-1880,-1920,1920)][InlineData(40,0,3440)][InlineData(1960,1920,2560)]
    public void ExpandingToTheRightKeepsLeftAnchorWhenSpaceExists(double left,double screenLeft,double screenWidth)=>Assert.Equal(left,WindowGeometry.FitOverlay(1000,900,left,32,screenLeft,0,screenWidth,1040)[2]);
    [Fact]public void RightEdgeAdjustmentStaysOnTheChosenScreen()=>Assert.Equal(new double[]{1000,900,920,32},WindowGeometry.FitOverlay(1000,900,1400,32,0,0,1920,1040));
    [Fact]public void SmallScreenClipsSizeInsteadOfCrossingToNeighbour()=>Assert.Equal(new double[]{800,900,-800,32},WindowGeometry.FitOverlay(1000,900,-780,32,-800,0,800,1040));
    [Theory][InlineData(1.25)][InlineData(1.5)][InlineData(2)]
    public void PhysicalLeftMonitorBoundsRemainValidAtDifferentDpi(double scale){var fit=WindowGeometry.FitOverlay(1000,900,-1880/scale,32/scale,-1920/scale,0,1920/scale,1040/scale);Assert.True(fit[2]*scale>=-1920);Assert.True((fit[2]+fit[0])*scale<=0);}
    [Fact]public void InventoryExpansionCannotCrossTheMonitorSeam()=>Assert.Equal(new double[]{850,760,1920,48},WindowGeometry.FitOverlay(850,760,1510,48,1920,0,2560,1400));
    [Fact]public void OversizedPanelFitsNarrowRightScreen()=>Assert.Equal(new double[]{775,1000,1920,0},WindowGeometry.FitOverlay(1200,1200,1900,-50,1920,0,775,1000));
    [Fact]public void SavedPositionOnLeftScreenMovesToRight()=>Assert.Equal(new double[]{440,760,1920,100},WindowGeometry.FitOverlay(440,760,100,100,1920,0,2560,1400));
    [Fact]public void RightScreenMayHaveNegativeDesktopCoordinates()=>Assert.Equal(new double[]{850,760,-1000,-100},WindowGeometry.FitOverlay(850,760,-1300,-100,-1000,-200,1000,1400));
    [Fact]public void TaskbarAndVerticalMonitorOffsetAreRespected()=>Assert.Equal(new double[]{850,760,2770,300},WindowGeometry.FitOverlay(850,760,3000,0,1920,300,1700,900));
    [Fact]public void BoundsConvertedAt125PercentDpiRemainInsideRightScreen()
    {
        var fitted=WindowGeometry.FitOverlay(850,760,1100,48,1920/1.25,0,2560/1.25,1400/1.25);
        Assert.Equal(1920,fitted[2]*1.25);Assert.True((fitted[2]+fitted[0])*1.25<=4480);
    }
    [Fact]public void TinyWorkAreaNeverProducesInvalidClampRange()=>Assert.Equal(new double[]{300,400,10,20},WindowGeometry.FitOverlay(850,760,0,0,10,20,300,400));
}
