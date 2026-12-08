using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Media;
using FishaoCompanion.Core;

namespace FishaoCompanion.App;

public partial class OverlayWindow
{
    private bool customMode;
    private double[]? customGeometry;
    private OverlayDashboard compactDashboard=null!,customDashboard=null!;
    private string? displayProfile;
    private bool CustomHome=>customMode&&currentPage.View==null;
    private string HomeMode=>customMode?"custom":bannerMode?"banner":"panel";
    private string DisplayProfile=>FormattableString.Invariant($"{CurrentWorkArea.Width:0}x{CurrentWorkArea.Height:0}");
    private string GeometryKey(string mode)=>"overlay-home-v4-"+DisplayProfile+"-"+mode;
    private void InitializeDashboards()
    {
        compactDashboard=new(this,OverlayWidgetDefaults.Create(),false);customDashboard=new(this,model.Store.Get("overlay-custom-widgets-v1",OverlayWidgetDefaults.Create()),true);
        CompactHost.Content=compactDashboard;CustomHost.Content=customDashboard;
        var previous=model.Store.Get("overlay-custom-widgets-v1",Array.Empty<OverlayWidget>());if(previous.Any(x=>x.Id is "recommendation" or "actions" or "button-correct" or "button-tools" or "history-count"))SaveCustomWidgets(customDashboard.Layout);
    }
    internal void SaveCustomWidgets(OverlayWidget[] widgets)=>model.Store.Set("overlay-custom-widgets-v1",widgets);
    private void EditCustomClick(object sender,RoutedEventArgs e)
    {
        if(customDashboard.Editing)FinishCustomEditing();else OrganizeCustomClick(sender,e);
    }
    internal void FinishCustomEditing(){customDashboard.SetEditing(false);CustomLayoutButton.Content="Organiser les blocs du mode personnalisé →";UpdateBannerScale();}
    private void OrganizeCustomClick(object sender,RoutedEventArgs e)
    {
        if(customDashboard.Editing){FinishCustomEditing();return;}
        LayoutChoice.SelectedIndex=2;ShowHome();customDashboard.SetEditing(true);CustomLayoutButton.Content="Terminer l’édition";UpdateBannerScale();
    }
    private double[] HomeBounds(string mode)
    {
        var area=CurrentWorkArea;var size=OverlayPresentation.Home(area.Width,area.Height,mode);
        var saved=model.Store.Get(GeometryKey(mode),new[]{size.Width,size.Height,double.IsFinite(Left)?Left:area.Right-size.Width-18,double.IsFinite(Top)?Top:area.Top+20});
        if(saved.Length!=4||saved.Any(x=>!double.IsFinite(x)))saved=new[]{size.Width,size.Height,area.Right-size.Width-18,area.Top+20};
        return Core.WindowGeometry.FitOverlay(saved[0],saved[1],saved[2],saved[3],area.Left,area.Top,area.Width,area.Height,1,1);
    }
    internal void RefreshDisplayProfile(){CheckDisplayProfile();ConstrainToDisplay();}
    private void CheckDisplayProfile()
    {
        if(!ready||native?.IsInteracting==true||animatingBounds||fittingDisplay)return;
        string profile=DisplayProfile;if(displayProfile==profile)return;
        string? previousProfile=displayProfile;
        double[]? activeHome=currentPage.View==null?CurrentBounds():bannerMode?bannerGeometry:customMode?customGeometry:homeGeometry;
        if(activeHome==null&&previousProfile!=null)activeHome=model.Store.Get("overlay-home-v4-"+previousProfile+"-"+HomeMode,HomeBounds(HomeMode));
        displayProfile=profile;
        if(previousProfile!=null&&activeHome is {Length:4}){
            // A monitor change carries the live presentation. An old destination
            // profile must never replace it with a previous banner/panel size.
            var area=CurrentWorkArea;
            var moved=OverlayPresentation.FitHome(activeHome[0],activeHome[1],Left,Top,area.Left,area.Top,area.Width,area.Height);
            model.Store.Set(GeometryKey(HomeMode),moved);
            if(bannerMode)bannerGeometry=moved;else if(customMode)customGeometry=moved;else homeGeometry=moved;
            if(currentPage.View==null)SetDisplayBounds(moved[0],moved[1],moved[2],moved[3]);
            else{var size=PageDimensions();SetDisplayBounds(size[0],size[1],Left,Top);}
        }else if(currentPage.View==null){
            var bounds=HomeBounds(HomeMode);bounds[2]=Left;bounds[3]=Top;SetDisplayBounds(bounds[0],bounds[1],bounds[2],bounds[3]);
            if(bannerMode)bannerGeometry=CurrentBounds();else if(customMode)customGeometry=CurrentBounds();
        }else{var size=PageDimensions();SetDisplayBounds(size[0],size[1],Left,Top);}
        ApplyHomeLayout();
    }
    private double[] PageDimensions()
    {
        var area=CurrentWorkArea;var defaults=OverlayPresentation.Page(area.Width,area.Height);
        var key=PageSizeKey();var preferred=currentPage.View is ProfileView?new[]{Math.Min(800,defaults.Width),defaults.Height}:new[]{defaults.Width,defaults.Height};var size=key==null?new[]{defaults.Width,defaults.Height}:model.Store.Get("overlay-page-v4-"+DisplayProfile+"-"+key,preferred);
        return size.Length==2&&size.All(x=>double.IsFinite(x)&&x>0)?size:new[]{defaults.Width,defaults.Height};
    }
    internal UIElement DashboardContent(string id,double textScale=1,string alignment="Left",string? color=null)
    {
        TextBlock Text(TextBlock source,double size=14,string? tone=null){var t=new TextBlock{FontSize=size*textScale,TextAlignment=Enum.TryParse<TextAlignment>(alignment,out var align)?align:TextAlignment.Left,TextWrapping=TextWrapping.NoWrap};t.SetBinding(TextBlock.TextProperty,new Binding(nameof(TextBlock.Text)){Source=source});if(color!=null)t.Foreground=Ui.Color(color);else if(tone!=null)t.SetResourceReference(TextBlock.ForegroundProperty,tone);else t.SetBinding(TextBlock.ForegroundProperty,new Binding(nameof(TextBlock.Foreground)){Source=source});return t;}
        StackPanel Column(params UIElement[] elements){var panel=new StackPanel();foreach(var element in elements)panel.Children.Add(element);return panel;}
        TextBlock Label(string value)=>new(){Text=value,FontSize=10*textScale,Foreground=color==null?Ui.Color("#A8B9CA"):Ui.Color(color),TextAlignment=Enum.TryParse<TextAlignment>(alignment,out var align)?align:TextAlignment.Left};
        UIElement Navigation(){var row=new StackPanel{Orientation=Orientation.Horizontal};row.Children.Add(Ui.Button("Inventaire",OpenInventoryPanel));row.Children.Add(Ui.Button("Marché",OpenMarketPanel));row.Children.Add(Ui.Button("Farm",OpenFarmPanel));return row;}
        TextBlock Counts(TextBlock count,TextBlock species){
            var summary=new TextBlock{FontSize=10*textScale,TextWrapping=TextWrapping.NoWrap};
            Run Value(TextBlock source,string? tone=null){var run=new Run();run.SetBinding(Run.TextProperty,new Binding(nameof(TextBlock.Text)){Source=source});if(color!=null)run.Foreground=Ui.Color(color);else if(tone!=null)run.SetResourceReference(TextElement.ForegroundProperty,tone);else run.SetBinding(TextElement.ForegroundProperty,new Binding(nameof(TextBlock.Foreground)){Source=source});return run;}
            summary.Inlines.Add(Value(count));summary.Inlines.Add(new Run(" prises · "){Foreground=color!=null?Ui.Color(color):Ui.Color("#A8B9CA")});summary.Inlines.Add(Value(species,"Cyan"));summary.Inlines.Add(new Run(" espèces"){Foreground=color!=null?Ui.Color(color):Ui.Color("#A8B9CA")});return summary;
        }
        UIElement History(){
            var row=new Grid();
            var fields=new[]{("Minimum",PriceMin),("Moyenne",PriceMean),("Maximum",PriceMax)};
            for(int i=0;i<fields.Length;i++){
                row.ColumnDefinitions.Add(new(){Width=GridLength.Auto});
                var cell=Column(Label(fields[i].Item1),Text(fields[i].Item2,17));cell.Margin=new Thickness(i==0?0:12,3,0,0);Grid.SetColumn(cell,i);row.Children.Add(cell);
            }
            var heading=Label("Historique du prix");heading.Margin=new Thickness(0,0,0,5);return Column(heading,row);
        }
        UIElement Zone(){var grid=new DockPanel();var reset=Ui.Button("↺",()=>ResetZoneClick(this,new RoutedEventArgs()));reset.Padding=new Thickness(5,0,5,0);reset.Margin=new Thickness(5,0,0,0);DockPanel.SetDock(reset,Dock.Right);grid.Children.Add(reset);grid.Children.Add(Label("Zone"));return Column(grid,Text(ZoneValue,19,"Gold"),Counts(ZoneCount,ZoneSpecies));}
        UIElement Today()=>Column(Label("Aujourd’hui"),Text(SessionValue,19,"Gold"),Counts(SessionCount,SessionCosts));
        switch(id){
            case "button-inventory":return Ui.Button("Inventaire",OpenInventoryPanel);case "button-market":return Ui.Button("Marché",OpenMarketPanel);case "button-farm":return Ui.Button("Farm",OpenFarmPanel);case "button-zone-reset":return Ui.Button("↺ Zone",()=>ResetZoneClick(this,new RoutedEventArgs()));
            case "zone-count":return Column(Label("Prises Zone"),Text(ZoneCount,22));case "zone-value":return Column(Label("Valeur Zone"),Text(ZoneValue,22,"Gold"));case "zone-species":return Column(Label("Espèces Zone"),Text(ZoneSpecies,22,"Cyan"));case "today-count":return Column(Label("Prises du jour"),Text(SessionCount,22));case "today-value":return Column(Label("Valeur du jour"),Text(SessionValue,22,"Gold"));case "today-species":return Column(Label("Espèces du jour"),Text(SessionCosts,22,"Cyan"));case "price-age":return Text(PriceAge,12,"Muted");
            case "portrait":var image=new Image{Width=64*PortraitSizeSlider.Value/100,Stretch=Stretch.Uniform};image.SetBinding(Image.SourceProperty,new Binding(nameof(Image.Source)){Source=FishPortrait});var portrait=new Grid();portrait.Children.Add(image);var fallback=new TextBlock{Text="◈",FontSize=26,HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center,Foreground=Ui.Color("#A8B9CA")};fallback.SetBinding(VisibilityProperty,new Binding(nameof(TextBlock.Visibility)){Source=FishPortraitFallback});portrait.Children.Add(fallback);return portrait;
            case "identity":return Column(Text(FishName,18),Column(Text(FishStars,10,"Gold"),Text(FishMeta,11,"Muted"),Text(FishOwned,11,"Cyan")));
            case "price":return Column(Label("Dernier poisson"),Text(FishValue,27,"Gold"),Text(PriceChange,15));
            case "history":return History();
            case "zone":return Zone();case "today":return Today();
            case "name":return Text(FishName,18);case "stars":return Text(FishStars,16,"Gold");case "size":return Text(FishMeta);case "owned":return Text(FishOwned,14,"Cyan");case "origin":return Text(CaptureOrigin,12,"Muted");case "value":return Text(FishValue,27,"Gold");case "change":return Text(PriceChange,20);case "minimum":return Column(Label("Minimum"),Text(PriceMin));case "mean":return Column(Label("Moyenne"),Text(PriceMean));case "maximum":return Column(Label("Maximum"),Text(PriceMax));case "stock":return Column(Label("Inventaire"),Text(InventoryValue,22,"Gold"));case "status":return Text(OverlayStatus,11,"Muted");case "navigation":return Navigation();case "title":return Label("FISHAO Companion");default:return Label(id);
        }
    }
    private void RefreshDashboards()
    {
        if(compactDashboard==null)return;
        foreach(var dashboard in new[]{compactDashboard,customDashboard})foreach(var text in Descendants(dashboard).OfType<TextBlock>()){
            string? summary=text.Tag switch{"zone-summary"=>$"{ZoneCount.Text} prises · {ZoneSpecies.Text} espèces","today-summary"=>$"{SessionCount.Text} prises · {SessionCosts.Text} espèces","history-summary"=>$"{PriceMin.Text} / {PriceMean.Text} / {PriceMax.Text}",_=>null};if(summary!=null)text.SetCurrentValue(TextBlock.TextProperty,summary);
        }
    }
}
