using CommunityToolkit.Mvvm.ComponentModel;
using FishaoCompanion.Core;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using static FishaoCompanion.App.Ui;

namespace FishaoCompanion.App;

internal sealed record InventorySort(string Member,ListSortDirection Direction);

internal partial class InventoryItem : ObservableObject
{
    public required Catch[] Captures { get;init; }
    public required string Name { get;init; }
    public required string VariantLabel { get;init; }
    public int Quantity=>Captures.Length;
    public string Size {
        get {
            var known=Captures.Where(c=>c.SizeCm.HasValue).Select(c=>c.SizeCm!.Value).ToArray();
            if(known.Length==0)return "—";
            string range=known.Min()==known.Max()?$"{known.Min():N1} cm":$"{known.Min():N1}–{known.Max():N1} cm";
            return range+(known.Length<Quantity?" *":"");
        }
    }
    public long? UnitPrice { get;init; }
    public long? Price=>UnitPrice is long value?checked(value*Quantity):null;
    public string UnitValue=>UnitPrice is long value?$"{value:N0} FB":"Inconnu";
    public string Value=>Price is long value?$"{value:N0} FB":"Inconnue";
    public double? MarketChange { get;init; }
    public string MarketPercent=>MarketChange is double change?$"{change:+0;-0;0} %":"—";
    public Brush MarketColor=>Color(MarketChange is <0?"#FF7F89":MarketChange is >0?"#72DEB6":"#A8B9CA");
    public string Details=>$"{Quantity} × {Name} · {VariantLabel}\nTailles connues : {Captures.Count(c=>c.SizeCm.HasValue)}/{Quantity}. * : tailles partiellement connues.\nDernière observation : {Captures.Max(c=>c.Utc).ToLocalTime():dd/MM HH:mm}\n% marché : variation publiée par le site ; aucune prévision de prix.";
    public SaleRecommendation Recommendation {get;set;}=null!;
    public decimal? Proximity=>Recommendation.Percent;
    public string ProximityLabel=>Proximity is {} p?$"{p:N1} %":"—";
    public long? HistoricalMaximum=>Recommendation.History.Maximum;
    public string HistoricalMaximumLabel=>HistoricalMaximum?.ToString("N0")??"—";
    public string IdentityLabel {get;init;}="";
    public string FishId=>Captures[0].FishId;
    public Variant Variant=>Captures[0].Variant;
    public bool CanOpenMarket {get;init;}
    public PriceTrend Trend {get;init;}=new([]);
    public string TrendLabel=>Trend.Label+"\n"+Trend.PercentLabel;
    public double? PeriodChange=>Trend.Percent;
    public string HistoryDetails {get;init;}="";
    public long? Minimum=>Trend.Minimum;
    public double? Mean=>Trend.Mean;
    public long? Maximum=>Trend.Maximum;
    public string MinimumLabel=>Minimum is long n?$"{n:N0}":"—";
    public string MeanLabel=>Mean is double n?$"{n:N2}":"—";
    public string MaximumLabel=>Maximum is long n?$"{n:N0}":"—";
    public string PeriodLabel {get;init;}="";
    public DateTimeOffset? ObservedUtc {get;init;}
    public double? Position=>new MarketFinance(UnitPrice is long n?new(FishId,Variant,default,n,null,default,""):null,null,Trend,Quantity,0).Position;
    public Brush PriceColor=>InventoryPricePresentation.LevelBrush(Position);
    public string PriceDetails=>$"{UnitValue} · "+(Position is double p?$"{p:P0} de l’intervalle min–max observé":"Historique insuffisant ou constant : couleur neutre")+$"\n{PeriodLabel} · relevé : {ObservedUtc?.ToLocalTime():dd/MM/yyyy HH:mm}";
    public string StockDetails=>$"{Quantity:N0} × {UnitValue} = {Value}\nEstimation du stock actuel, aucun bénéfice réalisé.";
    internal static InventoryItem[] Build(Workspace model,int period=3,int? saleThreshold=null)
    {
        int threshold=saleThreshold??SaleRecommendations.Threshold(model.Store.Get("inventory-sale-threshold",95));
        var histories=model.Prices.GroupBy(p=>(p.FishId,p.Variant)).ToDictionary(g=>g.Key,g=>PriceHistory.Daily(g));
        var catalogue=model.Fish.ToDictionary(f=>f.Id);var today=DateOnly.FromDateTime(DateTime.UtcNow);var now=DateTimeOffset.UtcNow;
        return model.Inventory.GroupBy(c=>(c.FishId,c.Variant)).Select(g=>{
            var history=histories.GetValueOrDefault(g.Key)??[];var price=history.LastOrDefault();var trend=PriceHistory.Describe(history,period,today);
            string name=catalogue.GetValueOrDefault(g.Key.FishId)?.Name??g.Key.FishId;
            string variant=g.Key.Variant==Variant.Shiny?"✦ Shiny":g.Key.Variant==Variant.Normal?"Normal":"Inconnue";
            string Money(long? n)=>n is long v?$"{v:N0} FB":"Indisponible";
            string detail=$"{name} · {variant}\nPériode : {PriceHistory.PeriodLabels[Math.Clamp(period,0,3)]} · {trend.Points.Length} journée(s) observée(s)\nPrix actuel : {Money(price?.Value)}\nPrix précédent observé (historique complet) : {Money(history.Length>1?history[^2].Value:null)}\nMinimum : {Money(trend.Minimum)} · Maximum : {Money(trend.Maximum)}\nMoyenne : {(trend.Mean is double mean?$"{mean:N2} FB":"Indisponible")}\nVariation sur la période : {(trend.Change is long delta?$"{delta:+0;-0;0} FB":"Indisponible")} · {trend.PercentLabel}\nTendance : {trend.Label}\n% marché : variation publiée par le site, distincte de la période.\nDernier relevé : {(price==null?"Indisponible":price.ObservedUtc.ToLocalTime().ToString("dd/MM/yyyy HH:mm"))}";
            if(price!=null&&now-price.ObservedUtc>TimeSpan.FromHours(6))detail+="\nRelevé ancien (> 6 h) : actualisez les prix dans Marché.";
            detail+="\nJours absents : courbe interrompue ; aucune valeur reconstituée.";
            return new InventoryItem{Captures=g.OrderBy(c=>c.Utc).ThenBy(c=>c.Id).ToArray(),Name=name,VariantLabel=variant,UnitPrice=price?.Value,MarketChange=price?.PublishedChange is double change&&double.IsFinite(change)?change:null,Trend=trend,HistoryDetails=detail,PeriodLabel=PriceHistory.PeriodLabels[Math.Clamp(period,0,3)],ObservedUtc=price?.ObservedUtc,IdentityLabel=$"{new string('★',Math.Clamp(catalogue.GetValueOrDefault(g.Key.FishId)?.Stars??0,0,5))} · {variant}",Recommendation=SaleRecommendations.Evaluate(g.Key.FishId,g.Key.Variant,g.Count(),catalogue.ContainsKey(g.Key.FishId),history,threshold,now),CanOpenMarket=catalogue.ContainsKey(g.Key.FishId)&&g.Key.Variant is Variant.Normal or Variant.Shiny};
        }).OrderBy(i=>i.Name).ThenBy(i=>i.Variant).ToArray();
    }
    [ObservableProperty] private bool isSelected;
}

