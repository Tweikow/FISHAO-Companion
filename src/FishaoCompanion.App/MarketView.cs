using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using FishaoCompanion.Core;
using static FishaoCompanion.App.Ui;

namespace FishaoCompanion.App;

internal sealed class MarketView:UserControl
{
    private readonly OverlayWindow owner;
    private readonly Workspace model;
    private readonly TextBox search=Input();
    private readonly ComboBox zones,baits,variant=Select(["Normal","✦ Shiny"]),sort=Select(["Nom A → Z","Prix décroissant","Prix croissant","Rareté décroissante","Min. relevé croissant","Max. relevé décroissant","Nom Z → A","Zone A → Z","Zone Z → A","Appât A → Z","Appât Z → A","Min. relevé décroissant","Max. relevé croissant","Hausse publiée","Baisse publiée","Quantité possédée ↓","Quantité possédée ↑","Valeur du stock ↓","Valeur du stock ↑","Rareté croissante","Évolution période ↓","Évolution période ↑"]);
    private static readonly (string Member,ListSortDirection Direction)[] Sorts=[
        (nameof(MarketEntry.Name),ListSortDirection.Ascending),(nameof(MarketEntry.CurrentValue),ListSortDirection.Descending),(nameof(MarketEntry.CurrentValue),ListSortDirection.Ascending),
        ("Stars",ListSortDirection.Descending),(nameof(MarketEntry.Minimum),ListSortDirection.Ascending),(nameof(MarketEntry.Maximum),ListSortDirection.Descending),
        (nameof(MarketEntry.Name),ListSortDirection.Descending),(nameof(MarketEntry.Places),ListSortDirection.Ascending),(nameof(MarketEntry.Places),ListSortDirection.Descending),
        (nameof(MarketEntry.BaitNames),ListSortDirection.Ascending),(nameof(MarketEntry.BaitNames),ListSortDirection.Descending),(nameof(MarketEntry.Minimum),ListSortDirection.Descending),(nameof(MarketEntry.Maximum),ListSortDirection.Ascending),
        (nameof(MarketEntry.PublishedChange),ListSortDirection.Descending),(nameof(MarketEntry.PublishedChange),ListSortDirection.Ascending),
        (nameof(MarketEntry.OwnedQuantity),ListSortDirection.Descending),(nameof(MarketEntry.OwnedQuantity),ListSortDirection.Ascending),
        (nameof(MarketEntry.StockValue),ListSortDirection.Descending),(nameof(MarketEntry.StockValue),ListSortDirection.Ascending),("Stars",ListSortDirection.Ascending),
        ("PeriodChange",ListSortDirection.Descending),("PeriodChange",ListSortDirection.Ascending)];
    private readonly ComboBox quick=Select(["Tous les poissons","Possédés","Non possédés","En hausse publiée","En baisse publiée"]),period=Select(PriceHistory.PeriodLabels,"Tout l’historique");
    private readonly CheckBox details=new(){Content="Détails de pêche",Margin=new Thickness(8,7,0,0)};
    private readonly DataGrid table;
    private readonly TextBlock count=Text("",12,"#A8B9CA"),freshness=Text("",11,"#A8B9CA"),notice=Text("",11,"#A8B9CA");
    private readonly Button sync;
    private MarketEntry[] entries=[];
    private bool updatingFilters;
    private MarketEntry[]? filteredEntries;
    private (string Query,int Zone,int Bait,int Sort,int Quick)? filterKey;
    private Price[]? cachedPrices;
    private Catch[]? cachedInventory;
    private Fish[]? cachedFish;
    private DateOnly cacheDay;
    private readonly Dictionary<(Variant Variant,int Period),MarketEntry[]> rowCache=[];
    internal MarketView(OverlayWindow owner,Workspace model)
    {
        this.owner=owner;this.model=model;
        zones=Select(new[]{"Toutes les zones"}.Concat(MarketCatalogue.AreaFilters(model.Fish,model.Areas)));
        baits=Select(new[]{"Tous les appâts"}.Concat(model.Fish.SelectMany(f=>f.Baits).Distinct(StringComparer.OrdinalIgnoreCase).Order()));
        var root=new Grid();Content=root;
        foreach(var length in new[]{GridLength.Auto,GridLength.Auto,new GridLength(1,GridUnitType.Star),GridLength.Auto})root.RowDefinitions.Add(new(){Height=length});
        sync=Button("↻ Actualiser les prix",()=>_ = Synchronize(),true);
        var heading=new DockPanel();DockPanel.SetDock(sync,Dock.Right);heading.Children.Add(sync);heading.Children.Add(Text("Prix et stock personnel",20,bold:true));root.Children.Add(Column(heading,freshness));
        var filters=new Grid();for(int i=0;i<3;i++)filters.ColumnDefinitions.Add(new(){Width=new GridLength(1,GridUnitType.Star)});
        var inputs=new[]{Column(Text("Rechercher",11,"#A8B9CA"),search),Column(Text("Zone de pêche",11,"#A8B9CA"),zones),Column(Text("Appât",11,"#A8B9CA"),baits)};
        for(int i=0;i<inputs.Length;i++){inputs[i].Margin=new Thickness(0,0,i==2?0:12,0);Grid.SetColumn(inputs[i],i);filters.Children.Add(inputs[i]);}
        search.ToolTip="Nom du poisson · recherche sans tenir compte des accents";
        zones.ToolTip="Afficher tous les poissons de cette zone";baits.ToolTip="Afficher tous les poissons acceptant cet appât";
        variant.Margin=new Thickness(0,0,12,12);sort.Margin=new Thickness(0,0,12,12);variant.ToolTip="Variante du poisson";sort.ToolTip="Ordre de la liste";
        foreach(var select in new[]{variant,quick,period,sort})select.Margin=new Thickness(0,0,8,8);
        quick.ToolTip="Filtre rapide · hausses/baisses selon le pourcentage publié";period.ToolTip="Période commune aux mini-graphiques · variation calculée sur les observations";
        var filterPanel=Column(filters,Row(variant,quick,period,sort,Button("Réinitialiser",Reset),details),count);
        Grid.SetRow(filterPanel,1);root.Children.Add(filterPanel);
        table=Table(Array.Empty<MarketEntry>(),("Variante","VariantLabel",74),("Prix actuel","CurrentLabel",100),("% marché","ChangeLabel",86),("Possédés","OwnedQuantity",75),("Valeur stock","StockLabel",112));
        table.Height=double.NaN;table.RowHeight=43;table.Margin=new Thickness(0);table.EnableRowVirtualization=true;table.EnableColumnVirtualization=true;table.CanUserSortColumns=true;VirtualizingPanel.SetVirtualizationMode(table,VirtualizationMode.Recycling);
        table.Resources[SystemColors.HighlightBrushKey]=Color("#173139");table.Resources[SystemColors.InactiveSelectionHighlightBrushKey]=Color("#173139");table.Resources[SystemColors.HighlightTextBrushKey]=Color("#EDF3FA");table.Resources[SystemColors.InactiveSelectionHighlightTextBrushKey]=Color("#EDF3FA");
        ScrollViewer.SetHorizontalScrollBarVisibility(table,ScrollBarVisibility.Auto);
        table.Columns[0].CanUserSort=false;table.Columns[1].SortMemberPath=nameof(MarketEntry.CurrentValue);table.Columns[2].SortMemberPath=nameof(MarketEntry.PublishedChange);table.Columns[3].SortMemberPath=nameof(MarketEntry.OwnedQuantity);table.Columns[4].SortMemberPath=nameof(MarketEntry.StockValue);
        var cell=new FrameworkElementFactory(typeof(StackPanel));
        var name=new FrameworkElementFactory(typeof(TextBlock));name.SetBinding(TextBlock.TextProperty,new Binding(nameof(MarketEntry.Name)));name.SetBinding(FrameworkElement.ToolTipProperty,new Binding(nameof(MarketEntry.Name)));name.SetValue(TextBlock.FontSizeProperty,13d);name.SetValue(TextBlock.FontWeightProperty,FontWeights.SemiBold);name.SetValue(TextBlock.TextTrimmingProperty,TextTrimming.CharacterEllipsis);name.SetValue(TextBlock.TextWrappingProperty,TextWrapping.NoWrap);cell.AppendChild(name);
        var rarity=new FrameworkElementFactory(typeof(TextBlock));rarity.SetBinding(TextBlock.TextProperty,new Binding(nameof(MarketEntry.RarityLabel)));rarity.SetValue(TextBlock.FontSizeProperty,10d);rarity.SetValue(TextBlock.ForegroundProperty,Color("#64DED4"));cell.AppendChild(rarity);
        var fishCell=new FrameworkElementFactory(typeof(DockPanel));
        var portrait=new FrameworkElementFactory(typeof(FishPortraitView));portrait.SetValue(FrameworkElement.WidthProperty,40d);portrait.SetValue(FrameworkElement.HeightProperty,30d);portrait.SetValue(FrameworkElement.MarginProperty,new Thickness(0,0,7,0));portrait.SetValue(DockPanel.DockProperty,Dock.Left);
        portrait.SetBinding(FishPortraitView.HostProperty,new Binding{RelativeSource=new RelativeSource(RelativeSourceMode.FindAncestor,typeof(OverlayWindow),1)});portrait.SetBinding(FishPortraitView.FishIdProperty,new Binding("Fish.Id"));
        fishCell.AppendChild(portrait);fishCell.AppendChild(cell);
        table.Columns.Insert(0,new DataGridTemplateColumn{Header="Poisson",Width=new DataGridLength(1,DataGridLengthUnitType.Star),MinWidth=235,CellTemplate=new DataTemplate{VisualTree=fishCell},SortMemberPath=nameof(MarketEntry.Name)});
        var trendCell=new FrameworkElementFactory(typeof(StackPanel));trendCell.SetValue(StackPanel.OrientationProperty,Orientation.Horizontal);trendCell.SetBinding(FrameworkElement.ToolTipProperty,new Binding(nameof(MarketEntry.Trend)){Converter=MarketTrendTooltip.Instance});
        var spark=new FrameworkElementFactory(typeof(PriceSparkline));spark.SetValue(FrameworkElement.WidthProperty,76d);spark.SetValue(FrameworkElement.HeightProperty,27d);spark.SetBinding(PriceSparkline.TrendProperty,new Binding(nameof(MarketEntry.Trend)));trendCell.AppendChild(spark);
        var trend=new FrameworkElementFactory(typeof(TextBlock));trend.SetBinding(TextBlock.TextProperty,new Binding(nameof(MarketEntry.TrendLabel)));trend.SetValue(TextBlock.FontSizeProperty,10d);trend.SetResourceReference(TextBlock.ForegroundProperty,"Muted");trend.SetValue(FrameworkElement.MarginProperty,new Thickness(5,0,0,0));trendCell.AppendChild(trend);
        table.Columns.Insert(4,new DataGridTemplateColumn{Header="Évolution",Width=178,SortMemberPath="PeriodChange",CellTemplate=new DataTemplate{VisualTree=trendCell}});
        foreach(var spec in new[]{("Zone","Places",180d),("Appâts","BaitNames",160d),("Min. total","MinimumLabel",100d),("Max. total","MaximumLabel",100d),("Rareté","RarityLabel",100d)}){
            var column=new DataGridTextColumn{Header=spec.Item1,Binding=new Binding(spec.Item2),Width=spec.Item3,Visibility=Visibility.Collapsed,SortMemberPath=spec.Item2 switch{"MinimumLabel"=>nameof(MarketEntry.Minimum),"MaximumLabel"=>nameof(MarketEntry.Maximum),"RarityLabel"=>"Stars",_=>spec.Item2}};table.Columns.Add(column);
        }
        details.Checked+=(_,_)=>SetDetails(true);details.Unchecked+=(_,_)=>SetDetails(false);
        var headers=new Style(typeof(System.Windows.Controls.Primitives.DataGridColumnHeader),(Style)FindResource(typeof(System.Windows.Controls.Primitives.DataGridColumnHeader)));headers.Setters.Add(new Setter(Control.PaddingProperty,new Thickness(8,10,8,10)));headers.Setters.Add(new Setter(Control.FontSizeProperty,12d));table.ColumnHeaderStyle=headers;
        var cells=new Style(typeof(DataGridCell),(Style)FindResource(typeof(DataGridCell)));cells.Setters.Add(new Setter(Control.PaddingProperty,new Thickness(6,5,6,5)));var hover=new DataTrigger{Binding=new Binding("IsMouseOver"){RelativeSource=new RelativeSource(RelativeSourceMode.FindAncestor,typeof(DataGridRow),1)},Value=true};hover.Setters.Add(new Setter(Control.BackgroundProperty,new System.Windows.DynamicResourceExtension("Raised")));cells.Triggers.Add(hover);
        var selected=new Trigger{Property=DataGridCell.IsSelectedProperty,Value=true};selected.Setters.Add(new Setter(Control.BackgroundProperty,Color("#173139")));selected.Setters.Add(new Setter(Control.BorderBrushProperty,Color("#64DED4")));selected.Setters.Add(new Setter(Control.BorderThicknessProperty,new Thickness(0,0,0,1)));cells.Triggers.Add(selected);table.CellStyle=cells;
        foreach(var column in table.Columns.Where(c=>c.Width.IsAbsolute))column.MinWidth=column.Width.Value;
        foreach(var column in table.Columns.OfType<DataGridTextColumn>()){
            var textStyle=new Style(typeof(TextBlock));textStyle.Setters.Add(new Setter(TextBlock.TextWrappingProperty,TextWrapping.NoWrap));textStyle.Setters.Add(new Setter(TextBlock.TextTrimmingProperty,TextTrimming.CharacterEllipsis));textStyle.Setters.Add(new Setter(FrameworkElement.ToolTipProperty,column.Binding));textStyle.Setters.Add(new Setter(FrameworkElement.VerticalAlignmentProperty,VerticalAlignment.Center));
            if(column.SortMemberPath is nameof(MarketEntry.CurrentValue) or nameof(MarketEntry.OwnedQuantity) or nameof(MarketEntry.StockValue) or nameof(MarketEntry.PublishedChange))textStyle.Setters.Add(new Setter(TextBlock.TextAlignmentProperty,TextAlignment.Right));
            if(column.SortMemberPath==nameof(MarketEntry.CurrentValue)){textStyle.Setters.Add(new Setter(TextBlock.ForegroundProperty,Color("#FFD873")));textStyle.Setters.Add(new Setter(TextBlock.FontWeightProperty,FontWeights.SemiBold));}
            if(column.SortMemberPath==nameof(MarketEntry.PublishedChange))textStyle.Setters.Add(new Setter(TextBlock.ForegroundProperty,new Binding(nameof(MarketEntry.PublishedChange)){Converter=MarketChangeBrush.Instance}));
            column.ElementStyle=textStyle;
        }
        table.Sorting+=(_,e)=>{e.Handled=true;SortColumn(e.Column);};
        table.ToolTip="Cliquez sur un poisson pour sa fiche · Évolution : variation sur la période · % marché : variation publiée · Valeur stock : estimation, pas une vente.";
        table.PreviewMouseLeftButtonUp+=OpenClickedRow;
        table.PreviewKeyDown+=(_,e)=>{if(e.Key==Key.Enter&&table.SelectedItem is MarketEntry entry){Open(entry);e.Handled=true;}};
        Grid.SetRow(table,2);root.Children.Add(table);
        Grid.SetRow(notice,3);notice.Margin=new Thickness(0,10,0,0);notice.Text="Prix observés en FB · stock actuel, sans bénéfice réalisé.";notice.ToolTip="Normal et Shiny séparés. Les jours absents interrompent les courbes. Les estimations ne sont pas des recommandations de vente.";root.Children.Add(notice);
        search.TextChanged+=(_,_)=>Filter();foreach(var choice in new[]{zones,baits,sort,quick})choice.SelectionChanged+=(_,_)=>Filter();variant.SelectionChanged+=(_,_)=>Reload();period.SelectionChanged+=(_,_)=>Reload();
        Loaded+=(_,_)=>{model.PropertyChanged+=Changed;Reload();};Unloaded+=(_,_)=>model.PropertyChanged-=Changed;
        Reload();
    }
    private void Changed(object? sender,PropertyChangedEventArgs e){if(e.PropertyName==nameof(Workspace.CurrentSession))Reload();}
    private void Reload()
    {
        var today=DateOnly.FromDateTime(DateTime.UtcNow);
        if(!ReferenceEquals(cachedPrices,model.Prices)||!ReferenceEquals(cachedInventory,model.Inventory)||!ReferenceEquals(cachedFish,model.Fish)||cacheDay!=today){rowCache.Clear();cachedPrices=model.Prices;cachedInventory=model.Inventory;cachedFish=model.Fish;cacheDay=today;}
        var key=(variant.SelectedIndex==1?Variant.Shiny:Variant.Normal,period.SelectedIndex);
        if(!rowCache.TryGetValue(key,out var rows)){rows=MarketCatalogue.Build(model.Fish,model.Prices,key.Item1,model.Inventory,key.Item2,today);rowCache[key]=rows;}
        entries=rows;
        var last=entries.Select(e=>e.Current).OfType<Price>().OrderByDescending(p=>p.ObservedUtc).FirstOrDefault();
        freshness.Text=last==null?"Aucun prix disponible · source : Fishao.net":$"Fishao.net · derniers prix relevés le {last.ObservedUtc.ToLocalTime():dd/MM/yyyy à HH:mm} · montants en Fishbucks";
        Filter();
    }
    private void Reset(){search.Clear();zones.SelectedIndex=0;baits.SelectedIndex=0;variant.SelectedIndex=0;sort.SelectedIndex=0;quick.SelectedIndex=0;period.SelectedIndex=3;details.IsChecked=false;Filter();}
    private void Filter()
    {
        if(updatingFilters)return;
        var signature=(Search.Normalize(search.Text),zones.SelectedIndex,baits.SelectedIndex,sort.SelectedIndex,quick.SelectedIndex);
        if(ReferenceEquals(filteredEntries,entries)&&filterKey==signature)return;
        filteredEntries=entries;filterKey=signature;
        var rows=MarketCatalogue.Filter(entries,search.Text,zones.SelectedIndex>0?zones.SelectedItem?.ToString():null,baits.SelectedIndex>0?baits.SelectedItem?.ToString():null);
        rows=quick.SelectedIndex switch{1=>rows.Where(e=>e.OwnedQuantity>0),2=>rows.Where(e=>e.OwnedQuantity==0),3=>rows.Where(e=>e.PublishedChange>0),4=>rows.Where(e=>e.PublishedChange<0),_=>rows};
        var spec=Sorts[Math.Max(0,sort.SelectedIndex)];bool ascending=spec.Direction==ListSortDirection.Ascending;
        if(spec.Member is nameof(MarketEntry.Name) or nameof(MarketEntry.Places) or nameof(MarketEntry.BaitNames)){
            Func<MarketEntry,string> key=e=>spec.Member==nameof(MarketEntry.Places)?e.Places:spec.Member==nameof(MarketEntry.BaitNames)?e.BaitNames:e.Name;
            rows=(ascending?rows.OrderBy(key,StringComparer.CurrentCultureIgnoreCase):rows.OrderByDescending(key,StringComparer.CurrentCultureIgnoreCase)).ThenBy(e=>e.Name);
        }else{
            Func<MarketEntry,decimal?> key=e=>spec.Member switch{nameof(MarketEntry.Minimum)=>e.Minimum,nameof(MarketEntry.Maximum)=>e.Maximum,"Stars"=>e.Fish.Stars,nameof(MarketEntry.OwnedQuantity)=>e.OwnedQuantity,nameof(MarketEntry.StockValue)=>e.StockValue,nameof(MarketEntry.PublishedChange)=>e.PublishedChange is double published?(decimal)published:null,"PeriodChange"=>e.Trend.Percent is double change?(decimal)change:null,_=>e.CurrentValue};
            var knownFirst=rows.OrderBy(e=>key(e)==null);
            rows=(ascending?knownFirst.ThenBy(key):knownFirst.ThenByDescending(key)).ThenBy(e=>e.Name);
        }
        var shown=rows.ToArray();table.ItemsSource=shown;count.Text=$"{shown.Length} poisson(s) sur {entries.Length} · {(variant.SelectedIndex==1?"Shiny":"Normal")}"+(shown.Length==0?" · aucun résultat, modifiez les filtres":"");
        foreach(var column in table.Columns){
            bool active=column.SortMemberPath==spec.Member;column.SortDirection=active?spec.Direction:null;
            // Explicit marker stays legible with the overlay's custom header theme.
            column.Header=column.Header.ToString()!.TrimEnd(' ','▲','▼')+(active?(ascending?" ▲":" ▼"):"");
        }
    }
    private void SortColumn(DataGridColumn column)
    {
        var current=Sorts[Math.Max(0,sort.SelectedIndex)];
        var direction=current.Member==column.SortMemberPath&&current.Direction==ListSortDirection.Ascending?ListSortDirection.Descending:ListSortDirection.Ascending;
        int index=Array.FindIndex(Sorts,s=>s.Member==column.SortMemberPath&&s.Direction==direction);
        if(index>=0)sort.SelectedIndex=index;
    }
    internal void SortByHeader(string member)=>SortColumn(table.Columns.Single(c=>c.SortMemberPath==member));
    internal MarketEntry[] VisibleRows=>table.Items.Cast<MarketEntry>().ToArray();
    private void OpenClickedRow(object sender,MouseButtonEventArgs e)
    {
        DependencyObject? element=e.OriginalSource as DependencyObject;
        while(element!=null&&element is not DataGridRow){if(element is System.Windows.Controls.Primitives.ScrollBar||element is System.Windows.Controls.Primitives.DataGridColumnHeader)return;element=VisualTreeHelper.GetParent(element);}
        if(element is DataGridRow {Item:MarketEntry entry})Open(entry);
    }
    internal bool OpenFish(string id,Variant selectedVariant)
    {
        if(selectedVariant is not (Variant.Normal or Variant.Shiny))return false;
        var fish=model.Fish.SingleOrDefault(f=>f.Id==id);if(fish==null)return false;
        search.Clear();zones.SelectedIndex=0;baits.SelectedIndex=0;quick.SelectedIndex=0;variant.SelectedIndex=selectedVariant==Variant.Shiny?1:0;Reload();
        var entry=entries.Single(e=>e.Fish.Id==id);table.SelectedItem=entry;table.ScrollIntoView(entry);Open(entry);return true;
    }
    private void Open(MarketEntry entry)=>owner.OpenPage(entry.Name,new MarketFishView(owner,model,entry.Fish,entry.Variant,period.SelectedIndex),true,900,900);
    private async Task Synchronize()
    {
        sync.IsEnabled=false;
        try{notice.Foreground=Color("#A8B9CA");notice.Text="Actualisation des prix…";var result=await model.UpdateMarket(new System.Windows.Interop.WindowInteropHelper(owner).Handle,force:true);model.Reload();notice.Text=result.StartsWith("Cache",StringComparison.Ordinal)?"Les derniers prix enregistrés sont affichés. Ils ont déjà été vérifiés récemment.":result.Contains("déjà en cours",StringComparison.Ordinal)?"Une actualisation est déjà en cours.":"✓ Prix, historique et graphiques actualisés.";}
        catch(Exception ex){notice.Foreground=Color("#F3939C");notice.Text=ex is System.IO.InvalidDataException or TimeoutException?ex.Message:"Actualisation indisponible. Vos derniers relevés sont conservés ; réessayez plus tard.";model.Store.Log("market-sync-error",ex.ToString());}
        finally{sync.IsEnabled=true;}
    }
    internal FishPortraitView[] RealizedPortraits()
    {
        var found=new List<FishPortraitView>();
        void Visit(DependencyObject node){if(node is FishPortraitView portrait){found.Add(portrait);return;}for(int i=0;i<VisualTreeHelper.GetChildrenCount(node);i++)Visit(VisualTreeHelper.GetChild(node,i));}
        table.UpdateLayout();Visit(table);return found.ToArray();
    }
    private void SetDetails(bool show){foreach(var column in table.Columns.Skip(7))column.Visibility=show?Visibility.Visible:Visibility.Collapsed;}
    internal void SetQuickFilter(int index)=>quick.SelectedIndex=index;
    internal void SetPeriod(int index)=>period.SelectedIndex=index;
    internal int VisibleCount=>table.Items.Count;
    internal void SetFilters(string query,string? area,string? bait)
    {
        updatingFilters=true;try{search.Text=query;zones.SelectedItem=area??"Toutes les zones";baits.SelectedItem=bait??"Tous les appâts";}finally{updatingFilters=false;}Filter();
    }
    internal void OpenFirst(){if(table.Items.Count>0)Open((MarketEntry)table.Items[0]);}
}
