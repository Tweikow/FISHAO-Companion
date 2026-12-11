using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace FishaoCompanion.App;

// Retains the existing synchronous form contract while rendering in the overlay's content slot.
// No secondary native window is shown when the owner is the overlay.
public sealed class OverlayDialog : Window
{
    private readonly StackPanel body;
    private readonly OverlayWindow? host;
    private DispatcherFrame? frame;
    private Action? restore;
    private bool? result;
    private bool active;
    internal FrameworkElement? FixedActions {get;set;}
    internal OverlayDialog(Window? owner,string title,StackPanel body,double width)
    {
        Owner=owner;Title=title;Width=width;Height=690;this.body=body;host=owner as OverlayWindow;ShowInTaskbar=false;
        if(host==null){Content=new ScrollViewer{Content=body,Margin=new Thickness(20),VerticalScrollBarVisibility=ScrollBarVisibility.Auto};WindowStartupLocation=WindowStartupLocation.CenterOwner;}
    }
    internal Window? HostWindow=>host??Owner;
    public new bool? DialogResult{get=>host==null?base.DialogResult:result;set{if(host==null)base.DialogResult=value;else{result=value;Close();}}}
    public new bool? ShowDialog()
    {
        if(host==null)return base.ShowDialog();
        active=true;frame=new DispatcherFrame();restore=host.PresentDialog(this,Title,body,Width);
        try{Dispatcher.PushFrame(frame);return result;}
        finally{if(active)Close();}
    }
    public new void Close()
    {
        if(host==null){base.Close();return;}
        if(!active)return;active=false;restore?.Invoke();restore=null;if(frame!=null)frame.Continue=false;base.Close();
    }
}
