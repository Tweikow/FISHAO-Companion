using System.Windows;
using System.Windows.Controls;

namespace FishaoCompanion.App;

public partial class OverlayWindow
{
    private sealed record OverlayPage(string Title,UIElement? View,bool Scroll,double PreferredWidth,double PreferredHeight=650);
    private OverlayPage currentPage=new("Pêche",null,false,440);
    private readonly Stack<OverlayPage> pageHistory=new();
    private readonly List<OverlayDialog> dialogs=[];
    private double[]? homeGeometry;
    private bool ending;
    private bool fittingDisplay;
    private bool layoutAnimations,animatingBounds;
    private Rect CurrentWorkArea=>OverlayDisplay.WorkArea(new System.Windows.Interop.WindowInteropHelper(this).Handle);
    private void QueueHomeFit(){}
    private void TrimHomeWhitespace(){}
    internal void ConstrainToDisplay()
    {
        if(fittingDisplay||animatingBounds||native?.IsInteracting==true||WindowState!=WindowState.Normal)return;
        var handle=new System.Windows.Interop.WindowInteropHelper(this).Handle;var actual=OverlayDisplay.WindowBoundsPixels(handle);double scale=OverlayDisplay.Scale(handle);
        SetDisplayBounds(Width,Height,actual.IsEmpty?Left:actual.Left/scale,actual.IsEmpty?Top:actual.Top/scale,CurrentWorkArea);
    }
    internal void BeginDisplayMove(){CancelBoundsAnimation();MaxWidth=double.PositiveInfinity;MaxHeight=double.PositiveInfinity;}
    internal void FinishDisplayMove()
    {
        CheckDisplayProfile();ConstrainToDisplay();PersistViewGeometry();
        if(currentPage.View!=null){var saved=HomeBounds(HomeMode);saved[2]=Left;saved[3]=Top;if(bannerMode)bannerGeometry=saved;else if(customMode)customGeometry=saved;else homeGeometry=saved;}
    }
    private void SetDisplayBounds(double width,double height,double left,double top,Rect? area=null,bool animate=false)
    {
        if(fittingDisplay||WindowState!=WindowState.Normal)return;
        fittingDisplay=true;
        try{
            var work=area??OverlayDisplay.WorkAreaAt(new System.Windows.Interop.WindowInteropHelper(this).Handle,left,top);MinWidth=currentPage.View==null?1:Math.Min(560,work.Width);MinHeight=currentPage.View==null?1:Math.Min(380,work.Height);MaxWidth=work.Width;MaxHeight=work.Height;
            var fitted=Core.WindowGeometry.FitOverlay(width,height,left,top,work.Left,work.Top,work.Width,work.Height,MinWidth,MinHeight);
            CancelBoundsAnimation();
            Width=fitted[0];Height=fitted[1];Left=fitted[2];Top=fitted[3];

        }finally{fittingDisplay=false;}
    }
    private double[] CurrentBounds()=>NavigationBounds(new[]{(double)GetAnimationBaseValue(WidthProperty),(double)GetAnimationBaseValue(HeightProperty),Left,Top});
    private string? PageSizeKey()=>ReferenceEquals(currentPage.View,SettingsContent)?"settings":currentPage.View switch {ProfileView=>"profile",DiagnosticsView=>"diagnostics",InventoryView=>"inventory",MarketView or MarketFishView=>"market",FarmView {IsGarden:true}=>"garden",FarmView=>"farm",FishDexView=>"fishdex",_=>null};
    private void PersistViewGeometry()
    {
        if(!ready)return;
        CancelBoundsAnimation();
        if(currentPage.View==null){var saved=CurrentBounds();model.Store.Set(GeometryKey(HomeMode),saved);if(bannerMode)bannerGeometry=saved;else if(customMode)customGeometry=saved;}
        else if(PageSizeKey() is {} key)model.Store.Set("overlay-page-v4-"+DisplayProfile+"-"+key,CurrentBounds()[..2]);
    }
    private double[] SaveOverlayGeometry()
    {
        PersistViewGeometry();
        var bounds=bannerMode?(bannerGeometry??HomeBounds(HomeMode)):customMode?(customGeometry??HomeBounds(HomeMode)):(homeGeometry??CurrentBounds());
        model.Store.Set(GeometryKey(HomeMode),bounds);
        model.Store.Set(bannerMode?"overlay-banner-bounds":"overlay-bounds",bounds);
        return bounds;
    }
    private void RenderPage(OverlayPage page)
    {
        PersistViewGeometry();
        // Capture the home rectangle before changing page, minimum size or visibility.
        if(currentPage.View==null&&page.View!=null&&!bannerMode&&!customMode&&homeGeometry==null)homeGeometry=CurrentBounds();
        if(PageHost.Content is ScrollViewer oldScroll)oldScroll.Content=null;
        PageHost.Content=null;currentPage=page;UpdateActionBar();settingsVisible=ReferenceEquals(page.View,SettingsContent);
        bool home=page.View==null;LastFishHeading.Visibility=home?Visibility.Visible:Visibility.Collapsed;BodyScroll.Visibility=home?Visibility.Visible:Visibility.Collapsed;PanelHost.Visibility=home?Visibility.Collapsed:Visibility.Visible;
        ApplyHomeLayout();
        if(home){
            var saved=bannerMode?bannerGeometry:customMode?customGeometry:homeGeometry;
            saved??=HomeBounds(HomeMode);
            if(saved is {Length:4})SetDisplayBounds(saved[0],saved[1],saved[2],saved[3],animate:!bannerMode);
            else ConstrainToDisplay();
            homeGeometry=null;NormalContent.Visibility=Visibility.Visible;if(navigationHandle!=null&&saved is {Length:4})compactNavigationHeight=saved[1];UpdateBannerScale();RefreshState();ApplyNavigationLayout();AnimatePage();return;
        }
        var work=CurrentWorkArea;
        var size=PageDimensions();
        SetDisplayBounds(size[0],size[1],Left,Top,work,true);
        ApplyNavigationLayout();
        PanelTitle.Text=page.Title;PanelTitle.Visibility=page.View is InventoryView?Visibility.Collapsed:Visibility.Visible;
        PageHost.Content=page.Scroll?new ScrollViewer{Content=page.View,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled}:page.View;AnimatePage();
    }
    private void UpdateActionBar()
    {
        StatisticsShortcut.Visibility=currentPage.View==null?Visibility.Collapsed:Visibility.Visible;ActionBar.Columns=currentPage.View==null?5:6;RefreshHeaderLayout();
        Button? active=currentPage.View==null?FishingShortcut:currentPage.View is InventoryView?InventoryShortcut:currentPage.View is FishDexView?FishDexShortcut:currentPage.View is FarmView?FarmShortcut:currentPage.View is MarketView or MarketFishView?MarketShortcut:null;
        foreach(var button in new[]{FishingShortcut,InventoryShortcut,MarketShortcut,FishDexShortcut,FarmShortcut,StatisticsShortcut}){
            originalThemeColors.Remove(button);
            button.Background=Ui.Color(button==active?"#286965":"#233B4B");
            button.BorderBrush=Ui.Color(button==active?"#64DED4":"#3A5264");button.BorderThickness=new Thickness(1);
            System.Windows.Automation.AutomationProperties.SetItemStatus(button,button==active?"Page actuelle":"");
        }
    }
    internal void OpenPage(string title,UIElement view,bool scroll=false,double width=760,double height=650)
    {
        if(native?.IsClickThrough==true)SetThrough(false);
        if(ReferenceEquals(currentPage.View,view)){PanelTitle.Text=title;return;}
        // Retain recent back navigation without retaining an unlimited number of WPF views.
        if(pageHistory.Count>=16){var recent=pageHistory.Take(15).Reverse().ToArray();pageHistory.Clear();foreach(var previous in recent)pageHistory.Push(previous);}
        pageHistory.Push(currentPage);RenderPage(new(title,view,scroll,width,height));
    }
    internal Action PresentDialog(OverlayDialog dialog,string title,StackPanel body,double width)
    {
        dialogs.Add(dialog);OverlaySettingsButton.IsEnabled=PinButton.IsEnabled=false;FishingShortcut.IsEnabled=InventoryShortcut.IsEnabled=MarketShortcut.IsEnabled=FishDexShortcut.IsEnabled=FarmShortcut.IsEnabled=StatisticsShortcut.IsEnabled=false;if(dialog.FixedActions is {} actions){var layout=new DockPanel();DockPanel.SetDock(actions,Dock.Top);layout.Children.Add(actions);layout.Children.Add(new ScrollViewer{Content=body,VerticalScrollBarVisibility=ScrollBarVisibility.Auto});OpenPage(title,layout,false,Math.Max(440,width));}else OpenPage(title,body,true,Math.Max(440,width));
        return ()=>{dialogs.Remove(dialog);OverlaySettingsButton.IsEnabled=PinButton.IsEnabled=dialogs.Count==0;FishingShortcut.IsEnabled=InventoryShortcut.IsEnabled=MarketShortcut.IsEnabled=FishDexShortcut.IsEnabled=FarmShortcut.IsEnabled=StatisticsShortcut.IsEnabled=dialogs.Count==0;if(!ending&&pageHistory.Count>0)RenderPage(pageHistory.Pop());};
    }
    internal void ShowHome()
    {
        while(dialogs.Count>0)dialogs[^1].Close();pageHistory.Clear();RenderPage(new("Pêche",null,false,440));
    }
    private void PanelBackClick(object sender,RoutedEventArgs e)
    {
        if(dialogs.Count>0){dialogs[^1].Close();return;}
        if(pageHistory.Count>0)RenderPage(pageHistory.Pop());else ShowHome();
    }
    private void PanelHomeClick(object sender,RoutedEventArgs e)=>ShowHome();
    internal void BackToPreviousPage()=>PanelBackClick(this,new RoutedEventArgs());
    private const double CatalogueWidth=1000,CatalogueHeight=900;
    private void FishDexClick(object sender,RoutedEventArgs e)=>OpenFishDexPanel();
    internal void OpenFishDexPanel()=>OpenPage("FishDex",new FishDexView(this,model),false,CatalogueWidth,CatalogueHeight);
    private void StatisticsClick(object sender,RoutedEventArgs e)=>OpenStatisticsPanel();
    internal void OpenStatisticsPanel()=>OpenPage("Statistiques",new StatisticsView(this,model),false,1100,900);
    private void FarmClick(object sender,RoutedEventArgs e)=>OpenFarmPanel();
    internal void OpenPlayerSettings(){RefreshCatchCalibrationHint();OpenPage("Paramètres",SettingsContent,true,CatalogueWidth,740);}
    internal void OpenGardenPanel()=>OpenPage("Jardin",new FarmView(this,model,true),false,CatalogueWidth,CatalogueHeight);
    internal void OpenFarmPanel()=>OpenPage("Farm du jour",new FarmView(this,model),false,CatalogueWidth,CatalogueHeight);
    internal void OpenMarketPanel()=>OpenPage("Marché",new MarketView(this,model),false,CatalogueWidth,CatalogueHeight);
    internal void OpenInventoryPanel()=>OpenPage("Mon inventaire",new InventoryView(this,model),false,CatalogueWidth,CatalogueHeight);
    internal void ResetOverlayLayout()
    {
        ShowHome();SetHomePreset(1);var area=CurrentWorkArea;SetDisplayBounds(Width,Height,area.Right-Width-18,area.Top+20);PersistViewGeometry();
    }
    private void SetHomePreset(double factor)
    {
        var area=CurrentWorkArea;var size=Core.OverlayPresentation.Home(area.Width,area.Height,HomeMode);
        var saved=HomeBounds(HomeMode);saved[0]=Math.Min(area.Width,size.Width*factor);saved[1]=Math.Min(area.Height,size.Height*factor);
        model.Store.Set(GeometryKey(HomeMode),saved);
        if(bannerMode)bannerGeometry=saved;else if(customMode)customGeometry=saved;else homeGeometry=saved;
        if(currentPage.View==null){SetDisplayBounds(saved[0],saved[1],saved[2],saved[3]);homeGeometry=null;UpdateBannerScale();}
    }
}
