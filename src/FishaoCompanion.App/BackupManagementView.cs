using System.Windows;
using System.Windows.Controls;
using FishaoCompanion.Infrastructure;
using static FishaoCompanion.App.Ui;

namespace FishaoCompanion.App;

internal sealed class BackupManagementView:UserControl
{
    internal sealed record Entry(Store.BackupEntry Source,string Date,string Reason,string Size,string Version,string Integrity,string Protection);
    internal DataGrid History {get;}
    internal TextBox Keep {get;}
    internal TextBox Age {get;}
    internal TextBlock Preview {get;}=Text("Aperçu non calculé.",12,"#64DED4");
    private readonly OverlayWindow owner;private readonly Workspace model;
    internal BackupManagementView(OverlayWindow owner,Workspace model)
    {
        this.owner=owner;this.model=model;var policy=model.Store.Get("backup-retention-preview-policy",new Store.RetentionPreviewPolicy());Keep=Input(policy.KeepCount.ToString());Age=Input(policy.MinAgeDays.ToString());
        History=Table(Array.Empty<Entry>(),("Date","Date",130),("Motif","Reason",0),("Taille","Size",80),("Version","Version",95),("Intégrité","Integrity",160),("Protection","Protection",85));History.Height=230;InventoryLedgerView.ConfigureTable(History);
        Content=new ScrollViewer{VerticalScrollBarVisibility=ScrollBarVisibility.Auto,Content=Column(Text("Protection des données",23,bold:true),Text("Sauvegardes SQLite · les images privées annexes ne sont pas incluses. Restauration depuis les paramètres en mode maintenance.",12,"#A8B9CA"),Card(Text("Historique des sauvegardes",18,bold:true),History,Row(Button("Créer une sauvegarde vérifiée",()=>Run(()=>{model.Store.CreateManualBackup();Refresh();}),true),Button("Protéger / déprotéger",()=>Run(ToggleProtection)),Button("Vérifier maintenant",()=>Run(Verify)))),Card(Text("Aperçu de rétention · aucune suppression",18,bold:true),Text("Les sauvegardes protégées, récentes, non vérifiées et les plus récentes conservées sont exclues.",12,"#A8B9CA"),Text("Nombre minimal à conserver"),Keep,Text("Âge minimal en jours"),Age,Row(Button("Calculer l’aperçu",()=>Run(ShowPreview)),Button("Mémoriser ces règles d’aperçu",()=>Run(SavePolicy))),Preview,Text("Nettoyage automatique désactivé. Mémoriser ces règles n’autorise aucune suppression.",12,"#FFD873")),Button("Retour aux paramètres",()=>{var tools=new ToolsView(model,owner);tools.Navigate("Paramètres");owner.OpenPage("Paramètres",tools,false,1100,850);}))};Refresh();
    }
    internal void Refresh()=>History.ItemsSource=model.Store.BackupHistory().Select(x=>new Entry(x,x.Utc.ToLocalTime().ToString("dd/MM/yyyy HH:mm"),x.Reason,$"{x.Bytes/1048576d:N1} Mio",$"{x.Version} · v{x.Schema?.ToString()??"?"}",x.Integrity,x.Protected?"Protégée":"Non protégée")).ToArray();
    private Store.RetentionPreviewPolicy Policy()=>new((int)Integer(Keep.Text,"Nombre",1,365),(int)Integer(Age.Text,"Âge",1,36500));
    internal void ShowPreview(){var entries=model.Store.PreviewBackupRetention(Policy());Preview.Text=$"{entries.Length} sauvegarde(s) éligible(s) dans cet aperçu · {entries.Sum(x=>x.Bytes)/1048576d:N1} Mio\n"+string.Join("\n",entries.Select(x=>x.Name))+"\nAucun fichier supprimé.";}
    private void SavePolicy(){var policy=Policy();ShowPreview();if(Ui.Message(owner,"Mémoriser ces règles pour les aperçus ? Le nettoyage reste désactivé.","Règles d’aperçu",MessageBoxButton.YesNo)!=MessageBoxResult.Yes)return;model.Store.SaveRetentionPreviewPolicy(policy with{PreviewConsentUtc=DateTimeOffset.UtcNow});}
    private void ToggleProtection(){if(History.SelectedItem is not Entry row)return;if(row.Source.Protected&&Ui.Message(owner,"Retirer la protection individuelle ? Le fichier reste conservé et aucune suppression automatique n’est activée.","Protection",MessageBoxButton.YesNo)!=MessageBoxResult.Yes)return;model.Store.ProtectBackup(row.Source.File,!row.Source.Protected);Refresh();}
    private void Verify(){if(History.SelectedItem is not Entry row)return;var result=Store.VerifyDatabase(row.Source.File);Preview.Text=$"Intégrité et références vérifiées maintenant · schéma v{result.SchemaVersion}\nSHA-256 : {result.Sha256}";}
    private void Run(Action action){try{action();}catch(Exception e){Ui.Message(owner,e.Message,"Sauvegardes");}}
}
public partial class ToolsView
{
    private void BackupManager()=>((OverlayWindow)HostWindow).OpenPage("Sauvegardes",new BackupManagementView((OverlayWindow)HostWindow,model),false,1100,850);
}
