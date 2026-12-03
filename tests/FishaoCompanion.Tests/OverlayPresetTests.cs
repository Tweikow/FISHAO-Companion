using System.Text.Json;
using FishaoCompanion.Core;
using Xunit;

namespace FishaoCompanion.Tests;

public class OverlayPresetTests
{
    [Fact]public void NamedLayoutsKeepIndependentGeometryAndStylesAcrossSerialization()
    {
        var panel=OverlayLayoutPresets.Panel(1920,1040) with{Name="Mon panneau"};
        panel.Widgets[0]=panel.Widgets[0] with{X=.12,Y=.23,Width=.41,Height=.32,Color="#FFEEDD",Bold=true,FontFamily="Arial",TextScale=1.4};
        var banner=OverlayLayoutPresets.Banner(1920,1040) with{Name="Ma bannière"};
        var saved=OverlayLayoutPresets.Save(OverlayLayoutPresets.Save([],panel),banner);
        var restored=JsonSerializer.Deserialize<OverlayLayoutPreset[]>(JsonSerializer.Serialize(saved))!;
        Assert.Equal(2,restored.Length);Assert.Equal(panel.Widgets,restored.Single(p=>p.Name==panel.Name).Widgets);
        Assert.Equal(panel.Width,restored.Single(p=>p.Name==panel.Name).Width);Assert.Equal(banner.Height,restored.Single(p=>p.Name==banner.Name).Height);
        Assert.NotEqual(panel.Widgets,restored.Single(p=>p.Name==banner.Name).Widgets);
    }
    [Fact]public void ReplacementUsesTrimmedCaseInsensitiveNameAndKeepsOtherPresets()
    {
        var first=OverlayLayoutPresets.Panel(1920,1040) with{Name="Panneau"};
        var other=first with{Name="Autre"};var changed=first with{Name="  PANNEAU  ",Width=220};
        var saved=OverlayLayoutPresets.Save([first,other],changed);
        Assert.Equal(2,saved.Length);Assert.Equal(220,saved.Single(p=>p.Name=="PANNEAU").Width);Assert.Contains(other,saved);
        changed.Widgets[0]=changed.Widgets[0] with{X=.9};Assert.NotEqual(changed.Widgets[0],saved.Single(p=>p.Name=="PANNEAU").Widgets[0]);
    }
    [Theory][InlineData(1920,1040)][InlineData(1280,720)][InlineData(800,600)]
    public void BuiltInsFitMonitorAndDoNotReintroduceRemovedControls(double width,double height)
    {
        foreach(var preset in new[]{OverlayLayoutPresets.Panel(width,height),OverlayLayoutPresets.Banner(width,height)}){
            Assert.True(preset.Valid);Assert.InRange(preset.Width,1,width);Assert.InRange(preset.Height,1,height);Assert.Equal(31,preset.Widgets.Length);
            Assert.DoesNotContain(preset.Widgets,w=>w.Id=="history-count"||w.Id=="actions");
        }
        var banner=OverlayLayoutPresets.Banner(width,height);Assert.Equal(6,banner.Widgets.Count(w=>w.Visible));Assert.All(banner.Widgets.Where(w=>w.Visible),w=>Assert.Equal(1,w.Height));
    }
    [Theory][InlineData(0,100)][InlineData(double.NaN,100)][InlineData(100,double.PositiveInfinity)]
    public void InvalidDimensionsAreRejected(double width,double height)=>Assert.Throws<ArgumentException>(()=>OverlayLayoutPresets.Save([],new("Test",width,height,OverlayWidgetDefaults.Create())));
    [Fact]public void EmptyNamesAndDuplicateWidgetsAreRejected()
    {
        var preset=OverlayLayoutPresets.Panel(1920,1040);
        Assert.False((preset with{Name=" "}).Valid);Assert.False((preset with{Name=new string('a',65)}).Valid);Assert.False((preset with{Widgets=[preset.Widgets[0],preset.Widgets[0]]}).Valid);
    }
}
