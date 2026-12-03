using System.ComponentModel;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Threading;
using FishaoCompanion.Core;
using static FishaoCompanion.App.Ui;

namespace FishaoCompanion.App;

internal sealed class FarmView:UserControl
{
    private readonly OverlayWindow owner;
    private readonly Workspace model;
    private readonly ComboBox bait;
    private readonly DataGrid fish;
    private readonly Button sync;
    private readonly Grid body=new();
    private readonly ScrollViewer cardsViewport;
    private readonly Border adviceCard,fishCard;
    private readonly TextBlock zone=Text("",30,"#FFD873",true),chosenBait=Text("",15,"#64DED4",true),
        net=Text("",28,"#FFD873",true),netCaption=Text("",11,"#A8B9CA"),expected=Text("",25,bold:true),
        rod=Text("",16,bold:true),line=Text("",16,bold:true),cost=Text("",16,bold:true),
        species=Text("",12,"#A8B9CA"),status=Text("",12,"#A8B9CA"),notice=Text("",12,"#F3939C");
    private readonly DispatcherTimer timer=new(){Interval=TimeSpan.FromSeconds(1)};
    private static readonly int[] Lengths=[40,50,60,70,80,90,100,125,150,175,200,250,300,400,500,750,1000,1250,1500,1750];
    private FarmPlan[] plans=[];
    private long refreshedMinute=-1;
    private DateTimeOffset? pendingPassExpiry;
    private readonly TextBlock breakdown=Text("",12,"#A8B9CA"),alternatives=Text("",12,"#A8B9CA");
    private FarmPlan? displayed;
    private bool nowOnly=true,stacked;
    private sealed record FishSort(string Member,ListSortDirection Direction);
    private FishSort? fishSort;

