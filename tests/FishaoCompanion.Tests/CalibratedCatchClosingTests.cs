using FishaoCompanion.Core;
using Xunit;
namespace FishaoCompanion.Tests;
public class CalibratedCatchClosingTests
{
    [Fact]public void ZeroDelayCanCloseOnlyAnActiveEnabledScopedAppearance(){var timer=new PopupCloseSchedule();Assert.False(timer.Due(TimeSpan.Zero,true,true,true,0,0));timer.Start(TimeSpan.Zero,0);Assert.True(timer.Due(TimeSpan.Zero,true,true,true,0,0));timer.Sent();Assert.False(timer.Due(TimeSpan.Zero,true,true,true,0,0));}
    [Fact]public void ClosingIsDueAt300MillisecondsWithoutAnyRecognitionOrSaving(){var timer=new PopupCloseSchedule();timer.Start(TimeSpan.Zero,0);Assert.False(timer.Due(TimeSpan.FromMilliseconds(299),true,true,true,0));Assert.True(timer.Due(TimeSpan.FromMilliseconds(300),true,true,true,0));}
    [Fact]public void OneClickPerAppearance(){var timer=new PopupCloseSchedule();timer.Start(TimeSpan.Zero,0);timer.Sent();Assert.False(timer.Due(TimeSpan.FromSeconds(1),true,true,true,0));timer.Disappeared();timer.Start(TimeSpan.FromSeconds(2),0);Assert.True(timer.Due(TimeSpan.FromMilliseconds(2300),true,true,true,0));}
    [Fact]public void ManuallyClosedPopupCancelsItsPendingClick(){var timer=new PopupCloseSchedule();timer.Start(TimeSpan.Zero,0);timer.Disappeared();Assert.False(timer.Due(TimeSpan.FromMilliseconds(300),true,true,true,0));}
    [Theory][InlineData(false,true,true)][InlineData(true,false,true)][InlineData(true,true,false)]
    public void PointAndInputScopeAreRequired(bool enabled,bool foreground,bool calibrated){var timer=new PopupCloseSchedule();timer.Start(TimeSpan.Zero,0);Assert.False(timer.Due(TimeSpan.FromMilliseconds(300),enabled,foreground,calibrated,0));}
    [Fact]public void CalibrationClickCannotBeFollowedByAnAutomaticSecondClick(){var timer=new PopupCloseSchedule();timer.Start(TimeSpan.Zero,1);Assert.False(timer.Due(TimeSpan.FromSeconds(1),true,true,true,2));timer.Start(TimeSpan.FromSeconds(2),2);Assert.True(timer.Due(TimeSpan.FromMilliseconds(2300),true,true,true,2));}
    [Fact]public void CalibratedPointFollowsClientCenterOnResize(){var p=CatchClickCalibration.FromClientPoint(2022,460,3440,1370,96,true);Assert.Equal((2022,460),p.ClientPoint(3440,1370,96));Assert.Equal((1262,315),p.ClientPoint(1920,1080,96));}
    [Fact]public void CalibratedPointUsesTheNewDpi(){var p=CatchClickCalibration.FromClientPoint(2022,460,3440,1370,96,true);Assert.Equal((2173,348),p.ClientPoint(3440,1370,144));}
    [Fact]public void InvalidOrOutOfBoundsCalibrationIsRejected(){Assert.Null(new CatchClickCalibration(double.NaN,0,1000,700,96).ClientPoint(1000,700,96));var p=CatchClickCalibration.FromClientPoint(2022,460,3440,1370,96);Assert.Null(p.ClientPoint(300,200,96));}
    [Fact]public void CalibrationSurvivesPersistence(){var p=CatchClickCalibration.FromClientPoint(2022,460,3440,1370,96,true);var loaded=System.Text.Json.JsonSerializer.Deserialize<CatchClickCalibration>(System.Text.Json.JsonSerializer.Serialize(p))!;Assert.True(loaded.Manual);Assert.Equal(p.ClientPoint(1920,1080,120),loaded.ClientPoint(1920,1080,120));}
}
