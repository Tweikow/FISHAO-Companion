using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;

namespace FishaoCompanion.App;

public partial class OverlayWindow
{
    private async Task<int> RunAppearanceChecks()
    {
        ShowHome();var original=new[]{Width,Height,Left,Top};int checks=0;
        void Require(bool condition,string message){if(!condition)throw new InvalidOperationException(message);checks++;}
        void SaveImage(string name){
            UpdateLayout();var image=new RenderTargetBitmap((int)ActualWidth,(int)ActualHeight,96,96,PixelFormats.Pbgra32);image.Render(this);
            var encoder=new PngBitmapEncoder();encoder.Frames.Add(BitmapFrame.Create(image));Directory.CreateDirectory("TestResults");using var file=File.Create("TestResults/appearance-"+name+".png");encoder.Save(file);
        }
        var daily=SessionCount.Text;int history=model.Catches.Length;
        zoneStarted=DateTimeOffset.MinValue;RefreshZone();Require(ZoneCount.Text==history.ToString(),"Zone ne compte pas l’historique sélectionné.");
        ResetZoneClick(this,new RoutedEventArgs());Require(ZoneCount.Text=="0"&&model.Catches.Length==history&&SessionCount.Text==daily,"Remise à zéro Zone destructive ou Aujourd’hui modifié.");
        Require(model.Store.Get("overlay-zone-start",DateTimeOffset.MinValue)==zoneStarted,"Point de remise à zéro non conservé.");
        Require(!Descendants(Frame).OfType<ResizeGrip>().Any(),"Poignée interne redondante encore présente.");
        await Task.Delay(220);SaveImage("panel");OpenPlayerSettings();
        foreach(double scale in new[]{60d,100d,150d}){
            ScaleSlider.Value=scale;UpdateLayout();
            Require(Frame.LayoutTransform is ScaleTransform t&&Math.Abs(t.ScaleX-scale/100)<.001,"L’échelle ne suit pas les textes.");
            Require(OverlayDisplay.WorkAreaPixels(new System.Windows.Interop.WindowInteropHelper(this).Handle).Contains(OverlayDisplay.WindowBoundsPixels(new System.Windows.Interop.WindowInteropHelper(this).Handle)),"Échelle hors écran.");
        }
        ScaleSlider.Value=100;PortraitSizeSlider.Value=50;Require(FishPortraitTile.Width==52&&PortraitColumn.Width.Value==64,"Le portrait ne rétrécit pas.");
        PortraitSizeSlider.Value=160;Require(FishPortraitTile.Width>160,"Le portrait ne s’agrandit pas.");PortraitSizeSlider.Value=100;
        foreach(int theme in new[]{1,2,3,0}){ThemeChoice.SelectedIndex=theme;await Task.Delay(220);UpdateLayout();SaveImage("theme-"+theme);Require(model.Store.Get("overlay-theme",-1)==theme,"Thème non conservé.");}
        CloseDelaySlider.Value=1.2;Require(model.Store.Get("catch-close-delay",0d)==1.2&&CloseDelayLabel.Text.Contains("1,2"),"Délai non enregistré.");CloseDelaySlider.Value=.3;
        LayoutChoice.SelectedIndex=1;ShowHome();UpdateLayout();
        Require(BannerHome&&BannerContent.IsVisible&&!BodyScroll.IsVisible&&Height<300,"Bannière non compacte.");await Task.Delay(220);SaveImage("banner");
        var bannerBounds=new[]{Width,Height};OpenInventoryPanel();Require(!BannerContent.IsVisible&&PanelHost.IsVisible,"Inventaire inaccessible en bannière.");ShowHome();UpdateLayout();
        Require(BannerHome&&Math.Abs(Width-bannerBounds[0])<1&&Math.Abs(Height-bannerBounds[1])<1,"Dimensions de bannière perdues au retour.");
        SetDisplayBounds(800,150,Left,Top);Require(Height==150,"Bannière bloquée par la hauteur du panneau.");
        Require(HeaderNavigation.IsVisible&&InventoryShortcut.TranslatePoint(new Point(),this).Y<BannerContent.TranslatePoint(new Point(),this).Y,"Boutons de bannière sous les informations.");
        layoutAnimations=true;
        foreach(string key in new[]{"inventory","market","farm"})model.Store.Set("overlay-page-size-"+key,new[]{1000d,900d});
        foreach(var open in new Action[]{OpenInventoryPanel,OpenMarketPanel,OpenFarmPanel}){
            SetDisplayBounds(640,92,Left,Top);PersistViewGeometry();
            open();await Task.Delay(260);UpdateLayout();
            Require(Height>=Math.Min(650,MaxHeight)&&Width>=Math.Min(800,MaxWidth),$"Une page reste aux dimensions de la bannière : {currentPage.Title}, {Width} × {Height}, cible {string.Join(",",CurrentBounds())}, animation={animatingBounds}.");
            SetDisplayBounds(820,680,Left,Top);ShowHome();await Task.Delay(240);UpdateLayout();
            Require(Math.Abs(Width-640)<.5&&Math.Abs(Height-92)<.5,"Retour animé : dimensions de bannière corrompues.");
            open();await Task.Delay(240);Require(Math.Abs(Width-Math.Min(820,MaxWidth))<.5&&Math.Abs(Height-Math.Min(680,MaxHeight))<.5,"Dimensions de page non mémorisées.");
            // Return before the expansion animation completes, then immediately reopen.
            ShowHome();open();await Task.Delay(25);ShowHome();await Task.Delay(250);
            Require(Math.Abs(Width-640)<.5&&Math.Abs(Height-92)<.5,"Navigation rapide : bannière agrandie par une ancienne animation.");
        }
        foreach(var size in new[]{new[]{300d,55d},new[]{30d,10d},new[]{2d,2d}}){
            SetDisplayBounds(size[0],size[1],Left,Top);UpdateLayout();Require(MinWidth==1&&MinHeight==1&&Width<=Math.Max(32,size[0])&&Height<=Math.Max(32,size[1]),"Limite de réduction artificielle en bannière.");
        }
        SetDisplayBounds(640,92,Left,Top);PersistViewGeometry();await Task.Delay(220);SaveImage("banner-compact");
        var savedBanner=model.Store.Get("overlay-banner-bounds",Array.Empty<double>());
        Require(savedBanner.Length==4&&savedBanner[0]==640&&savedBanner[1]==92,"Dimensions de bannière non sauvegardées.");
        OpenInventoryPanel();await Task.Delay(250);SaveOverlayGeometry();Require(model.Store.Get("overlay-banner-bounds",Array.Empty<double>())[1]==92,"Fermer depuis Inventaire écrase les dimensions de bannière.");ShowHome();
        Hide();
        var reopened=new OverlayWindow(new Workspace(new FishaoCompanion.Infrastructure.Store(model.Store.Root)),false);
        try{
            reopened.Show();await Task.Delay(240);reopened.UpdateLayout();
            Require(reopened.BannerHome&&Math.Abs(reopened.Width-640)<.5&&Math.Abs(reopened.Height-92)<.5,"Dimensions compactes perdues au redémarrage.");
            reopened.OpenInventoryPanel();reopened.UpdateLayout();Require(Math.Abs(reopened.Width-Math.Min(820,reopened.MaxWidth))<.5&&Math.Abs(reopened.Height-Math.Min(680,reopened.MaxHeight))<.5,"Dimensions de page perdues au redémarrage.");
            reopened.ShowHome();Require(Math.Abs(reopened.Height-92)<.5,"Retour compact perdu après redémarrage.");
        }finally{reopened.Close();Show();}
        layoutAnimations=false;
        OpenPlayerSettings();LayoutChoice.SelectedIndex=0;ShowHome();Require(!BannerHome&&BodyScroll.IsVisible,"Retour au panneau impossible.");
        layoutAnimations=true;OpenMarketPanel();await Task.Delay(260);UpdateLayout();Require(!animatingBounds&&Width>=original[0],"Animation d’agrandissement non terminée.");
        ShowHome();await Task.Delay(260);Require(!animatingBounds,"Animation de réduction non terminée.");layoutAnimations=false;
        SetDisplayBounds(original[0],original[1],original[2],original[3]);return checks;
    }
    private static IEnumerable<DependencyObject> Descendants(DependencyObject parent)
    {
        for(int i=0;i<VisualTreeHelper.GetChildrenCount(parent);i++){var child=VisualTreeHelper.GetChild(parent,i);yield return child;foreach(var nested in Descendants(child))yield return nested;}
    }
}

