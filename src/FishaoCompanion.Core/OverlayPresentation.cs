namespace FishaoCompanion.Core;

public static class OverlayPresentation
{
    public static double[] FitHome(double width,double height,double left,double top,double workLeft,double workTop,double workWidth,double workHeight)
    {
        double scale=double.IsFinite(width)&&double.IsFinite(height)&&width>0&&height>0?Math.Min(1,Math.Min(workWidth/width,workHeight/height)):1;
        return WindowGeometry.FitOverlay(width*scale,height*scale,left,top,workLeft,workTop,workWidth,workHeight,1,1);
    }
    public static (double Width,double Height) Home(double width,double height,string mode)=>mode switch {
        "banner"=>(Math.Min(width,Math.Clamp(width*.42,520,960)),Math.Min(height,94)),
        "custom"=>(Math.Min(width,Math.Clamp(width*.24,360,560)),Math.Min(height,Math.Clamp(height*.36,280,420))),
        _=>(Math.Min(width,Math.Clamp(width*.18,290,380)),Math.Min(height,Math.Clamp(height*.37,310,430)))
    };
    public static (double Width,double Height) Page(double width,double height)=>(Math.Min(width,Math.Clamp(width*.46,720,1100)),Math.Min(height,Math.Clamp(height*.68,560,800)));
}

public sealed record OverlayWidget(string Id,double X,double Y,double Width,double Height,bool Visible=true,double TextScale=1,string? Color=null,double Background=.25,int Layer=0,string Alignment="Left",string FontFamily="Segoe UI",bool Bold=false,string? BackgroundColor=null)
{
    public bool Valid=>new[]{X,Y,Width,Height,TextScale,Background}.All(double.IsFinite)&&Width>0&&Height>0&&TextScale>0&&Background is >=0 and <=1;
}

public static class OverlayWidgetDefaults
{
    // Positions are fractions of the content surface, independent of screen, window size and DPI.
    public static OverlayWidget[] Create()=>[
        new("portrait",0,0,.2,.25),new("identity",.23,0,.77,.25),
        new("price",0,.29,.48,.28),new("history",.52,.29,.48,.28),
        new("zone",0,.62,.48,.38),new("today",.52,.62,.48,.38),
        new("name",.2,0,.7,.15,false),new("stars",.2,.15,.3,.1,false),
        new("size",.2,.25,.7,.1,false),new("owned",.2,.35,.7,.1,false),
        new("origin",0,.45,1,.1,false),new("value",0,.55,.5,.2,false),
        new("change",.5,.55,.5,.2,false),new("minimum",0,.75,.32,.1,false),
        new("mean",.34,.75,.32,.1,false),new("maximum",.68,.75,.32,.1,false),
        new("stock",0,.88,.5,.1,false),new("status",0,.9,1,.1,false),
        new("navigation",0,0,1,.13,false),new("title",0,0,.5,.1,false),
        new("zone-count",0,0,.3,.2,false),new("zone-value",.3,0,.4,.2,false),new("zone-species",.7,0,.3,.2,false),
        new("today-count",0,.2,.3,.2,false),new("today-value",.3,.2,.4,.2,false),new("today-species",.7,.2,.3,.2,false),
        new("price-age",0,.4,1,.1,false),
        new("button-inventory",0,0,.32,.1,false),new("button-market",.34,0,.32,.1,false),new("button-farm",.68,0,.32,.1,false),
        new("button-zone-reset",.8,.5,.2,.1,false)
    ];
}
