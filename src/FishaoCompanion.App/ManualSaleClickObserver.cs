using System.ComponentModel;
using System.Runtime.InteropServices;
using FishaoCompanion.Core;

namespace FishaoCompanion.App;

// Installed on the WPF message-pump thread. No input is suppressed, replayed or generated.
internal sealed class ManualSaleClickObserver:IDisposable
{
    private readonly MouseProc mouseProc;
    private readonly FocusProc focusProc;
    private readonly Action<CapturedPixels,double,double,long> clicked;
    private readonly Action<uint,bool>? inputDiagnostic;
    private nint mouseHook,focusHook;
    private readonly ManualSaleInputGate gate=new(GameVisualCapture.ForegroundRoot);
    internal long Epoch=>gate.Epoch;
    internal ManualSaleClickObserver(Action<CapturedPixels,double,double,long> clicked,Action<uint,bool>? inputDiagnostic=null)
    {
        this.clicked=clicked;this.inputDiagnostic=inputDiagnostic;mouseProc=Mouse;focusProc=(_,_,window,_,_,_,_)=>gate.ObserveForeground(GetAncestor(window,2));
        focusHook=SetWinEventHook(3,3,0,focusProc,0,0,0);
        mouseHook=SetWindowsHookEx(14,mouseProc,GetModuleHandle(null),0);
        if(mouseHook==0||focusHook==0){Dispose();throw new Win32Exception(Marshal.GetLastWin32Error(),"Observation des ventes indisponible.");}
    }
    internal void Invalidate()=>gate.Invalidate();
    private nint Mouse(int code,nint message,nint data)
    {
        if(code>=0&&(message==0x201||message==0x202)){
            try{
                var input=Marshal.PtrToStructure<MouseData>(data);
                gate.ObserveForeground(GameVisualCapture.ForegroundRoot);
                nint game=GameVisualCapture.FindGame();
                nint atPoint=GetAncestor(WindowFromPoint(input.Point),2);
                if(message==0x201&&inputDiagnostic!=null&&atPoint==game)inputDiagnostic(input.Flags,GameVisualCapture.IsForegroundGame(game));
                var geometry=GameVisualCapture.ClientGeometry(game);
                if(geometry==null){if((input.Flags&1)==0)Invalidate();return CallNextHookEx(mouseHook,code,message,data);}
                var context=new SalePointerContext(game,geometry.Value.Width,geometry.Value.Height,geometry.Value.Dpi);
                bool sample=message==0x201?gate.Press(context,atPoint,input.Point.X,input.Point.Y,(input.Flags&1)!=0):gate.Release(context,atPoint,input.Point.X,input.Point.Y,(input.Flags&1)!=0);
                if(sample&&GameVisualCapture.IsForegroundGame(game)){
                    var point=input.Point;
                    // Already active: press image. Activating click: release image, after
                    // foreground acquisition and before the game receives this release.
                    if(ScreenToClient(game,ref point)&&GameVisualCapture.CaptureResultRegion(game) is {} frame)clicked(frame,point.X-frame.ClientX,point.Y-frame.ClientY,Epoch);
                    else Invalidate();
                }else if(message==0x201&&(input.Flags&1)==0&&atPoint!=game)Invalidate();
            }catch{Invalidate();}
        }
        return CallNextHookEx(mouseHook,code,message,data);
    }
    public void Dispose(){Invalidate();if(mouseHook!=0){UnhookWindowsHookEx(mouseHook);mouseHook=0;}if(focusHook!=0){UnhookWinEvent(focusHook);focusHook=0;}}
    private delegate nint MouseProc(int code,nint message,nint data);
    private delegate void FocusProc(nint hook,uint ev,nint window,int obj,int child,uint thread,uint time);
    [StructLayout(LayoutKind.Sequential)]private struct Point{public int X,Y;}
    [StructLayout(LayoutKind.Sequential)]private struct MouseData{public Point Point;public uint Mouse,Flags,Time;public nuint Extra;}
    [DllImport("user32.dll",SetLastError=true)]private static extern nint SetWindowsHookEx(int type,MouseProc callback,nint module,uint thread);
    [DllImport("user32.dll")]private static extern bool UnhookWindowsHookEx(nint hook);
    [DllImport("user32.dll")]private static extern nint CallNextHookEx(nint hook,int code,nint message,nint data);
    [DllImport("user32.dll")]private static extern nint SetWinEventHook(uint min,uint max,nint module,FocusProc callback,uint process,uint thread,uint flags);
    [DllImport("user32.dll")]private static extern bool UnhookWinEvent(nint hook);
    [DllImport("user32.dll")]private static extern bool ScreenToClient(nint window,ref Point point);
    [DllImport("user32.dll")]private static extern nint WindowFromPoint(Point point);
    [DllImport("user32.dll")]private static extern nint GetAncestor(nint window,uint flags);
    [DllImport("kernel32.dll",CharSet=CharSet.Unicode)]private static extern nint GetModuleHandle(string? name);
}
