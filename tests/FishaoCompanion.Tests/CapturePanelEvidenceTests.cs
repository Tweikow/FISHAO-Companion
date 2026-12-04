using FishaoCompanion.Core;
using FishaoCompanion.Infrastructure;
using Xunit;

namespace FishaoCompanion.Tests;

public class CapturePanelEvidenceTests
{
    [Theory][InlineData("ADVENT CALENDAR\nDAY 3\nNext present in 08:27:07")][InlineData("DAY 3\nOpened 3 of 24")][InlineData("ADVENT CALENDAR\nFinish each day's task, then open its present!")]
    public void CalendarNeedsCoherentIndependentLabels(string text)=>Assert.True(CapturePanelEvidence.IsAdventCalendar(text));
    [Theory][InlineData("ADVENT CALENDAR")][InlineData("DAY 3")][InlineData("Bluegill CAUGHT! 15 cm")][InlineData("Unreadable title")]
    public void ASingleLabelOrAnUnknownTitleIsNotProofOfACalendar(string text)=>Assert.False(CapturePanelEvidence.IsAdventCalendar(text));
    [Fact]public void RejectingAQueuedCalendarPreservesPixelsAndOtherPendingCatches()
    {
        var inbox=new CatchCaptureInbox(Path.Combine(Path.GetTempPath(),"FishaoReject-"+Guid.NewGuid().ToString("N")));
        CatchCaptureBatch B()=>new(Guid.NewGuid().ToString("N"),DateTimeOffset.UtcNow,[new(new byte[24],3,2)]);
        var calendar=B();var fish=B();inbox.Save(calendar);inbox.Save(fish);
        var original=File.ReadAllBytes(Path.Combine(inbox.Root,calendar.Id+".fcp"));inbox.RejectPanel(calendar.Id);
        Assert.Equal([fish.Id],inbox.Pending());Assert.Equal(fish.Frames[0].Bgra,inbox.Load(fish.Id).Frames[0].Bgra);
        Assert.Equal(original,File.ReadAllBytes(Path.Combine(inbox.Root,"rejected-panels",calendar.Id+".fcp")));
    }
}