    internal FarmView(OverlayWindow owner,Workspace model)
    {
        this.owner=owner;this.model=model;nowOnly=model.Store.Get("farm-now-only",true);fishSort=model.Store.Get<FishSort?>("farm-fish-sort",null)??new("Price.Value",ListSortDirection.Descending);
        if(fishSort!=null&&!new[]{"Name","Fish.Stars","Price.Value","Probability"}.Contains(fishSort.Member))fishSort=new("Price.Value",ListSortDirection.Descending);
        bait=Select(new[]{"Meilleur appât"}.Concat(model.FarmPlans.Baits.Where(b=>b.CostKnown).Select(b=>b.Name).Distinct().Order()));
        bait.SelectedItem=model.Store.Get("farm-bait","Meilleur appât");if(bait.SelectedIndex<0)bait.SelectedIndex=0;
        bait.MinWidth=0;bait.Margin=new Thickness(0);bait.HorizontalAlignment=HorizontalAlignment.Stretch;
        var root=new Grid();Content=root;
        root.RowDefinitions.Add(new(){Height=GridLength.Auto});root.RowDefinitions.Add(new(){Height=new GridLength(1,GridUnitType.Star)});root.RowDefinitions.Add(new(){Height=GridLength.Auto});
        sync=Button("↻ Actualiser les prix",()=>_=Synchronize());sync.Margin=new Thickness(12,0,0,0);
        var toolbar=new DockPanel{Margin=new Thickness(0,0,0,12)};DockPanel.SetDock(sync,Dock.Right);toolbar.Children.Add(sync);status.VerticalAlignment=VerticalAlignment.Center;status.Margin=new Thickness(0);toolbar.Children.Add(status);root.Children.Add(toolbar);

        var options=Button("Options",ShowOptions);options.Margin=new Thickness(10,0,0,0);options.ToolTip="Ligne, nombre de lancers et budget Fishcoins";
        var heading=new DockPanel{Margin=new Thickness(0,0,0,12)};DockPanel.SetDock(options,Dock.Right);heading.Children.Add(options);var label=Text("Meilleure zone",13,"#A8B9CA",true);label.Margin=new Thickness(0);label.VerticalAlignment=VerticalAlignment.Center;heading.Children.Add(label);
        var stats=new Grid{Margin=new Thickness(0,14,0,18)};stats.ColumnDefinitions.Add(new(){Width=new GridLength(1,GridUnitType.Star)});stats.ColumnDefinitions.Add(new(){Width=new GridLength(1,GridUnitType.Star)});
        var valueTile=Tile(Column(netCaption,net));valueTile.Margin=new Thickness(0,0,8,0);stats.Children.Add(valueTile);
        var fishTile=Tile(Column(Text("Poissons estimés · 1–3 ★",11,"#A8B9CA"),expected));Grid.SetColumn(fishTile,1);stats.Children.Add(fishTile);
        net.Margin=expected.Margin=new Thickness(0);
        string estimateHelp="Estimation selon les prix et les chances publiées, avec taux de réussite choisi. Appâts, cannes, énergie achetée et accès configurés sont déduits. Lots neufs : stock déjà possédé non déduit. Aucun rendement par minute garanti.";
        valueTile.ToolTip=fishTile.ToolTip=estimateHelp;
        var separator=new Border{BorderBrush=Color("#31404D"),BorderThickness=new Thickness(0,1,0,0),Margin=new Thickness(0,16,0,16)};
        var details=new Expander{Header="Détail du calcul",Content=breakdown,Foreground=Color("#A8B9CA"),Margin=new Thickness(0,0,0,10)};
        var advice=Column(heading,zone,chosenBait,stats,Field("Canne conseillée",rod),Field("Niveau de Ligne",line),Field("Achats prévus",cost),details,alternatives,separator,Text("Appât à comparer",12,"#A8B9CA"),bait);
        adviceCard=PanelCard(new ScrollViewer{Content=advice,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled});
        System.Windows.Automation.AutomationProperties.SetName(adviceCard,"Conseils Farm");
        body.ColumnDefinitions.Add(new(){Width=new GridLength(.85,GridUnitType.Star)});body.ColumnDefinitions.Add(new(){Width=new GridLength(1.35,GridUnitType.Star)});
        body.RowDefinitions.Add(new(){Height=new GridLength(1,GridUnitType.Star)});body.RowDefinitions.Add(new(){Height=new GridLength(0)});
        adviceCard.Margin=new Thickness(0,0,14,0);body.Children.Add(adviceCard);

        var fishLayout=new Grid();fishLayout.RowDefinitions.Add(new(){Height=GridLength.Auto});fishLayout.RowDefinitions.Add(new(){Height=new GridLength(1,GridUnitType.Star)});
        var fishHeading=new DockPanel{Margin=new Thickness(0,0,0,12)};DockPanel.SetDock(species,Dock.Right);species.Margin=new Thickness(10,0,0,0);species.VerticalAlignment=VerticalAlignment.Center;fishHeading.Children.Add(species);
        var fishTitle=Text("Poissons",20,bold:true);fishTitle.Margin=new Thickness(0);fishHeading.Children.Add(fishTitle);fishLayout.Children.Add(fishHeading);
        fish=Table(Array.Empty<FarmFishEntry>(),("Rareté","Stars",90),("Prix","PriceLabel",80),("Chance","ChanceLabel",85));
        fish.Height=double.NaN;fish.MinHeight=100;fish.Margin=new Thickness(0);fish.RowHeight=64;fish.EnableRowVirtualization=true;fish.CanUserSortColumns=true;
        var nameCell=new FrameworkElementFactory(typeof(DockPanel));
        var portrait=new FrameworkElementFactory(typeof(FishPortraitView));portrait.SetValue(FrameworkElement.WidthProperty,44d);portrait.SetValue(FrameworkElement.HeightProperty,42d);portrait.SetValue(FrameworkElement.MarginProperty,new Thickness(0,0,10,0));portrait.SetValue(DockPanel.DockProperty,Dock.Left);
        portrait.SetBinding(FishPortraitView.HostProperty,new Binding{RelativeSource=new RelativeSource(RelativeSourceMode.FindAncestor,typeof(OverlayWindow),1)});portrait.SetBinding(FishPortraitView.FishIdProperty,new Binding("Fish.Id"));nameCell.AppendChild(portrait);
        var name=new FrameworkElementFactory(typeof(TextBlock));name.SetBinding(TextBlock.TextProperty,new Binding(nameof(FarmFishEntry.Name)));name.SetBinding(FrameworkElement.ToolTipProperty,new Binding(nameof(FarmFishEntry.Conditions)));name.SetValue(TextBlock.FontWeightProperty,FontWeights.SemiBold);name.SetValue(TextBlock.FontSizeProperty,14d);name.SetValue(TextBlock.TextWrappingProperty,TextWrapping.Wrap);name.SetValue(FrameworkElement.VerticalAlignmentProperty,VerticalAlignment.Center);nameCell.AppendChild(name);
        fish.Columns.Insert(0,new DataGridTemplateColumn{Header="Poisson",Width=new DataGridLength(1,DataGridLengthUnitType.Star),MinWidth=150,SortMemberPath=nameof(FarmFishEntry.Name),CellTemplate=new DataTemplate{VisualTree=nameCell}});
        var stars=new FrameworkElementFactory(typeof(TextBlock),"FarmStars");stars.SetBinding(TextBlock.TextProperty,new Binding(nameof(FarmFishEntry.Stars)));stars.SetValue(TextBlock.FontFamilyProperty,new FontFamily("Segoe UI Symbol"));stars.SetValue(TextBlock.FontSizeProperty,14d);stars.SetValue(TextBlock.ForegroundProperty,Color("#FFD873"));stars.SetValue(TextBlock.TextWrappingProperty,TextWrapping.NoWrap);stars.SetValue(FrameworkElement.HorizontalAlignmentProperty,HorizontalAlignment.Center);stars.SetValue(FrameworkElement.VerticalAlignmentProperty,VerticalAlignment.Center);
        var cellStyle=new Style(typeof(DataGridCell),Application.Current.TryFindResource(typeof(DataGridCell)) as Style);cellStyle.Setters.Add(new Setter(Control.PaddingProperty,new Thickness(4,6,4,6)));
        fish.Columns[1]=new DataGridTemplateColumn{Header="Rareté",Width=90,MinWidth=90,SortMemberPath="Fish.Stars",CellTemplate=new DataTemplate{VisualTree=stars},CellStyle=cellStyle};
        fish.Columns[2].SortMemberPath="Price.Value";fish.Columns[3].SortMemberPath=nameof(FarmFishEntry.Probability);
        fish.Sorting+=(_,e)=>{e.Handled=true;SortFishColumn(e.Column);};
        fish.Resources[SystemColors.HighlightBrushKey]=Color("#28515E");fish.Resources[SystemColors.InactiveSelectionHighlightBrushKey]=Color("#254652");fish.Resources[SystemColors.HighlightTextBrushKey]=Color("#EDF3FA");fish.Resources[SystemColors.InactiveSelectionHighlightTextBrushKey]=Color("#EDF3FA");
        fish.MouseDoubleClick+=(_,e)=>{if(e.OriginalSource is DependencyObject node&&ItemsControl.ContainerFromElement(fish,node) is DataGridRow)OpenFish();};
        fish.PreviewKeyDown+=(_,e)=>{if(e.Key==Key.Enter){OpenFish();e.Handled=true;}};
        fish.ToolTip="Double-cliquez sur un poisson pour sa fiche et son graphique.";
        Grid.SetRow(fish,1);fishLayout.Children.Add(fish);fishCard=PanelCard(fishLayout);System.Windows.Automation.AutomationProperties.SetName(fishCard,"Poissons Farm");Grid.SetColumn(fishCard,1);body.Children.Add(fishCard);
        cardsViewport=new ScrollViewer{Content=body,VerticalScrollBarVisibility=ScrollBarVisibility.Disabled,HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled};Grid.SetRow(cardsViewport,1);root.Children.Add(cardsViewport);notice.Visibility=Visibility.Collapsed;notice.Margin=new Thickness(0,10,0,0);Grid.SetRow(notice,2);root.Children.Add(notice);
        body.SizeChanged+=(_,e)=>ArrangeCards(e.NewSize.Width);
        bait.SelectionChanged+=(_,_)=>{model.Store.Set("farm-bait",bait.SelectedItem?.ToString()??"Meilleur appât");Reload();};
        timer.Tick+=(_,_)=>{var utc=DateTimeOffset.UtcNow;if(utc.ToUnixTimeSeconds()/60!=refreshedMinute||pendingPassExpiry is {} expiry&&expiry<=utc)Reload();};Loaded+=(_,_)=>{model.PropertyChanged+=Changed;Reload();timer.Start();};Unloaded+=(_,_)=>{timer.Stop();model.PropertyChanged-=Changed;};Reload();
    }
    private static Border PanelCard(UIElement content)=>new(){Background=Color("#1C2937"),CornerRadius=new CornerRadius(12),Padding=new Thickness(16),Child=content};
    private static Border Tile(UIElement content)=>new(){Background=Color("#142430"),CornerRadius=new CornerRadius(8),Padding=new Thickness(12),Child=content};
    private static StackPanel Field(string title,TextBlock value){value.Margin=new Thickness(0);return new StackPanel{Margin=new Thickness(0,0,0,14),Children={Text(title,12,"#A8B9CA"),value}};}
    private void ArrangeCards(double width)
    {
        if(width<=0)return;bool narrow=width<720;if(narrow==stacked&&body.ActualHeight>0)return;stacked=narrow;
        body.ColumnDefinitions[0].Width=new GridLength(narrow?1:.85,GridUnitType.Star);body.ColumnDefinitions[1].Width=narrow?new GridLength(0):new GridLength(1.35,GridUnitType.Star);
        cardsViewport.VerticalScrollBarVisibility=narrow?ScrollBarVisibility.Auto:ScrollBarVisibility.Disabled;
        body.RowDefinitions[0].Height=narrow?GridLength.Auto:new GridLength(1,GridUnitType.Star);body.RowDefinitions[1].Height=narrow?GridLength.Auto:new GridLength(0);
        fishCard.Height=narrow?360:double.NaN;
        adviceCard.MaxHeight=narrow?320:double.PositiveInfinity;adviceCard.Margin=narrow?new Thickness(0,0,0,12):new Thickness(0,0,14,0);Grid.SetColumn(fishCard,narrow?0:1);Grid.SetRow(fishCard,narrow?1:0);
    }
    private void Changed(object? sender,PropertyChangedEventArgs e){if(e.PropertyName==nameof(Workspace.CurrentSession))Reload();}
    private void Reload()
    {
        var utc=DateTimeOffset.UtcNow;refreshedMinute=utc.ToUnixTimeSeconds()/60;
        var budget=model.Store.Get("farm-budget-v1",new FarmBudget(MaxFishcoins:50));pendingPassExpiry=budget.PalmPassUntil>utc?budget.PalmPassUntil:null;
        int count=Math.Clamp(model.Store.Get("farm-casts",100),1,10000),currentLine=Math.Clamp(model.Store.Get("farm-line-level",0),0,20);
        plans=FarmPlanner.Rank(model.Fish,model.Prices,model.Areas,model.FarmPlans,model.Profile,utc,bait.SelectedIndex>0?bait.SelectedItem?.ToString():null,model.Store.Get("farm-allow-fc",false),count,currentLine>0?Lengths[currentLine-1]:null,nowOnly,budget);
        displayed=plans.FirstOrDefault();
        var success=model.Store.Get<DateTimeOffset?>("market-sync-success",null);bool fresh=success.HasValue&&MarketSchedule.Cycle(success.Value)==MarketSchedule.Cycle(DateTimeOffset.UtcNow);
        status.Text=$"Niveau {model.Profile.Level} · "+(fresh?"Prix à jour":"Prix à actualiser");status.Foreground=Color(fresh?"#A8B9CA":"#FFD873");
        sync.ToolTip=(success.HasValue?$"Dernière vérification : {TimeZoneInfo.ConvertTime(success.Value,MarketSchedule.Paris):dd/MM HH:mm}\n":"")+"Renouvellement à 01 h, heure française.";
        netCaption.Text=$"Net estimé · {count} lancers";
        if(displayed is not FarmPlan plan){zone.Text="Aucune zone disponible";chosenBait.Text="Essayez un autre appât ou ajustez les options.";net.Text=expected.Text=rod.Text=line.Text=cost.Text="—";breakdown.Text=alternatives.Text="";species.Text="0 espèce";fish.ItemsSource=Array.Empty<FarmFishEntry>();return;}
        zone.Text=plan.Name;zone.ToolTip=plan.Zone.Area.Requirement;chosenBait.Text=plan.Bait.Name;
        net.Text=plan.NetLabel;net.Foreground=Color(plan.Net<0?"#FF7F89":"#FFD873");expected.Text=$"≈ {Math.Min(plan.Casts,plan.Casts*plan.Zone.Fish.Sum(f=>f.Probability)*plan.SuccessRate):N0}";
        rod.Text=plan.Rod.Name;rod.ToolTip=plan.EquipmentLabel+(plan.Rod.Uses<0?" · illimitée":$" · {plan.Rod.Uses} utilisations");
        line.Text=currentLine>0?$"Votre niveau {currentLine} · {plan.LineCm} cm":"Hypothèse niveau 1 · 40 cm";
        line.ToolTip="Critère prudent : taille maximale des cibles ≤ moyenne canne/ligne. Les autres espèces ne sont pas valorisées ; aucun achat de ligne supposé gratuit.";
        cost.Text=$"{plan.CostFb:N0} FB"+(plan.CostFc>0?$" + {plan.CostFc:N0} FC":"");cost.ToolTip="Lots complets neufs ; les FC sont un coût supplémentaire, sans conversion en FB.";
        breakdown.Text=$"Appâts : {plan.BaitCostFb:N0} FB + {plan.BaitCostFc} FC\nCannes : {plan.RodCostFb:N0} FB + {plan.RodCostFc} FC\nÉnergie : {plan.EnergyCostFb:N0} FB\n"+
            (plan.AccessDescription.Length>0?$"{plan.AccessDescription} : {plan.AccessCostFc} FC\n":"")+
            $"Réussite supposée : {plan.SuccessRate:P0} · seuil FB : {plan.BreakEvenRate:P0}\n"+
            (plan.OmittedSpecies>0?$"{plan.OmittedSpecies} espèce(s) trop grandes non valorisées.\n":"")+
            (budget.BuyEnergy?"Énergie manquante achetée.":"Énergie disponible/régénérée, attente non estimée.")+
            (plan.CostFc>0?"\nLes FC ne sont pas récupérés dans le net FB.":"");
        alternatives.Text=plans.Length>1?"Autres zones · net estimé\n"+string.Join("\n",plans.Skip(1).Take(3).Select(p=>$"{p.Name} · {p.NetLabel}"+(p.CostFc>0?$" − {p.CostFc} FC":""))):"";
        species.Text=$"{plan.Zone.Fish.Length} espèce"+(plan.Zone.Fish.Length>1?"s":"");if(!fish.ItemsSource.Cast<FarmFishEntry>().Select(f=>(f.Fish.Id,f.Price?.Value,f.Probability)).SequenceEqual(plan.Zone.Fish.Select(f=>(f.Fish.Id,f.Price?.Value,f.Probability)))){fish.ItemsSource=plan.Zone.Fish;ApplyFishSort();}
    }
    private void ApplyFishSort()
    {
        if(fishSort==null)return;var view=CollectionViewSource.GetDefaultView(fish.ItemsSource);if(view==null||!view.CanSort)return;
        using(view.DeferRefresh()){view.SortDescriptions.Clear();view.SortDescriptions.Add(new(fishSort.Member,fishSort.Direction));}
        foreach(var column in fish.Columns){bool active=column.SortMemberPath==fishSort.Member;column.SortDirection=active?fishSort.Direction:null;column.Header=column.Header.ToString()!.TrimEnd(' ','▲','▼')+(active?(fishSort.Direction==ListSortDirection.Ascending?" ▲":" ▼"):"");}
    }
    private void SortFishColumn(DataGridColumn column){fishSort=new(column.SortMemberPath,fishSort?.Member==column.SortMemberPath&&fishSort.Direction==ListSortDirection.Ascending?ListSortDirection.Descending:ListSortDirection.Ascending);model.Store.Set("farm-fish-sort",fishSort);ApplyFishSort();}
    internal void ShowOptions()
    {
        var count=Input(model.Store.Get("farm-casts",100).ToString());
        var currentLine=Select(new[]{"Ligne inconnue"}.Concat(Lengths.Select((cm,i)=>$"Niveau {i+1} · {cm} cm")));currentLine.SelectedIndex=Math.Clamp(model.Store.Get("farm-line-level",0),0,20);
        var coins=new CheckBox{Content="Autoriser les achats en Fishcoins",IsChecked=model.Store.Get("farm-allow-fc",false)};
        var available=new CheckBox{Content="Poissons disponibles maintenant",IsChecked=nowOnly};
        var saved=model.Store.Get("farm-budget-v1",new FarmBudget(MaxFishcoins:50));
        var success=Input((saved.SuccessRate*100).ToString("0",CultureInfo.InvariantCulture));
        var energy=new CheckBox{Content="Acheter l’énergie manquante",IsChecked=saved.BuyEnergy};
        var stock=Input(saved.AvailableEnergy.ToString());var maxCoins=Input((saved.MaxFishcoins==long.MaxValue?50:saved.MaxFishcoins).ToString());
        var pass=new DatePicker{SelectedDate=saved.PalmPassUntil?.ToLocalTime().AddTicks(-1).Date,Margin=new Thickness(0,0,0,8)};
        var visits=Input(saved.Visits.ToString());var freePyramid=new CheckBox{Content="Pyramide : visite gratuite encore disponible (décocher après usage)",IsChecked=saved.FreePyramidVisit};
        var checks=model.Areas.Where(a=>a.RequiresConfirmation).Select(a=>(Area:a,Box:new CheckBox{Content=a.Name,IsChecked=model.Profile.UnlockedAreas?.Contains(a.Id)==true})).ToArray();
        var error=Text("",12,"#FF7F89");var panel=Column(Text("Niveau de votre ligne",13),currentLine,Text("Nombre de lancers estimés",13),count,available,
            Text("Réussite supposée (%) · ajustez selon vos échecs",13),success,energy,Text("Énergie déjà disponible",13),stock,coins,Text("Budget maximal FC pour ces lancers",13),maxCoins,
            Text("Palm Island · dernier jour du pass actif (vide = achat de 50 FC)",13),pass,Text("Nombre de visites payantes prévues",13),visits,freePyramid,
            Text("Accès spéciaux confirmés · zones ordinaires débloquées par niveau",13));
        foreach(var check in checks)panel.Children.Add(check.Box);
        panel.Children.Add(Text("Lots neufs, stock d’appâts/cannes non déduit. Aucun FC converti en FB. Les voyages sont limités en temps : indiquez le nombre de visites nécessaire. Sans information de ligne : niveau 1. Les poissons à déblocage individuel restent exclus.",11,"#A8B9CA"));panel.Children.Add(error);
        var dialog=Dialog(owner,"Options Farm",panel,560);
        panel.MaxWidth=560;panel.HorizontalAlignment=HorizontalAlignment.Center;
        panel.Children.Add(Row(Button("Appliquer",()=>{try{
            int value=(int)Integer(count.Text,"Lancers",1,10000);
            var next=new FarmBudget(Integer(success.Text,"Réussite",1,100)/100d,energy.IsChecked==true,(int)Integer(stock.Text,"Énergie",0,10000),Integer(maxCoins.Text,"Budget FC",0,1000000),pass.SelectedDate is {} date?new DateTimeOffset(date.AddDays(1)).ToUniversalTime():null,(int)Integer(visits.Text,"Visites",1,10000),freePyramid.IsChecked==true);
            model.Store.Set("farm-budget-v1",next);model.Store.Set("farm-casts",value);model.Store.Set("farm-line-level",currentLine.SelectedIndex);model.Store.Set("farm-allow-fc",coins.IsChecked==true);nowOnly=available.IsChecked==true;model.Store.Set("farm-now-only",nowOnly);
            var confirmed=(model.Profile.UnlockedAreas??[]).Where(id=>!checks.Any(c=>c.Area.Id==id)).Concat(checks.Where(c=>c.Box.IsChecked==true).Select(c=>c.Area.Id)).ToArray();
            model.SaveProfile(model.Profile with{UnlockedAreas=confirmed});dialog.Close();Reload();
        }catch(ArgumentException ex){error.Text=ex.Message;}},true),Button("Annuler",()=>dialog.Close())));
        dialog.ShowDialog();
    }
    private void OpenFish(){if(fish.SelectedItem is FarmFishEntry entry)owner.OpenPage(entry.Name,new MarketFishView(owner,model,entry.Fish,Variant.Normal),true,900,900);}
    private async Task Synchronize(){sync.IsEnabled=false;notice.Visibility=Visibility.Collapsed;try{await model.UpdateMarket(new System.Windows.Interop.WindowInteropHelper(owner).Handle,force:true);model.Reload();}catch(Exception ex){model.Store.Log("farm-market-error",ex.ToString());notice.Text="Actualisation indisponible. Derniers prix conservés.";notice.Visibility=Visibility.Visible;}finally{sync.IsEnabled=true;Reload();}}
    internal FarmZoneScore[] Ranking=>plans.Select(p=>p.Zone).ToArray();
    internal FarmPlan[] Plans=>plans;
    internal void SortFishByHeader(string member)=>SortFishColumn(fish.Columns.Single(c=>c.SortMemberPath==member));
    internal FarmFishEntry[] VisibleFish=>fish.Items.Cast<FarmFishEntry>().ToArray();
    internal void SelectBait(string name)=>bait.SelectedItem=name;
    internal string? SelectedSpot=>displayed is null?null:displayed.Zone.SpotId+"/"+displayed.Bait.Category;
    internal string RodLabel=>"Canne conseillée : "+rod.Text;
    internal int FishCount=>fish.Items.Count;
    internal void SetNowOnly(bool value){nowOnly=value;Reload();}
    internal bool TwoCardsAligned=>!stacked&&Math.Abs(adviceCard.ActualHeight-fishCard.ActualHeight)<1&&fishCard.TranslatePoint(new Point(),body).X>=adviceCard.ActualWidth;
    internal bool CardsStacked=>stacked&&Grid.GetColumn(fishCard)==0&&Grid.GetRow(fishCard)==1;
    internal bool BestPlanDisplayed=>ReferenceEquals(displayed,plans.FirstOrDefault())&&zone.Text==(displayed?.Name??"Aucune zone disponible");
    internal string LayoutDetails=>$"stacked={stacked}; body={body.ActualWidth}x{body.ActualHeight}; cards={adviceCard.ActualWidth}x{adviceCard.ActualHeight}/{fishCard.ActualWidth}x{fishCard.ActualHeight}; aligned={TwoCardsAligned}; best={BestPlanDisplayed}; stars={RaritiesFit()}";
    internal void ExportPreview(string path)
    {
        UpdateLayout();var visual=new DrawingVisual();using(var dc=visual.RenderOpen()){dc.DrawRectangle(Color("#101720"),null,new Rect(0,0,ActualWidth,ActualHeight));dc.DrawRectangle(new VisualBrush(this),null,new Rect(0,0,ActualWidth,ActualHeight));}
        var bitmap=new System.Windows.Media.Imaging.RenderTargetBitmap((int)Math.Ceiling(ActualWidth),(int)Math.Ceiling(ActualHeight),96,96,PixelFormats.Pbgra32);bitmap.Render(visual);
        var encoder=new System.Windows.Media.Imaging.PngBitmapEncoder();encoder.Frames.Add(System.Windows.Media.Imaging.BitmapFrame.Create(bitmap));using var file=System.IO.File.Create(path);encoder.Save(file);
    }
    internal bool RaritiesFit()
    {
        fish.UpdateLayout();var labels=new List<TextBlock>();
        void Visit(DependencyObject node){if(node is TextBlock t&&BindingOperations.GetBinding(t,TextBlock.TextProperty)?.Path?.Path==nameof(FarmFishEntry.Stars))labels.Add(t);for(int i=0;i<VisualTreeHelper.GetChildrenCount(node);i++)Visit(VisualTreeHelper.GetChild(node,i));}
        Visit(fish);return labels.Count>0&&labels.All(t=>{double Width(string text)=>new FormattedText(text,CultureInfo.CurrentCulture,FlowDirection.LeftToRight,new Typeface(t.FontFamily,t.FontStyle,t.FontWeight,t.FontStretch),t.FontSize,t.Foreground,VisualTreeHelper.GetDpi(t).PixelsPerDip).WidthIncludingTrailingWhitespace;return t.ActualWidth+.5>=Width(t.Text)&&fish.Columns[1].ActualWidth-8>=Width("★★★")&&t.ActualHeight>=t.FontSize;});
    }
}
