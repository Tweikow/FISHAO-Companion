using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Interop;
using System.Windows.Media;

namespace FishaoCompanion.App;

// WS_EX_TRANSPARENT applies to a whole HWND. This owned, non-activating surface
// exposes only the recovery pin; the product pages stay in the original window.
internal sealed class NativeRecoveryPin:IDisposable
{
    private readonly Window owner;
    private readonly FrameworkElement anchor;
    private readonly HwndSource source;
    private Rect last=Rect.Empty;
    internal nint Handle=>source.Handle;
    internal bool IsExclusiveTarget=>source.RootVisual is Button&&GetWindow(source.Handle,4)==new WindowInteropHelper(owner).Handle&&
        (GetWindowLongPtr(source.Handle,-20)&0x20)==0&&(GetWindowLongPtr(source.Handle,-20)&0x80)!=0;
    internal void InvokeRecovery()=>((Button)source.RootVisual).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
    internal NativeRecoveryPin(Window owner,FrameworkElement anchor,Action recover)
    {
        this.owner=owner;this.anchor=anchor;
        var parameters=new HwndSourceParameters("FISHAO · épingle de récupération"){
            ParentWindow=new WindowInteropHelper(owner).Handle,WindowStyle=unchecked((int)0x80000000),
            ExtendedWindowStyle=0x08000080,UsesPerPixelOpacity=true,Width=1,Height=1};
        source=new HwndSource(parameters);
        var button=new Button{Content="📌",FontFamily=new FontFamily("Segoe UI Emoji"),FontSize=16,Focusable=false,
            Padding=new Thickness(0),Margin=new Thickness(0),Background=Ui.Color("#286965"),Foreground=Brushes.White,
            BorderBrush=Ui.Color("#64DED4"),BorderThickness=new Thickness(1),ToolTip="Désactiver le mode traversant"};
        System.Windows.Automation.AutomationProperties.SetAutomationId(button,"RecoveryPin");
        button.Click+=(_,_)=>recover();source.RootVisual=button;
        owner.LayoutUpdated+=Update;owner.IsVisibleChanged+=VisibilityChanged;owner.StateChanged+=Update;
        try{Reposition();}catch{Dispose();throw;}
    }
    private void VisibilityChanged(object sender,DependencyPropertyChangedEventArgs e)=>Reposition();
    private void Update(object? sender,EventArgs e)=>Reposition();
    private void Reposition()
    {
        if(source.IsDisposed)return;
        if(!owner.IsVisible||owner.WindowState==WindowState.Minimized){ShowWindow(source.Handle,0);last=Rect.Empty;return;}
        if(anchor.ActualWidth<=0||anchor.ActualHeight<=0)throw new InvalidOperationException("Épingle pas encore prête.");
        var top=anchor.PointToScreen(new Point());var bottom=anchor.PointToScreen(new Point(anchor.ActualWidth,anchor.ActualHeight));
        var rectangle=new Rect(top,bottom);if(rectangle==last)return;last=rectangle;
        if(!SetWindowPos(source.Handle,0,(int)Math.Round(top.X),(int)Math.Round(top.Y),(int)Math.Ceiling(rectangle.Width),(int)Math.Ceiling(rectangle.Height),0x54))throw new System.ComponentModel.Win32Exception(Marshal.GetLastPInvokeError());
    }
    public void Dispose(){owner.LayoutUpdated-=Update;owner.IsVisibleChanged-=VisibilityChanged;owner.StateChanged-=Update;if(!source.IsDisposed)source.Dispose();}
    [DllImport("user32.dll",SetLastError=true)]private static extern bool SetWindowPos(nint hwnd,nint after,int x,int y,int width,int height,uint flags);
    [DllImport("user32.dll")]private static extern bool ShowWindow(nint hwnd,int command);
    [DllImport("user32.dll")]private static extern nint GetWindow(nint hwnd,uint command);
    [DllImport("user32.dll",EntryPoint="GetWindowLongPtrW")]private static extern nint GetWindowLongPtr(nint hwnd,int index);
}
