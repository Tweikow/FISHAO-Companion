using System.Windows;
using System.Windows.Threading;
using FishaoCompanion.Core;
namespace FishaoCompanion.App;
public partial class OverlayWindow
{
    private DispatcherTimer? fishDexToastTimer;
    private NativeDiscoveryToast? fishDexToastSurface;
    private void ShowFishDexDiscovery(string id,Variant variant)
    {
        // Native card creation is presentation work; return to the validated-catch callback immediately.
        Dispatcher.BeginInvoke(DispatcherPriority.Background,new Action(()=>{if(ready&&!ending)PresentFishDexDiscovery(id,variant);}));
    }
    private void PresentFishDexDiscovery(string id,Variant variant)
    {
        if(!model.Store.Get("fishdex-notifications",true))return;
        bool shiny=variant==Variant.Shiny;var accent=Ui.Color(shiny?"#FFD873":"#64DED4");
        FishDexToastHeading.Text=shiny?"NOUVELLE VARIANTE SHINY":"NOUVEAU POISSON · FISHDEX";
        FishDexToastHeading.Foreground=FishDexToastIcon.Foreground=accent;
        FishDexToastIcon.Text=shiny?"✦":"▤";FishDexToastIconTile.Background=Ui.Color(shiny?"#453C22":"#163F3D");
        FishDexToastText.Text=model.Name(id);FishDexToastVariant.Text=shiny?"✦ Shiny débloqué":"Normal débloqué";
        FishDexToast.Background=Frame.Background.CloneCurrentValue();FishDexToast.BorderBrush=Frame.BorderBrush.CloneCurrentValue();
        FishDexToastText.Foreground=Foreground;
        if(fishDexToastSurface==null){ShellViewport.Children.Remove(FishDexToast);fishDexToastSurface=new(this,FishDexToast);}
        fishDexToastSurface.Show();
        fishDexToastTimer??=new DispatcherTimer{Interval=TimeSpan.FromSeconds(5)};fishDexToastTimer.Stop();fishDexToastTimer.Tick-=HideFishDexDiscovery;fishDexToastTimer.Tick+=HideFishDexDiscovery;fishDexToastTimer.Start();
    }
    private void HideFishDexDiscovery(object? sender,EventArgs e){fishDexToastTimer?.Stop();fishDexToastSurface?.Hide();FishDexToast.Visibility=Visibility.Collapsed;}
}
