namespace FishaoCompanion.Core;

public sealed record OverlayLayoutPreset(string Name,double Width,double Height,OverlayWidget[] Widgets,double Scale=100,double PortraitSize=100)
{
    public bool Valid=>!string.IsNullOrWhiteSpace(Name)&&Name.Trim().Length<=64&&
        double.IsFinite(Width)&&double.IsFinite(Height)&&Width>0&&Height>0&&
        Scale is >=60 and <=150&&PortraitSize is >=50 and <=160&&
        Widgets is {Length:>0}&&Widgets.All(w=>w is not null&&w.Valid)&&Widgets.Select(w=>w.Id).Distinct().Count()==Widgets.Length;
}

public static class OverlayLayoutPresets
{
    public static OverlayLayoutPreset[] Save(IEnumerable<OverlayLayoutPreset> saved,OverlayLayoutPreset preset)
    {
        if(!preset.Valid)throw new ArgumentException("Nom ou disposition invalide.");
        string name=preset.Name.Trim();
        return saved.Where(p=>p.Valid&&!p.Name.Equals(name,StringComparison.OrdinalIgnoreCase))
            .Append(preset with{Name=name,Widgets=preset.Widgets.ToArray()}).OrderBy(p=>p.Name,StringComparer.OrdinalIgnoreCase).ToArray();
    }
    public static OverlayLayoutPreset Panel(double screenWidth,double screenHeight)
    {
        var size=OverlayPresentation.Home(screenWidth,screenHeight,"panel");
        return new("Panneau · modèle",size.Width,size.Height,OverlayWidgetDefaults.Create());
    }
    public static OverlayLayoutPreset Banner(double screenWidth,double screenHeight)
    {
        var size=OverlayPresentation.Home(screenWidth,screenHeight,"banner");
        var positions=new[]{("portrait",0d,.1),("identity",.1,.25),("price",.35,.13),("history",.48,.18),("zone",.66,.16),("today",.82,.18)};
        var widgets=OverlayWidgetDefaults.Create().Select(w=>{
            var place=Array.FindIndex(positions,p=>p.Item1==w.Id);
            return place<0?w with{Visible=false}:w with{X=positions[place].Item2,Y=0,Width=positions[place].Item3,Height=1,Visible=true,Background=0};
        }).ToArray();
        return new("Bannière · modèle",size.Width,Math.Min(screenHeight,150),widgets);
    }
}
