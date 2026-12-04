using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Animation;
using FishaoCompanion.Core;

namespace FishaoCompanion.App;

public partial class OverlayWindow
{
    private bool bannerMode;
    private double[]? bannerGeometry;
    private DateTimeOffset zoneStarted;
    private double InterfaceScale=>ScaleSlider.Value/100;
    private bool BannerHome=>bannerMode&&currentPage.View==null;
    private void InitializeAppearance()
    {
        zoneStarted=model.Store.Get("overlay-zone-start",DateTimeOffset.UtcNow);
        model.Store.Set("overlay-zone-start",zoneStarted);
        ScaleSlider.Value=Math.Clamp(model.Store.Get("overlay-scale",100d),60,150);
        PortraitSizeSlider.Value=Math.Clamp(model.Store.Get("overlay-portrait-size",100d),50,160);
        ThemeChoice.SelectedIndex=Math.Clamp(model.Store.Get("overlay-theme",0),0,3);
        LayoutChoice.SelectedIndex=Math.Clamp(model.Store.Get("overlay-layout-v4",model.Store.Get("overlay-banner",false)?1:0),0,2);
        MotionCheck.IsChecked=model.Store.Get("overlay-motion",true);
        CloseDelaySlider.Value=Math.Clamp(model.Store.Get("catch-close-delay",.3d),0,5);
        CatchCloseMethod.SelectedIndex=model.Store.Get("catch-close-escape",true)?0:1;
    }
    private void AppearanceChanged(object sender,SelectionChangedEventArgs e){if(ready)ApplyAppearance(true);}
    private void AppearanceSliderChanged(object sender,RoutedPropertyChangedEventArgs<double> e){if(ready)ApplyAppearance(true);}
    private void CloseDelayChanged(object sender,RoutedPropertyChangedEventArgs<double> e)
    {
        if(!ready)return;
        model.Store.Set("catch-close-delay",CloseDelaySlider.Value);ApplyCloseDelay();
    }
    private void ApplyCloseDelay()
    {
        monitor.SetCloseDelay(CloseDelaySlider.Value);
        monitor.SetUseEscape(CatchCloseMethod.SelectedIndex!=1);
        CloseDelayLabel.Text=$"{CloseDelaySlider.Value:N1} s";
        CloseCatchCheck.ToolTip=$"La fiche se ferme après sauvegarde de l’image, au plus tôt après {CloseDelaySlider.Value:N1} seconde(s), sans attendre la reconnaissance.";
        RefreshCatchCalibrationHint();
    }
    private void CatchCloseMethodChanged(object sender,SelectionChangedEventArgs e)
    {
        if(!ready)return;
        monitor.SuppressCurrentPopupClose();model.Store.Set("catch-close-escape",CatchCloseMethod.SelectedIndex!=1);ApplyCloseDelay();
    }
    private void ApplyAppearance(bool persist)
    {
        bool nextBanner=LayoutChoice.SelectedIndex==1,nextCustom=LayoutChoice.SelectedIndex==2;
        if(nextBanner!=bannerMode||nextCustom!=customMode||!persist){
            if(persist)PersistViewGeometry();bannerMode=nextBanner;customMode=nextCustom;
            var saved=HomeBounds(HomeMode);
            if(bannerMode)bannerGeometry=saved;else if(customMode)customGeometry=saved;else homeGeometry=saved;
            if(currentPage.View==null){SetDisplayBounds(saved[0],saved[1],saved[2],saved[3]);homeGeometry=null;}
        }
        ScaleLabel.Text=$"{ScaleSlider.Value:N0} %";PortraitSizeLabel.Text=$"{PortraitSizeSlider.Value:N0} %";
        double portrait=PortraitSizeSlider.Value/100;
        FishPortraitTile.Width=104*portrait;FishPortraitTile.Height=90*portrait;PortraitColumn.Width=new GridLength(104*portrait+12);
        BannerPortrait.Width=70*portrait;BannerPortrait.Height=55*portrait;
        ApplyCloseDelay();ApplyTheme();ApplyHomeLayout();ConstrainToDisplay();QueueHomeFit();
        if(persist){
            model.Store.Set("overlay-scale",ScaleSlider.Value);model.Store.Set("overlay-portrait-size",PortraitSizeSlider.Value);
            model.Store.Set("overlay-theme",ThemeChoice.SelectedIndex);model.Store.Set("overlay-banner",bannerMode);model.Store.Set("overlay-layout-v4",LayoutChoice.SelectedIndex);
        }
    }
    private void ApplyHomeLayout()
    {
        bool home=currentPage.View==null;
        BannerContent.Visibility=BannerHome?Visibility.Visible:Visibility.Collapsed;
        BannerViewport.Visibility=BannerHome?Visibility.Visible:Visibility.Collapsed;

        CompactHost.Visibility=home&&!bannerMode&&!customMode?Visibility.Visible:Visibility.Collapsed;
        CustomSurfaceHost.Visibility=CustomHome?Visibility.Visible:Visibility.Collapsed;
        HeaderDetails.Visibility=Visibility.Collapsed;
        LegacyFishHeading.Visibility=Visibility.Collapsed;
        SessionBadgeTile.Visibility=home?Visibility.Collapsed:Visibility.Visible;

        Shell.RowDefinitions[2].Height=new GridLength(1,GridUnitType.Star);
        Frame.Padding=BannerHome?new Thickness(9,3,9,2):home?new Thickness(9,5,9,3):new Thickness(15,12,15,8);
        OverlayHeader.Margin=BannerHome?new Thickness(0,0,0,1):home?new Thickness(0,0,0,3):new Thickness(0,0,0,10);
        StatusFooter.Visibility=home?Visibility.Collapsed:Visibility.Visible;
        StatusFooter.Margin=home?new Thickness(0,2,0,0):new Thickness(0,8,0,0);
        HeaderDetails.Margin=home?new Thickness(0,0,0,3):new Thickness(0,0,0,10);
        BodyScroll.Visibility=Visibility.Collapsed;PanelHost.Visibility=home?Visibility.Collapsed:Visibility.Visible;
        UpdateBannerScale();ApplyTheme();
    }
    private void UpdateBannerScale()
    {
        if(Frame==null||Width<=0||Height<=0)return;
        bool home=currentPage.View==null;
        Frame.LayoutTransform=Transform.Identity;Frame.Width=Width;Frame.Height=Height;
        if(compactDashboard!=null)compactDashboard.LayoutTransform=home?new ScaleTransform(InterfaceScale,InterfaceScale):Transform.Identity;
        if(customDashboard!=null)customDashboard.LayoutTransform=home?new ScaleTransform(InterfaceScale,InterfaceScale):Transform.Identity;
        if(BannerHome){BannerContent.Width=Math.Max(780,Frame.Width-20);BannerContent.Height=double.NaN;}
        RefreshHeaderLayout();
    }
    private void ResetZoneClick(object sender,RoutedEventArgs e)
    {
        zoneStarted=DateTimeOffset.UtcNow;model.Store.Set("overlay-zone-start",zoneStarted);RefreshZone();RefreshDashboards();
    }
    private void RefreshZone()
    {
        var stats=OverlayStatistics.Since(model.Catches,zoneStarted);
        ZoneCount.Text=stats.Count.ToString();ZoneValue.Text=stats.ValueText;ZoneSpecies.Text=stats.Species.ToString();
        ZoneCard.ToolTip=$"Depuis le {zoneStarted.ToLocalTime():dd/MM à HH:mm} · remise à zéro indépendante de l’historique et d’Aujourd’hui.";
        ZoneValue.ToolTip=stats.Unknown>0?$"Total partiel : {stats.Unknown} prise(s) sans prix connu.":"Valeur des prises au prix connu lors de leur capture.";
        BannerZone.Text=$"{stats.Count} prises · {stats.ValueText} · {stats.Species} espèces";
        BannerInventory.Text="Inventaire : "+InventoryValue.Text;
        BannerToday.Text=$"{SessionCount.Text} prises · {SessionValue.Text} · {SessionCosts.Text} espèces";
    }
    private readonly ConditionalWeakTable<DependencyObject,Dictionary<DependencyProperty,string>> originalThemeColors=new();
    private void ApplyTheme()
    {
        // Dark palettes retain readable text contrast. Semantic price/red/green colors are preserved.
        string[][] palettes={new[]{"#101720","#1C2937","#243546","#64DED4"},new[]{"#10121E","#202237","#30334D","#B4AAFF"},new[]{"#101F1B","#20362D","#2C493D","#83E1B0"},new[]{"#1D242D","#303B48","#435263","#8FCFFF"}};
        var p=palettes[Math.Clamp(ThemeChoice.SelectedIndex,0,3)];
        foreach(var pair in new[]{("Background",p[0]),("Surface",p[1]),("Raised",p[2]),("Cyan",p[3])})Application.Current.Resources[pair.Item1]=Ui.Color(pair.Item2);
        void Visit(DependencyObject node){
            var properties=node is Border?new[]{Border.BackgroundProperty}:node is Panel?new[]{Panel.BackgroundProperty}:node is Control?new[]{Control.BackgroundProperty}:Array.Empty<DependencyProperty>();
            foreach(var property in properties){
                var originals=originalThemeColors.GetOrCreateValue(node);if(!originals.TryGetValue(property,out var color)&&node.GetValue(property) is SolidColorBrush brush){color=brush.Color.ToString();originals[property]=color;}
                string? replacement=color switch{"#FF101720" or "#F5101720"=>p[0],"#FF1C2937" or "#FF1E2C3A" or "#FF182430" or "#FF202F3E"=>p[1],"#FF243546" or "#FF233B4B" or "#FF142430"=>p[2],_=>null};
                if(replacement!=null)node.SetCurrentValue(property,Ui.Color(replacement));
            }
            for(int i=0;i<VisualTreeHelper.GetChildrenCount(node);i++)Visit(VisualTreeHelper.GetChild(node,i));
        }
        Visit(Frame);if(!SettingsContent.IsLoaded)Visit(SettingsContent);compactDashboard?.RefreshTheme();customDashboard?.RefreshTheme();ApplyBackgroundOpacity();
    }
    private UIElement? movingPage;
    private long pageTransitionGeneration;
    private void StopPageTransition()
    {
        pageTransitionGeneration++;
        if(movingPage!=null){movingPage.RenderTransform=Transform.Identity;movingPage=null;}
        Frame.RenderTransform=Transform.Identity;
    }
    private void AnimatePage()
    {
        StopPageTransition();
        var target=currentPage.View==null?(UIElement)(BannerHome?BannerContent:CustomHome?CustomSurfaceHost:CompactHost):PageHost;
        if(layoutAnimations&&SystemParameters.ClientAreaAnimation&&model.Store.Get("overlay-motion",true)){
            long generation=pageTransitionGeneration;var shift=new TranslateTransform(0,4);target.RenderTransform=shift;movingPage=target;
            var animation=new DoubleAnimation(4,0,TimeSpan.FromMilliseconds(140)){EasingFunction=new CubicEase{EasingMode=EasingMode.EaseOut},FillBehavior=FillBehavior.Stop};
            animation.Completed+=(_,_)=>{if(generation==pageTransitionGeneration){target.RenderTransform=Transform.Identity;movingPage=null;}};
            shift.BeginAnimation(TranslateTransform.YProperty,animation);
        }
        ApplyTheme();Dispatcher.BeginInvoke(System.Windows.Threading.DispatcherPriority.Loaded,new Action(ApplyTheme));
    }
    private void CancelBoundsAnimation()
    {
        bool previous=fittingDisplay;fittingDisplay=true;
        try{animatingBounds=false;BeginAnimation(WidthProperty,null);BeginAnimation(HeightProperty,null);Frame.RenderTransform=Transform.Identity;}
        finally{fittingDisplay=previous;}
    }
    private void MotionChanged(object sender,RoutedEventArgs e){if(!ready)return;model.Store.Set("overlay-motion",MotionCheck.IsChecked==true);if(MotionCheck.IsChecked!=true)StopPageTransition();}
}
