using System.Runtime.InteropServices;
using System.Windows;

namespace FishaoCompanion.App;
internal static class OverlayDisplay
{
    internal static Rect[] WorkAreasPixels()
    {
        var monitors=new List<Rect>();
        EnumDisplayMonitors(0,0,(nint monitor,nint dc,ref NativeRect bounds,nint data)=>{var info=new MonitorInfo{Size=Marshal.SizeOf<MonitorInfo>()};if(GetMonitorInfo(monitor,ref info))monitors.Add(Convert(info.Work));return true;},0);
        return monitors.Count>0?monitors.ToArray():[SystemParameters.WorkArea];
    }
    internal static Rect DefaultWorkAreaPixels()=>WorkAreasPixels().OrderByDescending(r=>r.Left).First();
    private static Rect MonitorWork(nint monitor)
    {
        var info=new MonitorInfo{Size=Marshal.SizeOf<MonitorInfo>()};return monitor!=0&&GetMonitorInfo(monitor,ref info)?Convert(info.Work):DefaultWorkAreaPixels();
    }
    internal static double Scale(nint window)=>window==0?1:Math.Max(1,GetDpiForWindow(window)/96d);
    internal static Rect WorkAreaPixels(nint window)=>window==0?DefaultWorkAreaPixels():MonitorWork(MonitorFromWindow(window,2));
    internal static Rect WorkArea(nint window)=>ToLogical(WorkAreaPixels(window),Scale(window));
    internal static Rect WorkAreaAt(nint window,double left,double top)
    {
        double scale=Scale(window);
        if(!double.IsFinite(left)||!double.IsFinite(top))return ToLogical(DefaultWorkAreaPixels(),scale);
        return ToLogical(MonitorWork(MonitorFromPoint(new Point{X=(int)Math.Round(left*scale),Y=(int)Math.Round(top*scale)},2)),scale);
    }
    internal static Rect ToLogical(Rect rect,double scale)=>new(rect.Left/scale,rect.Top/scale,rect.Width/scale,rect.Height/scale);
    internal static void MoveToPixels(nint window,double x,double y)=>SetWindowPos(window,0,(int)Math.Round(x),(int)Math.Round(y),0,0,1|4|16);
    private static Rect Convert(NativeRect rect)=>new(rect.Left,rect.Top,rect.Right-rect.Left,rect.Bottom-rect.Top);
    internal static Rect WindowBoundsPixels(nint window)=>GetWindowRect(window,out var rect)?Convert(rect):Rect.Empty;
    [StructLayout(LayoutKind.Sequential)]private struct Point{public int X,Y;}
    [StructLayout(LayoutKind.Sequential)]private struct NativeRect{public int Left,Top,Right,Bottom;}
    [StructLayout(LayoutKind.Sequential)]private struct MonitorInfo{public int Size;public NativeRect Bounds,Work;public uint Flags;}
    private delegate bool MonitorCallback(nint monitor,nint dc,ref NativeRect bounds,nint data);
    [DllImport("user32.dll")]private static extern bool EnumDisplayMonitors(nint dc,nint clip,MonitorCallback callback,nint data);
    [DllImport("user32.dll",EntryPoint="GetMonitorInfoW")]private static extern bool GetMonitorInfo(nint monitor,ref MonitorInfo info);
    [DllImport("user32.dll")]private static extern uint GetDpiForWindow(nint window);
    [DllImport("user32.dll")]private static extern bool GetWindowRect(nint window,out NativeRect rect);
    [DllImport("user32.dll")]private static extern nint MonitorFromWindow(nint window,uint flags);
    [DllImport("user32.dll")]private static extern nint MonitorFromPoint(Point point,uint flags);
    [DllImport("user32.dll")]private static extern bool SetWindowPos(nint window,nint after,int x,int y,int width,int height,uint flags);
}
