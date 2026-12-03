using System.Runtime.InteropServices;
using FishaoCompanion.Core;
namespace FishaoCompanion.App;

// No image, OCR, fish name, size, XP or title enters this click path.
internal static class CatchPanelCloser
{
    internal static bool TryClick(nint game,CatchClickCalibration calibration,CancellationToken token,out string issue)
    {
        issue="Jeu hors premier plan";if(token.IsCancellationRequested||!GameVisualCapture.IsForegroundGame(game))return false;
        var geometry=GameVisualCapture.ClientGeometry(game);issue="Point de fermeture hors du jeu";
        if(geometry is not {} g||calibration.ClientPoint(g.Width,g.Height,g.Dpi) is not {} target)return false;
        var point=new Point{X=target.X,Y=target.Y};
        if(!ClientToScreen(game,ref point)||GetAncestor(WindowFromPoint(point),2)!=game){issue="Point masqué par une autre fenêtre";return false;}
        if(!GetCursorPos(out var previous)||!SetCursorPos(point.X,point.Y)){issue="Pointeur indisponible";return false;}
        try{
            if(token.IsCancellationRequested||!GameVisualCapture.IsForegroundGame(game)||GetAncestor(WindowFromPoint(point),2)!=game)return false;
            var down=new[]{new Input{Mouse=new MouseInput{Flags=2}}};var up=new[]{new Input{Mouse=new MouseInput{Flags=4}}};
            if(SendInput(1,down,Marshal.SizeOf<Input>())!=1){issue="Clic indisponible";return false;}
            bool released;try{Thread.Sleep(16);}finally{released=SendInput(1,up,Marshal.SizeOf<Input>())==1;}
            issue=released?"Clic envoyé":"Relâchement du clic indisponible";return released;
        }finally{if(GetCursorPos(out var current)&&current.X==point.X&&current.Y==point.Y)SetCursorPos(previous.X,previous.Y);}
    }
    [StructLayout(LayoutKind.Sequential)]private struct Point{public int X,Y;}
    [StructLayout(LayoutKind.Sequential)]private struct MouseInput{public int X,Y;public uint Data,Flags,Time;public nuint Extra;}
    [StructLayout(LayoutKind.Explicit)]private struct Input{[FieldOffset(0)]public uint Type;[FieldOffset(8)]public MouseInput Mouse;}
    [DllImport("user32.dll")]private static extern bool ClientToScreen(nint window,ref Point point);
    [DllImport("user32.dll")]private static extern nint WindowFromPoint(Point point);
    [DllImport("user32.dll")]private static extern nint GetAncestor(nint window,uint flags);
    [DllImport("user32.dll")]private static extern bool SetCursorPos(int x,int y);
    [DllImport("user32.dll")]private static extern bool GetCursorPos(out Point point);
    [DllImport("user32.dll")]private static extern uint SendInput(uint count,Input[] input,int size);
}
