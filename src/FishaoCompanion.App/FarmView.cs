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
    private FarmAdvice[] advice=[];
    internal readonly ComboBox Objective=Select(["Rentabilité / 1 000 lancers","Rentabilité horaire estimée","Rapidité de capture","Poissons rares","FishDex Normal manquant","FishDex Shiny manquant"]);
    private readonly ComboBox discoveryPriority=Select(["Découvertes attendues","Coût minimal","Rapidité estimée"]);
    private readonly TextBox cadence=Input();
    private readonly TextBlock comparison=Text("",12,"#A8B9CA");
    internal FarmAdvice[] Recommendations=>advice;
    private long refreshedMinute=-1;
    private DateTimeOffset? pendingPassExpiry;
    private readonly TextBlock breakdown=Text("",12,"#A8B9CA"),alternatives=Text("",12,"#A8B9CA");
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
    private async Task VerifyLevel()
    {
        verification?.Cancel();
        using var request=new CancellationTokenSource();verification=request;
        levelState="Vérification en cours";RefreshLevelStatus();
        try{
            var value=await owner.VerifyFarmLevel(request.Token);
            if(request.IsCancellationRequested||verification!=request)return;
            bool accepted=value!=null&&model.RecordObservedLevel(value);
            levelState=accepted?"Niveau vérifié":"Dernier niveau connu";
        }catch(OperationCanceledException){return;}
        catch(Exception ex){if(request.IsCancellationRequested||verification!=request)return;model.Store.Log("farm-level-error",ex.Message);levelState="Dernier niveau connu";}
        finally{if(verification==request)verification=null;}
        if(!request.IsCancellationRequested)RefreshLevelStatus();
    }
    private void RefreshLevelStatus()
    {
        var success=model.Store.Get<DateTimeOffset?>("market-sync-success",null);
        bool fresh=success.HasValue&&MarketSchedule.Cycle(success.Value)==MarketSchedule.Cycle(DateTimeOffset.UtcNow);
        status.Text=$"Niveau {model.Profile.Level} · "+(levelState=="Niveau vérifié"?"":levelState+" · ")+(fresh?"Prix à jour":"Prix à actualiser");
        status.Foreground=Color(fresh?"#A8B9CA":"#FFD873");
    }

    internal FarmView(OverlayWindow owner,Workspace model)
    {
        this.owner=owner;this.model=model;nowOnly=model.Store.Get("farm-now-only",true);fishSort=model.Store.Get<FishSort?>("farm-fish-sort",null)??new("Price.Value",ListSortDirection.Descending);
        rarities.UnionWith(model.Store.Get("farm-rarities-v1",new[]{1,2,3}).Where(r=>r is >=1 and <=5));
        if(fishSort!=null&&!new[]{"Name","Fish.Stars","Price.Value","Probability","Contribution"}.Contains(fishSort.Member))fishSort=new("Price.Value",ListSortDirection.Descending);
        bait=Select(new[]{"Meilleur appât"}.Concat(model.FarmPlans.Baits.Where(b=>b.CostKnown).Select(b=>b.Name).Distinct().Order()));
        bait.SelectedItem=model.Store.Get("farm-bait","Meilleur appât");if(bait.SelectedIndex<0)bait.SelectedIndex=0;
        bait.MinWidth=0;bait.Margin=new Thickness(0);bait.HorizontalAlignment=HorizontalAlignment.Stretch;
        var root=new Grid();Content=root;
        root.RowDefinitions.Add(new(){Height=GridLength.Auto});root.RowDefinitions.Add(new(){Height=new GridLength(1,GridUnitType.Star)});root.RowDefinitions.Add(new(){Height=GridLength.Auto});
        sync=Button("↻ Actualiser les prix",()=>_=Synchronize());sync.Margin=new Thickness(12,0,0,0);
        var toolbar=new DockPanel{Margin=new Thickness(0,0,0,12)};DockPanel.SetDock(sync,Dock.Right);toolbar.Children.Add(sync);status.VerticalAlignment=VerticalAlignment.Center;status.Margin=new Thickness(0);toolbar.Children.Add(status);root.Children.Add(toolbar);

        var options=Button("Options",ShowOptions);options.Margin=new Thickness(10,0,0,0);options.ToolTip="Ligne, nombre de lancers et budget Fishcoins";
        var heading=new DockPanel{Margin=new Thickness(0,0,0,12)};DockPanel.SetDock(options,Dock.Right);heading.Children.Add(options);var label=Text("Stratégie selon l’objectif",13,"#A8B9CA",true);label.Margin=new Thickness(0);label.VerticalAlignment=VerticalAlignment.Center;heading.Children.Add(label);
        var stats=new Grid{Margin=new Thickness(0,14,0,18)};stats.ColumnDefinitions.Add(new(){Width=new GridLength(1,GridUnitType.Star)});stats.ColumnDefinitions.Add(new(){Width=new GridLength(1,GridUnitType.Star)});
        var valueTile=Tile(Column(netCaption,net));valueTile.Margin=new Thickness(0,0,8,0);stats.Children.Add(valueTile);
        var fishTile=Tile(Column(targetCaption,expected));Grid.SetColumn(fishTile,1);stats.Children.Add(fishTile);
        net.Margin=expected.Margin=new Thickness(0);
        string estimateHelp="Estimation selon les prix et les chances publiées, avec taux de réussite choisi. Appâts, cannes, énergie achetée et accès configurés sont déduits. Lots neufs : stock déjà possédé non déduit. Aucun rendement par minute garanti.";
        valueTile.ToolTip=fishTile.ToolTip=estimateHelp;
        var separator=new Border{BorderBrush=Color("#31404D"),BorderThickness=new Thickness(0,1,0,0),Margin=new Thickness(0,16,0,16)};
        var details=new Expander{Header="Détail du calcul",Content=breakdown,Foreground=Color("#A8B9CA"),Margin=new Thickness(0,0,0,10)};
        var rarityRow=new WrapPanel{Margin=new Thickness(0,0,0,8)};
        for(int i=1;i<=5;i++){int rarity=i;var box=new CheckBox{Content=$"{i} ★",IsChecked=rarities.Contains(i),Foreground=Color(i>=4?"#FFD873":"#64DED4"),Margin=new Thickness(0,4,12,4),ToolTip="Cibler cette rareté dans le calcul du net, sans modifier sa probabilité."};rarityButtons[i-1]=box;rarityRow.Children.Add(box);box.Checked+=(_,_)=>RarityChanged(rarity,true);box.Unchecked+=(_,_)=>RarityChanged(rarity,false);}
        Objective.SelectedIndex=Math.Clamp(model.Store.Get("farm-objective-v3",0),0,5);Objective.Margin=new Thickness(0,0,0,8);cadence.ToolTip="Facultatif : lancers/heure hypothétiques, sans enregistrement statistique";
        var advice=Column(Text("Objectif de pêche",12,"#A8B9CA"),Objective,discoveryPriority,Text("Simulation facultative · lancers / heure",11,"#A8B9CA"),cadence,heading,Text("Raretés ciblées",12,"#A8B9CA"),rarityRow,Row(Button("Toutes",()=>SetRarities([1,2,3,4,5])),Button("Réinitialiser",()=>SetRarities([1,2,3]))),zone,chosenBait,stats,Field("Canne conseillée",rod),Field("Niveau de Ligne",line),Field("Achats prévus",cost),details,comparison,Row(Button("Fiche Marché",OpenFish),Button("Fiche FishDex",()=>{if(fish?.SelectedItem is FarmFishEntry entry){var page=new FishDexView(owner,model);owner.OpenPage("FishDex",page,false,1000,900);page.FocusFish(entry.Fish.Id,Objective.SelectedIndex==5?Variant.Shiny:Variant.Normal);}}),Button("Informations de zone",()=>Ui.Message(owner,displayed?.Zone.Area.Requirement??"Sélectionnez une stratégie.","Zone"))),alternatives,separator,Text("Appât à comparer",12,"#A8B9CA"),bait);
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
        fish.Columns[2].SortMemberPath="Price.Value";fish.Columns[3].Width=115;fish.Columns[3].MinWidth=115;fish.Columns[3].SortMemberPath=nameof(FarmFishEntry.Probability);
        fish.Columns.Add(new DataGridTextColumn{Header="Revenu / lancer",Binding=new Binding(nameof(FarmFishEntry.ContributionLabel)),SortMemberPath=nameof(FarmFishEntry.Contribution),Width=115});
        fish.Sorting+=(_,e)=>{e.Handled=true;SortFishColumn(e.Column);};
        fish.Resources[SystemColors.HighlightBrushKey]=Color("#28515E");fish.Resources[SystemColors.InactiveSelectionHighlightBrushKey]=Color("#254652");fish.Resources[SystemColors.HighlightTextBrushKey]=Color("#EDF3FA");fish.Resources[SystemColors.InactiveSelectionHighlightTextBrushKey]=Color("#EDF3FA");
        fish.MouseDoubleClick+=(_,e)=>{if(e.OriginalSource is DependencyObject node&&ItemsControl.ContainerFromElement(fish,node) is DataGridRow)OpenFish();};
        fish.PreviewKeyDown+=(_,e)=>{if(e.Key==Key.Enter){OpenFish();e.Handled=true;}};
        fish.ToolTip="Double-cliquez sur un poisson pour sa fiche et son graphique. Revenu / lancer : estimation après le taux de réussite configuré.";
        Grid.SetRow(fish,1);fishLayout.Children.Add(fish);fishCard=PanelCard(fishLayout);System.Windows.Automation.AutomationProperties.SetName(fishCard,"Poissons Farm");Grid.SetColumn(fishCard,1);body.Children.Add(fishCard);
        cardsViewport=new ScrollViewer{Content=body,VerticalScrollBarVisibility=ScrollBarVisibility.Disabled,HorizontalScrollBarVisibility=ScrollBarVisibility.Disabled};Grid.SetRow(cardsViewport,1);root.Children.Add(cardsViewport);notice.Visibility=Visibility.Collapsed;notice.Margin=new Thickness(0,10,0,0);Grid.SetRow(notice,2);root.Children.Add(notice);
        body.SizeChanged+=(_,e)=>ArrangeCards(e.NewSize.Width);
        bait.SelectionChanged+=(_,_)=>{model.Store.Set("farm-bait",bait.SelectedItem?.ToString()??"Meilleur appât");Reload();};
        Objective.SelectionChanged+=(_,_)=>{model.Store.Set("farm-objective-v3",Objective.SelectedIndex);Reload();};discoveryPriority.SelectionChanged+=(_,_)=>Reload();cadence.TextChanged+=(_,_)=>Reload();
        timer.Tick+=(_,_)=>{var utc=DateTimeOffset.UtcNow;if(utc.ToUnixTimeSeconds()/60!=refreshedMinute||pendingPassExpiry is {} expiry&&expiry<=utc)Reload();};Loaded+=(_,_)=>{model.PropertyChanged+=Changed;Reload();timer.Start();_=VerifyLevel();};Unloaded+=(_,_)=>{verification?.Cancel();timer.Stop();model.PropertyChanged-=Changed;};Reload();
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
    private void Changed(object? sender,PropertyChangedEventArgs e){if(e.PropertyName==nameof(Workspace.CurrentSession)){
        var observed=model.Store.Get<LevelObservation?>("player-level-observation",null);
        if(observed?.Level==model.Profile.Level&&DateTimeOffset.UtcNow-observed.Utc<TimeSpan.FromSeconds(8))levelState="Niveau vérifié";
        else levelState="Dernier niveau connu";
        Reload();
    }}
    private void Reload()
    {
        var utc=DateTimeOffset.UtcNow;refreshedMinute=utc.ToUnixTimeSeconds()/60;
        var budget=model.Store.Get("farm-budget-v1",new FarmBudget(MaxFishcoins:50));pendingPassExpiry=budget.PalmPassUntil>utc?budget.PalmPassUntil:null;
        int count=Objective.SelectedIndex==0?1000:Math.Clamp(model.Store.Get("farm-casts",100),1,10000),currentLine=Math.Clamp(model.Store.Get("farm-line-level",0),0,20);
        plans=FarmPlanner.Rank(model.Fish,model.Prices,model.Areas,model.FarmPlans,model.Profile,utc,bait.SelectedIndex>0?bait.SelectedItem?.ToString():null,model.Store.Get("farm-allow-fc",false),count,currentLine>0?Lengths[currentLine-1]:null,nowOnly,budget,rarities,retainCandidates:true,allowMissingPrices:Objective.SelectedIndex>=2);
        double? rate=double.TryParse(cadence.Text.Replace(',','.'),NumberStyles.Float,CultureInfo.InvariantCulture,out double parsed)&&parsed>0&&double.IsFinite(parsed)?parsed:null;
        advice=FarmObjectives.Rank(plans,(FarmObjective)Math.Max(0,Objective.SelectedIndex),model.FishDex,model.Statistics,(DiscoveryPriority)discoveryPriority.SelectedIndex,rate);plans=advice.Select(x=>x.Plan).ToArray();
        displayed=plans.FirstOrDefault();
        var success=model.Store.Get<DateTimeOffset?>("market-sync-success",null);bool fresh=success.HasValue&&MarketSchedule.Cycle(success.Value)==MarketSchedule.Cycle(DateTimeOffset.UtcNow);
        RefreshLevelStatus();
        sync.ToolTip=(success.HasValue?$"Dernière vérification : {TimeZoneInfo.ConvertTime(success.Value,MarketSchedule.Paris):dd/MM HH:mm}\n":"")+"Renouvellement à 01 h, heure française.";
        netCaption.Text=$"Net ciblé · {count} lancers";targetCaption.Text="Poissons estimés · "+string.Join(", ",rarities.Order())+" ★";
        if(displayed is not FarmPlan plan){zone.Text="Aucune zone disponible";chosenBait.Text=rarities.Count==0?"Sélectionnez au moins une rareté.":"Aucune stratégie chiffrable : vérifiez accès, saison, matériel, prix et probabilités documentés.";net.Text=expected.Text=rod.Text=line.Text=cost.Text="—";breakdown.Text="Une probabilité ou un prix manquant ne signifie pas une rentabilité nulle.";alternatives.Text="";comparison.Text="Aucune stratégie calculable. Pour les poissons rares, choisissez 4 ou 5 étoiles.";species.Text="0 espèce";fish.ItemsSource=Array.Empty<FarmFishEntry>();return;}
        zone.Text=plan.Name;zone.ToolTip=plan.Zone.Area.Requirement;chosenBait.Text=plan.Bait.Name;
        var selected=advice.First(x=>ReferenceEquals(x.Plan,plan));
        netCaption.Text=selected.Unit;net.FontSize=selected.Score==null?20:28;net.TextWrapping=TextWrapping.NoWrap;net.TextTrimming=TextTrimming.CharacterEllipsis;net.Text=selected.Score is {} score?score.ToString("N2"):"Indisponible";
        comparison.Text=string.Join("\n",selected.Reason,selected.CadenceSource,"Théorie et résultats personnels",
            $"Captures / h : théorie {(selected.CastsPerHour is {} c?$"{(plan.ExpectedTargets+plan.ExpectedOthers)*c/plan.Casts:N1}":"—")} · observé {selected.Observed?.CapturesPerHour?.ToString("N1")??"—"}",
            $"Échantillon : {selected.Observed?.Captures??0} captures · {selected.Observed?.Attempts??0} tentatives",
            $"Coûts FB observés attribués : {(selected.Observed?.FinancialComplete==true?selected.Observed.ConfirmedCostFb.ToString("N0"):"—")}",
            $"Variantes manquantes : {selected.Missing.Length} · P(≥1) : {selected.AtLeastOne?.ToString("P2")??"—"}",
            $"Espérance de découvertes : {selected.ExpectedDiscoveries?.ToString("N2")??"—"} · lancers moyens première découverte : {selected.MeanCasts?.ToString("N1")??"—"}");
        if(selected.Personal is {} personal){
            double? theoryRate=selected.CastsPerHour is {} rateValue?(plan.ExpectedTargets+plan.ExpectedOthers)*rateValue/plan.Casts:null;
            comparison.Text+=$"\nValeur historique connue : {(personal.Catches.Length>0?personal.KnownCaptureValue.ToString("N0")+" FB":"—")} · {personal.UnknownCaptureValues} inconnue(s)\nMarge observée valorisée : {personal.EstimatedNet?.ToString("N0")??"—"} FB\nFréquences descriptives par rareté : "+string.Join(" · ",personal.Rarity.Select(x=>x.Label+" "+(x.Value?.ToString("N1")??"—")+" %"))+"\nÉcart captures/h observé − théorique : "+(theoryRate!=null&&personal.CapturesPerHour!=null?(personal.CapturesPerHour-theoryRate).Value.ToString("+0.0;-0.0;0.0"):"—")+"\nConditions et échantillon à vérifier ; fréquences non substituées au modèle.";
        }
        if(Objective.SelectedIndex>=4){fish.ItemsSource=selected.Missing;}
        net.Text=selected.Score is {} value?value.ToString("N2"):"Indisponible";net.Foreground=Color(selected.Score<0?"#FF7F89":"#FFD873");expected.Text=$"≈ {plan.ExpectedTargets:N1}";expected.ToolTip=$"Probabilité ciblée publiée : {plan.TargetProbability:P2} · réussite supposée : {plan.SuccessRate:P0}";
        rod.Text=plan.Rod.Name;rod.ToolTip=plan.EquipmentLabel+(plan.Rod.Uses<0?" · illimitée":$" · {plan.Rod.Uses} utilisations");
        line.Text=currentLine>0?$"Votre niveau {currentLine} · {plan.LineCm} cm":"Hypothèse niveau 1 · 40 cm";
        line.ToolTip="Critère prudent : taille maximale des cibles ≤ moyenne canne/ligne. Les autres espèces ne sont pas valorisées ; aucun achat de ligne supposé gratuit.";
        cost.Text=$"{plan.CostFb:N0} FB"+(plan.CostFc>0?$" + {plan.CostFc:N0} FC":"");cost.ToolTip="Lots complets neufs ; les FC sont un coût supplémentaire, sans conversion en FB.";
        breakdown.Text=$"Appâts : {plan.BaitCostFb:N0} FB + {plan.BaitCostFc} FC\nCannes : {plan.RodCostFb:N0} FB + {plan.RodCostFc} FC\nÉnergie : {plan.EnergyCostFb:N0} FB\n"+
            $"Cibles : {plan.ExpectedTargets:N2} · chance {plan.TargetProbability:P2}\nRevenu/net ciblés : {(plan.Zone.Complete?$"{plan.Gross:N2} / {plan.Net:N2} FB":"prix incomplets")}\nAutres captures : {plan.ExpectedOthers:N2} · revenu potentiel : {(plan.OtherGross is double other?$"{other:N2} FB":"incomplet")}\nNet potentiel avec autres captures : {(plan.PotentialNet is double potential?$"{potential:N2} FB":"incomplet")}\nCoût FB / cible : {plan.CostPerTarget:N2} (FC séparés)\n"+
            (plan.OtherFish.Length>0?"Autres espèces possibles : "+string.Join(" · ",plan.OtherFish.Select(f=>$"{f.Name} {f.Probability:P2}"))+"\n":"")+
            (plan.AccessDescription.Length>0?$"{plan.AccessDescription} : {plan.AccessCostFc} FC\n":"")+
            $"Réussite supposée : {plan.SuccessRate:P0} · seuil FB : {plan.BreakEvenRate:P0}\n"+
            (plan.OmittedSpecies>0?$"{plan.OmittedSpecies} espèce(s) trop grandes non valorisées.\n":"")+
            (budget.BuyEnergy?"Énergie manquante achetée.":"Énergie disponible/régénérée, attente non estimée.")+
            (plan.CostFc>0?"\nLes FC ne sont pas récupérés dans le net FB.":"");
        alternatives.Text=plans.Length>1?"Alternatives selon l’objectif\n"+string.Join("\n",advice.Skip(1).Take(3).Select(a=>$"{a.Plan.Name} · {a.Plan.Bait.Name} · {a.Score?.ToString("N2")??"—"} {a.Unit}"+(a.Plan.CostFc>0?$" − {a.Plan.CostFc} FC":""))):"";
        var recommended=(Objective.SelectedIndex>=4?selected.Missing:plan.Zone.Fish).Select(f=>f with{RevenueScale=plan.SuccessRate,ProbabilityKnown=Objective.SelectedIndex!=5,Price=Objective.SelectedIndex==5?model.Latest(f.Fish.Id,Variant.Shiny):f.Price}).ToArray();
        species.Text=$"{recommended.Length} espèce(s)";
        static object Key(FarmFishEntry f)=>(f.Fish.Id,f.Price?.Value,f.Price?.Variant,f.Probability,f.RevenueScale,f.ProbabilityKnown);
        if(!fish.ItemsSource.Cast<FarmFishEntry>().Select(Key).SequenceEqual(recommended.Select(Key))){string? selectedId=(fish.SelectedItem as FarmFishEntry)?.Fish.Id;fish.ItemsSource=recommended;ApplyFishSort();fish.SelectedItem=recommended.FirstOrDefault(x=>x.Fish.Id==selectedId);}

        if(Objective.SelectedIndex==5){expected.Text="—";expected.ToolTip="Taux Shiny inconnu";targetCaption.Text="Shiny manquants accessibles";breakdown.Text=$"Préparation : {plan.CostFb:N0} FB · {plan.CostFc:N0} FC séparés.\nAucun taux, rendement ou revenu Shiny déduit des probabilités Normal.\nMatériel et appâts compatibles ; stock de matériel personnel non documenté.";}
    }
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
        var count=Input(model.Store.Get("farm-casts",100).ToString());
        var currentLine=Select(new[]{"Ligne inconnue"}.Concat(Lengths.Select((cm,i)=>$"Niveau {i+1} · {cm} cm")));currentLine.SelectedIndex=Math.Clamp(model.Store.Get("farm-line-level",0),0,20);
        var coins=new CheckBox{Content="Autoriser les achats en Fishcoins",ToolTip="Les achats d’appâts et de cannes privilégient toujours les Fishbucks lorsqu’un prix en billets existe. Les Fishcoins restent autorisés pour les achats sans prix en Fishbucks et les accès payants.",IsChecked=model.Store.Get("farm-allow-fc",false)};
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
    private void OpenFish(){if(fish.SelectedItem is FarmFishEntry entry)owner.OpenPage(entry.Name,new MarketFishView(owner,model,entry.Fish,Objective.SelectedIndex==5?Variant.Shiny:Variant.Normal),true,900,900);}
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
