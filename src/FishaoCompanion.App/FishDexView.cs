using System.ComponentModel;
using System.Collections.ObjectModel;
using System.Windows.Automation;
using System.Windows.Threading;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using FishaoCompanion.Core;
using static FishaoCompanion.App.Ui;
namespace FishaoCompanion.App;

internal sealed class FishDexRow : INotifyPropertyChanged
{
    internal required FishDexView View;
    internal Fish? Fish;
    internal required FishDexZone Zone;
    public event PropertyChangedEventHandler? PropertyChanged;
    private string? stamp;
    internal void Refresh(){var d=View.Model.FishDex;string next=View.SelectedVariantFilter+"/"+(Fish is {} f?d.State(f.Id,Variant.Normal).Description+"/"+d.State(f.Id,Variant.Shiny).Description+"/"+d.Available(f.Id,Variant.Shiny):View.ZoneProgress(Zone).ToString()+View.IsZoneExpanded(Zone.Name)+View.Model.Profile.Level+string.Join(",",View.Model.Profile.UnlockedAreas??[]));if(next==stamp)return;stamp=next;PropertyChanged?.Invoke(this,new(null));}
}
internal sealed class FishDexView:UserControl
{
    internal readonly OverlayWindow Owner;
    internal readonly Workspace Model;
    private readonly TextBox search=Input();
    private readonly Button[] collectionButtons=new Button[3],variantButtons=new Button[3];
    internal FishDexCollectionFilter SelectedCollectionFilter {get;private set;}
    internal FishDexVariantFilter SelectedVariantFilter {get;private set;}
    internal FishDexProgress SelectedProgress {get;private set;}=new(0,0,0,0);
    internal string[] MatchingFishIds {get;private set;}=[];
    internal int MatchingVariantCount {get;private set;}
    private readonly ObservableCollection<FishDexRow> visibleRows=[];
    private readonly TextBlock selectedProgress=Text("",12,"#64DED4",true);
    private bool suppressFilters;
    private long scrollGeneration;
    private readonly ComboBox rarity=Select(["Toutes les raretés","1 ★","2 ★","3 ★","4 ★","5 ★"]),sort=Select(["Zone","Nom","Rareté croissante","Rareté décroissante","Progression","Récemment débloqués","Niveau d’accès"]);
    private readonly CheckBox accessible=new(){Content="Zones accessibles",Margin=new Thickness(0,0,12,8)},incomplete=new(){Content="Zones non complétées",Margin=new Thickness(0,0,12,8)};
    private readonly TextBlock global=Text("",22,"#64DED4",true),counts=Text("",11,"#A8B9CA");
    private readonly StackPanel metrics=Column(),recent=Column();
    internal readonly ListBox List=new(){HorizontalContentAlignment=HorizontalAlignment.Stretch,BorderThickness=new Thickness(0),Background=Brushes.Transparent};
    private readonly HashSet<string> expanded=[];
    private FishDexRow[] rows=[];
    private string? catalogueKey;
    private string? focusId;
    internal Variant FocusVariant {get;private set;}
    internal FishDexView(OverlayWindow owner,Workspace model)
    {
        Owner=owner;Model=model;var root=new Grid();Content=root;
        root.RowDefinitions.Add(new(){Height=GridLength.Auto});root.RowDefinitions.Add(new(){Height=new GridLength(1,GridUnitType.Star)});
        search.ToolTip="Rechercher un poisson par son nom";
        var notifications=new CheckBox{Content="Notifications de découverte",IsChecked=model.Store.Get("fishdex-notifications",true),Margin=new Thickness(0,0,8,4)};notifications.Click+=(_,_)=>model.Store.Set("fishdex-notifications",notifications.IsChecked==true);
        var clear=Button("Effacer les filtres",()=>SetFilters("",0,0));
        var header=new ScrollViewer{VerticalScrollBarVisibility=ScrollBarVisibility.Auto,HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled};
        SizeChanged+=(_,_)=>header.MaxHeight=Math.Max(110,ActualHeight*.66);
        header.Content=Column(Text("▤ FishDex",20,bold:true),global,metrics,new Expander{Header="Derniers déblocages",Content=recent,Foreground=Color("#A8B9CA"),Margin=new Thickness(0,0,0,8)},Text("Rechercher un poisson",11,"#A8B9CA"),search,Row(SegmentGroup("Collection",["Tous","Débloqués","Manquants"],collectionButtons,i=>SetCollectionFilter((FishDexCollectionFilter)i),"Collection"),SegmentGroup("Variante",["Toutes","Normal","✦ Shiny"],variantButtons,i=>SetVariantFilter((FishDexVariantFilter)i),"Variant")),Row(rarity,sort,accessible,incomplete,clear),selectedProgress,counts,notifications);root.Children.Add(header);
        Grid.SetRow(List,1);root.Children.Add(List);List.ItemsSource=visibleRows;
        var panel=new FrameworkElementFactory(typeof(VirtualizingStackPanel));List.ItemsPanel=new ItemsPanelTemplate(panel);
        VirtualizingPanel.SetIsVirtualizing(List,true);VirtualizingPanel.SetVirtualizationMode(List,VirtualizationMode.Recycling);ScrollViewer.SetCanContentScroll(List,true);ScrollViewer.SetHorizontalScrollBarVisibility(List,ScrollBarVisibility.Auto);
        List.ItemTemplate=new DataTemplate{VisualTree=new FrameworkElementFactory(typeof(FishDexLine))};
        var style=new Style(typeof(ListBoxItem));style.Setters.Add(new Setter(Control.PaddingProperty,new Thickness(0)));style.Setters.Add(new Setter(Control.HorizontalContentAlignmentProperty,HorizontalAlignment.Stretch));style.Setters.Add(new Setter(Control.FocusableProperty,false));List.ItemContainerStyle=style;
        search.TextChanged+=(_,_)=>Filter();foreach(var c in new[]{rarity,sort})c.SelectionChanged+=(_,_)=>Filter();accessible.Click+=(_,_)=>Filter();incomplete.Click+=(_,_)=>Filter();UpdateSegments();
        Loaded+=(_,_)=>{model.PropertyChanged-=Changed;model.PropertyChanged+=Changed;Refresh();if(focusId!=null)QueueFocusScroll();};Unloaded+=(_,_)=>model.PropertyChanged-=Changed;
        Refresh();
    }
    private UIElement SegmentGroup(string label,string[] labels,Button[] buttons,Action<int> choose,string kind)
    {
        var grid=new Grid();for(int i=0;i<3;i++){
            int index=i;grid.ColumnDefinitions.Add(new(){Width=GridLength.Auto});var button=Button(labels[i],()=>choose(index));button.MinWidth=74;button.FontSize=12;button.Padding=new Thickness(8,5,8,5);button.Margin=new Thickness(1);button.BorderThickness=new Thickness(1);
            string value=kind=="Collection"?((FishDexCollectionFilter)i).ToString():((FishDexVariantFilter)i).ToString();AutomationProperties.SetAutomationId(button,"FishDex-"+kind+"-"+value);AutomationProperties.SetName(button,kind=="Variant"&&i==0?"Toutes les variantes":labels[i]);button.ToolTip=label+" : "+AutomationProperties.GetName(button);buttons[i]=button;Grid.SetColumn(button,i);grid.Children.Add(button);
        }
        var group=Column(Text(label,10,"#A8B9CA"),new Border{Child=grid,Background=Color("#182B37"),CornerRadius=new CornerRadius(7),Padding=new Thickness(2)});group.Margin=new Thickness(0,0,12,4);return group;
    }
    private void UpdateSegments()
    {
        for(int i=0;i<3;i++)foreach(bool variant in new[]{false,true}){
            var button=(variant?variantButtons:collectionButtons)[i];if(button==null)continue;bool active=i==(variant?(int)SelectedVariantFilter:(int)SelectedCollectionFilter);bool gold=variant&&i==2;
            button.Background=Color(active?(gold?"#49402A":"#286965"):"#233B4B");button.BorderBrush=Color(active?(gold?"#FFD873":"#64DED4"):"#3A5264");button.Foreground=Color(active?(gold?"#FFD873":"#EDF3FA"):gold?"#FFD873":"#A8B9CA");button.FontWeight=active?FontWeights.SemiBold:FontWeights.Normal;AutomationProperties.SetItemStatus(button,active?"Sélectionné":"");
        }
    }
    internal void SetCollectionFilter(FishDexCollectionFilter value){SelectedCollectionFilter=value;focusId=null;UpdateSegments();Filter();}
    internal void SetVariantFilter(FishDexVariantFilter value){SelectedVariantFilter=value;focusId=null;if(value!=FishDexVariantFilter.All)FocusVariant=value==FishDexVariantFilter.Shiny?Variant.Shiny:Variant.Normal;UpdateSegments();foreach(var row in rows)row.Refresh();Filter();}
    internal bool ShowsVariant(Variant value)=>FishDexCatalogue.Includes(SelectedVariantFilter,value);
    internal FishDexProgress ZoneProgress(FishDexZone zone)=>Model.FishDex.Progress(zone.Fish,SelectedVariantFilter);
    private string VariantLabel=>SelectedVariantFilter switch{FishDexVariantFilter.Normal=>"Normal",FishDexVariantFilter.Shiny=>"Shiny",_=>"Toutes variantes"};
    private void Changed(object? sender,PropertyChangedEventArgs e){if(e.PropertyName==nameof(Workspace.CurrentSession))Refresh();}
    private static UIElement Meter(string label,int value,int total,string color)=>Column(Text($"{label}   {value:N0} / {total:N0}   ·   {(total==0?0:100d*value/total):N0} %",12,color,true),Bar(value,Math.Max(1,total),color));
    internal static void ManualCorrection(CheckBox check,FishDexState state,Action remove)
    {
        if(!state.Confirmed||!state.Proofs.Any(p=>p.Active&&p.Source=="Validation manuelle"))return;
        var menu=new ContextMenu();var item=new MenuItem{Header="Retirer la validation manuelle · capture conservée"};item.Click+=(_,_)=>remove();menu.Items.Add(item);check.ContextMenu=menu;ContextMenuService.SetShowOnDisabled(check,true);
    }
    internal static ProgressBar Bar(double value,double total,string color)
    {
        var track=new FrameworkElementFactory(typeof(Border));track.Name="PART_Track";track.SetValue(Border.BackgroundProperty,Color("#263846"));track.SetValue(Border.CornerRadiusProperty,new CornerRadius(3));
        var indicator=new FrameworkElementFactory(typeof(Border));indicator.Name="PART_Indicator";indicator.SetValue(Border.BackgroundProperty,Color(color));indicator.SetValue(Border.CornerRadiusProperty,new CornerRadius(3));indicator.SetValue(FrameworkElement.HorizontalAlignmentProperty,HorizontalAlignment.Left);track.AppendChild(indicator);
        return new ProgressBar{Minimum=0,Maximum=total,Value=value,Height=5,Margin=new Thickness(0,0,0,8),Template=new ControlTemplate(typeof(ProgressBar)){VisualTree=track}};
    }
    private void Refresh()
    {
        var dex=Model.FishDex;var p=dex.Progress();global.Text=$"Global · {p.Percent:N1} % · {p.Unlocked:N0} / {p.Total:N0} variantes";
        metrics.Children.Clear();var totals=new Grid();totals.ColumnDefinitions.Add(new(){Width=new GridLength(1,GridUnitType.Star)});totals.ColumnDefinitions.Add(new(){Width=new GridLength(1,GridUnitType.Star)});
        var normal=Meter("Normal",p.Normal,p.NormalTotal,"#64DED4");((FrameworkElement)normal).Margin=new Thickness(0,0,12,0);totals.Children.Add(normal);var shiny=Meter("✦ Shiny",p.Shiny,p.ShinyTotal,"#FFD873");Grid.SetColumn(shiny,1);totals.Children.Add(shiny);metrics.Children.Add(totals);
        metrics.Children.Add(Text($"{p.Remaining:N0} variantes restantes · {dex.Zones.Count(z=>dex.Progress(z.Fish).Complete)} / {dex.Zones.Length} zones complétées · progression globale hors filtres",11,"#A8B9CA"));
        recent.Children.Clear();var latest=dex.Fish.SelectMany(f=>new[]{Variant.Normal,Variant.Shiny}.Select(v=>(Fish:f,Variant:v,State:dex.State(f.Id,v)))).Where(x=>x.State.Unlocked).OrderByDescending(x=>x.State.RecentUtc).ThenByDescending(x=>x.State.FirstKnownUtc).Take(6).ToArray();
        foreach(var x in latest){var portrait=new FishPortraitView{Host=Owner,FishId=x.Fish.Id,Width=32,Height=26,Margin=new Thickness(0,0,8,0)};var text=Text($"{x.Fish.Name} · {x.Variant} · {new string('★',x.Fish.Stars)} · "+(x.State.RecentUtc is {} d?$"déclaré/découvert le {d.ToLocalTime():dd/MM HH:mm}":"historique importé · "+(x.State.FirstKnownUtc is {} known?known.ToLocalTime().ToString("dd/MM/yyyy"):"date inconnue")),11,x.Variant==Variant.Shiny?"#FFD873":"#A8B9CA");text.ToolTip=x.State.Description;recent.Children.Add(Row(portrait,text));}
        if(latest.Length==0)recent.Children.Add(Text("Aucun déblocage connu. L’historique local peut être incomplet.",11,"#A8B9CA"));
        string key=string.Join("|",Model.Fish.Select(f=>$"{f.Id}:{f.Name}:{f.Stars}:{string.Join(",",f.Areas)}:{string.Join(",",f.Baits)}:{f.MinCm}:{f.MaxCm}"))+string.Join("|",Model.Areas.Select(a=>$"{a.Id}:{a.Name}:{a.Level}:{a.Requirement}:{a.RequiresConfirmation}"));
        if(catalogueKey!=key){catalogueKey=key;RebuildRows();}
        else foreach(var row in rows)row.Refresh();
        Filter(true);
    }
    private void RebuildRows(){rows=Model.FishDex.Zones.SelectMany(z=>new[]{new FishDexRow{View=this,Zone=z}}.Concat(z.Fish.Select(f=>new FishDexRow{View=this,Zone=z,Fish=f}))).ToArray();}
    internal bool IsZoneExpanded(string zone)=>focusId!=null||expanded.Contains(zone);
    internal void ToggleZone(string zone){if(!expanded.Add(zone))expanded.Remove(zone);foreach(var row in rows.Where(r=>r.Fish==null&&r.Zone.Name==zone))row.Refresh();Filter(true);}
    internal void Toggle(string id,Variant variant,bool value){try{Model.SetFishDexManual(id,variant,value);}catch(Exception ex){Ui.Message(Owner,ex.Message,"FishDex");}}
    internal void OpenMarket(string id,Variant variant){var market=new MarketView(Owner,Model);Owner.OpenPage("Marché",market,false,1000,900);market.OpenFish(id,variant);}
    private static T? Child<T>(DependencyObject node) where T:DependencyObject
    {
        for(int i=0;i<VisualTreeHelper.GetChildrenCount(node);i++){var child=VisualTreeHelper.GetChild(node,i);if(child is T value)return value;if(Child<T>(child) is {} nested)return nested;}return null;
    }
    private void ApplyRows(List<FishDexRow> desired,bool preserveScroll)
    {
        var scroll=Child<ScrollViewer>(List);double offset=scroll?.VerticalOffset??0;int first=(int)Math.Floor(offset);var old=visibleRows.ToArray();var wanted=desired.ToHashSet();
        var anchor=preserveScroll?old.Skip(first).FirstOrDefault(wanted.Contains)??old.Take(first).Reverse().FirstOrDefault(wanted.Contains):null;
        bool changed=!old.SequenceEqual(desired);long generation=++scrollGeneration;
        if(changed){
            for(int i=visibleRows.Count-1;i>=0;i--)if(!wanted.Contains(visibleRows[i]))visibleRows.RemoveAt(i);
            for(int i=0;i<desired.Count;i++){if(i<visibleRows.Count&&ReferenceEquals(visibleRows[i],desired[i]))continue;int existing=visibleRows.IndexOf(desired[i]);if(existing>=0)visibleRows.Move(existing,i);else visibleRows.Insert(i,desired[i]);}
        }
        if(scroll!=null&&(!preserveScroll||changed))Dispatcher.BeginInvoke(DispatcherPriority.Loaded,new Action(()=>{
            if(generation!=scrollGeneration)return;int index=anchor==null?-1:visibleRows.IndexOf(anchor);scroll.ScrollToVerticalOffset(index<0?0:index+(offset-Math.Floor(offset)));
        }));
    }
    private void Filter(bool preserveScroll=false)
    {
        if(suppressFilters)return;var dex=Model.FishDex;var visible=new List<FishDexRow>();int count=0;var matchingIds=new HashSet<string>();var scopeIds=new HashSet<string>();
        var groups=rows.GroupBy(r=>r.Zone.Name);
        groups=sort.SelectedIndex==6?groups.OrderBy(g=>g.First().Zone.Area?.Level??0):sort.SelectedIndex==4?groups.OrderBy(g=>ZoneProgress(g.First().Zone).Percent):groups;
        foreach(var group in groups){var z=group.First().Zone;if(accessible.IsChecked==true&&(z.Area==null||!PlayerProgress.CanFarm(z.Area,Model.Profile)))continue;if(incomplete.IsChecked==true&&ZoneProgress(z).Complete)continue;
            var scoped=group.Where(r=>r.Fish is {} f&&(focusId==null||f.Id==focusId)&&dex.Matches(f,FishDexCollectionFilter.All,SelectedVariantFilter,rarity.SelectedIndex,search.Text)).ToArray();foreach(var row in scoped)scopeIds.Add(row.Fish!.Id);
            var matching=scoped.Where(r=>dex.Matches(r.Fish!,SelectedCollectionFilter,SelectedVariantFilter));
            matching=sort.SelectedIndex switch{2=>matching.OrderBy(r=>r.Fish!.Stars).ThenBy(r=>r.Fish!.Name),3=>matching.OrderByDescending(r=>r.Fish!.Stars).ThenBy(r=>r.Fish!.Name),4=>matching.OrderBy(r=>dex.Progress([r.Fish!],SelectedVariantFilter).Percent),5=>matching.OrderByDescending(r=>new[]{Variant.Normal,Variant.Shiny}.Where(ShowsVariant).Select(v=>dex.State(r.Fish!.Id,v).RecentUtc).Max()),_=>matching.OrderBy(r=>r.Fish!.Name)};
            var found=matching.ToArray();if(found.Length==0)continue;count+=found.Length;foreach(var row in found)matchingIds.Add(row.Fish!.Id);var heading=group.First();heading.Refresh();visible.Add(heading);if(IsZoneExpanded(z.Name))visible.AddRange(found);
        }
        MatchingFishIds=matchingIds.Order().ToArray();MatchingVariantCount=matchingIds.Sum(id=>dex.MatchingVariants(id,SelectedCollectionFilter,SelectedVariantFilter).Count());SelectedProgress=dex.Progress(dex.Fish.Where(f=>scopeIds.Contains(f.Id)),SelectedVariantFilter);
        selectedProgress.Foreground=Color(SelectedVariantFilter==FishDexVariantFilter.Shiny?"#FFD873":"#64DED4");selectedProgress.Text=$"Sélection {VariantLabel} · {SelectedProgress.Unlocked} / {SelectedProgress.Total} débloquées · {SelectedProgress.Percent:N0} % · {SelectedProgress.Remaining} restantes";selectedProgress.ToolTip="Progression selon la variante, la recherche, la rareté et les zones retenues ; avant le filtre Tous / Débloqués / Manquants. Les compteurs Global ci-dessus restent indépendants de tous les filtres.";
        counts.Text=$"{matchingIds.Count} espèces · {MatchingVariantCount} variantes correspondent · {count} présences par zone"+(focusId!=null?" · sélection ciblée, Effacer les filtres pour tout voir":"")+(count==0?" · aucun résultat":"");
        ApplyRows(visible,preserveScroll);
    }
    internal void SetFilters(string query,int mode,int stars)
    {
        suppressFilters=true;try{focusId=null;accessible.IsChecked=incomplete.IsChecked=false;search.Text=query;rarity.SelectedIndex=stars;SelectedCollectionFilter=mode is 2 or 3 or 4?FishDexCollectionFilter.Missing:mode==1?FishDexCollectionFilter.Unlocked:FishDexCollectionFilter.All;SelectedVariantFilter=mode==3?FishDexVariantFilter.Normal:mode==4?FishDexVariantFilter.Shiny:FishDexVariantFilter.All;}finally{suppressFilters=false;}
        UpdateSegments();foreach(var row in rows)row.Refresh();Filter();
    }
    private void QueueFocusScroll()
    {
        var target=visibleRows.FirstOrDefault(r=>r.Fish?.Id==focusId);if(target==null)return;List.SelectedItem=target;long generation=scrollGeneration;Dispatcher.BeginInvoke(DispatcherPriority.Loaded,new Action(()=>{if(generation==scrollGeneration)List.ScrollIntoView(target);}));
    }
    internal bool FocusFish(string id,Variant variant)
    {
        if(!Model.Fish.Any(f=>f.Id==id)||variant is not (Variant.Normal or Variant.Shiny))return false;SetFilters("",0,0);SelectedVariantFilter=variant==Variant.Shiny?FishDexVariantFilter.Shiny:FishDexVariantFilter.Normal;FocusVariant=variant;focusId=id;UpdateSegments();foreach(var row in rows)row.Refresh();Filter();QueueFocusScroll();return visibleRows.Any(r=>r.Fish?.Id==id);
    }
    internal int VisibleFishCount=>List.Items.OfType<FishDexRow>().Count(r=>r.Fish!=null);
}

