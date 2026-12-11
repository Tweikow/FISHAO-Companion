using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace FishaoCompanion.App;

public partial class OverlayWindow
{
    private void RefreshHeaderLayout()
    {
        if(HeaderNavigation==null||Width<=0)return;
        BrandGlyph.FontSize=18;BrandGlyph.Margin=new Thickness(0,0,6,0);
        ApplicationVersion.Text=AppVersion.Display;ApplicationVersion.Visibility=Width>=350?Visibility.Visible:Visibility.Collapsed;
        BrandName.FontSize=16;CompanionBrand.FontSize=13;
        foreach(var button in new[]{FishingShortcut,InventoryShortcut,MarketShortcut,FishDexShortcut,FarmShortcut,StatisticsShortcut}){button.FontSize=12;button.Height=26;button.Padding=new Thickness(6,3,6,3);}
        foreach(var button in new[]{PinButton,OverlaySettingsButton,HeaderMinimizeButton,HeaderCloseButton}){button.Width=26;button.Height=26;button.Padding=new Thickness(0);button.Margin=new Thickness(1,0,0,0);}
        PinButton.FontSize=16;HeaderStock.FontSize=12;HeaderStock.Margin=new Thickness(0,0,6,0);HeaderStock.ToolTip="Valeur de l’inventaire : "+InventoryValue.Text;
        double TextWidth(string value,double size)=>new FormattedText(value,CultureInfo.CurrentUICulture,FlowDirection.LeftToRight,new Typeface("Segoe UI"),size,Brushes.White,VisualTreeHelper.GetDpi(this).PixelsPerDip).WidthIncludingTrailingWhitespace;
        double available=Math.Max(0,Width-Frame.Padding.Left-Frame.Padding.Right-2);
        double stock=Math.Min(90,TextWidth(HeaderStock.Text,12))+6;
        double commands=stock+108;
        double title=76+TextWidth("FISHAO",16),companion=TextWidth(" Companion",13);
        double navigationWidth=currentPage.View==null?368:520;
        bool full=available>=title+companion+commands+navigationWidth+12;
        bool tabs=available>=title+commands+navigationWidth+12;
        HeaderBrand.Visibility=Visibility.Visible;BrandName.Visibility=Visibility.Visible;
        CompanionBrand.Visibility=available>=320?Visibility.Visible:Visibility.Collapsed;
        NavigationChrome.Visibility=tabs?Visibility.Visible:Visibility.Collapsed;
        HeaderMenuButton.Visibility=tabs?Visibility.Collapsed:Visibility.Visible;
        ActionBar.Width=navigationWidth;
        HeaderMenuButton.Content=available<170?"☰":"Menu ▾";
        HeaderMinimizeButton.Visibility=available<340?Visibility.Collapsed:Visibility.Visible;
        HeaderStock.Visibility=available<190?Visibility.Collapsed:Visibility.Visible;
        PinButton.Visibility=available<150?Visibility.Collapsed:Visibility.Visible;
        OverlaySettingsButton.Visibility=available<70?Visibility.Collapsed:Visibility.Visible;
        HeaderCloseButton.Visibility=available<115?Visibility.Collapsed:Visibility.Visible;
        if(!tabs&&available<title+commands+84)BrandName.Visibility=Visibility.Collapsed;
        if(available<190)HeaderBrand.Visibility=Visibility.Collapsed;
        HeaderCommands.Visibility=available<50?Visibility.Collapsed:Visibility.Visible;
        HeaderNavigation.Margin=new Thickness(3,0,3,0);
        NavigationChrome.Visibility=Visibility.Collapsed;HeaderMenuButton.Visibility=Visibility.Collapsed;
    }
    private void HeaderMenuClick(object sender,RoutedEventArgs e)
    {
        var menu=new ContextMenu{FontSize=13,MinWidth=168,PlacementTarget=HeaderMenuButton,Placement=System.Windows.Controls.Primitives.PlacementMode.Bottom,VerticalOffset=5};
        void Item(string text,Action action,bool active){
            var item=new MenuItem{Header=text,IsChecked=active,FontWeight=active?FontWeights.SemiBold:FontWeights.Normal};
            if(active){item.SetResourceReference(Control.ForegroundProperty,"Cyan");item.SetResourceReference(Control.BackgroundProperty,"Raised");}
            System.Windows.Automation.AutomationProperties.SetItemStatus(item,active?"Page actuelle":"");
            item.Click+=(_,_)=>action();menu.Items.Add(item);
        }
        Item("Accueil",ShowHome,currentPage.View==null);
        Item("Inventaire",OpenInventoryPanel,currentPage.View is InventoryView);
        Item("Marché",OpenMarketPanel,currentPage.View is MarketView or MarketFishView);
        Item("FishDex",OpenFishDexPanel,currentPage.View is FishDexView);
        Item("Farm",OpenFarmPanel,currentPage.View is FarmView {IsGarden:false});
        Item("Jardin",OpenGardenPanel,currentPage.View is FarmView {IsGarden:true});
        Item("Statistiques",OpenStatisticsPanel,currentPage.View is StatisticsView);
        HeaderMenuButton.ContextMenu=menu;menu.IsOpen=true;
    }
}


