using System.ComponentModel;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;

namespace FishaoCompanion.App;

// Non-interactive owned surface, like the recovery pin; no additional product window.
// A separate HWND lets the card sit below the overlay without changing its saved geometry.
internal sealed class NativeDiscoveryToast:IDisposable
{
    private readonly Window owner;
    private readonly Border card;
    private readonly HwndSource source;
    private bool active;
    private Rect last=Rect.Empty;
    internal Rect Bounds=>last.IsEmpty||source.IsDisposed?Rect.Empty:OverlayDisplay.WindowBoundsPixels(Handle);
    internal nint Handle=>source.Handle;
    internal bool InputTransparent=>(GetWindowLongPtr(Handle,-20)&0x080000A0)==0x080000A0;
    internal NativeDiscoveryToast(Window owner,Border card)
    {
        this.owner=owner;this.card=card;
        var parameters=new HwndSourceParameters("FISHAO · découverte FishDex"){
            ParentWindow=new WindowInteropHelper(owner).Handle,WindowStyle=unchecked((int)0x80000000),
            ExtendedWindowStyle=0x080000A0,UsesPerPixelOpacity=true,Width=1,Height=1};
        source=new HwndSource(parameters);source.AddHook(Hook);source.RootVisual=card;
        owner.LocationChanged+=Changed;owner.SizeChanged+=SizeChanged;owner.LayoutUpdated+=Changed;
        owner.StateChanged+=Changed;owner.IsVisibleChanged+=VisibilityChanged;
    }
    internal void Show(){active=true;card.Visibility=Visibility.Visible;Reposition();}
    internal void Hide(){active=false;HideSurface();card.Visibility=Visibility.Collapsed;}
    private void HideSurface(){ShowWindow(Handle,0);last=Rect.Empty;}
    private void Changed(object? sender,EventArgs e)=>Reposition();
    private void SizeChanged(object sender,SizeChangedEventArgs e)=>Reposition();
    private void VisibilityChanged(object sender,DependencyPropertyChangedEventArgs e)=>Reposition();
    private void Reposition()
    {
        if(source.IsDisposed)return;
        if(!active||!owner.IsVisible||owner.WindowState==WindowState.Minimized){if(!last.IsEmpty)HideSurface();return;}
        var hwnd=new WindowInteropHelper(owner).Handle;var bounds=OverlayDisplay.WindowBoundsPixels(hwnd);var work=OverlayDisplay.WorkAreaPixels(hwnd);double scale=OverlayDisplay.Scale(hwnd);
        double width=Math.Min(320,Math.Min(bounds.Width,work.Width)/scale);if(width<=0){HideSurface();return;}
        if(card.Width!=width)card.Width=width;
        card.Measure(new Size(width,double.PositiveInfinity));double height=Math.Ceiling(card.DesiredSize.Height*scale);
        double x=Math.Clamp(bounds.Left+8*scale,work.Left,Math.Max(work.Left,work.Right-width*scale)),y=bounds.Bottom+8*scale;
        // Never allow Windows to flip the card above or over the overlay at the bottom of a monitor.
        if(y+height>work.Bottom||height<=0){if(!last.IsEmpty)HideSurface();return;}
        var target=new Rect(Math.Round(x),Math.Round(y),Math.Ceiling(width*scale),height);if(target==last)return;
        if(!SetWindowPos(Handle,0,(int)target.X,(int)target.Y,(int)target.Width,(int)target.Height,0x54))throw new Win32Exception(Marshal.GetLastPInvokeError());last=target;
    }
    private nint Hook(nint hwnd,int message,nint wParam,nint lParam,ref bool handled)
    {
        if(message==0x84){handled=true;return -1;} // HTTRANSPARENT, in addition to layered WS_EX_TRANSPARENT.
        if(message==0x21){handled=true;return 3;} // MA_NOACTIVATE.
        if(message==0x2E0)owner.Dispatcher.BeginInvoke(Reposition);
        return 0;
    }
    public void Dispose()
    {
        owner.LocationChanged-=Changed;owner.SizeChanged-=SizeChanged;owner.LayoutUpdated-=Changed;
        owner.StateChanged-=Changed;owner.IsVisibleChanged-=VisibilityChanged;
        if(!source.IsDisposed){source.RemoveHook(Hook);source.RootVisual=null;source.Dispose();}
    }
    [DllImport("user32.dll",SetLastError=true)]private static extern bool SetWindowPos(nint hwnd,nint after,int x,int y,int width,int height,uint flags);
    [DllImport("user32.dll")]private static extern bool ShowWindow(nint hwnd,int command);
    [DllImport("user32.dll",EntryPoint="GetWindowLongPtrW")]private static extern nint GetWindowLongPtr(nint hwnd,int index);
}
