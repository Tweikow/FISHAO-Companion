using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Text;

namespace FishaoCompanion.App;

internal record CapturedPixels(byte[] Bgra,int Width,int Height,int ClientX=0,int ClientY=0,nint Window=0,int ClientWidth=0,int ClientHeight=0,double Dpi=96,long AcquiredAt=0);
internal static partial class GameVisualCapture
{
    public static nint FindGame()
    {
        var candidates=new List<nint>();
        EnumWindows((hwnd,_)=>{
            if(!IsWindowVisible(hwnd))return true;
            var title=new StringBuilder(256);GetWindowText(hwnd,title,title.Capacity);
            if(!title.ToString().StartsWith("FISHAO",StringComparison.OrdinalIgnoreCase)||title.ToString().Contains("Companion",StringComparison.OrdinalIgnoreCase))return true;
            GetWindowThreadProcessId(hwnd,out uint id);
            try{using var process=Process.GetProcessById((int)id);if(process.ProcessName.Equals("FishaoGame",StringComparison.OrdinalIgnoreCase))candidates.Add(hwnd);}catch(ArgumentException){/* Window closed during enumeration. */}
            return true;
        },0);
        return candidates.Count==1?candidates[0]:0;
    }
    public static (int Width,int Height,double Dpi)? ClientGeometry(nint window)
    {
        if(window==0||!GetClientRect(window,out var rect)||rect.Right<=0||rect.Bottom<=0)return null;
        uint dpi=GetDpiForWindow(window);return dpi==0?null:(rect.Right,rect.Bottom,dpi);
    }
    // Releasing an already held key must still reach the original game if a
    // second game makes FindGame ambiguous. Never use this to authorize a down.
    public static bool IsGameWindow(nint window)
    {
        if(window==0)return false;var title=new StringBuilder(256);GetWindowText(window,title,title.Capacity);
        if(!title.ToString().StartsWith("FISHAO",StringComparison.OrdinalIgnoreCase)||title.ToString().Contains("Companion",StringComparison.OrdinalIgnoreCase))return false;
        GetWindowThreadProcessId(window,out uint id);
        try{using var process=Process.GetProcessById((int)id);return process.ProcessName.Equals("FishaoGame",StringComparison.OrdinalIgnoreCase);}catch(ArgumentException){return false;}
    }
    public static bool ReturnToGame(nint window)=>window!=0&&FindGame()==window&&SetForegroundWindow(window);
    internal static nint ForegroundRoot=>GetAncestor(GetForegroundWindow(),2);
    public static bool IsForegroundGame(nint window)=>window!=0&&!IsIconic(window)&&ForegroundRoot==window;
    public static CapturedPixels? CaptureResultRegion(nint window)=>CaptureRegion(window,false);
    public static CapturedPixels? CaptureHudRegion(nint window)=>CaptureRegion(window,true);
    public static CapturedPixels? CaptureGameRegion(nint window)=>CaptureRegion(window,false,true);
    private static CapturedPixels? CaptureRegion(nint window,bool hud,bool full=false)
    {
        if(!IsForegroundGame(window)||!GetClientRect(window,out var client))return null;
        double scale=Math.Max(1,GetDpiForWindow(window)/96d);
        if(full&&(client.Right>6000||client.Bottom>4000))return null;
        int width=full?client.Right:hud?Math.Min(client.Right,4000):Math.Min(client.Right,(int)(1000*scale)),height=full?client.Bottom:Math.Min(client.Bottom,(int)((hud?100:700)*scale));
        if(width<300||height<(hud?40:200))return null;
        // Calibrated from the user's actual capture panel. The game reserves a 52px right toolbar.
        int x=full?0:Math.Clamp((client.Right-width)/2-(int)(26*scale),0,client.Right-width),y=full||hud?0:Math.Max(0,(client.Bottom-height)/2);
        nint source=GetDC(window);if(source==0)throw new InvalidOperationException("La fenêtre du jeu ne fournit pas d'image.");
        nint destination=0,bitmap=0,old=0;
        try{
            destination=CreateCompatibleDC(source);
            var info=new BitmapInfo{Header=new BitmapHeader{Size=(uint)Marshal.SizeOf<BitmapHeader>(),Width=width,Height=-height,Planes=1,BitCount=32}};
            bitmap=CreateDIBSection(destination,ref info,0,out var pixels,0,0);
            if(destination==0||bitmap==0)throw new InvalidOperationException("Impossible d'allouer l'image de reconnaissance.");
            old=SelectObject(destination,bitmap);
            // SRCCOPY only: no CAPTUREBLT, no desktop DC, no other application capture.
            if(!BitBlt(destination,0,0,width,height,source,x,y,0x00CC0020))throw new InvalidOperationException("Capture visuelle du jeu indisponible.");
            if(!IsForegroundGame(window))return null;
            var data=new byte[checked(width*height*4)];Marshal.Copy(pixels,data,0,data.Length);
            for(int i=3;i<data.Length;i+=4)data[i]=255;
            return new(data,width,height,x,y,window,client.Right,client.Bottom,GetDpiForWindow(window));
        }finally{if(old!=0)SelectObject(destination,old);if(bitmap!=0)DeleteObject(bitmap);if(destination!=0)DeleteDC(destination);ReleaseDC(window,source);}
    }
    private delegate bool EnumCallback(nint window,nint param);
    [StructLayout(LayoutKind.Sequential)]private struct Rect{public int Left,Top,Right,Bottom;}
    [StructLayout(LayoutKind.Sequential)]private struct BitmapHeader{public uint Size;public int Width,Height;public ushort Planes,BitCount;public uint Compression,SizeImage;public int XPels,YPels;public uint Used,Important;}
    [StructLayout(LayoutKind.Sequential)]private struct BitmapInfo{public BitmapHeader Header;public uint Colors;}
    [DllImport("user32.dll")]private static extern bool SetForegroundWindow(nint window);
    [DllImport("user32.dll")]private static extern bool EnumWindows(EnumCallback callback,nint param);
    [DllImport("user32.dll")]private static extern bool IsWindowVisible(nint window);
    [DllImport("user32.dll")]private static extern bool IsIconic(nint window);
    [DllImport("user32.dll")]private static extern nint GetForegroundWindow();
    [DllImport("user32.dll")]private static extern nint GetAncestor(nint window,uint flags);
    [DllImport("user32.dll")]private static extern uint GetDpiForWindow(nint window);
    [DllImport("user32.dll",CharSet=CharSet.Unicode)]private static extern int GetWindowText(nint window,StringBuilder text,int count);
    [DllImport("user32.dll")]private static extern uint GetWindowThreadProcessId(nint window,out uint id);
    [DllImport("user32.dll")]private static extern bool GetClientRect(nint window,out Rect rect);
    [DllImport("user32.dll")]private static extern nint GetDC(nint window);
    [DllImport("user32.dll")]private static extern int ReleaseDC(nint window,nint dc);
    [DllImport("gdi32.dll")]private static extern nint CreateCompatibleDC(nint dc);
    [DllImport("gdi32.dll")]private static extern bool DeleteDC(nint dc);
    [DllImport("gdi32.dll")]private static extern bool DeleteObject(nint obj);
    [DllImport("gdi32.dll")]private static extern nint SelectObject(nint dc,nint obj);
    [DllImport("gdi32.dll")]private static extern nint CreateDIBSection(nint dc,ref BitmapInfo info,uint usage,out nint pixels,nint section,uint offset);
    [DllImport("gdi32.dll")]private static extern bool BitBlt(nint dest,int x,int y,int width,int height,nint source,int sx,int sy,uint operation);
}
