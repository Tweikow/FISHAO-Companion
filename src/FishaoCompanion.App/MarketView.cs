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
    private readonly ComboBox zones,baits,variant=Select(["Normal","✦ Shiny"]),sort=Select(["Nom A → Z","Prix décroissant","Prix croissant","Rareté décroissante","Min. relevé croissant","Max. relevé décroissant","Nom Z → A","Zone A → Z","Zone Z → A","Appât A → Z","Appât Z → A","Min. relevé décroissant","Max. relevé croissant"]);
    private static readonly (string Member,ListSortDirection Direction)[] Sorts=[
        (nameof(MarketEntry.Name),ListSortDirection.Ascending),(nameof(MarketEntry.CurrentValue),ListSortDirection.Descending),(nameof(MarketEntry.CurrentValue),ListSortDirection.Ascending),
        ("Stars",ListSortDirection.Descending),(nameof(MarketEntry.Minimum),ListSortDirection.Ascending),(nameof(MarketEntry.Maximum),ListSortDirection.Descending),
        (nameof(MarketEntry.Name),ListSortDirection.Descending),(nameof(MarketEntry.Places),ListSortDirection.Ascending),(nameof(MarketEntry.Places),ListSortDirection.Descending),
        (nameof(MarketEntry.BaitNames),ListSortDirection.Ascending),(nameof(MarketEntry.BaitNames),ListSortDirection.Descending),(nameof(MarketEntry.Minimum),ListSortDirection.Descending),(nameof(MarketEntry.Maximum),ListSortDirection.Ascending)];
    private readonly DataGrid table;
    private readonly TextBlock count=Text("",12,"#A8B9CA"),freshness=Text("",11,"#A8B9CA"),coverage=Text("",12,"#A9C5D1"),notice=Text("",11,"#A8B9CA");
    private readonly Button sync;
    private MarketEntry[] entries=[];
    internal MarketView(OverlayWindow owner,Workspace model)
    {
        this.owner=owner;this.model=model;
        zones=Select(new[]{"Toutes les zones"}.Concat(model.Areas.Select(a=>a.Name).Concat(model.Fish.SelectMany(f=>f.Areas).Select(a=>a.Split(" (")[0])).Distinct(StringComparer.OrdinalIgnoreCase).Order()));
        baits=Select(new[]{"Tous les appâts"}.Concat(model.Fish.SelectMany(f=>f.Baits).Distinct(StringComparer.OrdinalIgnoreCase).Order()));
        var root=new Grid();Content=root;
        foreach(var length in new[]{GridLength.Auto,GridLength.Auto,new GridLength(1,GridUnitType.Star),GridLength.Auto})root.RowDefinitions.Add(new(){Height=length});
        sync=Button("↻ Actualiser les prix",()=>_ = Synchronize(),true);
        var heading=new DockPanel();DockPanel.SetDock(sync,Dock.Right);heading.Children.Add(sync);heading.Children.Add(Text("Prix des poissons",25,bold:true));root.Children.Add(Column(heading,freshness));
        var filters=new Grid();for(int i=0;i<3;i++)filters.ColumnDefinitions.Add(new(){Width=new GridLength(1,GridUnitType.Star)});
        var inputs=new[]{Column(Text("Rechercher",11,"#A8B9CA"),search),Column(Text("Zone de pêche",11,"#A8B9CA"),zones),Column(Text("Appât",11,"#A8B9CA"),baits)};
        for(int i=0;i<inputs.Length;i++){inputs[i].Margin=new Thickness(0,0,i==2?0:12,0);Grid.SetColumn(inputs[i],i);filters.Children.Add(inputs[i]);}
        search.ToolTip="Nom du poisson · recherche sans tenir compte des accents";
        zones.ToolTip="Afficher tous les poissons de cette zone";baits.ToolTip="Afficher tous les poissons acceptant cet appât";
        variant.Margin=new Thickness(0,0,12,12);sort.Margin=new Thickness(0,0,12,12);variant.ToolTip="Variante du poisson";sort.ToolTip="Ordre de la liste";
        var filterPanel=Column(filters,Row(variant,sort,Button("Réinitialiser",Reset)),new Border{Background=Color("#173139"),CornerRadius=new CornerRadius(8),Padding=new Thickness(12,8,12,2),Margin=new Thickness(0,0,0,8),Child=coverage},count);
        Grid.SetRow(filterPanel,1);root.Children.Add(filterPanel);
        table=Table(Array.Empty<MarketEntry>(),("Prix actuel","CurrentLabel",100),("Zone","Places",150),("Appâts","BaitNames",140),("Min. relevé","MinimumLabel",100),("Max. relevé","MaximumLabel",100),("Taux de capture","CatchRate",110));
        table.Height=double.NaN;table.RowHeight=60;table.Margin=new Thickness(0);table.EnableRowVirtualization=true;table.EnableColumnVirtualization=true;table.CanUserSortColumns=true;
        ScrollViewer.SetHorizontalScrollBarVisibility(table,ScrollBarVisibility.Auto);
        table.Columns[0].SortMemberPath=nameof(MarketEntry.CurrentValue);table.Columns[1].SortMemberPath=nameof(MarketEntry.Places);table.Columns[2].SortMemberPath=nameof(MarketEntry.BaitNames);
        table.Columns[3].SortMemberPath=nameof(MarketEntry.Minimum);table.Columns[4].SortMemberPath=nameof(MarketEntry.Maximum);table.Columns[5].CanUserSort=false;
        var cell=new FrameworkElementFactory(typeof(StackPanel));cell.SetValue(FrameworkElement.MarginProperty,new Thickness(8,6,8,0));
        var name=new FrameworkElementFactory(typeof(TextBlock));name.SetBinding(TextBlock.TextProperty,new Binding(nameof(MarketEntry.Name)));name.SetValue(TextBlock.FontSizeProperty,15d);name.SetValue(TextBlock.FontWeightProperty,FontWeights.SemiBold);cell.AppendChild(name);
        var rarity=new FrameworkElementFactory(typeof(TextBlock));rarity.SetBinding(TextBlock.TextProperty,new Binding(nameof(MarketEntry.RarityLabel)));rarity.SetValue(TextBlock.FontSizeProperty,11d);rarity.SetValue(TextBlock.ForegroundProperty,Color("#64DED4"));rarity.SetValue(FrameworkElement.MarginProperty,new Thickness(0,4,0,0));cell.AppendChild(rarity);
        var fishCell=new FrameworkElementFactory(typeof(DockPanel));
        var portrait=new FrameworkElementFactory(typeof(FishPortraitView));portrait.SetValue(FrameworkElement.WidthProperty,56d);portrait.SetValue(FrameworkElement.HeightProperty,44d);portrait.SetValue(FrameworkElement.MarginProperty,new Thickness(8,0,4,0));portrait.SetValue(DockPanel.DockProperty,Dock.Left);
        portrait.SetBinding(FishPortraitView.HostProperty,new Binding{RelativeSource=new RelativeSource(RelativeSourceMode.FindAncestor,typeof(OverlayWindow),1)});
        portrait.SetBinding(FishPortraitView.FishIdProperty,new Binding("Fish.Id"));
        fishCell.AppendChild(portrait);fishCell.AppendChild(cell);
        table.Columns.Insert(0,new DataGridTemplateColumn{Header="Poisson",Width=new DataGridLength(1,DataGridLengthUnitType.Star),MinWidth=265,CellTemplate=new DataTemplate{VisualTree=fishCell},SortMemberPath=nameof(MarketEntry.Name)});
        foreach(int i in new[]{2,3}){
            var style=new Style(typeof(TextBlock));style.Setters.Add(new Setter(TextBlock.TextTrimmingProperty,TextTrimming.CharacterEllipsis));style.Setters.Add(new Setter(FrameworkElement.VerticalAlignmentProperty,VerticalAlignment.Center));
            style.Setters.Add(new Setter(FrameworkElement.ToolTipProperty,new Binding(i==2?nameof(MarketEntry.Places):nameof(MarketEntry.BaitNames))));
            ((DataGridTextColumn)table.Columns[i]).ElementStyle=style;
        }
        table.Sorting+=(_,e)=>{e.Handled=true;SortColumn(e.Column);};
        var gold=new Style(typeof(TextBlock));gold.Setters.Add(new Setter(TextBlock.ForegroundProperty,Color("#FFD873")));gold.Setters.Add(new Setter(TextBlock.FontWeightProperty,FontWeights.SemiBold));gold.Setters.Add(new Setter(FrameworkElement.VerticalAlignmentProperty,VerticalAlignment.Center));
        ((DataGridTextColumn)table.Columns[1]).ElementStyle=gold;
        table.ToolTip="Cliquez sur un en-tête pour trier, puis recliquez pour inverser. Cliquez sur un poisson pour sa fiche. Min/max sur les journées réellement relevées.";
        table.PreviewMouseLeftButtonUp+=OpenClickedRow;
        table.PreviewKeyDown+=(_,e)=>{if(e.Key==Key.Enter&&table.SelectedItem is MarketEntry entry){Open(entry);e.Handled=true;}};
        Grid.SetRow(table,2);root.Children.Add(table);
        Grid.SetRow(notice,3);notice.Margin=new Thickness(0,10,0,0);notice.Text="Les probabilités dépendent du lieu et de l’appât. Consultez Farm pour les taux Dough des poissons 1–3 ★.";root.Children.Add(notice);
        search.TextChanged+=(_,_)=>Filter();foreach(var choice in new[]{zones,baits,sort})choice.SelectionChanged+=(_,_)=>Filter();variant.SelectionChanged+=(_,_)=>Reload();
        Loaded+=(_,_)=>{model.PropertyChanged+=Changed;Reload();};Unloaded+=(_,_)=>model.PropertyChanged-=Changed;
        Reload();
    }
    private void Changed(object? sender,PropertyChangedEventArgs e){if(e.PropertyName==nameof(Workspace.CurrentSession))Reload();}
    private void Reload()
    {
        entries=MarketCatalogue.Build(model.Fish,model.Prices,variant.SelectedIndex==1?Variant.Shiny:Variant.Normal);
        var last=entries.Select(e=>e.Current).OfType<Price>().OrderByDescending(p=>p.ObservedUtc).FirstOrDefault();
        freshness.Text=last==null?"Aucun prix disponible · source : Fishao.net":$"Fishao.net · derniers prix relevés le {last.ObservedUtc.ToLocalTime():dd/MM/yyyy à HH:mm} · montants en Fishbucks";
        int days=entries.Select(e=>e.Days).DefaultIfEmpty().Max();
        coverage.Text=days<=1?"Historique disponible : une seule journée. Les min/max reflètent ce relevé ; la courbe s’enrichit avec les prochains jours.":$"Jusqu’à {days} journées de prix enregistrées. Min/max sur tous les relevés disponibles ; période détaillée dans chaque fiche.";
        Filter();
    }
    private void Reset(){search.Clear();zones.SelectedIndex=0;baits.SelectedIndex=0;variant.SelectedIndex=0;sort.SelectedIndex=0;Filter();}
    private void Filter()
    {
        var rows=MarketCatalogue.Filter(entries,search.Text,zones.SelectedIndex>0?zones.SelectedItem?.ToString():null,baits.SelectedIndex>0?baits.SelectedItem?.ToString():null);
        var spec=Sorts[Math.Max(0,sort.SelectedIndex)];bool ascending=spec.Direction==ListSortDirection.Ascending;
        if(spec.Member is nameof(MarketEntry.Name) or nameof(MarketEntry.Places) or nameof(MarketEntry.BaitNames)){
            Func<MarketEntry,string> key=e=>spec.Member==nameof(MarketEntry.Places)?e.Places:spec.Member==nameof(MarketEntry.BaitNames)?e.BaitNames:e.Name;
            rows=(ascending?rows.OrderBy(key,StringComparer.CurrentCultureIgnoreCase):rows.OrderByDescending(key,StringComparer.CurrentCultureIgnoreCase)).ThenBy(e=>e.Name);
        }else{
            Func<MarketEntry,long?> key=e=>spec.Member==nameof(MarketEntry.Minimum)?e.Minimum:spec.Member==nameof(MarketEntry.Maximum)?e.Maximum:spec.Member=="Stars"?e.Fish.Stars:e.CurrentValue;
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
        if(index>=0){sort.SelectedIndex=index;Filter();}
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
        search.Clear();zones.SelectedIndex=0;baits.SelectedIndex=0;variant.SelectedIndex=selectedVariant==Variant.Shiny?1:0;Reload();
        var entry=entries.Single(e=>e.Fish.Id==id);table.SelectedItem=entry;table.ScrollIntoView(entry);Open(entry);return true;
    }
    private void Open(MarketEntry entry)=>owner.OpenPage(entry.Name,new MarketFishView(owner,model,entry.Fish,entry.Variant),true,900,900);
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
    internal int VisibleCount=>table.Items.Count;
    internal void SetFilters(string query,string? area,string? bait){search.Text=query;zones.SelectedItem=area??"Toutes les zones";baits.SelectedItem=bait??"Tous les appâts";Filter();}
    internal void OpenFirst(){if(table.Items.Count>0)Open((MarketEntry)table.Items[0]);}
}
