using FishaoCompanion.Core;
using Xunit;

namespace FishaoCompanion.Tests;
public class OverlayPersonalizationTests
{
    [Theory][InlineData(.1,99,100)][InlineData(.3,299,300)][InlineData(2,1999,2000)][InlineData(5,4999,5000)]
    public void ConfiguredDelayControlsClosing(double delay,int before,int due)
    {
        var schedule=new PopupCloseSchedule();schedule.Start(TimeSpan.Zero,0);
        Assert.False(schedule.Due(TimeSpan.FromMilliseconds(before),true,true,true,0,delay));
        Assert.True(schedule.Due(TimeSpan.FromMilliseconds(due),true,true,true,0,delay));
    }
    [Theory][InlineData(1920,1080,.6)][InlineData(1366,768,1)][InlineData(800,600,1.5)]
    public void BannerFitsItsMonitorWithoutThePanelMinimum(int width,int height,double scale)
    {
        var bounds=WindowGeometry.FitOverlay(1100*scale,165*scale,1900,1000,0,0,width,height,580*scale,125*scale);
        Assert.InRange(bounds[0],Math.Min(580*scale,width),width);Assert.True(bounds[1]<440*scale);
        Assert.True(bounds[2]+bounds[0]<=width);Assert.True(bounds[3]+bounds[1]<=height);
    }
    [Fact]public void ResetStatisticsDoesNotAlterHistoryAndIgnoresDelayedOlderCaptures()
    {
        var start=DateTimeOffset.UtcNow;
        Catch Make(string id,string fish,DateTimeOffset date,long? price)=>new(id,"session",fish,Variant.Normal,null,"","",date,price,0,null);
        var history=new[]{Make("old","one",start.AddSeconds(-1),90),Make("new","one",start,10),Make("unknown","two",start.AddSeconds(1),null)};
        var stats=OverlayStatistics.Since(history,start);
        Assert.Equal(2,stats.Count);Assert.Equal(10,stats.Value);Assert.Equal(2,stats.Species);Assert.Equal(1,stats.Unknown);Assert.StartsWith("≥ ",stats.ValueText);
        Assert.Equal(3,history.Length);Assert.Equal(0,OverlayStatistics.Since(history,start.AddMinutes(1)).Count);
    }
}
