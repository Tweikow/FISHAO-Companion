using System.Runtime.InteropServices;
using FishaoCompanion.Core;

namespace FishaoCompanion.App;

// Diagnostic only. Observes the physical close-button gesture in the active game;
// never logs other pointer coordinates, consumes input or generates a command.
internal sealed class ResultCloseGestureObserver:IDisposable
{
    private readonly HookProc proc;
    private readonly CatchClickCalibration calibration;
    private readonly Action<string,double> observed;
    private nint hook,pressedGame;
    internal ResultCloseGestureObserver(CatchClickCalibration calibration,Action<string,double> observed)
    {
        this.calibration=calibration;this.observed=observed;proc=Observe;
        hook=SetWindowsHookEx(14,proc,GetModuleHandle(null),0);
        if(hook==0)throw new InvalidOperationException("Observation du clic manuel indisponible.");
    }
    private nint Observe(int code,nint message,nint data)
    {
        if(code>=0&&(message==0x201||message==0x202))try{
            double at=LiveCatchMonitor.MonotonicMs;var mouse=Marshal.PtrToStructure<MouseData>(data);
            if((mouse.Flags&1)!=0)return CallNextHookEx(hook,code,message,data);
            nint game=GameVisualCapture.FindGame();
            if(message==0x202){if(pressedGame!=0&&pressedGame==game&&GameVisualCapture.IsForegroundGame(game))observed("ManualMouseUp",at);pressedGame=0;}
            else{
                pressedGame=0;
                if(GameVisualCapture.IsForegroundGame(game)&&GetAncestor(WindowFromPoint(mouse.Point),2)==game&&GameVisualCapture.ClientGeometry(game) is {} geometry&&calibration.ClientPoint(geometry.Width,geometry.Height,geometry.Dpi) is {} target){
                    var point=mouse.Point;
                    if(ScreenToClient(game,ref point)&&Math.Abs(point.X-target.X)<=24*geometry.Dpi/96&&Math.Abs(point.Y-target.Y)<=24*geometry.Dpi/96&&GameVisualCapture.CaptureResultRegion(game) is {} image&&ResultPanelVisual.IsCaptureResult(image.Bgra,image.Width,image.Height)){
                        pressedGame=game;observed("ManualMouseDown",at);
                    }
                }
            }
        }catch{pressedGame=0;}
        return CallNextHookEx(hook,code,message,data);
    }
    public void Dispose(){if(hook!=0){UnhookWindowsHookEx(hook);hook=0;}}
    private delegate nint HookProc(int code,nint message,nint data);
    [StructLayout(LayoutKind.Sequential)]private struct Point{public int X,Y;}
    [StructLayout(LayoutKind.Sequential)]private struct MouseData{public Point Point;public uint Mouse,Flags,Time;public nuint Extra;}
    [DllImport("user32.dll",SetLastError=true)]private static extern nint SetWindowsHookEx(int type,HookProc callback,nint module,uint thread);
    [DllImport("user32.dll")]private static extern bool UnhookWindowsHookEx(nint hook);
    [DllImport("user32.dll")]private static extern nint CallNextHookEx(nint hook,int code,nint message,nint data);
    [DllImport("user32.dll")]private static extern bool ScreenToClient(nint window,ref Point point);
    [DllImport("user32.dll")]private static extern nint WindowFromPoint(Point point);
    [DllImport("user32.dll")]private static extern nint GetAncestor(nint window,uint flags);
    [DllImport("kernel32.dll",CharSet=CharSet.Unicode)]private static extern nint GetModuleHandle(string? name);
}