internal sealed partial class InventoryView : UserControl
{
    private readonly Workspace model;
    internal Window HostWindow { get; }
    private readonly DataGrid table;
    private readonly TextBox search=Input();
    private (string Id,Variant Variant)? focusedFish;
    private readonly System.Windows.Controls.Button resetFocus;
    private readonly TextBlock total=Text("",15,"#FFD873",true),selection=Text("",13,"#A8B9CA");
    private readonly System.Windows.Controls.Button delete,clear,undo,sell;
    private InventoryItem[] items=[];
    private InventorySort sortSpec;
    private bool syncingSelection;
    private static readonly string[] SortMembers=["Name","Quantity","VariantLabel","Size","UnitPrice","Price","MarketChange","PeriodChange","Minimum","Mean","Maximum","HistoricalMaximum","Proximity"];
    private readonly ComboBox historyPeriod=Select(PriceHistory.PeriodLabels,"Tout l’historique");
    private CancellationTokenSource? syncCancellation;
    private bool confirmingName;
    private Catch[]? renderedInventory;
    private Price[]? renderedPrices;
    private Fish[]? renderedFish;
    private int renderedPeriod=-1;
    private DateOnly renderedDay;
    internal int RefreshCount {get;private set;}
    private readonly TextBlock syncStatus=Text("Ouvrez l’onglet Fish du jeu pour synchroniser toutes ses pages.",12,"#A8B9CA");
    private readonly System.Windows.Controls.Button synchronize,cancelSync;
    public InventoryView(OverlayWindow owner,Workspace workspace)
    {
        model=workspace;HostWindow=owner;sortSpec=model.Store.Get("inventory-sort",new InventorySort("Name",ListSortDirection.Ascending));if(!SortMembers.Contains(sortSpec.Member)||!Enum.IsDefined(sortSpec.Direction))sortSpec=new("Name",ListSortDirection.Ascending);FontFamily=new FontFamily("Segoe UI");FontSize=13;
        var root=new Grid{Margin=new Thickness(0)};Content=root;
        foreach(var height in new[]{GridLength.Auto,GridLength.Auto,new GridLength(1,GridUnitType.Star),GridLength.Auto})root.RowDefinitions.Add(new(){Height=height});
        synchronize=Button("↻ Synchroniser",()=>_ = Synchronize(),true);
        cancelSync=Button("Annuler la lecture",()=>syncCancellation?.Cancel());cancelSync.Visibility=Visibility.Collapsed;
        synchronize.ToolTip="Synchroniser avec l’inventaire du jeu";
        var heading=BuildHeading();root.Children.Add(heading);
        historyPeriod.ToolTip="Période commune aux mini-graphiques · % calculé entre les deux extrémités observées, distinct du % publié.";
        historyPeriod.SelectedIndex=Math.Clamp(model.Store.Get("inventory-history-period",3),0,3);
        resetFocus=Button("Afficher tout l’inventaire",ClearFocusedFish);resetFocus.Visibility=Visibility.Collapsed;
        var toolbar=Column(BuildTabs(),opportunities,search,new Expander{Header="Sélection, tri et options",Content=Column(Row(Button("Tout sélectionner",()=>{foreach(var item in Visible())item.IsSelected=true;}),Button("Tout désélectionner",()=>{foreach(var item in items)item.IsSelected=false;}),Button("Actualiser",()=>model.Reload()),Button("Oublier les noms confirmés",ForgetNames),resetFocus),Row(historyPeriod))});
        Grid.SetRow(toolbar,1);root.Children.Add(toolbar);search.TextChanged+=(_,_)=>{focusedFish=null;resetFocus.Visibility=Visibility.Collapsed;Filter();};
        table=Table(Array.Empty<InventoryItem>(),("Poisson","Name",0),("Qté","Quantity",44),("Variante","VariantLabel",70),("Taille","Size",100),("Prix unitaire","UnitValue",95),("Total FB","Value",100));
        var marketText=new FrameworkElementFactory(typeof(TextBlock));
        marketText.SetBinding(TextBlock.TextProperty,new Binding(nameof(InventoryItem.MarketPercent)));
        marketText.SetBinding(TextBlock.ForegroundProperty,new Binding(nameof(InventoryItem.MarketColor)));
        marketText.SetValue(TextBlock.FontWeightProperty,FontWeights.SemiBold);marketText.SetValue(TextBlock.FontSizeProperty,15d);
        marketText.SetValue(FrameworkElement.VerticalAlignmentProperty,VerticalAlignment.Center);
        marketText.SetValue(FrameworkElement.ToolTipProperty,"Variation publiée par le marché. Vert : positive ; rouge : négative. — : non publiée. Aucune prévision de prix.");
        table.Columns.Add(new DataGridTemplateColumn{Header="% marché",Width=85,SortMemberPath=nameof(InventoryItem.MarketChange),CellTemplate=new DataTemplate{VisualTree=marketText}});
        var historyCell=new FrameworkElementFactory(typeof(StackPanel));historyCell.SetValue(StackPanel.OrientationProperty,Orientation.Horizontal);
        historyCell.SetValue(FrameworkElement.ToolTipProperty,"Historique du prix");
        historyCell.AddHandler(FrameworkElement.ToolTipOpeningEvent,new ToolTipEventHandler((sender,_)=>{if(sender is FrameworkElement {DataContext:InventoryItem row} element)element.ToolTip=InventoryPricePresentation.Instance.Convert(row,typeof(object),null!,System.Globalization.CultureInfo.CurrentCulture);}));
        var spark=new FrameworkElementFactory(typeof(PriceSparkline));spark.SetValue(FrameworkElement.WidthProperty,74d);spark.SetValue(FrameworkElement.HeightProperty,27d);spark.SetValue(FrameworkElement.VerticalAlignmentProperty,VerticalAlignment.Center);spark.SetBinding(PriceSparkline.TrendProperty,new Binding(nameof(InventoryItem.Trend)));historyCell.AppendChild(spark);
        var trendText=new FrameworkElementFactory(typeof(TextBlock));trendText.SetBinding(TextBlock.TextProperty,new Binding(nameof(InventoryItem.TrendLabel)));trendText.SetResourceReference(TextBlock.ForegroundProperty,"Muted");trendText.SetValue(TextBlock.FontSizeProperty,10d);trendText.SetValue(FrameworkElement.MarginProperty,new Thickness(5,0,0,0));trendText.SetValue(FrameworkElement.VerticalAlignmentProperty,VerticalAlignment.Center);historyCell.AppendChild(trendText);
        table.Columns.Add(new DataGridTemplateColumn{Header="Évolution",Width=150,SortMemberPath=nameof(InventoryItem.PeriodChange),CellTemplate=new DataTemplate{VisualTree=historyCell}});
        var marketButton=new FrameworkElementFactory(typeof(System.Windows.Controls.Button));marketButton.SetValue(ContentControl.ContentProperty,"▥");marketButton.SetValue(FrameworkElement.ToolTipProperty,"Afficher les détails");marketButton.SetValue(FrameworkElement.MarginProperty,new Thickness(0));marketButton.SetValue(Control.PaddingProperty,new Thickness(4,0,4,0));marketButton.SetValue(FrameworkElement.HeightProperty,27d);marketButton.SetBinding(UIElement.IsEnabledProperty,new Binding(nameof(InventoryItem.CanOpenMarket)));marketButton.SetBinding(System.Windows.Automation.AutomationProperties.NameProperty,new Binding(nameof(InventoryItem.Name)){StringFormat="Voir {0} dans le Market"});
        marketButton.AddHandler(System.Windows.Controls.Button.ClickEvent,new RoutedEventHandler((_,e)=>{if(e.Source is FrameworkElement {DataContext:InventoryItem item})ToggleDetails(item);e.Handled=true;}));
        table.Columns.Add(new DataGridTemplateColumn{Header="▥",Width=48,CanUserSort=false,CellTemplate=new DataTemplate{VisualTree=marketButton}});
        var headerStyle=new Style(typeof(System.Windows.Controls.Primitives.DataGridColumnHeader),(Style)FindResource(typeof(System.Windows.Controls.Primitives.DataGridColumnHeader)));
        headerStyle.Setters.Add(new Setter(Control.PaddingProperty,new Thickness(8,10,8,10)));headerStyle.Setters.Add(new Setter(Control.FontSizeProperty,12d));table.ColumnHeaderStyle=headerStyle;
        var cellStyle=new Style(typeof(DataGridCell),(Style)FindResource(typeof(DataGridCell)));cellStyle.Setters.Add(new Setter(Control.PaddingProperty,new Thickness(6,7,6,7)));table.CellStyle=cellStyle;
        var nameStyle=new Style(typeof(TextBlock));nameStyle.Setters.Add(new Setter(TextBlock.TextWrappingProperty,TextWrapping.NoWrap));nameStyle.Setters.Add(new Setter(TextBlock.TextTrimmingProperty,TextTrimming.CharacterEllipsis));((DataGridTextColumn)table.Columns[0]).ElementStyle=nameStyle;
        table.Columns[0].MinWidth=145;
        table.EnableRowVirtualization=true;table.EnableColumnVirtualization=true;VirtualizingPanel.SetVirtualizationMode(table,VirtualizationMode.Recycling);
        ScrollViewer.SetHorizontalScrollBarVisibility(table,ScrollBarVisibility.Auto);
        table.Columns[4].SortMemberPath=nameof(InventoryItem.UnitPrice);table.Columns[5].SortMemberPath=nameof(InventoryItem.Price);
        var priceCell=new FrameworkElementFactory(typeof(TextBlock));priceCell.SetBinding(TextBlock.TextProperty,new Binding(nameof(InventoryItem.UnitValue)));priceCell.SetBinding(TextBlock.ForegroundProperty,new Binding(nameof(InventoryItem.PriceColor)));priceCell.SetBinding(ToolTipProperty,new Binding(nameof(InventoryItem.PriceDetails)));priceCell.SetValue(TextBlock.TextAlignmentProperty,TextAlignment.Right);priceCell.SetValue(VerticalAlignmentProperty,VerticalAlignment.Center);
        table.Columns[4]=new DataGridTemplateColumn{Header="Prix FB",Width=90,SortMemberPath=nameof(InventoryItem.UnitPrice),CellTemplate=new DataTemplate{VisualTree=priceCell}};
        foreach(var metric in new[]{("Minimum","MinimumLabel","Minimum","#F3939C"),("Moyenne","MeanLabel","Mean","#EDF3FA"),("Maximum","MaximumLabel","Maximum","#72DEB6")}){
            var value=new FrameworkElementFactory(typeof(TextBlock));value.SetBinding(TextBlock.TextProperty,new Binding(metric.Item2));value.SetValue(TextBlock.TextAlignmentProperty,TextAlignment.Right);value.SetValue(VerticalAlignmentProperty,VerticalAlignment.Center);value.SetValue(TextBlock.ForegroundProperty,Color(metric.Item4));value.SetBinding(ToolTipProperty,new Binding(nameof(InventoryItem.PeriodLabel)){StringFormat=metric.Item1+" observé(e) · {0} · FB"});
            table.Columns.Add(new DataGridTemplateColumn{Header=metric.Item1,Width=88,SortMemberPath=metric.Item3,CellTemplate=new DataTemplate{VisualTree=value}});
        }
        var ordered=new[]{table.Columns[0],table.Columns[2],table.Columns[1],table.Columns[4],table.Columns[9],table.Columns[10],table.Columns[11],table.Columns[7],table.Columns[5],table.Columns[8],table.Columns[3],table.Columns[6]};
        table.Columns.Clear();foreach(var column in ordered)table.Columns.Add(column);
        var fishCell=new FrameworkElementFactory(typeof(DockPanel));
        var portraitCell=new FrameworkElementFactory(typeof(FishPortraitView));portraitCell.SetValue(WidthProperty,32d);portraitCell.SetValue(HeightProperty,28d);portraitCell.SetValue(MarginProperty,new Thickness(0,0,6,0));portraitCell.SetValue(DockPanel.DockProperty,Dock.Left);portraitCell.SetBinding(FishPortraitView.HostProperty,new Binding{RelativeSource=new RelativeSource(RelativeSourceMode.FindAncestor,typeof(OverlayWindow),1)});portraitCell.SetBinding(FishPortraitView.FishIdProperty,new Binding(nameof(InventoryItem.FishId)));fishCell.AppendChild(portraitCell);
        var fishName=new FrameworkElementFactory(typeof(TextBlock));fishName.SetBinding(TextBlock.TextProperty,new Binding(nameof(InventoryItem.Name)));fishName.SetBinding(ToolTipProperty,new Binding(nameof(InventoryItem.Name)));fishName.SetValue(TextBlock.TextTrimmingProperty,TextTrimming.CharacterEllipsis);fishName.SetValue(VerticalAlignmentProperty,VerticalAlignment.Center);var fishLabels=new FrameworkElementFactory(typeof(StackPanel));fishLabels.AppendChild(fishName);var identity=new FrameworkElementFactory(typeof(TextBlock));identity.SetBinding(TextBlock.TextProperty,new Binding(nameof(InventoryItem.IdentityLabel)));identity.SetResourceReference(TextBlock.ForegroundProperty,"Muted");identity.SetValue(TextBlock.FontSizeProperty,10d);fishLabels.AppendChild(identity);fishCell.AppendChild(fishLabels);
        table.Columns[0]=new DataGridTemplateColumn{Header="Poisson",MinWidth=145,Width=new DataGridLength(1,DataGridLengthUnitType.Star),SortMemberPath=nameof(InventoryItem.Name),CellTemplate=new DataTemplate{VisualTree=fishCell}};
        var compactColumns=new[]{table.Columns[0],table.Columns[2],table.Columns[3],new DataGridTextColumn{Header="Max FB",Width=72,Binding=new Binding(nameof(InventoryItem.HistoricalMaximumLabel)),SortMemberPath=nameof(InventoryItem.HistoricalMaximum)},new DataGridTextColumn{Header="% max.",Width=76,Binding=new Binding(nameof(InventoryItem.ProximityLabel)),SortMemberPath=nameof(InventoryItem.Proximity)},table.Columns[8],table.Columns[9]};
        table.Columns.Clear();foreach(var c in compactColumns)table.Columns.Add(c);table.RowHeight=42;
        foreach(var numeric in table.Columns.OfType<DataGridTextColumn>().Where(c=>c.SortMemberPath is "Quantity" or "Price" or "HistoricalMaximum" or "Proximity")){var style=new Style(typeof(TextBlock));style.Setters.Add(new Setter(TextBlock.TextAlignmentProperty,TextAlignment.Right));style.Setters.Add(new Setter(VerticalAlignmentProperty,VerticalAlignment.Center));style.Setters.Add(new Setter(ToolTipProperty,new Binding(nameof(InventoryItem.StockDetails))));numeric.ElementStyle=style;}
        // Preserve the grid theme: a local row style can override WPF RowBackground transfer.
        table.IsReadOnly=false;foreach(var column in table.Columns)column.IsReadOnly=true;
        table.Height=double.NaN;table.Margin=new Thickness(0,0,0,14);
        table.SelectionMode=DataGridSelectionMode.Extended;table.SelectionUnit=DataGridSelectionUnit.FullRow;
        table.ToolTip="Clic : une ligne · Maj + clic : une plage · Ctrl + clic : ajouter ou retirer une ligne.";
        var check=new FrameworkElementFactory(typeof(CheckBox));check.SetBinding(System.Windows.Controls.Primitives.ToggleButton.IsCheckedProperty,new Binding(nameof(InventoryItem.IsSelected)){Mode=BindingMode.OneWay});
        check.SetValue(UIElement.IsHitTestVisibleProperty,false);check.SetValue(UIElement.FocusableProperty,false);
        check.SetValue(FrameworkElement.HorizontalAlignmentProperty,HorizontalAlignment.Center);check.SetValue(FrameworkElement.VerticalAlignmentProperty,VerticalAlignment.Center);check.SetValue(FrameworkElement.MarginProperty,new Thickness(0));
        check.SetBinding(System.Windows.Automation.AutomationProperties.NameProperty,new Binding(nameof(InventoryItem.Name)){StringFormat="Sélectionner {0}"});
        table.Columns.Insert(0,new DataGridTemplateColumn{Header="✓",CanUserSort=false,Width=36,CellTemplate=new DataTemplate{VisualTree=check}});
        foreach(var column in table.Columns.Where(c=>c.Width.IsAbsolute))column.MinWidth=column.Width.Value;
        table.Sorting+=(_,e)=>{e.Handled=true;SortByHeader(e.Column.SortMemberPath);};
        Grid.SetRow(table,2);root.Children.Add(table);
        delete=Button("Supprimer la sélection",()=>Remove(false));delete.Background=Color("#68404D");
        clear=Button("Vider l’inventaire",()=>Remove(true));clear.Background=Color("#4C303B");clear.ToolTip="Retire les poissons du registre après confirmation. L’historique est conservé.";
        undo=Button("Annuler le dernier retrait",()=>Run(()=>{model.Store.UndoInventoryRemoval();model.Reload();}));
        sell=Button("Vendre la sélection",Sale);sell.ToolTip="Le total est calculé automatiquement aux derniers prix wiki des poissons sélectionnés.";
        var undoSale=Button("Corriger la dernière vente détectée",()=>Run(()=>{
            if(Ui.Message(this,"Rétablir les poissons de la dernière vente détectée dans le Companion ? Cette correction ne modifie pas le jeu.","Corriger une détection",MessageBoxButton.YesNo)!=MessageBoxResult.Yes)return;
            int restored=model.Store.UndoObservedSale();model.Reload();model.Status=restored>0?$"{restored} poisson(s) rétabli(s) dans le Companion.":"Aucune vente détectée à corriger.";
        }));
        var footer=Column(displayedTotal,detailsPanel,new Expander{Header="Gestion du stock et historique",Content=Column(selection,Row(delete,clear,sell,undo),Row(undoSale,Button("Ventes à vérifier",ReviewSales),Button("Journal et synchronisations",()=>owner.OpenPage("Journal",new InventoryLedgerView(owner,model),false,1100,900))))});
        Grid.SetRow(footer,3);root.Children.Add(footer);
        historyPeriod.SelectionChanged+=(_,_)=>{model.Store.Set("inventory-history-period",historyPeriod.SelectedIndex);RefreshRows();};
        table.SelectionChanged+=RowsSelected;
        Loaded+=(_,_)=>{model.PropertyChanged-=ModelChanged;model.PropertyChanged+=ModelChanged;RefreshRows();};Unloaded+=(_,_)=>{model.PropertyChanged-=ModelChanged;if(!confirmingName)syncCancellation?.Cancel();};RefreshRows();
    }
    private void ReviewSales()
    {
        var pending=model.Store.UnresolvedSales();var panel=Column(Text("Ces ventes n’ont pas été déduites. Confirmez uniquement les ventes réellement terminées dans le jeu.",12,"#A8B9CA"));
        if(model.Store.Get<ManualSaleIssue?>("john-last-issue",null) is {} issue)panel.Children.Add(Text($"Dernier signalement · {issue.Utc.ToLocalTime():dd/MM HH:mm}\n{issue.Message}\nSi le poisson ou la quantité n’ont pas été lus : utilisez la synchronisation avec le jeu.",12,"#FFD873"));
        var dialog=Dialog(HostWindow,"Ventes à vérifier",panel,560);
        if(pending.Length==0)panel.Children.Add(Text("Aucune vente en attente.",14));
        foreach(var entry in pending){var sale=entry.Sale;var card=Column(Text($"{model.Name(sale.FishId)} · {sale.Variant} × {sale.Quantity}",15,bold:true),Text($"{sale.Utc.ToLocalTime():dd/MM/yyyy HH:mm} · {entry.Reason}",12,"#A8B9CA"));
            if(entry.Confirmation!=null)card.Children.Add(Text($"Confirmation lue : {entry.Confirmation}\nNom extrait : {entry.ExtractedName ?? "non identifié"}",12,"#FFD873"));
            card.Children.Add(Text($"Quantité finale observée : {sale.Quantity} · Variante : {sale.Variant}\nPrix unitaire : {(sale.UnitPrice is {} price?price+" FB":"inconnu")} · Référence : {sale.Id}",11,"#A8B9CA"));
            foreach(string? evidence in new[]{entry.EvidencePath,entry.ConfirmationEvidencePath}){
                try{
                    string privateDirectory=System.IO.Path.GetFullPath(System.IO.Path.Combine(model.Store.Root,"sale-review"))+System.IO.Path.DirectorySeparatorChar;
                    if(evidence==null||!System.IO.Path.GetFullPath(evidence).StartsWith(privateDirectory,StringComparison.OrdinalIgnoreCase)||!System.IO.File.Exists(evidence))continue;
                    var bitmap=new System.Windows.Media.Imaging.BitmapImage();bitmap.BeginInit();bitmap.CacheOption=System.Windows.Media.Imaging.BitmapCacheOption.OnLoad;bitmap.UriSource=new Uri(System.IO.Path.GetFullPath(evidence));bitmap.DecodePixelWidth=480;bitmap.EndInit();
                    card.Children.Add(new Image{Source=bitmap,Stretch=Stretch.Uniform,MaxHeight=260,ToolTip="Image privée observée pendant cette vente"});
                }catch(System.IO.IOException){}catch(NotSupportedException){}
            }
            var identity=new ComboBox{ItemsSource=model.Fish.OrderBy(f=>f.Name).ToArray(),DisplayMemberPath=nameof(Fish.Name),SelectedItem=model.Fish.FirstOrDefault(f=>f.Id==sale.FishId),IsTextSearchEnabled=true,MinWidth=220};
            var variant=new ComboBox{ItemsSource=new[]{Variant.Normal,Variant.Shiny},SelectedItem=sale.Variant,MinWidth=85};
            var quantity=new TextBox{Text=sale.Quantity.ToString(System.Globalization.CultureInfo.InvariantCulture),Width=70};
            card.Children.Add(Text("Corriger au besoin d’après la vente réellement effectuée :",11,"#A8B9CA"));
            var suggestions=SaleOcrSuggestions.Rank(entry.ExtractedName,model.Fish);
            if(suggestions.Length>0){card.Children.Add(Text("Suggestions OCR · à vérifier sur la preuve, sans déduction automatique",11,"#64DED4"));var choices=Row();foreach(var suggestion in suggestions)choices.Children.Add(Button($"{suggestion.Name} · {suggestion.Variant} (écart {suggestion.Distance})",()=>{identity.SelectedItem=model.Fish.Single(f=>f.Id==suggestion.FishId);variant.SelectedItem=suggestion.Variant;}));card.Children.Add(choices);}
            card.Children.Add(Row(identity,variant,quantity));
            card.Children.Add(Row(Button("Confirmer la vente",()=>Run(()=>{
                if(identity.SelectedItem is not Fish chosen||variant.SelectedItem is not Variant selectedVariant||!int.TryParse(quantity.Text,out int count)||count is <1 or >100000)throw new InvalidOperationException("Choisissez un poisson, une variante et une quantité entière entre 1 et 100 000.");
                var corrected=sale with{FishId=chosen.Id,Variant=selectedVariant,Quantity=count,UnitPrice=chosen.Id==sale.FishId&&selectedVariant==sale.Variant?sale.UnitPrice:null};
                if(Ui.Message(this,$"Confirmer la vente réelle de {corrected.Quantity} × {chosen.Name} ({corrected.Variant}) ? Cette quantité sera retirée du Companion.","Vente à vérifier",MessageBoxButton.YesNo)!=MessageBoxResult.Yes)return;
                model.Store.RecordObservedSale(corrected);model.Reload();card.IsEnabled=false;
            })),Button("Écarter",()=>{if(Ui.Message(this,"Écarter cette détection sans modifier le stock ?", "Vente à vérifier",MessageBoxButton.YesNo)==MessageBoxResult.Yes){model.Store.DismissUnresolvedSale(sale.Id);card.IsEnabled=false;}})));panel.Children.Add(Card(card));
        }
        panel.Children.Add(Button("Fermer",()=>dialog.Close()));dialog.ShowDialog();
    }
    internal void OpenMarket(InventoryItem item)
    {
        if(!item.CanOpenMarket)return;
        var market=new MarketView((OverlayWindow)HostWindow,model);
        ((OverlayWindow)HostWindow).OpenPage("Marché",market,false,1000,900);
        market.OpenFish(item.FishId,item.Variant);
    }
    private void ClearFocusedFish(){focusedFish=null;resetFocus.Visibility=Visibility.Collapsed;Filter();}
    internal bool FocusFish(string id,Variant variant)
    {
        var item=items.SingleOrDefault(i=>i.FishId==id&&i.Variant==variant);if(item==null)return false;
        search.Clear();activeTab=0;opportunities.Visibility=Visibility.Collapsed;focusedFish=(id,variant);resetFocus.Visibility=Visibility.Visible;Filter();item.IsSelected=true;table.ScrollIntoView(item);return true;
    }
    internal void SetHistoryPeriod(int index)=>historyPeriod.SelectedIndex=index;
    private void ForgetNames()
    {
        if(syncCancellation!=null){syncStatus.Text="Annulez la lecture en cours avant de réinitialiser les confirmations.";return;}
        if(Ui.Message(this,"Oublier les noms que vous avez confirmés ? Vos poissons et leurs historiques sont conservés.","Noms confirmés",MessageBoxButton.YesNo)!=MessageBoxResult.Yes)return;
        model.Store.Set("inventory-confirmed-visuals-v1",Array.Empty<InventoryVisualConfirmation>());model.Store.Set("catch-confirmed-visuals-v1",Array.Empty<CatchVisualConfirmation>());syncStatus.Text="Confirmations oubliées. Vos poissons sont conservés.";
    }
    private async Task Synchronize()
    {
        if(syncCancellation!=null||!model.TryBeginInventorySync())return;
        using var operation=model.BeginDataOperation();
        using var cancellation=new CancellationTokenSource(TimeSpan.FromMinutes(15));syncCancellation=cancellation;
        synchronize.IsEnabled=false;cancelSync.Visibility=Visibility.Visible;
        var basis=model.Store.HasJournal?model.Store.InventoryVersion():null;InventorySnapshot? verifiedPartial=null;
        try{
            var catalogue=model.Fish.ToArray();
            var snapshot=await Task.Run(()=>new InventoryGameSync(catalogue,cancellation.Token,message=>Dispatcher.Invoke(()=>syncStatus.Text=message),question=>Dispatcher.InvokeAsync(()=>ConfirmName(question,cancellation.Token)).Task,model.Store).Scan(pageVerified:snapshot=>verifiedPartial=snapshot),cancellation.Token);
            cancellation.Token.ThrowIfCancellationRequested();
            if(basis!=null&&model.Store.InventoryVersion()!=basis)throw new InvalidOperationException("Stock modifié pendant la lecture : nouvelle synchronisation nécessaire.");
            var rows=snapshot.Validate(catalogue);model.Store.Set("inventory-sync-preview",snapshot);HostWindow.Activate();
            string detail=string.Join("\n",rows.Select(r=>$"{r.Quantity} × {model.Name(r.FishId)}{(r.Variant==Variant.Shiny?" ✦":"")}"));
            // Release before opening the inline confirmation: the view temporarily unloads for it.
            syncCancellation=null;
            if(basis==null&&Ui.Message(this,$"{snapshot.Pages.Length} page(s) vérifiée(s) · {rows.Sum(r=>r.Quantity)} poissons\n\n{detail}\n\nRapprocher l’inventaire de l’overlay avec cette lecture ? L’historique est conservé. Les tailles non affichées restent inconnues.","Inventaire du jeu lu",MessageBoxButton.YesNo,MessageBoxImage.Question)!=MessageBoxResult.Yes){syncStatus.Text="Lecture terminée, remplacement annulé.";return;}
            if(basis!=null)model.Store.ReconcileInventory(snapshot,false,basis);else model.Store.ReplaceInventory(snapshot);model.Reload();syncStatus.Text=$"✓ {rows.Sum(r=>r.Quantity)} poissons synchronisés · {DateTime.Now:HH:mm}";
        }
        catch(OperationCanceledException){syncStatus.Text="Lecture annulée. L’inventaire local est conservé.";}
        catch(Exception ex){
            syncStatus.Text=ex.Message;model.Store.Log("inventory-sync-error",ex.Message);
            if(basis!=null&&verifiedPartial is {} partial&&model.Store.InventoryVersion()==basis){
                syncCancellation=null;
                if(Ui.Message(this,$"Lecture interrompue : {partial.Pages.Length}/{partial.Pages[0].TotalPages} page(s) entièrement vérifiée(s).\nRapprocher uniquement les poissons observés ? Les poissons absents de ces pages seront conservés.","Lecture partielle",MessageBoxButton.YesNo)==MessageBoxResult.Yes)Run(()=>{model.Store.ReconcileInventory(partial,true,basis);model.Reload();syncStatus.Text="Lecture partielle rapprochée · poissons non observés conservés.";});
            }
        }
        finally{model.EndInventorySync();syncCancellation=null;synchronize.IsEnabled=true;cancelSync.Visibility=Visibility.Collapsed;}
    }
    internal Fish? ConfirmName(InventoryNameQuestion question,CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        var screen=question.Screen;var layout=question.Layout;var frame=question.Frame;
        int x=Math.Max(0,(int)(layout.X-215*layout.Scale)),y=Math.Max(0,(int)(layout.Y+30*layout.Scale));
        int width=Math.Min(frame.Width-x,(int)(550*layout.Scale)),height=Math.Min(frame.Height-y,(int)(215*layout.Scale));
        var pixels=new byte[checked(width*height*4)];for(int row=0;row<height;row++)Buffer.BlockCopy(frame.Bgra,((y+row)*frame.Width+x)*4,pixels,row*width*4,width*4);
        var image=System.Windows.Media.Imaging.BitmapSource.Create(width,height,96,96,PixelFormats.Bgra32,null,pixels,width*4);
        confirmingName=true;
        try{return FishNameConfirmation.Show(this,model,image,"Confirmer une fiche","Le nom n’a pas été reconnu automatiquement. Vérifiez le poisson pour poursuivre la synchronisation déjà commencée.",
            $"Page {screen.Page}/{screen.TotalPages} · fiche {question.Slot+1} · quantité lue : {screen.Quantity}",screen.Identity?.Evidence??"Le nom n’a pas été reconnu automatiquement.",screen.Headers??[],screen.Identity?.Candidates??[],token,variant:screen.Variant)?.Fish;}
        finally{confirmingName=false;}
    }

