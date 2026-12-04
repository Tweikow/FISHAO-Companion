using System.Runtime.InteropServices;
using FishaoCompanion.Core;
namespace FishaoCompanion.App;

// No image, OCR, fish name, size, XP or title enters this click path.
internal static class CatchPanelCloser
{
    private static void Timing(Action<string,long>? callback,string phase){try{callback?.Invoke(phase,System.Diagnostics.Stopwatch.GetTimestamp());}catch{/* Measurement must never prevent release. */}}
    // One directed down/up pair after a fresh positive capture-panel sample and
    // durable acquisition. No global keyboard state, pointer movement or QTE input.
    internal static bool TryEscape(nint game,CapturedPixels frame,CancellationToken token,out string issue,Action<string,long>? timing=null)
    {
        issue="Contexte de fermeture modifié";
        if(token.IsCancellationRequested||frame.AcquiredAt==0||System.Diagnostics.Stopwatch.GetElapsedTime(frame.AcquiredAt).TotalMilliseconds>100||game!=frame.Window||GameVisualCapture.FindGame()!=game||!GameVisualCapture.IsForegroundGame(game)||
            GameVisualCapture.ClientGeometry(game)!=(frame.ClientWidth,frame.ClientHeight,frame.Dpi))return false;
        if(!PostMessage(game,0x100,0x1b,(nint)0x00010001)){issue="Échap indisponible";return false;}
        Timing(timing,"EscapeDownQueued");
        // Release is directed to the original window even if focus changes.
        bool released=PostMessage(game,0x101,0x1b,unchecked((nint)0xC0010001));
        if(!released)released=PostMessage(game,0x101,0x1b,unchecked((nint)0xC0010001));
        Timing(timing,"EscapeUpQueued");
        issue=released?"Échap envoyé":"Relâchement Échap indisponible";return released;
    }
    [DllImport("user32.dll",EntryPoint="PostMessageW",SetLastError=true)]private static extern bool PostMessage(nint window,uint message,nint wParam,nint lParam);
    internal static bool TryClick(nint game,CatchClickCalibration calibration,CancellationToken token,out string issue,CapturedPixels? frame=null,Action<string,long>? timing=null)
    {
        issue="Jeu hors premier plan";if(token.IsCancellationRequested||GameVisualCapture.FindGame()!=game||!GameVisualCapture.IsForegroundGame(game))return false;
        if(frame!=null&&(frame.Window!=game||frame.AcquiredAt==0||System.Diagnostics.Stopwatch.GetElapsedTime(frame.AcquiredAt).TotalMilliseconds>100||GameVisualCapture.ClientGeometry(game)!=(frame.ClientWidth,frame.ClientHeight,frame.Dpi)))return false;
        var geometry=GameVisualCapture.ClientGeometry(game);issue="Point de fermeture hors du jeu";
        if(geometry is not {} g||calibration.ClientPoint(g.Width,g.Height,g.Dpi) is not {} target)return false;
        var point=new Point{X=target.X,Y=target.Y};
        if(!ClientToScreen(game,ref point)||GetAncestor(WindowFromPoint(point),2)!=game){issue="Point masqué par une autre fenêtre";return false;}
        if(!GetCursorPos(out var previous)||!SetCursorPos(point.X,point.Y)){issue="Pointeur indisponible";return false;}
        try{
            if(token.IsCancellationRequested||!GameVisualCapture.IsForegroundGame(game)||GetAncestor(WindowFromPoint(point),2)!=game)return false;
            var down=new[]{new Input{Mouse=new MouseInput{Flags=2}}};var up=new[]{new Input{Mouse=new MouseInput{Flags=4}}};
            if(SendInput(1,down,Marshal.SizeOf<Input>())!=1){issue="Clic indisponible";return false;}
            Timing(timing,"MouseDownQueued");
            bool released;try{Thread.Sleep(16);}finally{released=SendInput(1,up,Marshal.SizeOf<Input>())==1;}
            Timing(timing,"MouseUpQueued");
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
