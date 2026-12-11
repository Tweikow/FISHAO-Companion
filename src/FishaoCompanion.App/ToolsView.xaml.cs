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
    private string page="Paramètres";
    internal Window HostWindow { get; }
    public void Dispose(){syncCancellation?.Cancel();model.PropertyChanged-=RefreshStatisticsOnChange;}
    private Action? refreshStatistics;
    private void RefreshStatisticsOnChange(object? sender,PropertyChangedEventArgs e){if(e.PropertyName==nameof(Workspace.CurrentSession))refreshStatistics?.Invoke();}
    private CancellationTokenSource? syncCancellation;
    private static readonly string[] Pages=["Zones","Appâts","Équipements","Progression","Statistiques","Alertes","Paramètres"];
    public ToolsView(Workspace workspace, OverlayWindow host)
    {
        InitializeComponent();model=workspace;DataContext=model;
        HostWindow=host; Modules.ItemsSource=Pages; Modules.SelectionChanged+=(_,_)=>{if(Modules.SelectedItem is string target && target!=page)Navigate(target);};
        Navigate(page);
        Loaded+=(_,_)=>{model.PropertyChanged-=RefreshStatisticsOnChange;model.PropertyChanged+=RefreshStatisticsOnChange;};
        Unloaded+=(_,_)=>model.PropertyChanged-=RefreshStatisticsOnChange;
    }
    private void Safe(Action action){try{action();}catch(Exception ex){model.Status=ex.Message;Ui.Message(this,ex.Message,"Opération non aboutie",MessageBoxButton.OK,MessageBoxImage.Warning);}}
    internal void Navigate(string target)
    {
        if(target=="FishDex"){Modules.SelectedItem=page;((OverlayWindow)HostWindow).OpenFishDexPanel();return;}
        if(target=="Marché"){Modules.SelectedItem=page;((OverlayWindow)HostWindow).OpenMarketPanel();return;}
        if(!Pages.Contains(target))throw new ArgumentException("Module indisponible : "+target);
        refreshStatistics=null;page=target;PageTitle.Text=target;PageContent.Children.Clear();PageScroll.ScrollToTop();Modules.SelectedItem=target;
        var last=model.Prices.OrderByDescending(p=>p.ObservedUtc).FirstOrDefault();
        Freshness.Text=last==null?"Aucun prix importé · import manuel et synchronisation disponibles dans Paramètres":$"Prix observés le {last.ObservedUtc.ToLocalTime():dd/MM/yyyy HH:mm} · {model.Fish.Length} espèces locales · données initiales partielles · date serveur non vérifiée";
        switch(target){case "Zones":Zones();break;case "Appâts":Equipment(true);break;case "Équipements":Equipment(false);break;case "Progression":Progression();break;case "Statistiques":Statistics();break;case "Alertes":Alerts();break;case "Paramètres":Settings();break;}
    }
    private void Add(UIElement element)=>PageContent.Children.Add(element);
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
    private void Statistics()=>Add(new StatisticsView((OverlayWindow)HostWindow,model));
    private void Alerts()
    {
        Add(Card(Text("Alertes locales de prix",23,bold:true),Text("Évaluées après import ou ouverture de l'application. Une seule notification par règle et journée observée. Aucune surveillance en arrière-plan lorsque l'application est fermée.",13,"#A8B9CA"),Button("＋ Créer une alerte",()=>AlertForm(),true)));
        foreach(var rule in model.Store.Read<AlertRule>("Alerts"))Add(Card(Text(model.Name(rule.FishId),18,bold:true),Text($"{rule.Variant} · prix {(rule.Above?"≥":"≤")} {rule.Threshold:N0} FB",14,"#FFD873")));
        Add(Text("Notifications enregistrées",19,bold:true));foreach(var n in model.Store.Read<Notification>("Notifications").OrderByDescending(n=>n.Utc).Take(30))Add(Card(Text(n.Message),Text(n.Utc.ToLocalTime().ToString("dd/MM/yyyy HH:mm"),12,"#A8B9CA")));
    }
    private void Settings()
    {
        Add(new DiagnosticsView((OverlayWindow)HostWindow,model));
        Add(Card(Text("Saisie manuelle",20,bold:true),Row(Button("Enregistrer une capture",CaptureForm),Button("Enregistrer un échec",Failure))));
        Add(Card(Text("Sources et synchronisation",20,bold:true),Button("Ouvrir les statistiques",()=>((OverlayWindow)HostWindow).OpenStatisticsPanel()),Text("Uniquement les pages publiques www.fishao.net. Une synchronisation au plus toutes les 6 heures, requêtes séquentielles espacées, validation avant intégration. Aucun identifiant.",13,"#A8B9CA"),Row(Button("Synchroniser maintenant",()=>_ = SyncNow(),true),Button("Annuler la synchronisation",()=>syncCancellation?.Cancel()),Button("Importer JSON / CSV / HTML",()=>Import()),Button("Exporter le référentiel JSON",()=>ExportReference()),Button("Exporter les prix CSV",()=>ExportPrices()))));
        Add(Card(Text("Overlay et reconnaissance",20,bold:true),Text("L’overlay est l’interface principale. Sa transparence, sa taille, ses cartes et le maintien au premier plan se règlent avec le bouton ⚙ du panneau.",14,"#64DED4"),Text(Compliance.Reason,12,"#A8B9CA"),Text("Reconnaissance automatique activée sur le panneau de capture du client.",13,"#64DED4"),Button("Tester l'OCR sur une image fournie manuellement",()=>_ = ManualOcr()),Button("Lire le règlement officiel ↗",()=>Safe(()=>OpenLink("https://www.fishao.net/rules")))));
        Add(Card(Text("Stockage et sauvegardes",20,bold:true),Text(model.Store.DatabasePath,12,"#A8B9CA"),Text("Sauvegardes SQLite vérifiées ; fichiers privés annexes non inclus. Restauration uniquement en mode maintenance, avec sauvegarde de sécurité vérifiée.",13,"#A8B9CA"),Row(Button("Gérer les sauvegardes",BackupManager),Button("Sauvegarder la base",()=>Backup()),Button("Restaurer une sauvegarde…",()=>Restore()),Button("Exporter les données personnelles",()=>ExportPersonal()),Button("Exporter les paramètres (partiel)",()=>ExportSettings()),Button("Importer les paramètres",()=>ImportSettings()))));
        var retention=Input(model.Store.Get("backup-retention",14).ToString());Add(Card(Text("Suppression automatique des sauvegardes désactivée",bold:true),Text("Aucune ancienne sauvegarde n’est supprimée. Le nombre ci-dessous est une préférence conservée pour une future politique avec aperçu et autorisation explicite.",13,"#A8B9CA"),retention,Button("Enregistrer le nombre souhaité (1 à 365)",()=>Safe(()=>{model.Store.Set("backup-retention",(int)Integer(retention.Text,"Rétention",1,365));model.Status="Préférence enregistrée · suppression automatique désactivée.";}))));
        Add(Card(Text("Apparence et confidentialité",20,bold:true),Text("Thème sombre · mode compact · position et dimensions conservées · aucune télémétrie · aucun stockage automatique des images OCR · aucun démarrage automatique Windows.",13,"#A8B9CA"),Button("Réinitialiser la disposition",()=>{if(Confirm("Réinitialiser uniquement les dimensions et la position de la fenêtre ? Les données sont conservées.")){((OverlayWindow)HostWindow).ResetOverlayLayout();}})));
    }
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
}
