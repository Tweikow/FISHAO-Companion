using System.Runtime.InteropServices;

namespace FishaoCompanion.App;

internal static partial class GameVisualCapture
{
    [StructLayout(LayoutKind.Sequential)]private struct LevelPoint { public int X,Y; }
    [DllImport("user32.dll")]private static extern bool ClientToScreen(nint window,ref LevelPoint point);
    [DllImport("user32.dll",EntryPoint="GetWindowRect")]private static extern bool GetLevelWindowRect(nint window,out Rect rect);
    internal static bool LevelHudContext(CapturedPixels frame,nint overlay)
    {
        var geometry=ClientGeometry(frame.Window);
        if(FindGame()!=frame.Window||geometry==null||geometry.Value!=(frame.ClientWidth,frame.ClientHeight,frame.Dpi)||IsIconic(frame.Window))return false;
        if(!IsForegroundGame(frame.Window)&&(overlay==0||ForegroundRoot!=overlay))return false;
        var origin=new LevelPoint{X=frame.ClientX,Y=frame.ClientY};
        if(!ClientToScreen(frame.Window,ref origin))return false;
        bool clear=true;
        EnumWindows((window,_)=>{
            if(window==frame.Window)return false;
            if(IsWindowVisible(window)&&!IsIconic(window)&&GetLevelWindowRect(window,out var rect)&&
                rect.Right>origin.X&&rect.Left<origin.X+frame.Width&&rect.Bottom>origin.Y&&rect.Top<origin.Y+frame.Height){clear=false;return false;}
            return true;
        },0);
        return clear;
    }
    internal static (int X,int Width,int Height)? LevelHudBounds(int clientWidth,int clientHeight,double dpi)
    {
        if(clientWidth<300||clientHeight<40||!double.IsFinite(dpi)||dpi<96||dpi>384)return null;
        int width=Math.Min(clientWidth,(int)Math.Min(1300,Math.Ceiling(500*dpi/96))),height=Math.Min((int)(100*dpi/96),clientHeight);
        // FISHAO Reborn places the XP badge just to the right of the
        // horizontal centre of the client, not at the right window edge.
        // Leave room on the left for the star and on the right for XP.
        int x=Math.Clamp(clientWidth/2-(int)Math.Ceiling(100*dpi/96),0,clientWidth-width);
        return (x,width,height);
    }
    internal static CapturedPixels? CaptureLevelHud(nint game,nint overlay)
    {
        if(game==0||ClientGeometry(game) is not {} geometry)return null;
        // Physical client pixels; keep the central HUD, never the desktop or a DPI-scaled WPF rectangle.
        if(LevelHudBounds(geometry.Width,geometry.Height,geometry.Dpi) is not {} bounds)return null;
        int width=bounds.Width,height=bounds.Height;
        var context=new CapturedPixels([],width,height,bounds.X,0,game,geometry.Width,geometry.Height,geometry.Dpi,System.Diagnostics.Stopwatch.GetTimestamp());
        if(!LevelHudContext(context,overlay))return null;
        nint source=GetDC(game),destination=0,bitmap=0,old=0;
        if(source==0)return null;
        try{
            destination=CreateCompatibleDC(source);
            var info=new BitmapInfo{Header=new BitmapHeader{Size=(uint)Marshal.SizeOf<BitmapHeader>(),Width=width,Height=-height,Planes=1,BitCount=32}};
            bitmap=CreateDIBSection(destination,ref info,0,out var pixels,0,0);
            if(destination==0||bitmap==0)return null;
            old=SelectObject(destination,bitmap);
            if(!BitBlt(destination,0,0,width,height,source,context.ClientX,0,0x00CC0020)||!LevelHudContext(context,overlay))return null;
            var data=new byte[width*height*4];Marshal.Copy(pixels,data,0,data.Length);
            for(int i=3;i<data.Length;i+=4)data[i]=255;
            return context with {Bgra=data};
        }finally{if(old!=0)SelectObject(destination,old);if(bitmap!=0)DeleteObject(bitmap);if(destination!=0)DeleteDC(destination);ReleaseDC(game,source);}
    }
}
