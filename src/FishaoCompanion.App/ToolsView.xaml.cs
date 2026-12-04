using System.IO;
using System.ComponentModel;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using FishaoCompanion.Core;
using FishaoCompanion.Infrastructure;
using Microsoft.Win32;
using static FishaoCompanion.App.Ui;

namespace FishaoCompanion.App;
public partial class ToolsView : UserControl, IDisposable
{
    private readonly Workspace model;
    private string page="Tableau de bord";
    internal Window HostWindow { get; }
    public void Dispose(){syncCancellation?.Cancel();model.PropertyChanged-=RefreshObservedSales;}
    private Action? refreshStatistics;
    private void RefreshObservedSales(object? sender,PropertyChangedEventArgs e){if(e.PropertyName==nameof(Workspace.CurrentSession))refreshStatistics?.Invoke();}
    private CancellationTokenSource? syncCancellation;
    private static readonly string[] Pages=["Tableau de bord","Marché","FishDex","Optimiseur","Zones","Appâts","Équipements","Inventaire","Progression","Calendrier","Statistiques","Assistant","Alertes","Paramètres"];
    public ToolsView(Workspace workspace, OverlayWindow host)
    {
        InitializeComponent();model=workspace;DataContext=model;
        HostWindow=host; Modules.ItemsSource=Pages; Modules.SelectionChanged+=(_,_)=>{if(Modules.SelectedItem is string target && target!=page)Navigate(target);};
        Navigate(page);
        Loaded+=(_,_)=>{model.PropertyChanged-=RefreshObservedSales;model.PropertyChanged+=RefreshObservedSales;};
        Unloaded+=(_,_)=>model.PropertyChanged-=RefreshObservedSales;
    }
    private void Safe(Action action){try{action();}catch(Exception ex){model.Status=ex.Message;Ui.Message(this,ex.Message,"Opération non aboutie",MessageBoxButton.OK,MessageBoxImage.Warning);}}
    internal void Navigate(string target)
    {
        if(target=="Marché"){Modules.SelectedItem=page;((OverlayWindow)HostWindow).OpenMarketPanel();return;}
        refreshStatistics=null;page=target;PageTitle.Text=target;PageContent.Children.Clear();PageScroll.ScrollToTop();Modules.SelectedItem=target;
        var last=model.Prices.OrderByDescending(p=>p.ObservedUtc).FirstOrDefault();
        Freshness.Text=last==null?"Aucun prix importé · import manuel et synchronisation disponibles dans Paramètres":$"Prix observés le {last.ObservedUtc.ToLocalTime():dd/MM/yyyy HH:mm} · {model.Fish.Length} espèces locales · données initiales partielles · date serveur non vérifiée";
        switch(target){case "Tableau de bord":Dashboard();break;case "Marché":Market();break;case "FishDex":Dex();break;case "Optimiseur":Optimization();break;case "Zones":Zones();break;case "Appâts":Equipment(true);break;case "Équipements":Equipment(false);break;case "Inventaire":Inventory();break;case "Progression":Progression();break;case "Calendrier":Calendar();break;case "Statistiques":Statistics();break;case "Assistant":Assistant();break;case "Alertes":Alerts();break;case "Paramètres":Settings();break;}
    }
    private void Add(UIElement element)=>PageContent.Children.Add(element);
    private Border Metric(string label,string value,string color="#EDF3FA")=>Card(Text(label,12,"#A8B9CA"),Text(value,29,color,true));
    private void Dashboard()
    {
        var captures=model.Catches.Where(c=>c.SessionId==model.CurrentSession?.Id).ToArray();var attempts=model.Attempts.Where(a=>a.SessionId==model.CurrentSession?.Id).ToArray();
        Add(Row(Button("Actualiser les captures",()=>{model.Reload();Navigate(page);},true),Button("Enregistrer un échec",()=>Failure()),Button("Synchroniser le wiki",()=>_ = SyncNow())));
        var latest=model.Catches.OrderByDescending(c=>c.Utc).FirstOrDefault();
        if(latest==null) Add(Card(Text("VOTRE CARNET COMMENCE ICI",11,"#64DED4",true),Text("Chaque capture raconte quelque chose.",26,bold:true),Text("Enregistrez votre première capture pour suivre sa valeur, construire vos statistiques et alimenter votre inventaire personnel.",14,"#A8B9CA"),Row(Button("＋ Enregistrer une capture",()=>CaptureForm(),true),Button("Explorer le FishDex",()=>Navigate("FishDex")))));
        else {
            Add(Text(latest.Origin=="Ocr"?"DERNIÈRE CAPTURE · DÉTECTION AUTOMATIQUE":"DERNIÈRE CAPTURE · SAISIE MANUELLE",11,"#A8B9CA",true));
            Add(Card(Text("◈  "+model.Name(latest.FishId),28,bold:true),Text($"{(latest.Variant==Variant.Shiny?"Shiny ✦":latest.Variant==Variant.Normal?"Normale":"Variante inconnue")} · {latest.SizeCm?.ToString("N1")??"Taille inconnue"} cm · {latest.Utc.ToLocalTime():dd/MM HH:mm}",13,"#A8B9CA"),Button("Voir la fiche et l'historique",()=>FishDetails(latest.FishId,latest.Variant))));
            PriceCard(latest.FishId,latest.Variant);
        }
        Add(Card(Text("Session actuelle",16,bold:true),Text(model.CurrentSession==null?"Aucune session active.":$"Depuis le {model.CurrentSession.Start.ToLocalTime():dd/MM HH:mm} · {captures.Length} captures · {attempts.Length} tentatives enregistrées",13,"#A8B9CA"),
            Row(Metric("Captures",captures.Length.ToString()),Metric("Valeur connue à la capture",captures.Sum(c=>c.ValueAtCatch??0).ToString("N0")+" FB","#FFD873"),Metric("Dépenses enregistrées",attempts.Sum(a=>a.Cost).ToString("N0")+" FB")),
            Text($"{captures.Count(c=>c.ValueAtCatch==null)} capture(s) sans valeur connue. Les ventes réellement encaissées sont séparées des estimations.",12,"#A8B9CA")));
        Add(Card(Text("Votre référentiel",16,bold:true),Text($"{model.Fish.Length} espèces · {model.Areas.Length} zones · {model.Gear.Count(g=>g.Category=="Bait")} appâts · {model.Prices.Length} observations de prix",14,"#A8B9CA"),Text("Les données du wiki restent consultables hors connexion. Aucune donnée personnelle n'est transmise.",12,"#64DED4")));
    }
    private void PriceCard(string id,Variant variant)
    {
        var price=model.Latest(id,variant);if(price==null){Add(Card(Text("Prix inconnu pour cette espèce et cette variante.",18,"#FFD873")));return;}
        var history=model.History(id,variant);var s=MarketMath.Summarize(history,price.Value,model.MarketClosed())!;
        Add(Card(Text("Valeur marchande observée",12,"#A8B9CA"),Text($"{price.Value:N0} FB",44,"#FFD873",true),Text(price.PublishedChange is double p?$"Variation publiée : {p:+0;-0;0} % (ne reconstitue pas le prix d'hier)":"Variation non publiée pour cette variante.",13,"#64DED4"),
            Row(Metric("Min. observé",$"{s.Min:N0} FB","#F5919E"),Metric("Moyenne",$"{s.Mean:N1} FB"),Metric("Max. observé",$"{s.Max:N0} FB","#64DED4")),
            Text(s.RangePosition is double position?$"Position dans l'intervalle observé : {position:F0} %":"Position dans l'intervalle : indéfinie (prix constants)",12,"#A8B9CA"),
            new ProgressBar{Value=s.RangePosition??0,Maximum=100,Height=7,Foreground=Color("#64DED4"),Background=Color("#344655"),Margin=new Thickness(0,3,0,14)},
            Text(s.Recommendation,16,"#64DED4",true),Text(s.Reason,12,"#A8B9CA"),Text($"Confiance : {s.Confidence} · médiane {s.Median:N1} · écart-type {s.StandardDeviation:N1} · moyennes 7 j / 30 j : {s.Moving7:N1} / {s.Moving30:N1} FB",12,"#A8B9CA"),
            Text($"{s.Count} observations · du {history[0].Day:dd/MM/yyyy} au {history[^1].Day:dd/MM/yyyy} · âge : {(DateTimeOffset.UtcNow-price.ObservedUtc).TotalHours:F1} h. {price.DateBasis}.",12,"#A8B9CA")));
    }
    private void Market()=>((OverlayWindow)HostWindow).OpenMarketPanel();
    private void Dex(string initial="")
    {
        Add(Text("Catalogue local · les conditions non vérifiées restent inconnues.",14,"#A8B9CA"));
        var search=Input(initial);Add(Text("Recherche tolérant les fautes",12,"#A8B9CA"));Add(search);
        var area=Select(new[]{"Toutes les zones"}.Concat(model.Areas.Select(a=>a.Name)));var bait=Select(new[]{"Tous les appâts"}.Concat(model.Fish.SelectMany(f=>f.Baits).Distinct().Order()));var stars=Select(["Toutes les raretés","1","2","3","4","5"]);var sort=Select(["Nom","Prix décroissant","Rareté décroissante"]);
        var missing=new CheckBox{Content="Non capturés"};var favorites=new CheckBox{Content="Favoris"};Add(Row(area,bait,stars,sort,missing,favorites));
        var grid=Table(Array.Empty<object>(),("Poisson","Name",0),("Rareté","Stars",100),("Taille","Size",125),("Zones","Areas",0),("Appâts","Baits",0));Add(grid);
        void Filter(){var rows=Search.Find(model.Fish,search.Text).Where(f=>area.SelectedIndex==0||f.Areas.Any(a=>a==area.SelectedItem?.ToString()||a.StartsWith(area.SelectedItem+" ("))).Where(f=>bait.SelectedIndex==0||f.Baits.Contains(bait.SelectedItem?.ToString())).Where(f=>stars.SelectedIndex==0||f.Stars==stars.SelectedIndex).Where(f=>missing.IsChecked!=true||!model.Catches.Any(c=>c.FishId==f.Id)).Where(f=>favorites.IsChecked!=true||(model.Profile.Favorites??[]).Contains(f.Id));rows=sort.SelectedIndex==1?rows.OrderByDescending(f=>model.Latest(f.Id)?.Value??-1):sort.SelectedIndex==2?rows.OrderByDescending(f=>f.Stars):rows.OrderBy(f=>f.Name);grid.ItemsSource=rows.Select(f=>new DexRow(f.Id,f.Name,new string('★',f.Stars),f.MaxCm==null?"Inconnue":$"{f.MinCm}–{f.MaxCm} cm",string.Join(", ",f.Areas),string.Join(", ",f.Baits))).ToArray();}
        search.TextChanged+=(_,_)=>Filter();foreach(var c in new[]{area,bait,stars,sort})c.SelectionChanged+=(_,_)=>Filter();missing.Click+=(_,_)=>Filter();favorites.Click+=(_,_)=>Filter();Filter();
        Add(Button("Voir la fiche sélectionnée",()=>{if(grid.SelectedItem is DexRow r)FishDetails(r.Id);else model.Status="Sélectionnez une espèce.";}));grid.MouseDoubleClick+=(_,_)=>{if(grid.SelectedItem is DexRow r)FishDetails(r.Id);};
    }
    private void FishDetails(string id,Variant variant=Variant.Normal)
    {
        var fish=model.Fish.Single(f=>f.Id==id);PageContent.Children.Clear();PageTitle.Text=fish.Name;
        Add(Row(Button("← FishDex",()=>Navigate("FishDex")),Button((model.Profile.Favorites??[]).Contains(id)?"★ Retirer des favoris":"☆ Ajouter aux favoris",()=>{model.SaveProfile(model.Profile with{Favorites=(model.Profile.Favorites??[]).Contains(id)?(model.Profile.Favorites??[]).Where(x=>x!=id).ToArray():(model.Profile.Favorites??[]).Append(id).ToArray()});FishDetails(id,variant);}),Button("Source officielle ↗",()=>Safe(()=>OpenLink(fish.Source)))));
        Add(Card(Text(new string('★',fish.Stars),19,"#FFD873"),Text(fish.MaxCm==null?"Taille non importée":$"Taille documentée : {fish.MinCm}–{fish.MaxCm} cm"),Text("Zones : "+(fish.Areas.Length==0?"non importées":string.Join(", ",fish.Areas))),Text("Appâts : "+(fish.Baits.Length==0?"non importés":string.Join(", ",fish.Baits))),Text(fish.Conditions,13,"#A8B9CA"),Text($"Collection personnelle : {model.Catches.Count(c=>c.FishId==id)} captures · record : {model.Catches.Where(c=>c.FishId==id).Select(c=>c.SizeCm).Max()?.ToString("N1")??"—"} cm",13,"#64DED4")));
        var variants=Select(["Normale","Shiny"],variant==Variant.Shiny?"Shiny":"Normale");Add(variants);variants.SelectionChanged+=(_,_)=>FishDetails(id,variants.SelectedIndex==1?Variant.Shiny:Variant.Normal);
        PriceCard(id,variant);HistoryChart(id,variant);
    }
    private void HistoryChart(string id,Variant variant)
    {
        var period=Select(["7 jours","14 jours","30 jours","90 jours","180 jours","365 jours","Tout l'historique"],"30 jours");Add(period);
        var canvas=new Canvas{Height=190,Background=Color("#14202C"),ClipToBounds=true,Margin=new Thickness(0,5,0,10)};Add(canvas);Add(Text("Points = observations réelles. Les jours manquants interrompent les lignes. Aucun historique antérieur n'est reconstitué.",12,"#A8B9CA"));
        void Draw(){canvas.Children.Clear();var history=model.History(id,variant);int[] days=[7,14,30,90,180,365,int.MaxValue];int n=days[Math.Max(0,period.SelectedIndex)];DateOnly end=DateOnly.FromDateTime(DateTime.UtcNow);var rows=history.Where(p=>n==int.MaxValue||p.Day>=end.AddDays(1-n)).ToArray();if(rows.Length==0){canvas.Children.Add(Text("Aucune observation sur cette période.",14,"#A8B9CA"));return;}DateOnly start=n==int.MaxValue?rows[0].Day:end.AddDays(1-n);double width=Math.Max(100,canvas.ActualWidth-60),height=140,min=rows.Min(p=>p.Value),max=rows.Max(p=>p.Value);Point? previous=null;DateOnly? prevDay=null;
            foreach(var p in rows){double x=30+width*(p.Day.DayNumber-start.DayNumber)/Math.Max(1,end.DayNumber-start.DayNumber),y=20+height*(max==min?.5:1-(p.Value-min)/(max-min));var point=new Point(x,y);if(previous is Point a && p.Day.DayNumber-prevDay!.Value.DayNumber==1)canvas.Children.Add(new Line{X1=a.X,Y1=a.Y,X2=x,Y2=y,Stroke=Color("#64DED4"),StrokeThickness=2});var dot=new Ellipse{Width=8,Height=8,Fill=Color("#64DED4"),ToolTip=$"{p.Day:dd/MM/yyyy} : {p.Value:N0} FB"};Canvas.SetLeft(dot,x-4);Canvas.SetTop(dot,y-4);canvas.Children.Add(dot);previous=point;prevDay=p.Day;}
            var axis=Text($"{start:dd/MM/yyyy}                                      {end:dd/MM/yyyy}    |    {min:N0}–{max:N0} FB",11,"#A8B9CA");Canvas.SetTop(axis,166);Canvas.SetLeft(axis,12);canvas.Children.Add(axis);}
        canvas.SizeChanged+=(_,_)=>Draw();period.SelectionChanged+=(_,_)=>Draw();Draw();
    }
    private void Zones()
    {
        Add(Text("Les niveaux ne suffisent pas toujours à débloquer une zone. Confirmez les accès spéciaux dans Progression.",14,"#A8B9CA"));
        foreach(var area in model.Areas.OrderBy(a=>a.Level??0)){
            int count=model.Fish.Count(f=>f.Areas.Any(x=>x==area.Name||x.StartsWith(area.Name+" (")));
            Add(Card(Text(area.Name,20,bold:true),Text($"Prérequis officiel : {area.Requirement} · {count} espèces dans le catalogue local",13,"#A8B9CA"),Text(area.RequiresConfirmation?"Accès à confirmer manuellement dans le profil.":area.Level>model.Profile.Level?"Niveau insuffisant.":"Condition de niveau satisfaite ; disponibilité des espèces à vérifier.",12,"#64DED4"),Row(Button("Voir les espèces",()=>{Navigate("FishDex");model.Status="Filtrez le catalogue par zone : "+area.Name;}),Button("Source ↗",()=>Safe(()=>OpenLink(area.Source))))));
        }
    }
    private void Equipment(bool baits)
    {
        Add(Text("Caractéristiques publiées sur le wiki officiel. Les prix Fishbucks et Fishcoins restent séparés.",14,"#A8B9CA"));
        var search=Input();Add(search);var host=new StackPanel();Add(host);
        void Filter(){host.Children.Clear();foreach(var g in model.Gear.Where(g=>(g.Category=="Bait")==baits&&g.Name.Contains(search.Text,StringComparison.OrdinalIgnoreCase)))host.Children.Add(Card(Text(g.Name,19,bold:true),Text(g.Category+" · "+g.Price,13,"#FFD873"),Text(g.Details,13,"#A8B9CA"),Button("Source officielle ↗",()=>Safe(()=>OpenLink(g.Source)))));}
        search.TextChanged+=(_,_)=>Filter();Filter();
    }
    private void Inventory()
    {
        var held=model.Inventory.OrderByDescending(c=>c.Utc).ToArray();
        Add(Button("Gérer les poissons et les sélections",()=>((OverlayWindow)HostWindow).OpenInventoryPanel(),true));
        long known=held.Sum(c=>model.Latest(c.FishId,c.Variant)?.Value??0);int unknown=held.Count(c=>model.Latest(c.FishId,c.Variant)==null);
        Add(Card(Text("Inventaire déclaré",23,bold:true),Text($"{held.Length} poissons · valeur observée connue : {known:N0} FB · {unknown} sans prix",16,"#FFD873"),Text("Une capture enregistrée n'est pas une preuve de présence dans le jeu. Déclarez chaque vente, échange ou utilisation. Aucune vente n'est effectuée par l'application.",13,"#A8B9CA")));
        var grid=Table(held.Select(c=>new InventoryRow(c.Id,model.Name(c.FishId),c.Variant.ToString(),c.SizeCm?.ToString("N1")??"—",model.Latest(c.FishId,c.Variant) is Price p?$"{p.Value:N0} FB":"Inconnue",c.Utc.ToLocalTime().ToString("dd/MM HH:mm"))).ToArray(),("Poisson","Name",0),("Variante","Variant",100),("Taille cm","Size",90),("Valeur observée","Value",130),("Acquisition","Date",125));Add(grid);
        Add(Row(Button("Déclarer une vente / sortie",()=>{if(grid.SelectedItem is InventoryRow r)SaleForm(r.Id);else model.Status="Sélectionnez le poisson concerné.";},true),Button("Exporter les données personnelles",()=>ExportPersonal())));
    }
    private void Progression()
    {
        Add(Card(Text("Votre profil, renseigné manuellement",23,bold:true),Text("Ces informations servent à exclure les zones inaccessibles. Les budgets Fishbucks et Fishcoins ne sont jamais convertis automatiquement.",13,"#A8B9CA")));
        var level=Input(model.Profile.Level.ToString());var fb=Input(model.Profile.Fishbucks.ToString());var fc=Input(model.Profile.Fishcoins.ToString());var goal=Select(["Fishbucks","Expérience","Collection","Faible coût"],model.Profile.Goal);var tz=Input(model.Profile.ServerTimeZone);
        Add(Card(Text("Niveau"),level,Text("Budget Fishbucks"),fb,Text("Budget Fishcoins"),fc,Text("Objectif"),goal,Text("Fuseau serveur Windows (laisser vide si inconnu)"),tz,Text("Exemples de syntaxe : UTC, Romance Standard Time. Ne configurez ce champ que si vous connaissez réellement le fuseau du serveur.",12,"#A8B9CA")));
        var checks=model.Areas.Where(a=>a.RequiresConfirmation).Select(a=>(Area:a,Box:new CheckBox{Content=a.Name+" — "+a.Requirement,IsChecked=(model.Profile.UnlockedAreas??[]).Contains(a.Id)})).ToArray();
        Add(Card(new[]{Text("Accès spéciaux confirmés par le joueur",17,bold:true)}.Cast<UIElement>().Concat(checks.Select(x=>(UIElement)x.Box)).ToArray()));
        Add(Button("Enregistrer le profil",()=>Safe(()=>{
            if(tz.Text.Trim().Length>0)TimeZoneInfo.FindSystemTimeZoneById(tz.Text.Trim());
            model.SaveProfile(model.Profile with{Level=(int)Integer(level.Text,"Niveau",1,10000),CurrentXp=level.Text.Trim()==model.Profile.Level.ToString()?model.Profile.CurrentXp:0,RequiredXp=level.Text.Trim()==model.Profile.Level.ToString()?model.Profile.RequiredXp:null,Fishbucks=Integer(fb.Text,"Fishbucks"),Fishcoins=Integer(fc.Text,"Fishcoins"),Goal=goal.SelectedItem!.ToString()!,ServerTimeZone=tz.Text.Trim(),UnlockedAreas=checks.Where(x=>x.Box.IsChecked==true).Select(x=>x.Area.Id).ToArray()});model.Status="Profil enregistré.";Navigate(page);
        }),true));
        foreach(var area in model.Areas.Where(a=>a.Level>model.Profile.Level).OrderBy(a=>a.Level).Take(3))Add(Card(Text("Prochaine zone : "+area.Name,18,bold:true),Text("Condition publiée : "+area.Requirement,13,"#A8B9CA")));
        var notes=Input(model.Store.Get("personal-goals",""));notes.AcceptsReturn=true;notes.Height=110;Add(Card(Text("Objectifs, missions et équipements personnels (notes)"),notes,Button("Enregistrer les notes",()=>{model.Store.Set("personal-goals",notes.Text);model.Status="Notes enregistrées.";})));
    }
    private void Calendar()
    {
        Add(Card(Text("Calendrier de disponibilité",23,bold:true),Text(model.ServerNow()==null?"Le fuseau serveur n'est pas établi : l'heure de renouvellement et le statut actuel ne sont pas déduits de l'heure du PC.":$"Heure serveur configurée manuellement : {model.ServerNow():dd/MM/yyyy HH:mm}",14,"#A8B9CA"),Text("Le marché est fermé le dimanche. Les pages importées ne fournissent pas toutes les saisons et plages horaires : ces disponibilités restent inconnues.",14,"#A8B9CA"),Row(Button("Configurer le fuseau",()=>Navigate("Progression")),Button("Règles du marché ↗",()=>Safe(()=>OpenLink("https://www.fishao.net/wiki/guides/fish-market"))))));
        var today=DateTime.Today;for(int i=0;i<7;i++){var date=today.AddDays(i);Add(Card(Text(date.ToString("dddd dd MMMM"),18,bold:true),Text(date.DayOfWeek==DayOfWeek.Sunday?"Fermeture hebdomadaire du marché (date à interpréter dans le fuseau serveur).":"Jour habituel d'ouverture du marché. Événements et tournois : non importés.",13,"#A8B9CA")));}
    }
    private void Statistics()
    {
        var scope=Select(["Tout l'historique","Session actuelle","Aujourd'hui","7 jours","30 jours"]);Add(scope);var host=new StackPanel();Add(host);
        void Draw(){host.Children.Clear();DateTimeOffset start=scope.SelectedIndex switch{1=>model.CurrentSession?.Start??DateTimeOffset.MaxValue,2=>new DateTimeOffset(DateTime.Today),3=>DateTimeOffset.UtcNow.AddDays(-7),4=>DateTimeOffset.UtcNow.AddDays(-30),_=>DateTimeOffset.MinValue};var captures=model.Catches.Where(c=>c.Utc>=start&&(scope.SelectedIndex!=1||c.SessionId==model.CurrentSession?.Id)).ToArray();var attempts=model.Attempts.Where(a=>a.Utc>=start&&(scope.SelectedIndex!=1||a.SessionId==model.CurrentSession?.Id)).ToArray();var sales=model.Sales.Where(s=>s.Utc>=start).ToArray();
            long costs=attempts.Sum(a=>a.Cost),value=captures.Sum(c=>c.ValueAtCatch??0),real=sales.Where(s=>s.RevenueKnown).Sum(s=>s.Revenue);
            int unknownRevenue=sales.Count(s=>!s.RevenueKnown);
            if(unknownRevenue>0)host.Children.Add(Text($"{unknownRevenue} poisson(s) vendu(s) avec montant inconnu : revenus et solde ci-dessous partiels.",13,"#FFD873"));
            host.Children.Add(Row(Metric("Captures",captures.Length.ToString()),Metric("Tentatives enregistrées",attempts.Length.ToString()),Metric("Réussite observée",attempts.Length==0?"—":$"{100d*attempts.Count(a=>a.Success)/attempts.Length:F1} %")));
            host.Children.Add(Card(Text("Valeurs et revenus",19,bold:true),Text($"Valeur théorique connue à la capture : {value:N0} FB · {captures.Count(c=>c.ValueAtCatch==null)} inconnue(s)",15,"#FFD873"),Text($"Revenus déclarés encaissés : {real:N0} FB\nDépenses enregistrées : {costs:N0} FB\nSolde de trésorerie sur la période : {real-costs:N0} FB\nMarge estimée sur les captures valorisées : {value-costs:N0} FB",15),Text("Le solde de trésorerie inclut les ventes d'anciennes captures et n'est pas une marge comptable par lot. La marge estimée est partielle si des prix manquent.",12,"#A8B9CA"),Text($"Shiny : {captures.Count(c=>c.Variant==Variant.Shiny)} · espèces capturées : {captures.Select(c=>c.FishId).Distinct().Count()}/{model.Fish.Length} locales · XP connue : {captures.Sum(c=>c.Xp??0):N0}",13,"#64DED4")));
            host.Children.Add(Table(captures.GroupBy(c=>c.Area).Select(g=>new{Name=g.Key,Count=g.Count(),Value=g.Sum(c=>c.ValueAtCatch??0).ToString("N0")+" FB"}).ToArray(),("Zone déclarée","Name",0),("Captures","Count",100),("Valeur connue","Value",160)));
        }
        refreshStatistics=Draw;scope.SelectionChanged+=(_,_)=>Draw();Draw();Add(Button("Exporter l'historique personnel JSON",()=>ExportPersonal()));
    }
    private void Optimization()
    {
        Add(Card(Text("Apprendre de vos sessions",23,bold:true),Text("Classement descriptif des combinaisons zone/appât enregistrées. Les tentatives échouées sont incluses. Les captures sans valeur connue empêchent le calcul ; les étoiles ne sont jamais transformées en probabilités.",13,"#A8B9CA")));
        var objective=Select(["Fishbucks par lancer","Fishbucks par heure","XP par lancer"],model.Profile.Goal=="Expérience"?"XP par lancer":"Fishbucks par lancer");Add(objective);
        var grid=Table(Array.Empty<object>(),("Zone / appât","Name",0),("Lancers","Attempts",80),("Net/lancer","Net",100),("Net/h","Hourly",100),("XP/lancer","Xp",100),("Confiance","Confidence",0));Add(grid);
        void Rank(){var rows=Optimizer.Rank(model.Attempts,model.Catches,model.Areas,model.Profile);rows=objective.SelectedIndex==2?rows.OrderByDescending(x=>x.XpPerCast):objective.SelectedIndex==1?rows.OrderByDescending(x=>x.NetPerHour??double.MinValue):rows.OrderByDescending(x=>x.NetPerCast);grid.ItemsSource=rows.Select(s=>new{Name=s.Area+" / "+s.Bait,s.Attempts,Net=s.NetPerCast.ToString("N2"),Hourly=s.NetPerHour?.ToString("N1")??"Inconnu",Xp=s.XpPerCast?.ToString("N2")??"Inconnu",s.Confidence}).ToArray();}
        objective.SelectionChanged+=(_,_)=>Rank();Rank();Add(Text("Aucun résultat si vos observations sont insuffisantes ou les zones inaccessibles. Équipement, saisons et boosters ne sont pas segmentés dans cette version : ne comparez que des sessions aux conditions similaires.",12,"#A8B9CA"));
        Add(Button("Ouvrir le simulateur de session",()=>SimulationForm(),true));
    }
    private void Assistant()
    {
        Add(Card(Text("Chercher dans vos connaissances locales",23,bold:true),Text("Moteur de recherche à règles, sans API d'IA. Essayez « où trouver Acanthodes », « poisson le plus cher », « énergie » ou un nom d'appât.",14,"#A8B9CA")));
        var question=Input();Add(question);var answer=new StackPanel();Add(Button("Rechercher",()=>{
            answer.Children.Clear();string q=Search.Normalize(question.Text);
            if(q.Contains("pluscher")){var best=model.Prices.Where(p=>p.Variant==Variant.Normal).GroupBy(p=>p.FishId).Select(g=>g.OrderByDescending(p=>p.Day).First()).OrderByDescending(p=>p.Value).Take(5);foreach(var p in best)answer.Children.Add(Card(Text(model.Name(p.FishId),19,bold:true),Text($"{p.Value:N0} FB · observé le {p.Day:dd/MM/yyyy} · classement limité aux données importées",13,"#FFD873"),Button("Voir la fiche",()=>FishDetails(p.FishId))));}
            else if(q.Contains("energie")||q.Contains("energy")){answer.Children.Add(Card(Text("Énergie — guide officiel",20,bold:true),Text("Un lancer classique consomme une énergie. La régénération naturelle s'arrête à 20 ; certaines récompenses peuvent dépasser cette limite. Les lancers en tournoi sont gratuits. Aucun délai de régénération n'est supposé."),Button("Source ↗",()=>Safe(()=>OpenLink("https://www.fishao.net/wiki/guides/fishing-basics")))));}
            else {
                var matches=model.Fish.Where(f=>q.Contains(Search.Normalize(f.Name))||f.Baits.Any(b=>q.Contains(Search.Normalize(b)))||f.Areas.Any(a=>q.Contains(Search.Normalize(a)))).Take(20).ToArray();
                if(matches.Length==0)matches=Search.Find(model.Fish,question.Text).Take(10).ToArray();
                foreach(var f in matches)answer.Children.Add(Card(Text(f.Name,19,bold:true),Text("Zones : "+string.Join(", ",f.Areas)+"\nAppâts : "+string.Join(", ",f.Baits)+"\n"+f.Conditions,13,"#A8B9CA"),Row(Button("Fiche",()=>FishDetails(f.Id)),Button("Source ↗",()=>Safe(()=>OpenLink(f.Source))))));
                if(matches.Length==0)answer.Children.Add(Card(Text("Réponse indisponible dans le référentiel local. Importez davantage de données ou consultez le wiki officiel.",16,"#A8B9CA")));
            }
        },true));Add(answer);
    }
    private void Alerts()
    {
        Add(Card(Text("Alertes locales de prix",23,bold:true),Text("Évaluées après import ou ouverture de l'application. Une seule notification par règle et journée observée. Aucune surveillance en arrière-plan lorsque l'application est fermée.",13,"#A8B9CA"),Button("＋ Créer une alerte",()=>AlertForm(),true)));
        foreach(var rule in model.Store.Read<AlertRule>("Alerts"))Add(Card(Text(model.Name(rule.FishId),18,bold:true),Text($"{rule.Variant} · prix {(rule.Above?"≥":"≤")} {rule.Threshold:N0} FB",14,"#FFD873")));
        Add(Text("Notifications enregistrées",19,bold:true));foreach(var n in model.Store.Read<Notification>("Notifications").OrderByDescending(n=>n.Utc).Take(30))Add(Card(Text(n.Message),Text(n.Utc.ToLocalTime().ToString("dd/MM/yyyy HH:mm"),12,"#A8B9CA")));
    }
    private void Settings()
    {
        Add(Card(Text("Sources et synchronisation",20,bold:true),Text("Uniquement les pages publiques www.fishao.net. Une synchronisation au plus toutes les 6 heures, requêtes séquentielles espacées, validation avant intégration. Aucun identifiant.",13,"#A8B9CA"),Row(Button("Synchroniser maintenant",()=>_ = SyncNow(),true),Button("Annuler la synchronisation",()=>syncCancellation?.Cancel()),Button("Importer JSON / CSV / HTML",()=>Import()),Button("Exporter le référentiel JSON",()=>ExportReference()),Button("Exporter les prix CSV",()=>ExportPrices()))));
        Add(Card(Text("Overlay et reconnaissance",20,bold:true),Text("L’overlay est l’interface principale. Sa transparence, sa taille, ses cartes et le maintien au premier plan se règlent avec le bouton ⚙ du panneau.",14,"#64DED4"),Text(Compliance.Reason,12,"#A8B9CA"),Text("Reconnaissance automatique activée sur le panneau de capture du client.",13,"#64DED4"),Button("Tester l'OCR sur une image fournie manuellement",()=>_ = ManualOcr()),Button("Lire le règlement officiel ↗",()=>Safe(()=>OpenLink("https://www.fishao.net/rules")))));
        Add(Card(Text("Stockage et sauvegardes",20,bold:true),Text(model.Store.DatabasePath,12,"#A8B9CA"),Text("Sauvegarde automatique au démarrage. Une restauration conserve d'abord une sauvegarde de la base active.",13,"#A8B9CA"),Row(Button("Sauvegarder la base",()=>Backup()),Button("Restaurer une sauvegarde…",()=>Restore()),Button("Exporter les données personnelles",()=>ExportPersonal()),Button("Exporter les paramètres",()=>ExportSettings()),Button("Importer les paramètres",()=>ImportSettings()))));
        var retention=Input(model.Store.Get("backup-retention",14).ToString());Add(Card(Text("Nombre de sauvegardes automatiques conservées (1 à 365)"),retention,Button("Enregistrer la rétention",()=>Safe(()=>{model.Store.Set("backup-retention",(int)Integer(retention.Text,"Rétention",1,365));model.Status="Rétention enregistrée.";}))));
        Add(Card(Text("Apparence et confidentialité",20,bold:true),Text("Thème sombre · mode compact · position et dimensions conservées · aucune télémétrie · aucun stockage automatique des images OCR · aucun démarrage automatique Windows.",13,"#A8B9CA"),Button("Réinitialiser la disposition",()=>{if(Confirm("Réinitialiser uniquement les dimensions et la position de la fenêtre ? Les données sont conservées.")){((OverlayWindow)HostWindow).ResetOverlayLayout();}})));
    }
    private static Button Disabled(string title,string reason){var b=new Button{Content=title,IsEnabled=false,ToolTip=reason};ToolTipService.SetShowOnDisabled(b,true);return b;}
    private bool Confirm(string text)=>Ui.Message(this,text,"Confirmation",MessageBoxButton.YesNo,MessageBoxImage.Question)==MessageBoxResult.Yes;
    private async Task SyncNow()
    {
        if(model.Busy){model.Status="Une synchronisation est déjà en cours.";return;}
        model.Busy=true;syncCancellation=new();
        try{var progress=new Progress<string>(s=>model.Status=s);var result=await model.Sync.Sync(progress,syncCancellation.Token);model.Reload();model.Status=result;Navigate(page);}
        catch(OperationCanceledException){model.Status="Synchronisation annulée. Les données existantes sont conservées.";}
        catch(Exception ex){model.Status="Synchronisation non aboutie : "+ex.Message+" Données existantes conservées.";Ui.Message(this,model.Status,"Synchronisation",MessageBoxButton.OK,MessageBoxImage.Information);}
        finally{model.Busy=false;syncCancellation.Dispose();syncCancellation=null;}
    }
    private void AddCapture(object sender,RoutedEventArgs e)=>CaptureForm();
    private record DexRow(string Id,string Name,string Stars,string Size,string Areas,string Baits);
    private record InventoryRow(string Id,string Name,string Variant,string Size,string Value,string Date);
}