public sealed class FishDexLine:ContentControl
{
    private FishDexRow? row;
    public FishDexLine(){HorizontalContentAlignment=HorizontalAlignment.Stretch;DataContextChanged+=(_,_)=>Attach();Loaded+=(_,_)=>Attach();Unloaded+=(_,_)=>{if(row!=null)row.PropertyChanged-=Changed;};}
    private void Attach(){if(row!=null)row.PropertyChanged-=Changed;row=DataContext as FishDexRow;if(row!=null){row.PropertyChanged+=Changed;Draw();}}
    private void Changed(object? sender,PropertyChangedEventArgs e)=>Draw();
    private void Draw()
    {
        if(row==null)return;var view=row.View;var dex=view.Model.FishDex;
        if(row.Fish is not {} fish){var p=view.ZoneProgress(row.Zone);var a=row.Zone.Area;var label=Text($"{(view.IsZoneExpanded(row.Zone.Name)?"▾":"▸")} {row.Zone.Name}   ·   {p.Percent:N0} % {(p.Complete?"✓":"")}",13,"#64DED4",true);
            string access=a==null?"Accès non documenté":(a.Level is {} l?$"Niveau {l}":a.Requirement)+(PlayerProgress.CanFarm(a,view.Model.Profile)?"":" · accès non confirmé / niveau insuffisant");
            string progress=view.SelectedVariantFilter==FishDexVariantFilter.Normal?$"Normal {p.Normal}/{p.NormalTotal}":view.SelectedVariantFilter==FishDexVariantFilter.Shiny?$"✦ Shiny {p.Shiny}/{p.ShinyTotal}":$"Normal {p.Normal}/{p.NormalTotal} · ✦ Shiny {p.Shiny}/{p.ShinyTotal}";
            var content=Column(label,Text($"{access} · {progress} · {p.Remaining} restantes",11,"#A8B9CA"),FishDexView.Bar(p.Percent,100,view.SelectedVariantFilter==FishDexVariantFilter.Shiny?"#FFD873":"#64DED4"));var button=Button("",()=>view.ToggleZone(row.Zone.Name));button.Content=content;button.HorizontalContentAlignment=HorizontalAlignment.Stretch;button.Margin=new Thickness(0,4,0,4);Content=button;return;}
        var grid=new Grid{MinWidth=view.SelectedVariantFilter==FishDexVariantFilter.All?550:445,Height=55,Margin=new Thickness(6,0,6,0)};foreach(var width in new[]{48d,double.NaN,view.ShowsVariant(Variant.Normal)?105d:0,view.ShowsVariant(Variant.Shiny)?105d:0,86d})grid.ColumnDefinitions.Add(new(){Width=double.IsNaN(width)?new GridLength(1,GridUnitType.Star):new GridLength(width)});
        var normal=dex.State(fish.Id,Variant.Normal);var shiny=dex.State(fish.Id,Variant.Shiny);
        grid.Children.Add(new FishPortraitView{Host=view.Owner,FishId=fish.Id,Width=40,Height=32,Opacity=dex.Progress([fish],view.SelectedVariantFilter).Unlocked>0?1:.6});
        var name=Column(Text(fish.Name,12,bold:true),Text(new string('★',fish.Stars),10,fish.Stars>=4?"#FFD873":"#64DED4"));var nameText=(TextBlock)name.Children[0];nameText.TextWrapping=TextWrapping.NoWrap;nameText.TextTrimming=TextTrimming.CharacterEllipsis;name.VerticalAlignment=VerticalAlignment.Center;Grid.SetColumn(name,1);grid.Children.Add(name);
        grid.ToolTip=$"{fish.Name} · {new string('★',fish.Stars)}\nLieux : {string.Join(" · ",fish.Areas)}\nAppâts : {string.Join(" · ",fish.Baits)}\nTaille : {(fish.MaxCm is {} max?$"{fish.MinCm}–{max} cm":"non documentée")}\nNormal : {normal.Description}\nShiny : {shiny.Description}";
        for(int i=0;i<2;i++){var v=i==0?Variant.Normal:Variant.Shiny;if(!view.ShowsVariant(v))continue;if(!dex.Available(fish.Id,v)){var unavailable=Text("—",12,"#A8B9CA");unavailable.ToolTip="Variante non collectionnable ou non documentée";Grid.SetColumn(unavailable,i+2);grid.Children.Add(unavailable);continue;}var state=dex.State(fish.Id,v);var check=new CheckBox{Content=i==0?"Normal":"✦ Shiny",IsChecked=state.Unlocked,IsEnabled=dex.Available(fish.Id,v)&&!state.Confirmed,Foreground=Color(i==0?"#64DED4":"#FFD873"),VerticalAlignment=VerticalAlignment.Center,ToolTip=state.Confirmed?state.Description+" · preuve confirmée conservée":dex.Available(fish.Id,v)?state.Description+" · validation manuelle indépendante du stock":"Variante non documentée"};FishDexView.ManualCorrection(check,state,()=>view.Toggle(fish.Id,v,false));check.Click+=(_,_)=>view.Toggle(fish.Id,v,check.IsChecked==true);Grid.SetColumn(check,i+2);grid.Children.Add(check);}
        var market=Button("Marché ↗",()=>view.OpenMarket(fish.Id,view.FocusVariant==Variant.Shiny?Variant.Shiny:Variant.Normal));market.FontSize=11;market.Padding=new Thickness(5,3,5,3);market.VerticalAlignment=VerticalAlignment.Center;Grid.SetColumn(market,4);grid.Children.Add(market);Content=grid;
    }
}
