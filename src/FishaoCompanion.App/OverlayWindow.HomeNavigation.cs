using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using static FishaoCompanion.App.Ui;
namespace FishaoCompanion.App;
public partial class OverlayWindow
{
    private Button? navigationHandle;private ScrollViewer? homeNavigation;private bool navigationExpanded,navigationSizing;private double compactNavigationHeight;
    internal void ConfigureFailureObservation(bool enabled){monitor.Failures.Enabled=enabled;monitor.Failures.ContextLost();model.Store.Set("observe-escaped-results",enabled);}
    internal bool NavigationExpanded=>navigationExpanded;
    private const double HandleHeight=18;
    private void InitializeHomeNavigation()
    {
        compactNavigationHeight=Height;navigationExpanded=model.Store.Get("home-navigation-expanded-v1",false);
        Shell.RowDefinitions.Insert(3,new(){Height=new GridLength(HandleHeight)});Shell.RowDefinitions.Insert(4,new(){Height=new GridLength(0)});Grid.SetRow(StatusFooter,5);
        var separator=new Border{BorderBrush=Color("#3A5264"),BorderThickness=new Thickness(0,1,0,0),Margin=new Thickness(0,8,0,8)};Grid.SetRow(separator,3);Shell.Children.Add(separator);
        navigationHandle=Button("⌄",()=>SetNavigationExpanded(!navigationExpanded));navigationHandle.Width=44;navigationHandle.Height=16;navigationHandle.FontSize=12;navigationHandle.Padding=new Thickness(0);navigationHandle.Margin=new Thickness(0);navigationHandle.HorizontalAlignment=HorizontalAlignment.Center;navigationHandle.Foreground=Color("#64DED4");navigationHandle.Background=Color("#1C2937");navigationHandle.BorderBrush=Color("#3A5264");navigationHandle.BorderThickness=new Thickness(1);Grid.SetRow(navigationHandle,3);Shell.Children.Add(navigationHandle);
        homeNavigation=new ScrollViewer{Content=NavigationCards(),VerticalScrollBarVisibility=ScrollBarVisibility.Auto,HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled};Grid.SetRow(homeNavigation,4);Shell.Children.Add(homeNavigation);
        SizeChanged+=(_,_)=>{if(navigationSizing||fittingDisplay||animatingBounds||currentPage.View!=null||navigationHandle==null)return;if(navigationExpanded)model.Store.Set("home-navigation-height-v1",Math.Max(32,Height-compactNavigationHeight-HandleHeight));else compactNavigationHeight=Math.Max(1,Height-HandleHeight);ApplyNavigationLayout();};
        ApplyNavigationLayout();
    }
    private StackPanel NavigationCards()
    {
        var root=Column();var grid=new Grid{Margin=new Thickness(0,6,0,0)};grid.ColumnDefinitions.Add(new());grid.ColumnDefinitions.Add(new());
        var items=new (string Icon,string Name,string Description,Action Open)[]{("♙","Profil","Tableau de bord personnel.",()=>OpenPage("Profil",new ProfileView(this,model),false,850,900)),("◇","Inventaire","Stock, ventes et journal.",OpenInventoryPanel),("▤","Marché","Prix et fiches poissons.",OpenMarketPanel),("▱","FishDex","Collection Normal / Shiny.",OpenFishDexPanel),("♧","Farm","Stratégies personnalisées.",OpenFarmPanel),("▥","Statistiques","Sessions et finances.",OpenStatisticsPanel),("▤","Guides","Connaissances et progression.",()=>OpenPage("Guides",new GuidesView(this,model),false,900,900)),("⚙","Paramètres","Configuration et diagnostics.",()=>{var view=new ToolsView(model,this);view.Navigate("Paramètres");OpenPage("Paramètres",view,false,1000,900);})};
        for(int i=0;i<items.Length;i++){var item=items[i];if(i%2==0)grid.RowDefinitions.Add(new(){Height=GridLength.Auto});var button=Button("",item.Open);button.Content=Column(Text(item.Icon+"  "+item.Name,13,"#EDF3FA",true),Text(item.Description,11,"#A8B9CA"));button.HorizontalContentAlignment=HorizontalAlignment.Stretch;button.Padding=new Thickness(10,8,10,6);button.MinHeight=60;button.Margin=new Thickness(i%2==0?0:4,3,i%2==0?4:0,3);button.ToolTip=item.Description;System.Windows.Automation.AutomationProperties.SetAutomationId(button,"HomeCard-"+i);Grid.SetRow(button,i/2);Grid.SetColumn(button,i%2);grid.Children.Add(button);}
        root.Children.Add(grid);root.Children.Add(Button("← Retour à la pêche",()=>{SetNavigationExpanded(false);ShowHome();},true));return root;
    }
    private void FuturePage(string name)=>OpenPage(name,Column(Text(name,23,bold:true),Text("Cette page sera disponible dans une phase ultérieure. Aucun contenu fictif n’est affiché.",14,"#A8B9CA")),true,760,500);
    internal void SetNavigationExpanded(bool value)
    {
        if(navigationHandle==null)return;navigationExpanded=value;model.Store.Set("home-navigation-expanded-v1",value);ApplyNavigationLayout();
    }
    private void ApplyNavigationLayout()
    {
        if(navigationHandle==null||homeNavigation==null||navigationSizing)return;navigationSizing=true;
        try{
            bool home=currentPage.View==null;navigationHandle.Visibility=home?Visibility.Visible:Visibility.Collapsed;homeNavigation.Visibility=home&&navigationExpanded?Visibility.Visible:Visibility.Collapsed;Shell.RowDefinitions[3].Height=home?new GridLength(HandleHeight):new GridLength(0);Shell.RowDefinitions[4].Height=new GridLength(0);
            navigationHandle.Content=navigationExpanded?"⌃":"⌄";navigationHandle.ToolTip=navigationExpanded?"Replier la navigation":"Déplier la navigation";
            if(!home)return;
            double header=Math.Max(26,OverlayHeader.ActualHeight)+OverlayHeader.Margin.Top+OverlayHeader.Margin.Bottom;
            Shell.RowDefinitions[2].Height=new GridLength(Math.Max(1,compactNavigationHeight-header-Frame.Padding.Top-Frame.Padding.Bottom-2));
            double available=Math.Max(0,CurrentWorkArea.Bottom-Top-compactNavigationHeight-HandleHeight);double panel=navigationExpanded?Math.Min(Math.Clamp(model.Store.Get("home-navigation-height-v1",340d),32,900),available):0;
            Shell.RowDefinitions[4].Height=new GridLength(panel);double target=Math.Min(CurrentWorkArea.Bottom-Top,compactNavigationHeight+HandleHeight+panel);
            CancelBoundsAnimation();Height=Math.Max(1,target);UpdateBannerScale();
            if(navigationExpanded&&panel<24){navigationHandle.Visibility=Visibility.Collapsed;homeNavigation.Visibility=Visibility.Collapsed;Shell.RowDefinitions[3].Height=new GridLength(0);Shell.RowDefinitions[4].Height=new GridLength(0);OpenPage("Navigation",NavigationCards(),true,Math.Max(560,Width),650);}
        }finally{navigationSizing=false;}
    }
    private double[] NavigationBounds(double[] actual){if(navigationHandle!=null&&currentPage.View==null){actual[1]=compactNavigationHeight;}return actual;}
}
