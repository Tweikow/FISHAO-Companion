using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using FishaoCompanion.Core;
using FishaoCompanion.Infrastructure;
using static FishaoCompanion.App.Ui;
namespace FishaoCompanion.App;
internal sealed record ServiceDiagnostic(string Service,string State,string Evidence,DateTimeOffset CheckedUtc);
internal sealed class DiagnosticsView:UserControl
{
    private readonly OverlayWindow owner;private readonly Workspace model;private readonly StackPanel body=Column();private readonly bool compact;
    private ServiceDiagnostic[] entries=[];private ServiceDiagnostic? database;
    internal ServiceDiagnostic[] Entries=>entries;
    internal DiagnosticsView(OverlayWindow owner,Workspace model,bool compact=false){this.owner=owner;this.model=model;this.compact=compact;Content=new ScrollViewer{Content=body,VerticalScrollBarVisibility=ScrollBarVisibility.Auto};Refresh();}
    private void Refresh()
    {
        var now=DateTimeOffset.UtcNow;var level=model.Store.Get<LevelObservation?>("player-level-observation",null);var last=model.Catches.Where(x=>x.Origin=="Ocr").OrderByDescending(x=>x.Utc).FirstOrDefault();var market=model.Prices.OrderByDescending(x=>x.ObservedUtc).FirstOrDefault();var failure=model.Attempts.Where(x=>x.Id.StartsWith("escaped/")).OrderByDescending(x=>x.Utc).FirstOrDefault();var backup=model.Store.BackupHistory().FirstOrDefault(x=>x.Integrity=="Vérifiée à la création");int pending=model.Store.UnresolvedSales().Length;
        ServiceDiagnostic D(string name,string state,string evidence)=>new(name,state,evidence,now);
        string pendingDirectory=System.IO.Path.Combine(model.Store.Root,"capture-pending");int? queued=null;try{queued=System.IO.Directory.Exists(pendingDirectory)?System.IO.Directory.EnumerateFiles(pendingDirectory,"*.fcp").Count():0;}catch(System.IO.IOException){}catch(UnauthorizedAccessException){}
        entries=[D("Capture du dernier poisson",owner.LiveServicesStarted?"En veille":"Désactivé",last==null?"Aucune capture OCR enregistrée":$"Dernière capture reconnue : {last.Utc:O} · aucune garantie sur l’état courant"),D("Reconnaissance OCR","Non vérifié","Pas de sonde OCR exécutée à l’ouverture"),D("File de captures",queued==null?"Non vérifié":queued>0?"En cours":"En veille",queued==null?"Comptage indisponible":$"{queued} fichier(s) durable(s) à la consultation · pas de sondage permanent"),D("Dernier échec observé",failure==null?"Non vérifié":"En veille",failure==null?"Aucune preuve enregistrée":failure.Utc.ToString("O")),D("Détection des ventes",pending>0?"Avertissement":"En veille",$"{pending} vente(s) à vérifier · absence d’alerte ≠ service opérationnel"),database??D("Base SQLite","Non vérifié","Lecture du profil disponible ; intégrité à vérifier à la demande"),D("Schéma du profil","Opérationnel",model.Store.HasJournal?"v2 · journal transactionnel disponible":"v1 · fonctions transactionnelles v2 indisponibles"),D("Market",market==null?"Non vérifié":now-market.ObservedUtc>TimeSpan.FromHours(6)?"Avertissement":"Opérationnel",market==null?"Aucun relevé":$"Dernier relevé disponible : {market.ObservedUtc:O}"),D("Niveau du joueur",level==null?"Non vérifié":"En veille",level==null?"Aucune observation stable":$"Dernière vérification : {level.Utc:O}"),D("FishDex","Opérationnel","Projection locale disponible ; disponibilité Shiny documentée uniquement"),D("Farm","En veille","Calcul à la demande ; aucune cadence supposée"),D("Statistiques","En veille","Projection locale ; couverture et durée inconnues conservées"),D("Contrôleur QTE",model.Store.Get("fishing-auto-qte",false)?"En veille":"Désactivé","Choix enregistré uniquement ; contrôleur de production inchangé"),D("Dernière sauvegarde",backup==null?"Non vérifié":"En veille",backup==null?"Aucune sauvegarde vérifiée à la création":$"Vérifiée à la création : {backup.Utc:O} · pas de revalidation actuelle"),D("Audit des dépendances","Non vérifié","Aucun audit réseau exécuté par cette vue")];
        var escaped=owner.FailureDiagnostics.Snapshot;
        string ReadingDate=escaped.ReadUtc is {} read?$"Dernière lecture passive : {read:O} · pas une sonde au moment de la consultation":"Aucune lecture depuis ce démarrage";
        string RecordDate=escaped.RecordUtc is {} written?$"Dernier retour de persistance : {written:O} · indépendant de la dernière lecture":"Aucun retour de persistance depuis ce démarrage";
        string Seen(bool? value)=>value is null?"Non vérifié":value.Value?"Oui":"Non";
        entries=[..entries,
            D("Échec · panneau détecté",Seen(escaped.Panel),ReadingDate),
            D("Échec · titre reconnu",Seen(escaped.Title),ReadingDate),
            D("Échec · explication reconnue",Seen(escaped.Explanation),ReadingDate),
            D("Échec enregistré",Seen(escaped.Recorded),RecordDate),
            D("Échec déjà enregistré",Seen(escaped.Recorded is {} registered?!registered:null),RecordDate+" · Oui seulement si Store refuse le même identifiant ; le filtrage visuel n’est pas un nouvel enregistrement"),
            D("Demande de fermeture simulée",escaped.SimulatedUtc is null?"Non demandée":"Simulation uniquement",escaped.SimulatedUtc is {} simulated?$"Émetteur simulé accepté : {simulated:O} · aucune fermeture réelle prouvée":"Transport réservé aux tests isolés ; aucun appel de production"),
            D("Fermeture native des échecs","Indisponible","Aucun transport natif raccordé ; aucune disparition automatique du panneau dans le jeu")];
        body.Children.Clear();var panel=Column(Text(compact?"État des services":"Diagnostic et état des services",16,bold:true));
        foreach(var entry in entries.Where(x=>!compact||x.Service is "Capture du dernier poisson" or "Market" or "Détection des ventes" or "Dernière sauvegarde" or "Schéma du profil")){
            var row=new Grid{Margin=new Thickness(0,compact?2:4,0,compact?2:4)};row.ColumnDefinitions.Add(new(){Width=new GridLength(1,GridUnitType.Star)});row.ColumnDefinitions.Add(new(){Width=GridLength.Auto});var label=Text(entry.Service,12);label.ToolTip=entry.Evidence+"\nConsulté : "+entry.CheckedUtc.ToLocalTime().ToString("dd/MM HH:mm:ss");row.Children.Add(label);var state=Text(entry.State,11,entry.State=="Avertissement"?"#FFD873":entry.State=="Opérationnel"?"#64DED4":"#A8B9CA");Grid.SetColumn(state,1);row.Children.Add(state);panel.Children.Add(row);
            
        }
        if(!compact)panel.Children.Add(new Expander{Header="Observations et dates de consultation",Content=Column(entries.Select(x=>(UIElement)Text(x.Service+" : "+x.Evidence+" · consulté "+x.CheckedUtc.ToLocalTime().ToString("dd/MM HH:mm:ss"),11,"#A8B9CA")).ToArray())});
        if(compact)panel.Children.Add(Button("Détails dans Paramètres",()=>{var view=new ToolsView(model,owner);view.Navigate("Paramètres");owner.OpenPage("Paramètres",view,false,1000,900);}));
        else panel.Children.Add(Row(Button("Actualiser",Refresh),Button("Vérifier SQLite",()=>{try{var check=Store.VerifyDatabase(model.Store.DatabasePath);database=D("Base SQLite","Opérationnel",$"Intégrité et FK vérifiées : {DateTimeOffset.UtcNow:O} · schéma v{check.SchemaVersion}");}catch{database=D("Base SQLite","Erreur","Échec du contrôle d’intégrité ; consulter le gestionnaire de sauvegardes");}Refresh();}),Button("Exporter un diagnostic anonymisé",PreviewExport),Button("Sauvegardes",()=>owner.OpenPage("Sauvegardes",new BackupManagementView(owner,model),false,1000,850))));
        panel.Children.Add(Text("Suppression automatique des sauvegardes désactivée.",11,"#A8B9CA"));var card=Card(panel);card.Padding=new Thickness(10);body.Children.Add(card);
    }
    internal string ExportJson()=>JsonSerializer.Serialize(new{Application="FISHAO Companion",Version=AppVersion.Display,GeneratedUtc=DateTimeOffset.UtcNow,Services=entries.Select(x=>new{x.Service,x.State,x.CheckedUtc}),AutomaticBackupDeletion=false,Note="États seulement ; aucun compte, chemin, inventaire, calibration, image ou base inclus."},Store.Json);
    private void PreviewExport()
    {
        string json=ExportJson();var content=Column(Text("Aperçu exact du diagnostic local · aucun envoi réseau",14,bold:true),new TextBox{Text=json,IsReadOnly=true,TextWrapping=TextWrapping.Wrap,Height=330,VerticalScrollBarVisibility=ScrollBarVisibility.Auto});var dialog=Dialog(owner,"Diagnostic anonymisé",content,650);
        content.Children.Add(Row(Button("Enregistrer…",()=>{var save=new Microsoft.Win32.SaveFileDialog{Filter="Diagnostic JSON|*.json",FileName="FishaoCompanion-diagnostic.json"};if(save.ShowDialog(owner)==true){System.IO.File.WriteAllText(save.FileName,json);dialog.Close();}}),Button("Annuler",dialog.Close)));dialog.ShowDialog();
    }
}
public partial class OverlayWindow
{
    internal bool LiveServicesStarted {get;private set;}
    internal EscapedDiagnostics FailureDiagnostics=>monitor.Failures.Diagnostics;
}

