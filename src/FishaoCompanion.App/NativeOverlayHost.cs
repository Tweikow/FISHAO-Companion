using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;

namespace FishaoCompanion.App;

internal sealed class NativeOverlayHost : IDisposable
{
    private const int HotKeyMessage=0x312,TrayMessage=0x8001;
    private readonly Window window;
    private readonly HwndSource source;
    private readonly nint handle;
    private NotifyData tray;
    internal bool IsInteracting { get; private set; }
    internal void BeginInteraction(){IsInteracting=true;if(window is OverlayWindow overlay)overlay.BeginDisplayMove();}
    internal void EndInteraction(){IsInteracting=false;if(window is OverlayWindow overlay)overlay.FinishDisplayMove();}
    public bool HideShortcut { get; }
    public bool QteStopShortcut { get; }
    public Action? StopQte {get;set;}
    public bool TrayReady { get; }
    public bool IsClickThrough { get;private set; }
    public Action? ExitThrough { get;set; }
    public FrameworkElement? RecoveryAnchor { get;set; }
    private NativeRecoveryPin? recoveryPin;
    internal nint RecoveryHandle=>recoveryPin?.Handle??0;
    internal bool HasExclusiveRecoveryTarget=>IsClickThrough&&(GetWindowLongPtr(handle,-20)&0x20)!=0&&recoveryPin?.IsExclusiveTarget==true;
    internal void InvokeRecoveryPin()=>recoveryPin?.InvokeRecovery();
    public NativeOverlayHost(Window window)
    {
        this.window=window;handle=new WindowInteropHelper(window).Handle;
        source=HwndSource.FromHwnd(handle)??throw new InvalidOperationException("Fenêtre native indisponible.");source.AddHook(Hook);
        HideShortcut=RegisterHotKey(handle,8,0x4003,0x77);
        QteStopShortcut=RegisterHotKey(handle,9,0x4003,0x78);
        tray=new NotifyData{Size=(uint)Marshal.SizeOf<NotifyData>(),Window=handle,Id=1,Flags=7,Callback=TrayMessage,Icon=LoadIcon(0,(nint)32512),Tip="FISHAO Companion — cliquer pour reprendre le contrôle",Info="",InfoTitle=""};
        TrayReady=ShellNotifyIcon(0,ref tray);
    }
    public void SetClickThrough(bool enabled)
    {
        if(enabled&&recoveryPin==null)recoveryPin=new NativeRecoveryPin(window,RecoveryAnchor??throw new InvalidOperationException("Épingle indisponible."),()=>ExitThrough?.Invoke());
        nint style=GetWindowLongPtr(handle,-20);Marshal.SetLastPInvokeError(0);
        nint result=SetWindowLongPtr(handle,-20,enabled?style|0x20:style&~(nint)0x20);
        int error=Marshal.GetLastPInvokeError();if(result==0&&error!=0){if(enabled){recoveryPin?.Dispose();recoveryPin=null;}throw new Win32Exception(error);}
        IsClickThrough=enabled;
        if(!enabled){recoveryPin?.Dispose();recoveryPin=null;}
    }
    public void Recover(){if(ExitThrough!=null)ExitThrough();else SetClickThrough(false);window.Show();window.WindowState=WindowState.Normal;window.Activate();}
    private nint Hook(nint hwnd,int message,nint wParam,nint lParam,ref bool handled)
    {
        if(message==0x231)BeginInteraction(); // WM_ENTERSIZEMOVE: let the window cross monitor seams.
        if(message==0x232){IsInteracting=false;window.Dispatcher.BeginInvoke(()=>EndInteraction());}
        if(message==0x7E||message==0x2E0)window.Dispatcher.BeginInvoke(()=>{if(window is OverlayWindow overlay)overlay.RefreshDisplayProfile();});
        if(message==HotKeyMessage&&wParam==8){if(window.IsVisible)window.Hide();else Recover();handled=true;}
        if(message==HotKeyMessage&&wParam==9){StopQte?.Invoke();handled=true;}
        if(message==TrayMessage&&(lParam==0x202||lParam==0x205)){Recover();handled=true;}
        return 0;
    }
    public void Dispose(){StopQte?.Invoke();SetClickThrough(false);if(HideShortcut)UnregisterHotKey(handle,8);if(QteStopShortcut)UnregisterHotKey(handle,9);if(TrayReady)ShellNotifyIcon(2,ref tray);source.RemoveHook(Hook);}
    [StructLayout(LayoutKind.Sequential,CharSet=CharSet.Unicode)]private struct NotifyData { public uint Size;public nint Window;public uint Id,Flags;public int Callback;public nint Icon;[MarshalAs(UnmanagedType.ByValTStr,SizeConst=128)]public string Tip;public uint State,StateMask;[MarshalAs(UnmanagedType.ByValTStr,SizeConst=256)]public string Info;public uint Timeout;[MarshalAs(UnmanagedType.ByValTStr,SizeConst=64)]public string InfoTitle;public uint InfoFlags;public Guid Guid;public nint BalloonIcon; }
    [DllImport("user32.dll",SetLastError=true)]private static extern bool RegisterHotKey(nint h,int id,uint modifiers,uint key);
    [DllImport("user32.dll")]private static extern bool UnregisterHotKey(nint h,int id);
    [DllImport("user32.dll",EntryPoint="GetWindowLongPtrW",SetLastError=true)]private static extern nint GetWindowLongPtr(nint h,int index);
    [DllImport("user32.dll",EntryPoint="SetWindowLongPtrW",SetLastError=true)]private static extern nint SetWindowLongPtr(nint h,int index,nint value);
    [DllImport("user32.dll",EntryPoint="LoadIconW")]private static extern nint LoadIcon(nint instance,nint name);
    [DllImport("shell32.dll",EntryPoint="Shell_NotifyIconW",CharSet=CharSet.Unicode)]private static extern bool ShellNotifyIcon(uint message,ref NotifyData data);
}