    internal void VerifyCompactLayout()
    {
        UpdateLayout();var root=(Grid)Content;var footer=(StackPanel)root.Children.Cast<UIElement>().Single(c=>Grid.GetRow(c)==3);
        if(footer.Children.Count!=3||root.RowDefinitions[2].Height.GridUnitType!=GridUnitType.Star)throw new InvalidOperationException("Bas d’inventaire non simplifié.");
        double gap=footer.TranslatePoint(new Point(),root).Y-table.TranslatePoint(new Point(0,table.ActualHeight),root).Y-table.Margin.Bottom;
        if(table.ActualHeight<=0||Math.Abs(gap)>2)throw new InvalidOperationException("Le tableau inventaire n’occupe pas la hauteur disponible.");
    }
    internal void VerifyRowTheme()
    {
        table.UpdateLayout();int realized=0;
        for(int i=0;i<table.Items.Count;i++)if(table.ItemContainerGenerator.ContainerFromIndex(i) is DataGridRow row){
            realized++;
            if(row.Background is not SolidColorBrush background||background.Color.R>80||background.Color.G>90||background.Color.B>100)
                throw new InvalidOperationException("Une ligne inventaire ne respecte pas le fond sombre.");
            if(row.Foreground is not SolidColorBrush foreground||foreground.Color.R<180||foreground.Color.G<180||foreground.Color.B<180)
                throw new InvalidOperationException("Le texte inventaire ne respecte pas le thème clair sur fond sombre.");
        }
        if(realized==0)throw new InvalidOperationException("Aucune ligne réalisée pour vérifier le thème inventaire.");
    }
    internal InventoryItem[] GroupedRows=>items;
    internal string[] SelectedCaptureIds=>items.Where(i=>i.IsSelected).SelectMany(i=>i.Captures).Select(c=>c.Id).ToArray();
    private IEnumerable<InventoryItem> Visible()=>items.Where(i=>(focusedFish is not {} key||i.FishId==key.Id&&i.Variant==key.Variant)&&MatchesTab(i)&&(string.IsNullOrWhiteSpace(search.Text)||Search.Normalize(i.Name).Contains(Search.Normalize(search.Text))));
    private void Filter()
    {
        syncingSelection=true;
        try{
            var visible=Visible().ToArray();foreach(var hidden in items.Except(visible))hidden.IsSelected=false;
            table.ItemsSource=visible;
            var view=CollectionViewSource.GetDefaultView(table.ItemsSource);view.SortDescriptions.Clear();view.SortDescriptions.Add(new(sortSpec.Member,sortSpec.Direction));
            foreach(var column in table.Columns){bool active=column.SortMemberPath==sortSpec.Member;column.SortDirection=active?sortSpec.Direction:null;column.Header=column.Header.ToString()!.TrimEnd(' ','▲','▼')+(active?(sortSpec.Direction==ListSortDirection.Ascending?" ▲":" ▼"):"");}
            foreach(var item in table.Items.Cast<InventoryItem>().Where(i=>i.IsSelected))table.SelectedItems.Add(item);
        }finally{syncingSelection=false;}
        UpdateFinancials();UpdateSelection();
    }
    internal void SortByHeader(string member)
    {
        if(!SortMembers.Contains(member))return;
        sortSpec=new(member,sortSpec.Member==member&&sortSpec.Direction==ListSortDirection.Ascending?ListSortDirection.Descending:ListSortDirection.Ascending);
        model.Store.Set("inventory-sort",sortSpec);Filter();
    }
    internal InventoryItem[] VisibleSortedRows=>table.Items.Cast<InventoryItem>().ToArray();
    internal string ActiveSortHeader=>table.Columns.Single(c=>c.SortMemberPath==sortSpec.Member).Header.ToString()!;
    private void ModelChanged(object? sender,PropertyChangedEventArgs e){if(e.PropertyName==nameof(Workspace.CurrentSession))RefreshRows();}
    private void RefreshRows()
    {
        var day=DateOnly.FromDateTime(DateTime.UtcNow);
        if(ReferenceEquals(renderedInventory,model.Inventory)&&ReferenceEquals(renderedPrices,model.Prices)&&ReferenceEquals(renderedFish,model.Fish)&&renderedPeriod==historyPeriod.SelectedIndex&&renderedDay==day)return;
        RefreshCount++;
        var selected=items.Where(i=>i.IsSelected).Select(i=>(i.Captures[0].FishId,i.Captures[0].Variant)).ToHashSet();
        foreach(var item in items)item.PropertyChanged-=ItemChanged;
        items=InventoryItem.Build(model,historyPeriod.SelectedIndex,threshold);
        foreach(var item in items)item.IsSelected=selected.Contains((item.Captures[0].FishId,item.Captures[0].Variant));
        foreach(var item in items)item.PropertyChanged+=ItemChanged;
        int unknown=items.Where(i=>i.Price==null).Sum(i=>i.Quantity);total.Text=$"{items.Sum(i=>i.Quantity)} poisson(s) · {items.Length} lot(s) · {(unknown>0?"au moins ":"")}{items.Sum(i=>i.Price??0):N0} FB"+(unknown>0?$" · {unknown} prix inconnu(s)":" aux derniers prix observés");
        Filter();
        if(detailKey is {} key)ShowDetails(items.SingleOrDefault(x=>x.FishId==key.Id&&x.Variant==key.Variant));
        renderedInventory=model.Inventory;renderedPrices=model.Prices;renderedFish=model.Fish;renderedPeriod=historyPeriod.SelectedIndex;renderedDay=day;
    }
    private void RowsSelected(object sender,SelectionChangedEventArgs e)
    {
        if(syncingSelection)return;
        syncingSelection=true;
        try{var selected=table.SelectedItems.Cast<InventoryItem>().ToHashSet();foreach(var item in items)item.IsSelected=selected.Contains(item);}
        finally{syncingSelection=false;}
        UpdateSelection();
    }
    private void ItemChanged(object? sender,PropertyChangedEventArgs e)
    {
        if(e.PropertyName!=nameof(InventoryItem.IsSelected)||syncingSelection)return;
        syncingSelection=true;
        try{if(sender is InventoryItem item&&table.Items.Contains(item)){if(item.IsSelected&&!table.SelectedItems.Contains(item))table.SelectedItems.Add(item);else if(!item.IsSelected)table.SelectedItems.Remove(item);}}
        finally{syncingSelection=false;}
        UpdateSelection();
    }
    internal DataGrid SelectionTable=>table;
    private void UpdateSelection()
    {
        var selected=items.Where(i=>i.IsSelected).ToArray();selection.Text=$"{Visible().Count()} lot(s) affiché(s) · {selected.Sum(i=>i.Quantity)} poisson(s) sélectionné(s) · valeur connue de la sélection : {selected.Sum(i=>i.Price??0):N0} FB";
        delete.IsEnabled=selected.Length>0;clear.IsEnabled=items.Length>0;sell.IsEnabled=selected.Length>0&&selected.All(i=>i.UnitPrice!=null);sell.ToolTip=selected.Any(i=>i.UnitPrice==null)?"Un prix manque dans la sélection. Actualisez les prix du marché.":"Calcul automatique aux derniers prix wiki pour tous les poissons des lots sélectionnés.";undo.IsEnabled=model.Store.Get("inventory-last-removal",Array.Empty<string>()).Length>0;
    }
    private void Remove(bool all)=>Run(()=>{
        var ids=(all?model.Inventory.Select(c=>c.Id):items.Where(i=>i.IsSelected).SelectMany(i=>i.Captures).Select(c=>c.Id)).ToArray();if(ids.Length==0)return;
        string question=all?$"Vider l’inventaire entier ({ids.Length} poissons), y compris ceux masqués par le filtre ?":$"Retirer les {ids.Length} poissons sélectionnés de cet inventaire ?";
        if(Ui.Message(this,question+"\n\nL’historique sera conservé. Vous pourrez annuler ce retrait.","Confirmer le retrait",MessageBoxButton.YesNo,MessageBoxImage.Question)!=MessageBoxResult.Yes)return;
        model.Store.Backup();model.Store.RemoveInventory(ids);model.Reload();
    });
    internal bool CanSellSelection=>sell.IsEnabled;
    internal void BeginSale()=>Sale();
    private void Sale()=>Run(()=>
    {
        var selected=items.Where(i=>i.IsSelected).ToArray();if(selected.Length==0)return;
        var quote=selected.SelectMany(i=>i.Captures.Select(c=>(CatchId:c.Id,Price:model.Latest(c.FishId,c.Variant)??throw new InvalidOperationException("Un prix manque. Actualisez les prix du marché avant la vente.")))).ToArray();
        long value=quote.Sum(r=>r.Price.Value);
        var details=Column();foreach(var item in selected){long unit=quote.First(q=>q.CatchId==item.Captures[0].Id).Price.Value;details.Children.Add(Text($"{item.Quantity} × {item.Name} · {item.VariantLabel}\n{unit:N0} FB / poisson · {checked(unit*item.Quantity):N0} FB",14));}
        var body=Column(Card(details,Text("TOTAL DE LA VENTE",11,"#A8B9CA"),Text($"{value:N0} FB",30,"#FFD873",true),Text("Calculé aux derniers prix du wiki. La confirmation enregistre la vente dans votre inventaire Companion.",12,"#A8B9CA")));
        body.MaxWidth=560;body.HorizontalAlignment=HorizontalAlignment.Center;body.Margin=new Thickness(0,12,0,0);
        var dialog=Dialog(this,"Confirmer la vente",body,600);
        body.Children.Add(Row(Button("Confirmer la vente",()=>Run(()=>{model.Store.Backup();model.Store.DisposeInventoryAtPrices(quote);dialog.Close();model.Reload();}),true),Button("Annuler",dialog.Close)));
        dialog.ShowDialog();
    });
    private void Run(Action action){try{action();}catch(Exception ex){Ui.Message(this,ex.Message,"L’opération n’a pas abouti",MessageBoxButton.OK,MessageBoxImage.Information);}}
}
