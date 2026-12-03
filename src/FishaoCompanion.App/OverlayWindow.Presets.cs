using FishaoCompanion.Core;

namespace FishaoCompanion.App;

public partial class OverlayWindow
{
    internal OverlayLayoutPreset[] CustomPresets=>model.Store.Get("overlay-custom-presets-v1",Array.Empty<OverlayLayoutPreset>()).Where(p=>p is not null&&p.Valid).ToArray();
    internal OverlayLayoutPreset? PreviousCustomPreset=>model.Store.Get<OverlayLayoutPreset?>("overlay-custom-preset-previous-v1",null) is {Valid:true} preset?preset:null;
    internal OverlayLayoutPreset[] BuiltInCustomPresets=>[OverlayLayoutPresets.Panel(CurrentWorkArea.Width,CurrentWorkArea.Height),OverlayLayoutPresets.Banner(CurrentWorkArea.Width,CurrentWorkArea.Height)];
    private OverlayLayoutPreset CaptureCustomPreset(string name)
    {
        var bounds=CustomHome?CurrentBounds():customGeometry??HomeBounds("custom");return new(name,bounds[0],bounds[1],customDashboard.Layout,ScaleSlider.Value,PortraitSizeSlider.Value);
    }
    internal void SaveCustomPreset(string name)
    {
        model.Store.Set("overlay-custom-presets-v1",OverlayLayoutPresets.Save(CustomPresets,CaptureCustomPreset(name)));
    }
    internal void DeleteCustomPreset(string name)=>model.Store.Set("overlay-custom-presets-v1",CustomPresets.Where(p=>!p.Name.Equals(name,StringComparison.OrdinalIgnoreCase)).ToArray());
    internal void LoadCustomPreset(OverlayLayoutPreset preset)
    {
        if(!preset.Valid)throw new ArgumentException("Disposition invalide.");
        if(!CustomHome)throw new InvalidOperationException("Ouvrez l’éditeur personnalisé pour charger une disposition.");
        model.Store.Set("overlay-custom-preset-previous-v1",CaptureCustomPreset("Disposition précédente"));
        customDashboard.LoadLayout(preset.Widgets);
        ScaleSlider.Value=preset.Scale;PortraitSizeSlider.Value=preset.PortraitSize;
        // Keep the current monitor/position; only the saved size is fitted to its work area.
        SetDisplayBounds(preset.Width,preset.Height,Left,Top);PersistViewGeometry();UpdateBannerScale();
    }
}
