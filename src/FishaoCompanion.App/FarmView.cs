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
    internal bool IsGarden {get;}
    private const string GardenKey="garden-species-v1", GardenIncludeKey="garden-include-v1";
    private readonly ProgressBar gardenBar=new(){Height=7,Minimum=0,Maximum=1,Foreground=Color("#64DED4")},otherBar=new(){Height=7,Minimum=0,Maximum=1,Foreground=Color("#718FAD")};
    private readonly TextBlock gardenComparison=Text("",12,"#A8B9CA");
    private Fish[] GardenMembers()=>GardenScenario.Members(model.Fish,model.Store.Get(GardenKey,Array.Empty<string>()));
    private readonly ComboBox bait;
    private readonly DataGrid fish;
    private readonly Button sync;
    private readonly Grid body=new();
    private readonly ScrollViewer cardsViewport;
    private readonly Border adviceCard,fishCard;
    private readonly TextBlock zone=Text("",30,"#FFD873",true),chosenBait=Text("",15,"#64DED4",true),
        net=Text("",28,"#FFD873",true),netCaption=Text("",11,"#A8B9CA"),expected=Text("",25,bold:true),
        rod=Text("",16,bold:true),cost=Text("",16,bold:true),
        species=Text("",12,"#A8B9CA"),status=Text("",12,"#A8B9CA"),notice=Text("",12,"#F3939C");
    private readonly DispatcherTimer timer=new(){Interval=TimeSpan.FromSeconds(1)};
    private static readonly int[] Lengths=[40,50,60,70,80,90,100,125,150,175,200,250,300,400,500,750,1000,1250,1500,1750];
    private FarmPlan[] plans=[];
    private readonly TextBox castsInput=Input();
    private readonly ComboBox lineChoice=Select(new[]{"Ligne inconnue (40 cm)"}.Concat(Lengths.Select((cm,i)=>$"Niveau {i+1} · {cm} cm")));
    private readonly TextBox coinLimit=Input(),dailyCoins=Input();
    private readonly TextBlock coinError=Text("",11,"#FF7F89"),coinSummary=Text("",12,"#A8B9CA");
    private readonly StackPanel coinControls=new();
    private FarmBudget ReadBudget()=>model.Store.Get("farm-budget-v1",new FarmBudget(MaxFishcoins:15));
    private long CoinLimit(FarmBudget budget)=>budget.MaxFishcoins==long.MaxValue?15:budget.MaxFishcoins;
    private int DailyCoins()=>Math.Clamp(model.Store.Get("farm-daily-fc-v1",15),1,1000000);
    private void ApplyCoinBudget()
    {
        try{
            long limit=Integer(coinLimit.Text,"Budget FC",0,1000000);
            int daily=(int)Integer(dailyCoins.Text,"Gains quotidiens FC",1,1000000);
            if(limit==CoinLimit(ReadBudget())&&daily==DailyCoins()){coinError.Text="";return;}
            model.Store.Set("farm-budget-v1",ReadBudget() with{MaxFishcoins=limit});
            model.Store.Set("farm-daily-fc-v1",daily);coinError.Text="";Reload();
        }catch(ArgumentException ex){coinError.Text=ex.Message;}
    }
    private readonly CheckBox allowCoins=new(){Content="Autoriser les achats en FC"};
    private readonly CheckBox luckII=new(){Content="Luck Potion II active"},blueRadar=new(){Content="Radar bleu actif"},magicWatch=new(){Content="Magic Watch active"};
    private readonly TextBlock boostSummary=Text("",11,"#A8B9CA"),baitPolicy=Text("",11,"#A8B9CA"),duration=Text("",12,"#A8B9CA");
    private FarmBoostScenario calibration=new();
    private FarmBoostScenario BoostScenario()=>calibration with{LuckII=luckII.IsChecked==true,BlueRadar=blueRadar.IsChecked==true,MagicWatch=magicWatch.IsChecked==true};
    private readonly TextBlock castsError=Text("",11,"#FF7F89"),filterSummary=Text("",11,"#A8B9CA");
    private int casts=1000;
    internal int EstimatedCasts=>casts;
    internal void SetEstimatedCasts(int value)=>castsInput.Text=value.ToString(CultureInfo.InvariantCulture);
    internal void SetLineLevel(int value)=>lineChoice.SelectedIndex=value;
    internal void SetAllowCoins(bool value)=>allowCoins.IsChecked=value;
    private long refreshedMinute=-1;
    private DateTimeOffset? pendingPassExpiry;
    private readonly TextBlock breakdown=Text("",12,"#A8B9CA");
    private FarmPlan? displayed;
    private bool nowOnly=true,stacked;
    private sealed record FishSort(string Member,ListSortDirection Direction);
    private FishSort? fishSort;
    private readonly HashSet<int> rarities=[];
    private readonly CheckBox[] rarityButtons=new CheckBox[5];
    private readonly TextBlock targetCaption=Text("",11,"#A8B9CA");
    private bool changingRarities;
    private CancellationTokenSource? verification;
    private string levelState="Dernier niveau connu";
    private DateTimeOffset? manualLevelUtc;
    private async Task VerifyLevel(bool interactive=false)
    {
        verification?.Cancel();
        using var request=new CancellationTokenSource();verification=request;
        levelState="Vérification en cours";RefreshLevelStatus();
        try{
            var value=await owner.VerifyFarmLevel(request.Token);
            if(request.IsCancellationRequested||verification!=request)return;
            if(value!=null&&model.RecordObservedLevel(value)){
                manualLevelUtc=null;
                levelState="Niveau vérifié";
            }else if(value!=null){
                levelState=$"Lecture {value.Level} non validée";
                if(interactive)ShowLevelCorrection(value.Level);
            }else{
                levelState="HUD non reconnu · Niveau conservé";
                if(interactive)ShowLevelCorrection();
            }
        }catch(OperationCanceledException){return;}
        catch(Exception ex){
            if(request.IsCancellationRequested||verification!=request)return;
            model.Store.Log("farm-level-error",ex.Message);
            levelState="Erreur de détection · Niveau conservé";
        }
        finally{
            if(verification==request){
                verification=null;
                if(!request.IsCancellationRequested)RefreshLevelStatus();
            }
        }
    }
    private void ShowLevelCorrection(int? detected=null)
    {
        var level=Input((detected??model.Profile.Level).ToString(CultureInfo.InvariantCulture));
        var error=Text("",12,"#FF7F89");
        var panel=Column(
            Text($"Niveau enregistré : {model.Profile.Level}",13),
            Text(detected.HasValue?$"Niveau lu par OCR : {detected.Value}. Vérifiez ce nombre dans le jeu avant de confirmer.":"Saisissez le niveau affiché dans l’étoile du jeu.",12,"#A8B9CA"),
            Text("Niveau réel du joueur",13),level,error);
        var dialog=Dialog(owner,"Correction du niveau",panel,440);
        panel.Children.Add(Row(Button("Confirmer",()=>{
            if(!int.TryParse(level.Text,NumberStyles.Integer,CultureInfo.InvariantCulture,out int next)||next is <1 or >10000){
                error.Text="Saisissez un niveau entier entre 1 et 10 000.";return;
            }
            try{
                if(next!=model.Profile.Level){
                    model.SaveProfile(model.Profile with{Level=next,CurrentXp=0,RequiredXp=null});
                }
                manualLevelUtc=DateTimeOffset.UtcNow;
                levelState="Niveau confirmé manuellement";
                Reload();dialog.Close();
            }catch(Exception ex){model.Store.Log("farm-level-manual-error",ex.Message);error.Text="Impossible d’enregistrer le niveau : "+ex.Message;}
        },true),Button("Annuler",()=>dialog.Close())));
        dialog.ShowDialog();
        RefreshLevelStatus();
    }
    private void RefreshLevelStatus()
    {
        var success=model.Store.Get<DateTimeOffset?>("market-sync-success",null);
        bool fresh=success.HasValue&&MarketSchedule.Cycle(success.Value)==MarketSchedule.Cycle(DateTimeOffset.UtcNow);
        status.Text=IsGarden?(fresh?"Prix à jour":"Prix à actualiser"):$"Niveau {model.Profile.Level} · "+(levelState=="Niveau vérifié"?"":levelState+" · ")+(fresh?"Prix à jour":"Prix à actualiser");
        status.ToolTip=status.Text;status.Foreground=Color(fresh?"#A8B9CA":"#FFD873");
    }

    internal FarmView(OverlayWindow owner,Workspace model,bool garden=false)
    {
        this.owner=owner;this.model=model;IsGarden=garden;calibration=model.Store.Get("farm-boost-calibration-v1",new FarmBoostScenario());nowOnly=model.Store.Get("farm-now-only",true);fishSort=model.Store.Get<FishSort?>("farm-fish-sort",null)??new("Price.Value",ListSortDirection.Descending);
        rarities.UnionWith(model.Store.Get("farm-rarities-v1",new[]{1,2,3}).Where(r=>r is >=1 and <=5));
        if(fishSort!=null&&!new[]{"Name","Fish.Stars","Price.Value","Probability","Contribution"}.Contains(fishSort.Member))fishSort=new("Price.Value",ListSortDirection.Descending);
        bait=Select(new[]{"Meilleur appât"}.Concat(model.FarmPlans.Baits.Where(b=>b.CostKnown).Select(b=>b.Name).Distinct().Order()));
        bait.SelectedItem=model.Store.Get("farm-bait","Meilleur appât");if(bait.SelectedIndex<0)bait.SelectedIndex=0;
        bait.MinWidth=0;bait.Margin=new Thickness(0);bait.HorizontalAlignment=HorizontalAlignment.Stretch;
        var root=new Grid();Content=root;
        root.RowDefinitions.Add(new(){Height=GridLength.Auto});root.RowDefinitions.Add(new(){Height=new GridLength(1,GridUnitType.Star)});root.RowDefinitions.Add(new(){Height=GridLength.Auto});
        sync=Button("↻ Actualiser les prix",()=>_=Synchronize());sync.Margin=new Thickness(12,0,0,0);
        var toolbar=new DockPanel{Margin=new Thickness(0,0,0,6)};
        var actions=new WrapPanel{HorizontalAlignment=HorizontalAlignment.Right};
        var redetect=Button("↻",()=>_=VerifyLevel(true));
        redetect.ToolTip="Relancer la lecture du HUD et confirmer un niveau différent si nécessaire.";
        var correct=Button("✎",()=>{verification?.Cancel();ShowLevelCorrection();});
        correct.Margin=new Thickness(8,0,0,0);
        correct.ToolTip="Renseigner le niveau réel si la lecture OCR est indisponible.";
        if(!IsGarden){actions.Children.Add(redetect);actions.Children.Add(correct);}actions.Children.Add(sync);
        foreach(var b in actions.Children.OfType<Button>()){b.Padding=new Thickness(7,3,7,3);b.Margin=new Thickness(3,0,0,0);b.MinHeight=25;b.FontSize=12;}
        if(IsGarden){var add=Button("+ Ajouter",AddGardenFish,true);add.Padding=new Thickness(7,3,7,3);add.Margin=new Thickness(3,0,0,0);add.MinHeight=25;actions.Children.Add(add);}
        status.VerticalAlignment=VerticalAlignment.Center;status.Margin=new Thickness(0,0,0,6);status.TextWrapping=TextWrapping.NoWrap;status.TextTrimming=TextTrimming.CharacterEllipsis;
        DockPanel.SetDock(actions,Dock.Right);toolbar.Children.Add(actions);toolbar.Children.Add(status);root.Children.Add(toolbar);

        var options=Button("Options avancées",ShowOptions);options.Margin=new Thickness(10,0,0,0);options.ToolTip="Énergie, réussite, budget et accès spéciaux";
        var heading=new DockPanel{Margin=new Thickness(0,0,0,6)};DockPanel.SetDock(options,Dock.Right);heading.Children.Add(options);var label=Text(IsGarden?"Analyse du jardin":"Recherche",14,"#EDF3FA",true);label.Margin=new Thickness(0);label.VerticalAlignment=VerticalAlignment.Center;heading.Children.Add(label);
        var stats=new Grid{Margin=new Thickness(0,6,0,10)};stats.ColumnDefinitions.Add(new(){Width=new GridLength(1,GridUnitType.Star)});stats.ColumnDefinitions.Add(new(){Width=new GridLength(1,GridUnitType.Star)});
        var valueTile=Tile(Column(netCaption,net));valueTile.Margin=new Thickness(0,0,8,0);stats.Children.Add(valueTile);
        var fishTile=Tile(Column(targetCaption,expected));Grid.SetColumn(fishTile,1);stats.Children.Add(fishTile);
        net.Margin=expected.Margin=new Thickness(0);
        string estimateHelp="Estimation selon les prix et les chances publiées, avec taux de réussite choisi. Appâts, cannes, énergie achetée et accès configurés sont déduits. Lots neufs : stock déjà possédé non déduit. Aucun rendement par minute garanti.";
        valueTile.ToolTip=fishTile.ToolTip=estimateHelp;
        var separator=new Border{BorderBrush=Color("#31404D"),BorderThickness=new Thickness(0,1,0,0),Margin=new Thickness(0,3,0,4)};
        var details=new Expander{Header="Détail du calcul",Foreground=Color("#A8B9CA"),Margin=new Thickness(0,0,0,10)};
        var rarityRow=new System.Windows.Controls.Primitives.UniformGrid{Rows=1,Columns=5,Margin=new Thickness(0,0,0,3)};
        for(int i=1;i<=5;i++){int rarity=i;var box=new CheckBox{Content=$"{i}★",IsChecked=rarities.Contains(i),Foreground=Color(i>=4?"#FFD873":"#64DED4"),FontSize=12,Margin=new Thickness(0,2,0,2),ToolTip="Cibler cette rareté dans le calcul du net, sans modifier sa probabilité."};rarityButtons[i-1]=box;rarityRow.Children.Add(box);box.Checked+=(_,_)=>RarityChanged(rarity,true);box.Unchecked+=(_,_)=>RarityChanged(rarity,false);}
        casts=Math.Clamp(model.Store.Get("farm-casts",1000),1,10000);
        castsInput.Text=casts.ToString(CultureInfo.InvariantCulture);
        castsInput.ToolTip="Nombre de lancers prévus ; si un lancer coûte une énergie, utilisez votre énergie disponible.";
        castsError.Visibility=Visibility.Collapsed;
        lineChoice.SelectedIndex=Math.Clamp(model.Store.Get("farm-line-level",0),0,20);
        lineChoice.MinWidth=0;
        allowCoins.IsChecked=model.Store.Get("farm-allow-fc",false);
        allowCoins.ToolTip="À efficacité égale, les appâts gratuits/FB restent prioritaires. FC possibles sans équivalent ou sur appât imposé.";
        coinLimit.Text=CoinLimit(ReadBudget()).ToString(CultureInfo.InvariantCulture);
        dailyCoins.Text=DailyCoins().ToString(CultureInfo.InvariantCulture);
        coinSummary.TextWrapping=coinError.TextWrapping=TextWrapping.Wrap;
        var coinRow=new DockPanel{Margin=new Thickness(0,0,0,2)};coinLimit.Width=80;coinLimit.MinHeight=26;coinLimit.Padding=new Thickness(5,2,5,2);coinLimit.Margin=new Thickness(0);DockPanel.SetDock(coinLimit,Dock.Right);coinRow.Children.Add(coinLimit);coinRow.Children.Add(Text("Budget FC",12,"#A8B9CA"));coinControls.Children.Add(coinRow);coinControls.Children.Add(coinError);
        coinLimit.LostKeyboardFocus+=(_,_)=>ApplyCoinBudget();coinLimit.KeyDown+=(_,e)=>{if(e.Key==Key.Enter){ApplyCoinBudget();e.Handled=true;}};
        luckII.ToolTip="Double les chances 4–5 étoiles (modèle borné), 15 min.";
        blueRadar.ToolTip="Meilleurs spots, 15 min. Facteur de touches et temps d’attente mesurés facultatifs dans Options avancées.";
        magicWatch.ToolTip="Réduit de moitié l’attente d’un résultat, pas le combat, 15 min.";
        boostSummary.TextWrapping=baitPolicy.TextWrapping=duration.TextWrapping=TextWrapping.Wrap;
        var quick=new WrapPanel{Margin=new Thickness(0,0,0,8)};
        foreach(int amount in new[]{50,100,250,500,1000,2000}){int value=amount;var button=Button(value.ToString("N0"),()=>SetEstimatedCasts(value));button.Padding=new Thickness(7,4,7,4);button.Margin=new Thickness(0,0,5,5);quick.Children.Add(button);}
        zone.FontSize=25;zone.Margin=new Thickness(0);chosenBait.Margin=new Thickness(0,0,0,3);net.FontSize=20;expected.FontSize=20;
        foreach(var check in new[]{allowCoins,luckII,blueRadar,magicWatch})check.Margin=new Thickness(0,2,0,3);
        castsInput.MinHeight=28;castsInput.Padding=new Thickness(5,3,5,3);castsInput.Margin=new Thickness(0,2,0,4);lineChoice.Margin=new Thickness(0,2,0,4);lineChoice.MinHeight=28;
        var advice=Column(heading,zone,chosenBait,stats,Field("Canne conseillée",rod),Field("Achats prévus",cost),separator,
            Text("Raretés ciblées",12,"#A8B9CA"),rarityRow,Row(Button("Toutes",()=>SetRarities([1,2,3,4,5])),Button("Réinitialiser",()=>SetRarities([1,2,3]))),
            Text("Nombre de lancers",12,"#A8B9CA"),castsInput,castsError,quick,Text("Niveau de ligne",12,"#A8B9CA"),lineChoice,
            luckII,blueRadar,magicWatch,allowCoins,coinControls,coinSummary,details);
        details.Content=Column(breakdown,baitPolicy,duration,boostSummary,filterSummary);
        if(IsGarden){
            gardenComparison.TextWrapping=TextWrapping.Wrap;advice.Children.Add(gardenComparison);advice.Children.Add(Text("Jardin",11));advice.Children.Add(gardenBar);advice.Children.Add(Text("Meilleure autre zone",11));advice.Children.Add(otherBar);
            var include=new CheckBox{Content="Inclure le jardin dans Farm (simulation)",IsChecked=model.Store.Get(GardenIncludeKey,true)};
            include.Checked+=(_,_)=>model.Store.Set(GardenIncludeKey,true);include.Unchecked+=(_,_)=>model.Store.Set(GardenIncludeKey,false);advice.Children.Add(include);
            advice.Children.Add(Text("Probabilités publiées filtrées, sans redistribution. Jardin personnalisé : estimation non calibrée.",11,"#FFD873"));
        }else advice.Children.Add(Text("Jardin personnel : scénario indicatif si inclus. Les chances publiées ne sont pas calibrées pour votre population.",11,"#A8B9CA"));
        adviceCard=PanelCard(new ScrollViewer{Content=advice,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled});
        System.Windows.Automation.AutomationProperties.SetName(adviceCard,"Conseils Farm");
        body.ColumnDefinitions.Add(new(){Width=new GridLength(1,GridUnitType.Star)});body.ColumnDefinitions.Add(new(){Width=new GridLength(1.35,GridUnitType.Star)});
        body.RowDefinitions.Add(new(){Height=new GridLength(1,GridUnitType.Star)});body.RowDefinitions.Add(new(){Height=new GridLength(0)});
        adviceCard.Margin=new Thickness(0,0,14,0);body.Children.Add(adviceCard);

        var fishLayout=new Grid();fishLayout.RowDefinitions.Add(new(){Height=GridLength.Auto});fishLayout.RowDefinitions.Add(new(){Height=new GridLength(1,GridUnitType.Star)});
        var fishHeading=new DockPanel{Margin=new Thickness(0,0,0,12)};DockPanel.SetDock(species,Dock.Right);species.Margin=new Thickness(10,0,0,0);species.VerticalAlignment=VerticalAlignment.Center;fishHeading.Children.Add(species);
        var fishTitle=Text(IsGarden?"Poissons du jardin":"Poissons à farmer",20,bold:true);fishTitle.Margin=new Thickness(0);fishHeading.Children.Add(fishTitle);fishLayout.Children.Add(fishHeading);
        fish=Table(Array.Empty<FarmFishEntry>(),("Rareté","Stars",90),("Prix","PriceLabel",80),("Chance","ChanceLabel",85));
        fish.Height=double.NaN;fish.MinHeight=100;fish.Margin=new Thickness(0);fish.RowHeight=48;fish.EnableRowVirtualization=true;fish.CanUserSortColumns=true;
        var nameCell=new FrameworkElementFactory(typeof(DockPanel));
        var portrait=new FrameworkElementFactory(typeof(FishPortraitView));portrait.SetValue(FrameworkElement.WidthProperty,36d);portrait.SetValue(FrameworkElement.HeightProperty,34d);portrait.SetValue(FrameworkElement.MarginProperty,new Thickness(0,0,10,0));portrait.SetValue(DockPanel.DockProperty,Dock.Left);
        portrait.SetBinding(FishPortraitView.HostProperty,new Binding{RelativeSource=new RelativeSource(RelativeSourceMode.FindAncestor,typeof(OverlayWindow),1)});portrait.SetBinding(FishPortraitView.FishIdProperty,new Binding("Fish.Id"));nameCell.AppendChild(portrait);
        var name=new FrameworkElementFactory(typeof(TextBlock));name.SetBinding(TextBlock.TextProperty,new Binding(nameof(FarmFishEntry.Name)));name.SetBinding(FrameworkElement.ToolTipProperty,new Binding(nameof(FarmFishEntry.Conditions)));name.SetValue(TextBlock.FontWeightProperty,FontWeights.SemiBold);name.SetValue(TextBlock.FontSizeProperty,14d);name.SetValue(TextBlock.TextWrappingProperty,TextWrapping.Wrap);name.SetValue(FrameworkElement.VerticalAlignmentProperty,VerticalAlignment.Center);nameCell.AppendChild(name);
        fish.Columns.Insert(0,new DataGridTemplateColumn{Header="Poisson",Width=new DataGridLength(1,DataGridLengthUnitType.Star),MinWidth=130,SortMemberPath=nameof(FarmFishEntry.Name),CellTemplate=new DataTemplate{VisualTree=nameCell}});
        var stars=new FrameworkElementFactory(typeof(TextBlock),"FarmStars");stars.SetBinding(TextBlock.TextProperty,new Binding(nameof(FarmFishEntry.Stars)));stars.SetValue(TextBlock.FontFamilyProperty,new FontFamily("Segoe UI Symbol"));stars.SetValue(TextBlock.FontSizeProperty,14d);stars.SetValue(TextBlock.ForegroundProperty,Color("#FFD873"));stars.SetValue(TextBlock.TextWrappingProperty,TextWrapping.NoWrap);stars.SetValue(FrameworkElement.HorizontalAlignmentProperty,HorizontalAlignment.Center);stars.SetValue(FrameworkElement.VerticalAlignmentProperty,VerticalAlignment.Center);
        var cellStyle=new Style(typeof(DataGridCell),Application.Current.TryFindResource(typeof(DataGridCell)) as Style);cellStyle.Setters.Add(new Setter(Control.PaddingProperty,new Thickness(4,6,4,6)));
        fish.Columns[1]=new DataGridTemplateColumn{Header="Rareté",Width=80,MinWidth=80,SortMemberPath="Fish.Stars",CellTemplate=new DataTemplate{VisualTree=stars},CellStyle=cellStyle};
        fish.Columns[2].SortMemberPath="Price.Value";fish.Columns[2].Width=70;fish.Columns[2].MinWidth=65;fish.Columns[3].Width=75;fish.Columns[3].MinWidth=65;fish.Columns[3].SortMemberPath=nameof(FarmFishEntry.Probability);
        fish.Columns.Add(new DataGridTextColumn{Header="FB/lancer",Binding=new Binding(nameof(FarmFishEntry.ContributionLabel)),SortMemberPath=nameof(FarmFishEntry.Contribution),Width=85,MinWidth=75});
        if(IsGarden){
            fish.Columns.Add(new DataGridTextColumn{Header="Max FB",Binding=new Binding("Fish.Id"){Converter=new GardenMaxConverter(model)},Width=70,CanUserSort=false});
            fish.Columns.Add(new DataGridTextColumn{Header="Appâts",Binding=new Binding("Fish.Baits"){Converter=new GardenBaitsConverter()},Width=100,CanUserSort=false});
            fishLayout.RowDefinitions.Add(new(){Height=GridLength.Auto});
            var remove=Button("Retirer la sélection",RemoveGardenFish);Grid.SetRow(remove,2);fishLayout.Children.Add(remove);
        }
        fish.CellStyle=cellStyle;fish.CanUserResizeColumns=true;ScrollViewer.SetHorizontalScrollBarVisibility(fish,ScrollBarVisibility.Auto);
        var headerStyle=new Style(typeof(System.Windows.Controls.Primitives.DataGridColumnHeader),Application.Current.TryFindResource(typeof(System.Windows.Controls.Primitives.DataGridColumnHeader)) as Style);headerStyle.Setters.Add(new Setter(Control.PaddingProperty,new Thickness(5,5,5,5)));headerStyle.Setters.Add(new Setter(Control.FontSizeProperty,12d));fish.ColumnHeaderStyle=headerStyle;
        fish.Sorting+=(_,e)=>{e.Handled=true;SortFishColumn(e.Column);};
        fish.Resources[SystemColors.HighlightBrushKey]=Color("#28515E");fish.Resources[SystemColors.InactiveSelectionHighlightBrushKey]=Color("#254652");fish.Resources[SystemColors.HighlightTextBrushKey]=Color("#EDF3FA");fish.Resources[SystemColors.InactiveSelectionHighlightTextBrushKey]=Color("#EDF3FA");
        fish.MouseDoubleClick+=(_,e)=>{if(e.OriginalSource is DependencyObject node&&ItemsControl.ContainerFromElement(fish,node) is DataGridRow)OpenFish();};
        fish.PreviewKeyDown+=(_,e)=>{if(e.Key==Key.Enter){OpenFish();e.Handled=true;}};
        fish.ToolTip="Double-cliquez sur un poisson pour sa fiche et son graphique. Revenu / lancer : estimation après le taux de réussite configuré.";
        Grid.SetRow(fish,1);fishLayout.Children.Add(fish);fishCard=PanelCard(fishLayout);System.Windows.Automation.AutomationProperties.SetName(fishCard,"Poissons Farm");Grid.SetColumn(fishCard,1);body.Children.Add(fishCard);
        cardsViewport=new ScrollViewer{Content=body,VerticalScrollBarVisibility=ScrollBarVisibility.Disabled,HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled};Grid.SetRow(cardsViewport,1);root.Children.Add(cardsViewport);notice.Visibility=Visibility.Collapsed;notice.Margin=new Thickness(0,10,0,0);Grid.SetRow(notice,2);root.Children.Add(notice);
        body.SizeChanged+=(_,e)=>ArrangeCards(e.NewSize.Width);
        bait.SelectionChanged+=(_,_)=>{model.Store.Set("farm-bait",bait.SelectedItem?.ToString()??"Meilleur appât");Reload();};
        castsInput.TextChanged+=(_,_)=>{
            if(!int.TryParse(castsInput.Text,NumberStyles.Integer,CultureInfo.InvariantCulture,out int next)||next is <1 or >10000){castsError.Text=$"Saisissez 1 à 10 000. Calcul actuel : {casts:N0} lancers.";castsError.Visibility=Visibility.Visible;return;}
            castsError.Visibility=Visibility.Collapsed;if(next==casts)return;casts=next;model.Store.Set("farm-casts",casts);Reload();
        };
        lineChoice.SelectionChanged+=(_,_)=>{model.Store.Set("farm-line-level",Math.Max(0,lineChoice.SelectedIndex));Reload();};
        allowCoins.Checked+=(_,_)=>CoinsChanged();allowCoins.Unchecked+=(_,_)=>CoinsChanged();
        foreach(var check in new[]{luckII,blueRadar,magicWatch}){check.Checked+=(_,_)=>Reload();check.Unchecked+=(_,_)=>Reload();}
        timer.Tick+=(_,_)=>{var utc=DateTimeOffset.UtcNow;if(utc.ToUnixTimeSeconds()/60!=refreshedMinute||pendingPassExpiry is {} expiry&&expiry<=utc)Reload();};Loaded+=(_,_)=>{model.PropertyChanged+=Changed;Reload();timer.Start();if(!IsGarden)_=VerifyLevel();};Unloaded+=(_,_)=>{verification?.Cancel();timer.Stop();model.PropertyChanged-=Changed;};Reload();
    }
    private static Border PanelCard(UIElement content)=>new(){Background=Color("#1C2937"),CornerRadius=new CornerRadius(12),Padding=new Thickness(10),Child=content};
    private static Border Tile(UIElement content)=>new(){Background=Color("#142430"),CornerRadius=new CornerRadius(8),Padding=new Thickness(7),Child=content};
    private static StackPanel Field(string title,TextBlock value){value.Margin=new Thickness(0);return new StackPanel{Margin=new Thickness(0,0,0,4),Children={Text(title,12,"#A8B9CA"),value}};}
    private void ArrangeCards(double width)
    {
        if(width<=0)return;bool narrow=width<760;if(narrow==stacked&&body.ActualHeight>0)return;stacked=narrow;
        body.ColumnDefinitions[0].Width=new GridLength(narrow?1:1,GridUnitType.Star);body.ColumnDefinitions[1].Width=narrow?new GridLength(0):new GridLength(1.35,GridUnitType.Star);
        cardsViewport.VerticalScrollBarVisibility=narrow?ScrollBarVisibility.Auto:ScrollBarVisibility.Disabled;
        body.RowDefinitions[0].Height=narrow?GridLength.Auto:new GridLength(1,GridUnitType.Star);body.RowDefinitions[1].Height=narrow?GridLength.Auto:new GridLength(0);
        fishCard.Height=narrow?360:double.NaN;
        adviceCard.MaxHeight=narrow?320:double.PositiveInfinity;adviceCard.Margin=narrow?new Thickness(0,0,0,12):new Thickness(0,0,14,0);Grid.SetColumn(fishCard,narrow?0:1);Grid.SetRow(fishCard,narrow?1:0);
    }
    private void Changed(object? sender,PropertyChangedEventArgs e){if(e.PropertyName==nameof(Workspace.CurrentSession)){
        var observed=model.Store.Get<LevelObservation?>("player-level-observation",null);
        var now=DateTimeOffset.UtcNow;
        if(observed?.Level==model.Profile.Level&&observed.Utc<=now&&now-observed.Utc<TimeSpan.FromSeconds(8)&&(!manualLevelUtc.HasValue||observed.Utc>manualLevelUtc.Value)){
            manualLevelUtc=null;levelState="Niveau vérifié";
        }else if(manualLevelUtc.HasValue)levelState="Niveau confirmé manuellement";
        else if(verification==null&&levelState=="Niveau vérifié")levelState="Dernier niveau connu";
        Reload();
    }}
    private void Reload()
    {
        var utc=DateTimeOffset.UtcNow;refreshedMinute=utc.ToUnixTimeSeconds()/60;
        var savedBudget=ReadBudget();var budget=savedBudget with{MaxFishcoins=allowCoins.IsChecked==true?CoinLimit(savedBudget):0};coinControls.Visibility=allowCoins.IsChecked==true?Visibility.Visible:Visibility.Collapsed;coinSummary.Text=allowCoins.IsChecked==true?$"Plafond : {budget.MaxFishcoins:N0} FC":"";pendingPassExpiry=budget.PalmPassUntil>utc?budget.PalmPassUntil:null;
        int count=casts,currentLine=Math.Clamp(model.Store.Get("farm-line-level",0),0,20);
        var boosts=BoostScenario();
        var members=GardenMembers();bool includeGarden=IsGarden||model.Store.Get(GardenIncludeKey,true);
        var data=GardenScenario.Filter(model.FarmPlans,members,includeGarden,IsGarden);
        var player=members.Length>0&&includeGarden?GardenScenario.ConfirmAccess(model.Profile):model.Profile;
        FarmPlan[] Rank(FarmPlanData source,FarmBudget limit,bool coins,bool retain=false)=>FarmPlanner.Rank(model.Fish,model.Prices,model.Areas,source,player,utc,bait.SelectedIndex>0?bait.SelectedItem?.ToString():null,coins,count,currentLine>0?Lengths[currentLine-1]:null,nowOnly,limit,rarities,retainCandidates:retain,boosts:boosts);
        plans=Rank(data,budget,allowCoins.IsChecked==true);
        if(IsGarden){
            var other=Rank(GardenScenario.Filter(model.FarmPlans,members,false),budget,allowCoins.IsChecked==true).FirstOrDefault();
            var own=plans.FirstOrDefault();
            var scale=Math.Max(1,Math.Max(own?.Net??0,other?.Net??0));gardenBar.Value=Math.Max(0,own?.Net??0)/scale;otherBar.Value=Math.Max(0,other?.Net??0)/scale;gardenBar.Visibility=otherBar.Visibility=own!=null&&other!=null?Visibility.Visible:Visibility.Collapsed;
            gardenComparison.Text=own==null?"Jardin : aucune stratégie calculable avec ces filtres.":other==null?$"Jardin : {own.Net:N2} FB nets (simulation). Aucune autre zone comparable.":$"Comparaison indicative : {other.Name} {other.Net:N2} FB / {other.CostFc:N0} FC. Jardin {own.Net:N2} FB / {own.CostFc:N0} FC. "+(own.Net>other.Net?"Jardin potentiellement plus rentable en FB.":own.Net<other.Net?"Autre zone potentiellement plus rentable en FB.":"Net FB équivalent.");
        }
        boostSummary.Text=boosts.Active?$"{boosts.Coverage(count):N0}/{count:N0} lancers couverts · 15 min par activation · boosts déjà disponibles, achats non inclus."+(boosts.CoveredCasts==null?" Renouvellement supposé.":"")+(boosts.BlueRadar&&boosts.RadarBiteFactor==null?" Radar : bonus de touches non chiffré.":""):"Aucun boost simulé.";
        if(boosts.Active&&boosts.DurationSeconds(count) is double seconds&&seconds>900)boostSummary.Text+=" Session potentiellement > 15 min ; vérifiez la couverture.";
        displayed=plans.FirstOrDefault();
        var success=model.Store.Get<DateTimeOffset?>("market-sync-success",null);
        RefreshLevelStatus();
        sync.ToolTip=(success.HasValue?$"Dernière vérification : {TimeZoneInfo.ConvertTime(success.Value,MarketSchedule.Paris):dd/MM HH:mm}\n":"")+"Renouvellement à 01 h, heure française.";
        netCaption.Text=$"Net · {count:N0} lancers";targetCaption.Text="Captures estimées";
        filterSummary.Text=(nowOnly?"Disponibles maintenant":"Toutes heures (conditions à vérifier)")+(bait.SelectedIndex>0?$" · Appât imposé : {bait.SelectedItem}":"")+(budget.BuyEnergy?$" · Achat d’énergie si nécessaire (stock : {budget.AvailableEnergy:N0})":"");
        if(displayed is not FarmPlan plan){baitPolicy.Text=duration.Text="";zone.Text="Aucune zone disponible";zone.ToolTip=null;chosenBait.Text=rarities.Count==0?"Sélectionnez au moins une rareté.":"Aucune stratégie calculable avec ces filtres.";net.Text=expected.Text=rod.Text=cost.Text="—";net.Foreground=Color("#FFD873");breakdown.Text="Vérifiez les accès, le matériel et les prix disponibles.";
            if(allowCoins.IsChecked==true&&rarities.Count>0){var unrestricted=Rank(data,budget with{MaxFishcoins=long.MaxValue},true,true);if(unrestricted.Length>0){long minimum=unrestricted.Min(p=>p.CostFc);if(minimum>budget.MaxFishcoins){chosenBait.Text=$"Budget dépassé : minimum {minimum:N0} FC (plafond {budget.MaxFishcoins:N0}).";breakdown.Text="Plan exclu. Réduisez les lancers, retirez l’appât imposé ou modifiez explicitement le budget.";}}}UpdateFishRows(IsGarden?GardenRows(members,null):[]);return;}
        zone.Text=plan.Name+(plan.Zone.Area.Id==GardenScenario.AreaId?" · simulation":"");zone.ToolTip=plan.Zone.Area.Requirement;chosenBait.Text=plan.Bait.Name;
        baitPolicy.Text=plan.BaitCostFc==0?"Appât gratuit ou en FB prioritaire à efficacité équivalente.":bait.SelectedIndex>0?"Appât FC imposé par votre choix.":"Appât FC : aucun équivalent gratuit/FB admissible pour ce plan. FC non convertis en FB.";
        if(plan.BaitCostFc>0&&bait.SelectedIndex==0&&plans.FirstOrDefault(p=>p.BaitCostFc==0) is {} fbPlan)
            baitPolicy.Text+=$"\nMeilleur plan sans appât FC : {fbPlan.Name} / {fbPlan.Bait.Name}, net {fbPlan.Net:N2} FB (écart {plan.Net-fbPlan.Net:N2} FB ; autres coûts FC possibles).";
        if(plan.CoinBaitAlternative is {} alt)baitPolicy.Text+=$"\nAlternative : {alt.Name} · {alt.CostFb:N0} FB + {alt.CostFc:N0} FC (appâts) · net FB {alt.Net:N2}. Même efficacité modélisée. Total du plan : {alt.TotalCostFb:N0} FB + {alt.TotalCostFc:N0} FC ; {alt.TotalCostFc/(double)DailyCoins():N1} j de gains FC.";
        var secs=boosts.DurationSeconds(count);
        duration.Text=secs is double elapsed?$"Durée simulée : {TimeSpan.FromSeconds(elapsed).TotalHours:N2} h · net estimé : {plan.Net*3600/elapsed:N0} FB/h (hors FC)":boosts.MagicWatch?"Montre : attente réduite de 50 % sur les lancers couverts. Durée totale inconnue (mesures dans Options avancées).":boosts.BlueRadar?"Radar : attente plus courte, durée non chiffrée sans mesures.":"Durée non estimée : renseignez les temps mesurés dans Options avancées.";
        net.Text=$"{plan.Net:N2} FB";net.FontSize=20;net.TextWrapping=TextWrapping.Wrap;net.Foreground=Color(plan.Net<0?"#FF7F89":"#FFD873");
        expected.Text=$"≈ {plan.ExpectedTargets:N1}";expected.ToolTip=$"Chance ciblée : {plan.TargetProbability:P2} · réussite supposée : {plan.SuccessRate:P0}";
        rod.Text=plan.Rod.Name;rod.ToolTip=plan.EquipmentLabel+(plan.Rod.Uses<0?" · illimitée":$" · {plan.Rod.Uses} utilisations");
        cost.Text=$"{plan.CostFb:N0} FB · {plan.CostFc:N0} FC";coinSummary.Text=allowCoins.IsChecked==true?$"FC : {plan.CostFc:N0} / {budget.MaxFishcoins:N0}":"";cost.ToolTip="Lots complets neufs ; les FC restent séparés du bénéfice en FB.";
        breakdown.Text=$"Revenu brut ciblé : {plan.Gross:N2} FB\nAppâts : {plan.BaitCostFb:N0} FB + {plan.BaitCostFc:N0} FC\nCanne : {plan.RodCostFb:N0} FB + {plan.RodCostFc:N0} FC\nÉnergie : {plan.EnergyCostFb:N0} FB\nAccès : {plan.AccessCostFc:N0} FC\nTotal achats : {plan.CostFb:N0} FB + {plan.CostFc:N0} FC\nNet ciblé : {plan.Net:N2} FB\nRéussite supposée : {plan.SuccessRate:P0}";
        var recommended=plan.Zone.Fish.Select(f=>f with{RevenueScale=plan.SuccessRate}).ToArray();
        UpdateFishRows(IsGarden?GardenRows(members,plan):recommended);
    }
    private void UpdateFishRows(FarmFishEntry[] recommended)
    {
        species.Text=$"{recommended.Length} espèce(s)";
        static object Key(FarmFishEntry f)=>(f.Fish.Id,f.Price?.Value,f.Price?.Variant,f.Probability,f.RevenueScale,f.ProbabilityKnown);
        if(!fish.ItemsSource.Cast<FarmFishEntry>().Select(Key).SequenceEqual(recommended.Select(Key))){string? selectedId=(fish.SelectedItem as FarmFishEntry)?.Fish.Id;fish.ItemsSource=recommended;ApplyFishSort();fish.SelectedItem=recommended.FirstOrDefault(x=>x.Fish.Id==selectedId);}
    }
    private FarmFishEntry[] GardenRows(Fish[] members,FarmPlan? plan)
    {
        var entries=plan?.Zone.Fish.Concat(plan.OtherFish).ToDictionary(f=>f.Fish.Id)??new Dictionary<string,FarmFishEntry>();
        return members.Select(f=>entries.TryGetValue(f.Id,out var e)?e with{RevenueScale=plan!.SuccessRate}:new FarmFishEntry(f,model.Latest(f.Id),0,"Non ciblé ou chances indisponibles pour ce plan"){ProbabilityKnown=false}).ToArray();
    }
    private void AddGardenFish()
    {
        var known=model.Store.Get(GardenKey,Array.Empty<string>()).ToHashSet(StringComparer.Ordinal);
        var available=model.Fish.Where(f=>GardenScenario.Eligible(f)&&!known.Contains(f.Id)).OrderBy(f=>f.Name).ToArray();
        var search=Input();var list=new ListBox{Height=340,SelectionMode=SelectionMode.Multiple,Background=Color("#172633"),Foreground=Color("#EDF3FA"),BorderBrush=Color("#314657"),BorderThickness=new Thickness(1)};
        var itemStyle=new Style(typeof(ListBoxItem));
        itemStyle.Setters.Add(new Setter(Control.ForegroundProperty,Color("#EDF3FA")));
        itemStyle.Setters.Add(new Setter(Control.BackgroundProperty,Color("#1C2937")));
        itemStyle.Setters.Add(new Setter(Control.PaddingProperty,new Thickness(10,6,10,6)));
        itemStyle.Setters.Add(new Setter(Control.HorizontalContentAlignmentProperty,HorizontalAlignment.Stretch));
        var template=new ControlTemplate(typeof(ListBoxItem));
        var border=new FrameworkElementFactory(typeof(Border));border.Name="GardenRow";
        border.SetValue(Border.BackgroundProperty,new TemplateBindingExtension(Control.BackgroundProperty));
        border.SetValue(Border.PaddingProperty,new TemplateBindingExtension(Control.PaddingProperty));
        border.SetValue(Border.BorderBrushProperty,Color("#314657"));border.SetValue(Border.BorderThicknessProperty,new Thickness(0,0,0,1));
        var presenter=new FrameworkElementFactory(typeof(ContentPresenter));
        presenter.SetValue(ContentPresenter.HorizontalAlignmentProperty,HorizontalAlignment.Stretch);
        presenter.SetValue(ContentPresenter.VerticalAlignmentProperty,VerticalAlignment.Center);
        border.AppendChild(presenter);template.VisualTree=border;
        var hover=new Trigger{Property=UIElement.IsMouseOverProperty,Value=true};hover.Setters.Add(new Setter(Border.BackgroundProperty,Color("#294253"),"GardenRow"));template.Triggers.Add(hover);
        var selected=new Trigger{Property=ListBoxItem.IsSelectedProperty,Value=true};selected.Setters.Add(new Setter(Border.BackgroundProperty,Color("#286965"),"GardenRow"));template.Triggers.Add(selected);
        var focus=new Trigger{Property=UIElement.IsKeyboardFocusWithinProperty,Value=true};focus.Setters.Add(new Setter(Border.BorderBrushProperty,Color("#64DED4"),"GardenRow"));focus.Setters.Add(new Setter(Border.BorderThicknessProperty,new Thickness(1),"GardenRow"));template.Triggers.Add(focus);
        itemStyle.Setters.Add(new Setter(Control.TemplateProperty,template));list.ItemContainerStyle=itemStyle;
        var chosen=new HashSet<string>(StringComparer.Ordinal);bool refreshing=false;
        void Refresh(){refreshing=true;try{list.Items.Clear();foreach(var f in available.Where(f=>f.Name.Contains(search.Text,StringComparison.OrdinalIgnoreCase))){var item=new ListBoxItem{Tag=f.Id,Content=$"{f.Name} · {new string('★',f.Stars)} · "+(model.Latest(f.Id) is {} p?$"{p.Value:N0} FB":"prix inconnu")};list.Items.Add(item);item.IsSelected=chosen.Contains(f.Id);}}finally{refreshing=false;}}
        list.SelectionChanged+=(_,e)=>{if(refreshing)return;foreach(ListBoxItem item in e.RemovedItems)chosen.Remove((string)item.Tag);foreach(ListBoxItem item in e.AddedItems)chosen.Add((string)item.Tag);};
        search.TextChanged+=(_,_)=>Refresh();Refresh();
        var panel=Column(Text("Espèces Home Backyard uniquement · sélection multiple",13),search,list);
        var dialog=Dialog(owner,"Ajouter des poissons au jardin",panel,540);
        panel.Children.Add(Row(Button("Ajouter",()=>{model.Store.Set(GardenKey,known.Concat(chosen).Distinct(StringComparer.Ordinal).ToArray());dialog.Close();Reload();},true),Button("Annuler",()=>dialog.Close())));dialog.ShowDialog();
    }
    private void RemoveGardenFish()
    {
        if(fish.SelectedItem is not FarmFishEntry row)return;
        model.Store.Set(GardenKey,model.Store.Get(GardenKey,Array.Empty<string>()).Where(id=>id!=row.Fish.Id).ToArray());Reload();
    }
    private sealed class GardenMaxConverter(Workspace workspace):IValueConverter
    {
        public object Convert(object value,Type targetType,object parameter,CultureInfo culture)=>value is string id&&workspace.History(id).Length>0?$"{workspace.History(id).Max(p=>p.Value):N0}":"—";
        public object ConvertBack(object value,Type targetType,object parameter,CultureInfo culture)=>Binding.DoNothing;
    }
    private sealed class GardenBaitsConverter:IValueConverter
    {
        public object Convert(object value,Type targetType,object parameter,CultureInfo culture)=>value is string[] b?string.Join(", ",b):"—";
        public object ConvertBack(object value,Type targetType,object parameter,CultureInfo culture)=>Binding.DoNothing;
    }
    private void CoinsChanged(){model.Store.Set("farm-allow-fc",allowCoins.IsChecked==true);Reload();}
    private void RarityChanged(int stars,bool selected){if(changingRarities)return;if(selected)rarities.Add(stars);else rarities.Remove(stars);model.Store.Set("farm-rarities-v1",rarities.Order().ToArray());Reload();}
    internal void SetRarities(int[] values){changingRarities=true;try{rarities.Clear();rarities.UnionWith(values.Where(r=>r is >=1 and <=5));for(int i=0;i<5;i++)rarityButtons[i].IsChecked=rarities.Contains(i+1);}finally{changingRarities=false;}model.Store.Set("farm-rarities-v1",rarities.Order().ToArray());Reload();}
    private void ApplyFishSort()
    {
        if(fishSort==null)return;var view=CollectionViewSource.GetDefaultView(fish.ItemsSource);if(view==null||!view.CanSort)return;
        using(view.DeferRefresh()){view.SortDescriptions.Clear();view.SortDescriptions.Add(new(fishSort.Member,fishSort.Direction));}
        foreach(var column in fish.Columns){bool active=column.SortMemberPath==fishSort.Member;column.SortDirection=active?fishSort.Direction:null;column.Header=column.Header.ToString()!.TrimEnd(' ','▲','▼')+(active?(fishSort.Direction==ListSortDirection.Ascending?" ▲":" ▼"):"");}
    }
    private void SortFishColumn(DataGridColumn column){fishSort=new(column.SortMemberPath,fishSort?.Member==column.SortMemberPath&&fishSort.Direction==ListSortDirection.Ascending?ListSortDirection.Descending:ListSortDirection.Ascending);model.Store.Set("farm-fish-sort",fishSort);ApplyFishSort();}
    internal void ShowOptions()
    {
        var baitOption=Select(bait.Items.Cast<string>(),bait.SelectedItem?.ToString());
        var available=new CheckBox{Content="Poissons disponibles maintenant",IsChecked=nowOnly};
        var saved=ReadBudget();
        var success=Input((saved.SuccessRate*100).ToString("0",CultureInfo.InvariantCulture));
        var energy=new CheckBox{Content="Acheter l’énergie manquante",IsChecked=saved.BuyEnergy};
        var stock=Input(saved.AvailableEnergy.ToString());
        var pass=new DatePicker{SelectedDate=saved.PalmPassUntil?.ToLocalTime().AddTicks(-1).Date,Margin=new Thickness(0,0,0,8)};
        var visits=Input(saved.Visits.ToString());var freePyramid=new CheckBox{Content="Pyramide : visite gratuite encore disponible (décocher après usage)",IsChecked=saved.FreePyramidVisit};
        var checks=model.Areas.Where(a=>a.RequiresConfirmation).Select(a=>(Area:a,Box:new CheckBox{Content=a.Name,IsChecked=model.Profile.UnlockedAreas?.Contains(a.Id)==true})).ToArray();
        string Number(double? x)=>x?.ToString(CultureInfo.CurrentCulture)??"";
        var coverage=Input(calibration.CoveredCasts?.ToString()??"");var baseWait=Input(Number(calibration.BaseWaitSeconds));var radarWait=Input(Number(calibration.RadarWaitSeconds));var otherTime=Input(Number(calibration.OtherSeconds));var radarFactor=Input(Number(calibration.RadarBiteFactor));
        double? OptionalNumber(string text,string label){if(string.IsNullOrWhiteSpace(text))return null;if(!double.TryParse(text,NumberStyles.Float,CultureInfo.CurrentCulture,out var number)||!double.IsFinite(number))throw new ArgumentException(label+" : nombre invalide.");return number;}
        var error=Text("",12,"#FF7F89");
        var limitOption=Input(CoinLimit(saved).ToString(CultureInfo.InvariantCulture));var dailyOption=Input(DailyCoins().ToString(CultureInfo.InvariantCulture));
        var left=Column(Text("Pêche et énergie",16,bold:true),Text("Appât imposé",12),baitOption,available,Text("Réussite (%)",12),success,energy,Text("Énergie disponible",12),stock,Text("Accès et voyages",16,bold:true),Text("Palm Island · dernier jour du pass",12),pass,Text("Visites payantes",12),visits,freePyramid);
        foreach(var check in checks)left.Children.Add(check.Box);
        var right=Column(Text("Économie",16,bold:true),Text("Budget maximal FC",12),limitOption,Text("Gains quotidiens FC",12),dailyOption);
        var presets=new WrapPanel();foreach(int amount in new[]{5,10,15,20,30,50}){int value=amount;presets.Children.Add(Button(value.ToString(),()=>limitOption.Text=value.ToString()));}right.Children.Add(presets);
        foreach(var control in new UIElement[]{Text("Boosters et cadence",16,bold:true),Text("Lancers couverts (vide = tous)",12),coverage,Text("Attente normale (s)",12),baseWait,Text("Attente radar (s)",12),radarWait,Text("Combat et relance (s)",12),otherTime,Text("Facteur de touches radar",12),radarFactor,Text("Boosts : 15 min ; renouvellement supposé si couverture non renseignée. Mesures facultatives ; aucun achat automatique.",11,"#A8B9CA"),Text("Lots neufs ; FC distincts des FB. Les poissons à déblocage individuel restent exclus.",11,"#A8B9CA")})right.Children.Add(control);
        var columns=new Grid();columns.ColumnDefinitions.Add(new(){Width=new GridLength(1,GridUnitType.Star)});columns.ColumnDefinitions.Add(new(){Width=new GridLength(1,GridUnitType.Star)});
        var leftCard=PanelCard(left);leftCard.Margin=new Thickness(0,0,6,0);columns.Children.Add(leftCard);var rightCard=PanelCard(right);Grid.SetColumn(rightCard,1);columns.Children.Add(rightCard);
        foreach(var field in new[]{success,stock,visits,limitOption,dailyOption,coverage,baseWait,radarWait,otherTime,radarFactor}){field.MinHeight=28;field.Padding=new Thickness(5,3,5,3);field.Margin=new Thickness(0,2,0,5);}
        var panel=Column(columns);var dialog=Dialog(owner,"Options avancées",panel,900);
        var header=new DockPanel{Margin=new Thickness(0,0,0,6)};var buttons=new StackPanel{Orientation=Orientation.Horizontal};DockPanel.SetDock(buttons,Dock.Right);header.Children.Add(buttons);header.Children.Add(error);dialog.FixedActions=header;
        buttons.Children.Add(Button("Annuler",()=>dialog.Close()));buttons.Children.Add(Button("Appliquer",()=>{try{
            var next=new FarmBudget(Integer(success.Text,"Réussite",1,100)/100d,energy.IsChecked==true,(int)Integer(stock.Text,"Énergie",0,10000),Integer(limitOption.Text,"Budget FC",0,1000000),pass.SelectedDate is {} date?new DateTimeOffset(date.AddDays(1)).ToUniversalTime():null,(int)Integer(visits.Text,"Visites",1,10000),freePyramid.IsChecked==true);
            var newCalibration=new FarmBoostScenario(CoveredCasts:string.IsNullOrWhiteSpace(coverage.Text)?null:(int)Integer(coverage.Text,"Lancers couverts",0,10000),BaseWaitSeconds:OptionalNumber(baseWait.Text,"Attente"),RadarWaitSeconds:OptionalNumber(radarWait.Text,"Attente radar"),OtherSeconds:OptionalNumber(otherTime.Text,"Autres secondes"),RadarBiteFactor:OptionalNumber(radarFactor.Text,"Facteur radar"));
            int daily=(int)Integer(dailyOption.Text,"Gains quotidiens FC",1,1000000);newCalibration.Validate();calibration=newCalibration;model.Store.Set("farm-boost-calibration-v1",calibration);
            model.Store.Set("farm-budget-v1",next);model.Store.Set("farm-daily-fc-v1",daily);coinLimit.Text=next.MaxFishcoins.ToString(CultureInfo.InvariantCulture);dailyCoins.Text=daily.ToString(CultureInfo.InvariantCulture);nowOnly=available.IsChecked==true;model.Store.Set("farm-now-only",nowOnly);bait.SelectedItem=baitOption.SelectedItem;
            var confirmed=(model.Profile.UnlockedAreas??[]).Where(id=>!checks.Any(c=>c.Area.Id==id)).Concat(checks.Where(c=>c.Box.IsChecked==true).Select(c=>c.Area.Id)).ToArray();
            model.SaveProfile(model.Profile with{UnlockedAreas=confirmed});dialog.Close();Reload();
        }catch(ArgumentException ex){error.Text=ex.Message;}},true));
        dialog.ShowDialog();
    }
    internal void OpenFish(){if(fish.SelectedItem is FarmFishEntry entry)owner.OpenPage(entry.Name,new MarketFishView(owner,model,entry.Fish,Variant.Normal),true,900,900);}
    private async Task Synchronize(){sync.IsEnabled=false;notice.Visibility=Visibility.Collapsed;try{await model.UpdateMarket(new System.Windows.Interop.WindowInteropHelper(owner).Handle,force:true);model.Reload();}catch(Exception ex){model.Store.Log("farm-market-error",ex.ToString());notice.Text="Actualisation indisponible. Derniers prix conservés.";notice.Visibility=Visibility.Visible;}finally{sync.IsEnabled=true;Reload();}}
    internal string LevelStatus=>status.Text;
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
    internal bool BestPlanDisplayed=>ReferenceEquals(displayed,plans.FirstOrDefault())&&zone.Text==(displayed==null?"Aucune zone disponible":displayed.Name+(displayed.Zone.Area.Id==GardenScenario.AreaId?" · simulation":""));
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
        Visit(fish);return labels.Count>0&&labels.All(t=>{double Width(string text)=>new FormattedText(text,CultureInfo.CurrentCulture,FlowDirection.LeftToRight,new Typeface(t.FontFamily,t.FontStyle,t.FontWeight,t.FontStretch),t.FontSize,t.Foreground,VisualTreeHelper.GetDpi(t).PixelsPerDip).WidthIncludingTrailingWhitespace;return t.ActualWidth+.5>=Width(t.Text)&&fish.Columns[1].ActualWidth-8>=Width("★★★★★")&&t.ActualHeight>=t.FontSize;});
    }
}
