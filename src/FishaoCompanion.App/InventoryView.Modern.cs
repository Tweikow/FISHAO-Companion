using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using FishaoCompanion.Core;
using static FishaoCompanion.App.Ui;
namespace FishaoCompanion.App;
internal sealed partial class InventoryView
{
    private int activeTab;
    private int threshold;
    private readonly Button[] tabs=new Button[4];
    private Slider thresholdSlider=null!;
    private readonly System.Windows.Threading.DispatcherTimer thresholdSave=new(){Interval=TimeSpan.FromMilliseconds(300)};
    private readonly System.Windows.Threading.DispatcherTimer freshnessClock=new(){Interval=TimeSpan.FromMinutes(1)};
    private readonly TextBlock stockQuantity=Text("",11,"#A8B9CA"),advisedQuantity=Text("",11,"#A8B9CA");
    private static Border CompactCard(params UIElement[] content){var card=Card(content);card.Padding=new Thickness(10);card.CornerRadius=new CornerRadius(7);card.Margin=new Thickness(0,0,0,8);return card;}
    private readonly TextBlock advised=Text("",20,"#64DED4",true),stock=Text("",20,"#FFD873",true),displayedTotal=Text("",13,"#FFD873"),thresholdLabel=Text("",12,"#64DED4");
    private readonly Border opportunities=new(){Visibility=Visibility.Collapsed};
    private readonly StackPanel detailsPanel=Column();
    private (string Id,Variant Variant)? detailKey;
    internal int ActiveTab=>activeTab;
    internal int RecommendationCount=>items.Count(x=>x.Recommendation.Recommended);
    internal decimal RecommendationValue=>items.Where(x=>x.Recommendation.Recommended).Sum(x=>x.Recommendation.Value??0);
    private FrameworkElement BuildHeading()
    {
        threshold=SaleRecommendations.Threshold(model.Store.Get("inventory-sale-threshold",95));
        freshnessClock.Tick+=(_,_)=>RefreshRecommendations();
        thresholdSave.Tick+=(_,_)=>{thresholdSave.Stop();model.Store.Set("inventory-sale-threshold",threshold);};
        Loaded+=(_,_)=>{threshold=SaleRecommendations.Threshold(model.Store.Get("inventory-sale-threshold",95));thresholdSlider.Value=threshold;RefreshRecommendations();freshnessClock.Start();};Unloaded+=(_,_)=>{freshnessClock.Stop();if(thresholdSave.IsEnabled){thresholdSave.Stop();model.Store.Set("inventory-sale-threshold",threshold);}};
        var line=new Grid();line.ColumnDefinitions.Add(new(){Width=new GridLength(1,GridUnitType.Star)});line.ColumnDefinitions.Add(new(){Width=GridLength.Auto});
        line.Children.Add(Column(Text("◇ Inventaire",18,bold:true),Text("Prix observés · valorisation estimée",10,"#A8B9CA")));var commands=Row(synchronize,cancelSync);Grid.SetColumn(commands,1);line.Children.Add(commands);
        var cards=new Grid();cards.ColumnDefinitions.Add(new());cards.ColumnDefinitions.Add(new());
        stock.Margin=advised.Margin=new Thickness(0,0,0,3);stockQuantity.Margin=advisedQuantity.Margin=new Thickness(0);
        var left=CompactCard(Text("Valeur totale du stock",11,"#A8B9CA"),stock,stockQuantity);var right=CompactCard(Text("Ventes conseillées",11,"#A8B9CA"),advised,advisedQuantity);right.BorderBrush=Color("#487F7C");right.BorderThickness=new Thickness(1);right.Margin=new Thickness(5,0,0,8);Grid.SetColumn(right,1);cards.Children.Add(left);cards.Children.Add(right);
        return Column(line,cards,syncStatus);
    }
    private FrameworkElement BuildTabs()
    {
        var grid=new Grid();for(int i=0;i<4;i++){grid.ColumnDefinitions.Add(new());int index=i;tabs[i]=Button(new[]{"Tous","Normal","Shiny","À vendre"}[i],()=>SetTab(index));tabs[i].Margin=new Thickness(0,0,4,6);Grid.SetColumn(tabs[i],i);grid.Children.Add(tabs[i]);}
        var slider=thresholdSlider=new Slider{Minimum=80,Maximum=100,TickFrequency=1,IsSnapToTickEnabled=true,Value=threshold,Margin=new Thickness(0,4,0,4)};
        slider.ValueChanged+=(_,_)=>SetThreshold((int)slider.Value);
        var marks=new Grid();for(int i=0;i<3;i++){marks.ColumnDefinitions.Add(new());var label=Text(new[]{"80 %","90 %","100 %"}[i],10,"#A8B9CA");label.Margin=new Thickness(0);label.HorizontalAlignment=i==0?HorizontalAlignment.Left:i==1?HorizontalAlignment.Center:HorizontalAlignment.Right;Grid.SetColumn(label,i);marks.Children.Add(label);}
        opportunities.Child=CompactCard(Text("↗ Opportunités de vente",13,bold:true),thresholdLabel,slider,marks);
        return grid;
    }
    internal void SetTab(int index)
    {
        activeTab=Math.Clamp(index,0,3);focusedFish=null;resetFocus.Visibility=Visibility.Collapsed;
        opportunities.Visibility=activeTab==3?Visibility.Visible:Visibility.Collapsed;
        if(activeTab==3)sortSpec=new("Proximity",System.ComponentModel.ListSortDirection.Descending);
        Filter();
    }
    internal void SetThreshold(int value)
    {
        threshold=SaleRecommendations.Threshold(value);thresholdSave.Stop();thresholdSave.Start();
        if(thresholdSlider.Value!=threshold)thresholdSlider.Value=threshold;
        RefreshRecommendations();
    }
    internal void RefreshRecommendations(DateTimeOffset? at=null)
    {
        // Reuse workspace snapshots; no SQLite read, network or Workspace.Reload per tick.
        var now=at??DateTimeOffset.UtcNow;
        foreach(var item in items)item.Recommendation=SaleRecommendations.Evaluate(item.FishId,item.Variant,item.Quantity,item.CanOpenMarket,model.History(item.FishId,item.Variant),threshold,now);
        Filter();if(detailKey is {} key)ShowDetails(items.SingleOrDefault(x=>x.FishId==key.Id&&x.Variant==key.Variant));
    }
    private bool MatchesTab(InventoryItem item)=>activeTab switch{1=>item.Variant==Variant.Normal,2=>item.Variant==Variant.Shiny,3=>item.Recommendation.Recommended,_=>true};
    private void UpdateFinancials()
    {
        int unknown=items.Where(x=>x.Price==null).Sum(x=>x.Quantity);stock.Text=$"{items.Sum(x=>(decimal)(x.Price??0)):N0} FB";stockQuantity.Text=$"{items.Sum(x=>x.Quantity):N0} poissons"+(unknown>0?$" · partielle ({unknown} sans prix)":" · estimation");
        advised.Text=$"{RecommendationValue:N0} FB";advisedQuantity.Text=$"{items.Where(x=>x.Recommendation.Recommended).Sum(x=>x.Quantity):N0} poissons à vendre";
        tabs[3].Content=$"À vendre ({RecommendationCount})";for(int i=0;i<4;i++)tabs[i].BorderBrush=Color(i==activeTab?"#64DED4":"#344655");
        thresholdLabel.Text=$"Prix ≥ {threshold} % du maximum observé · 3 jours minimum · prix ≤ 6 h";
        var rows=Visible().ToArray();displayedTotal.Text=$"{rows.Length} espèces / variantes · {rows.Sum(x=>x.Quantity):N0} poissons affichés · {rows.Sum(x=>(decimal)(x.Price??0)):N0} FB"+(rows.Any(x=>x.Price==null)?" (partiel)":"");
    }
    internal void ToggleDetails(InventoryItem item){if(detailKey==(item.FishId,item.Variant))ShowDetails(null);else ShowDetails(item);}
    private void ShowDetails(InventoryItem? item)
    {
        detailsPanel.Children.Clear();detailKey=item==null?null:(item.FishId,item.Variant);if(item==null)return;
        var r=item.Recommendation;
        var chart=new PriceHistoryChart(r.History.Points);
        string Money(decimal? value)=>value is {} n?$"{n:N0} FB":"Inconnu";
        Grid Pair(UIElement left,UIElement right)
        {
            var grid=new Grid();grid.ColumnDefinitions.Add(new());grid.ColumnDefinitions.Add(new(){Width=GridLength.Auto});
            grid.Children.Add(left);Grid.SetColumn(right,1);grid.Children.Add(right);return grid;
        }
        var close=Button("×",()=>ShowDetails(null));close.Padding=new Thickness(7,2,7,2);close.Margin=new Thickness(8,0,0,0);close.VerticalAlignment=VerticalAlignment.Top;close.ToolTip="Fermer la fiche";
        var identity=Row(new FishPortraitView{Host=(OverlayWindow)HostWindow,FishId=item.FishId,Width=36,Height=36},Column(Text(item.Name,15,bold:true),Text(item.IdentityLabel,11,"#FFD873"),Text($"{item.Quantity:N0} en stock",12)));
        var price=Column(Text(item.UnitValue,21,"#64DED4",true),Text(item.ProximityLabel+" du max.",12));price.HorizontalAlignment=HorizontalAlignment.Right;
        var metrics=new Grid();foreach(int _ in Enumerable.Range(0,4))metrics.ColumnDefinitions.Add(new());
        decimal? difference=r.Current is {} current&&r.History.Maximum is {} maximum?(decimal)current.Value-maximum:null;
        var values=new[]{("Minimum",Money(r.History.Minimum),"#F3939C"),("Moyenne",r.History.Mean is {} mean?$"{mean:N0} FB":"Inconnue","#EDF3FA"),("Maximum",Money(r.History.Maximum),"#EDF3FA"),("Écart au max.",difference is {} delta?$"{delta:+0;-0;0} FB":"Inconnu","#64DED4")};
        for(int i=0;i<values.Length;i++){var (label,value,color)=values[i];var field=Column(Text(label,11),Text(value,12,color));field.Margin=new Thickness(0,6,i==3?0:8,0);Grid.SetColumn(field,i);metrics.Children.Add(field);}
        var range=Pair(Text("0 FB",10),Text("Maximum historique : "+Money(r.History.Maximum),10));
        var recommendation=Column(Text(r.Status,12,r.Recommended?"#64DED4":"#EDF3FA"),Text(r.Percent is {} percent?$"{Math.Max(0,100-percent):N1} % sous le maximum":"Proximité inconnue",11));recommendation.HorizontalAlignment=HorizontalAlignment.Right;
        var valuation=Pair(Column(Text("Valeur du stock",12),Text(Money(r.Value),18,"#FFD873",true)),recommendation);valuation.Margin=new Thickness(0,10,0,3);
        var graph=Column(Text("Historique des prix",13,bold:true),chart,
            Pair(Text("Valeur du stock au prix maximum",11),Text(Money(r.MaximumValue),11,"#FFD873")),
            Pair(Text("Gain supplémentaire si le max revient",11),Text(Money(r.PotentialGain),11)),
            Text("Le retour au prix maximum n’est pas garanti.",10));
        var graphFrame=new Border{Child=graph,Background=Color("#101B24"),CornerRadius=new CornerRadius(7),Padding=new Thickness(10),Margin=new Thickness(0,4,0,8)};
        var open=Button("Ouvrir dans le Marché",()=>OpenMarket(item));open.Margin=new Thickness(0);open.Padding=new Thickness(10,6,10,6);open.Foreground=Color("#64DED4");
        var body=Column(Pair(identity,Row(price,close)),metrics,new ProgressBar{Minimum=0,Maximum=100,Value=(double)(r.Percent??0),Foreground=Color("#64DED4"),Height=4},range,
            new Border{BorderBrush=Color("#344655"),BorderThickness=new Thickness(0,1,0,0),Margin=new Thickness(0,5,0,0)},valuation,graphFrame,open);
        var frame=new Border{Child=body,Background=Color("#1C2E3A"),BorderBrush=Color("#64DED4"),BorderThickness=new Thickness(1),CornerRadius=new CornerRadius(7),Padding=new Thickness(12)};
        detailsPanel.Children.Add(new ScrollViewer{Content=frame,MaxHeight=350,VerticalScrollBarVisibility=ScrollBarVisibility.Auto});
    }
}
