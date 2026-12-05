using System.IO;
using System.Runtime.InteropServices;
using System.Windows;
using System.Windows.Interop;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using FishaoCompanion.Core;
namespace FishaoCompanion.App;
public partial class OverlayWindow
{
    internal async Task<object> CheckFishDexToast(string report)
    {
        var checks=new List<string>();void Check(bool ok,string label){if(!ok)throw new InvalidOperationException(label);checks.Add(label);}
        async Task Idle()=>await Dispatcher.InvokeAsync(()=>{},DispatcherPriority.ApplicationIdle);
        void Save(string suffix,double dpi=96)
        {
            var ownerBounds=OverlayDisplay.WindowBoundsPixels(new WindowInteropHelper(this).Handle);var toastBounds=fishDexToastSurface!.Bounds;double scale=OverlayDisplay.Scale(new WindowInteropHelper(this).Handle);
            double width=ActualWidth,height=(toastBounds.Bottom-ownerBounds.Top)/scale;var visual=new DrawingVisual();
            using(var drawing=visual.RenderOpen()){drawing.DrawRectangle(new VisualBrush(this),null,new Rect(0,0,width,ActualHeight));drawing.DrawRectangle(new VisualBrush(FishDexToast),null,new Rect((toastBounds.X-ownerBounds.X)/scale,(toastBounds.Y-ownerBounds.Y)/scale,toastBounds.Width/scale,toastBounds.Height/scale));}
            var bitmap=new RenderTargetBitmap((int)Math.Ceiling(width*dpi/96),(int)Math.Ceiling(height*dpi/96),dpi,dpi,PixelFormats.Pbgra32);bitmap.Render(visual);var encoder=new PngBitmapEncoder();encoder.Frames.Add(BitmapFrame.Create(bitmap));using var stream=File.Create(Path.ChangeExtension(report,null)+suffix+".png");encoder.Save(stream);
        }
        ShowHome();LayoutChoice.SelectedIndex=1;var area=CurrentWorkArea;
        SetDisplayBounds(Math.Min(1100,area.Width-48),145,area.Left+24,area.Top+24);await Idle();
        var fish=model.Fish.OrderBy(f=>f.Name).First();var before=CurrentBounds();var foreground=ToastForeground();
        ShowFishDexDiscovery(fish.Id,Variant.Normal);await Idle();
        var surface=fishDexToastSurface!;var ownerBounds=OverlayDisplay.WindowBoundsPixels(new WindowInteropHelper(this).Handle);
        Check(!surface.Bounds.IsEmpty,"Carte visible sous la bannière");Check(surface.Bounds.Top>=ownerBounds.Bottom+7*OverlayDisplay.Scale(new WindowInteropHelper(this).Handle),"Aucun recouvrement de l’overlay");
        Check(surface.Bounds.Width<=321*OverlayDisplay.Scale(new WindowInteropHelper(this).Handle),"Carte compacte, pas une bande pleine largeur");Check(before.SequenceEqual(CurrentBounds()),"Géométrie de l’overlay inchangée");
        Check(ToastForeground()==foreground,"Aucune prise de focus");Check(surface.InputTransparent&&!FishDexToast.IsHitTestVisible&&!FishDexToast.Focusable,"Styles natifs traversants et sans activation");
        Check(ToastMessage(surface.Handle,0x84,0,0)==-1,"Hit-test natif HTTRANSPARENT");Check(ToastMessage(surface.Handle,0x21,0,0)==3,"Activation native refusée");
        Check(Application.Current.Windows.Count==1,"Aucune fenêtre produit supplémentaire");
        Save("-banner-normal");Save("-banner-dpi144",144);Save("-banner-dpi192",192);
        double oldX=surface.Bounds.X;SetDisplayBounds(Width,Height,Left+35,Top+20);await Idle();Check(surface.Bounds.X>oldX&&surface.Bounds.Top>=OverlayDisplay.WindowBoundsPixels(new WindowInteropHelper(this).Handle).Bottom,"Carte suit le déplacement");
        ShowFishDexDiscovery(fish.Id,Variant.Shiny);await Idle();Check(FishDexToastHeading.Text.Contains("SHINY")&&FishDexToastIcon.Text=="✦","Shiny distinct, typographie commune");Save("-banner-shiny");
        for(int theme=0;theme<4;theme++){
            ThemeChoice.SelectedIndex=theme;await Idle();ShowFishDexDiscovery(fish.Id,Variant.Normal);await Idle();
            Check(FishDexToast.Background is SolidColorBrush toast&&Frame.Background is SolidColorBrush frame&&toast.Color==frame.Color&&toast.Opacity==frame.Opacity,"Fond identique au thème "+theme);
        }
        ThemeChoice.SelectedIndex=0;await Idle();
        native!.SetClickThrough(true);ShowFishDexDiscovery(fish.Id,Variant.Normal);await Idle();Check(surface.InputTransparent&&native.IsClickThrough,"Carte reste traversante en mode épinglé");native.SetClickThrough(false);
        Hide();await Idle();Check(surface.Bounds.IsEmpty,"Carte masquée avec l’overlay");Show();await Idle();Check(!surface.Bounds.IsEmpty,"Carte réapparaît avec l’overlay avant expiration");
        HideFishDexDiscovery(null,EventArgs.Empty);Check(surface.Bounds.IsEmpty,"Expiration masque la carte native");
        model.Store.Set("fishdex-notifications",false);ShowFishDexDiscovery(fish.Id,Variant.Normal);await Idle();Check(surface.Bounds.IsEmpty,"Notifications désactivées respectées");model.Store.Set("fishdex-notifications",true);
        SetDisplayBounds(Width,145,area.Left+24,area.Bottom-145);await Idle();ShowFishDexDiscovery(fish.Id,Variant.Normal);await Idle();Check(surface.Bounds.IsEmpty,"Bas d’écran : aucun rabattement au-dessus de l’overlay");HideFishDexDiscovery(null,EventArgs.Empty);
        LayoutChoice.SelectedIndex=0;SetDisplayBounds(420,340,area.Left+24,area.Top+24);await Idle();before=CurrentBounds();ShowFishDexDiscovery(fish.Id,Variant.Normal);await Idle();Check(!surface.Bounds.IsEmpty&&before.SequenceEqual(CurrentBounds()),"Carte sous l’accueil compact sans le redimensionner");Save("-compact");
        HideFishDexDiscovery(null,EventArgs.Empty);
        return new{Count=checks.Count,Checks=checks,NativeDpi=VisualTreeHelper.GetDpi(this).PixelsPerInchX,ServicesStarted=false};
    }
    [DllImport("user32.dll",EntryPoint="GetForegroundWindow")]private static extern nint ToastForeground();
    [DllImport("user32.dll",EntryPoint="SendMessageW")]private static extern nint ToastMessage(nint hwnd,int message,nint wParam,nint lParam);
}
