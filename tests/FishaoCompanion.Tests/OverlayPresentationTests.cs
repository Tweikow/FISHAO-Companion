using FishaoCompanion.Core;
using Xunit;

namespace FishaoCompanion.Tests;
public class OverlayPresentationTests
{
    [Theory][InlineData(320,430,1920,1040,320,430)][InlineData(650,120,1280,720,650,120)][InlineData(1000,800,800,600,750,600)][InlineData(900,200,600,700,600,133.3333333333)]
    public void MovingHomeKeepsItsSizeOrShrinksProportionally(double width,double height,double screenWidth,double screenHeight,double expectedWidth,double expectedHeight)
    {
        var moved=OverlayPresentation.FitHome(width,height,-500,3000,-1920,0,screenWidth,screenHeight);
        Assert.Equal(expectedWidth,moved[0],7);Assert.Equal(expectedHeight,moved[1],7);Assert.Equal(width/height,moved[0]/moved[1],7);
        Assert.InRange(moved[2],-1920,-1920+screenWidth-moved[0]);Assert.InRange(moved[3],0,screenHeight-moved[1]);
    }
    [Fact]public void RemovedHomeControlsAreNotReintroducedByTheDefaults()
    {
        var ids=OverlayWidgetDefaults.Create().Select(x=>x.Id).ToArray();
        foreach(string id in new[]{"actions","recommendation","button-correct","button-tools","history-count"})Assert.DoesNotContain(id,ids);
    }
    [Theory][InlineData(1920,1040)][InlineData(1536,832)][InlineData(1280,720)][InlineData(3440,1392)][InlineData(800,600)]
    public void DefaultsLeaveRoomForTheGame(double width,double height)
    {
        var home=OverlayPresentation.Home(width,height,"panel");Assert.InRange(home.Width,1,width);Assert.InRange(home.Height,1,height);Assert.True(home.Height<=430);Assert.True(home.Width<=380);
        var banner=OverlayPresentation.Home(width,height,"banner");Assert.InRange(banner.Width,1,width);Assert.InRange(banner.Height,1,94);
        var page=OverlayPresentation.Page(width,height);Assert.InRange(page.Width,1,width);Assert.InRange(page.Height,1,height);
    }
    [Fact]public void FullHdHomeIsAboutHalfThePreviousHeight(){var size=OverlayPresentation.Home(1920,1040,"panel");Assert.InRange(size.Height,350,400);Assert.InRange(size.Width,320,350);}
    [Fact]public void LargerScreensDoNotCauseProportionallyHugeOverlays(){var size=OverlayPresentation.Home(7680,4320,"panel");Assert.Equal(380,size.Width);Assert.Equal(430,size.Height);}
    [Fact]public void CustomLayoutKeepsIndependentFieldsAndAllowsOverlapsAndOffCanvasPositions(){var layout=OverlayWidgetDefaults.Create();Assert.Equal(layout.Length,layout.Select(x=>x.Id).Distinct().Count());Assert.Contains(layout,x=>x.Id=="portrait");Assert.Contains(layout,x=>x.Id=="stock");Assert.All(layout,x=>Assert.True(x.Valid));Assert.True((layout[0] with{X=-1,Y=2,Width=.001,Height=3}).Valid);}
    [Theory][InlineData(double.NaN,1)][InlineData(1,0)][InlineData(1,-1)]public void InvalidWidgetGeometryIsRejected(double x,double width){Assert.False(new OverlayWidget("name",x,0,width,1).Valid);}
    [Fact]public void LayoutSurvivesPersistenceIncludingVisibilityAndStyle(){var widget=new OverlayWidget("name",-.3,.2,.4,.5,false,1.3,"#FFE099",.7,12,"Center");Assert.Equal(widget,System.Text.Json.JsonSerializer.Deserialize<OverlayWidget>(System.Text.Json.JsonSerializer.Serialize(widget)));}
}
