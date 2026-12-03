namespace FishaoCompanion.Core;

public static class WindowGeometry
{
    public static double[] FitOverlay(double width,double height,double left,double top,double workLeft,double workTop,double workWidth,double workHeight,double minWidth=350,double minHeight=440)
    {
        if(!double.IsFinite(workLeft)||!double.IsFinite(workTop)||!double.IsFinite(workWidth)||!double.IsFinite(workHeight)||workWidth<=0||workHeight<=0)throw new ArgumentException("Zone d’écran invalide.");
        var safe=new[]{double.IsFinite(width)&&width>0?width:440,double.IsFinite(height)&&height>0?height:760,double.IsFinite(left)?left:0,double.IsFinite(top)?top:0};
        width=Math.Clamp(safe[0],Math.Min(minWidth,workWidth),workWidth);height=Math.Clamp(safe[1],Math.Min(minHeight,workHeight),workHeight);
        return [width,height,Math.Clamp(safe[2],workLeft,workLeft+workWidth-width),Math.Clamp(safe[3],workTop,workTop+workHeight-height)];
    }
    public static double[] ForOverlayPersistence(double width,double height,double left,double top) =>
    [double.IsFinite(width)&&width>=350?width:440,
     double.IsFinite(height)&&height>=440?height:760,
     double.IsFinite(left)?left:0,
     double.IsFinite(top)?top:0];
    public static double[] ForPersistence(double width,double height,double left,double top) =>
    [double.IsFinite(width)&&width>=560?width:1220,
     double.IsFinite(height)&&height>=560?height:850,
     double.IsFinite(left)?left:0,
     double.IsFinite(top)?top:0];
}
