using System.ComponentModel;
using System.Runtime.InteropServices;
using FishaoCompanion.Core;
namespace FishaoCompanion.App;

// Observe the user's next real left click inside FISHAO. Never consume, replay or record other input.
internal sealed class GameClickCalibration:IDisposable
{
    private readonly TaskCompletionSource<CatchClickCalibration> result=new(TaskCreationOptions.RunContinuationsAsynchronously);
    private readonly HookProc callback;
    private readonly CancellationTokenRegistration registration;
    private readonly nint game;
    private nint hook;
    internal Task<CatchClickCalibration> Result=>result.Task;
    internal bool IsListening=>hook!=0;
    internal GameClickCalibration(nint game,CancellationToken token)
    {
        this.game=game;callback=Observe;hook=SetWindowsHookEx(14,callback,GetModuleHandle(null),0);
        if(hook==0)throw new Win32Exception(Marshal.GetLastWin32Error(),"Calibrage du clic indisponible.");
        registration=token.Register(()=>result.TrySetCanceled(token));
    }
    private nint Observe(int code,nint message,nint data)
    {
        if(code>=0&&message==0x201&&!result.Task.IsCompleted){
            try{
                var mouse=Marshal.PtrToStructure<MouseData>(data);
                if((mouse.Flags&1)==0&&GameVisualCapture.IsForegroundGame(game)&&GetAncestor(WindowFromPoint(mouse.Point),2)==game){
                    // Ignore the player's casts and other clicks while waiting for the result popup.
                    var frame=GameVisualCapture.CaptureResultRegion(game);
                    if(frame==null||!ResultPanelVisual.IsCaptureResult(frame.Bgra,frame.Width,frame.Height))return CallNextHookEx(hook,code,message,data);
                    var point=mouse.Point;var g=GameVisualCapture.ClientGeometry(game);
                    if(g is {} geometry&&ScreenToClient(game,ref point))result.TrySetResult(CatchClickCalibration.FromClientPoint(point.X,point.Y,geometry.Width,geometry.Height,geometry.Dpi,true));
                }
            }catch(ArgumentException){/* Ignore a click outside the current client rectangle. */}
        }
        return CallNextHookEx(hook,code,message,data);
    }
    public void Dispose(){registration.Dispose();if(hook!=0){UnhookWindowsHookEx(hook);hook=0;}}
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
