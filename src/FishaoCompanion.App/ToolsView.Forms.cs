using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using FishaoCompanion.Core;
using FishaoCompanion.Infrastructure;
using Microsoft.Win32;
using static FishaoCompanion.App.Ui;

namespace FishaoCompanion.App;
public partial class ToolsView
{
    private ComboBox FishSelector(){var c=new ComboBox{ItemsSource=model.Fish.OrderBy(f=>f.Name).ToArray(),DisplayMemberPath="Name",SelectedValuePath="Id",MinWidth=200};c.SelectedIndex=c.Items.Count>0?0:-1;return c;}
    private void CaptureForm()
    {
        if(model.Fish.Length==0){model.Status="Importez d'abord un catalogue dans Paramètres.";Navigate("Paramètres");return;}
        var fish=FishSelector();var filter=Input();filter.ToolTip="Filtrer la liste des poissons";filter.TextChanged+=(_,_)=>{fish.ItemsSource=Search.Find(model.Fish,filter.Text).OrderBy(f=>f.Name).ToArray();fish.SelectedIndex=fish.Items.Count>0?0:-1;};
        var variant=Select(["Normale","Shiny","Inconnue"]);var size=Input();var area=Select(new[]{"Non renseignée"}.Concat(model.Areas.Select(a=>a.Name)));var bait=Input(model.Store.Get("last-bait",""));var cost=Input("0");var xp=Input();var seconds=Input("0");
        var panel=Column(Text("Saisie manuelle · aucun accès au client",12,"#64DED4"),Text("Rechercher une espèce"),filter,Text("Espèce"),fish,Text("Variante"),variant,Text("Taille en cm (facultative)"),size,Text("Zone déclarée"),area,Text("Appât déclaré"),bait,Text("Coût total de cette tentative en FB"),cost,Text("XP connue (facultative)"),xp,Text("Durée totale en secondes (0 = inconnue)"),seconds);
        var dialog=Dialog(this,"Enregistrer une capture",panel);
        panel.Children.Add(Button("Enregistrer la capture",()=>Safe(()=>{
            if(fish.SelectedItem is not Fish f)throw new ArgumentException("Sélectionnez une espèce.");
            double? cm=string.IsNullOrWhiteSpace(size.Text)?null:(double)Number(size.Text,"Taille",.01m,100000);
            long costs=Integer(cost.Text,"Coût");int? experience=string.IsNullOrWhiteSpace(xp.Text)?null:(int)Integer(xp.Text,"XP",0,int.MaxValue);double duration=(double)Number(seconds.Text,"Durée",0,1000000);
            if(cm!=null&&(cm<f.MinCm||cm>f.MaxCm)&&!Confirm("La taille est hors de la plage importée. Conserver explicitement cette mesure manuelle ?"))return;
            model.StartSession();var v=variant.SelectedIndex==1?Variant.Shiny:variant.SelectedIndex==2?Variant.Unknown:Variant.Normal;
            var item=new Catch(Guid.NewGuid().ToString(),model.CurrentSession!.Id,f.Id,v,cm,area.SelectedItem!.ToString()!,bait.Text.Trim(),DateTimeOffset.UtcNow,model.Latest(f.Id,v)?.Value,costs,experience);
            model.Store.AddCatch(item,new(Guid.NewGuid().ToString(),item.SessionId,item.Area,item.Bait,true,costs,1,duration,item.Utc,item.Id));model.Store.Set("last-bait",bait.Text.Trim());model.Reload();dialog.Close();model.Status="Capture enregistrée et ajoutée à l'inventaire déclaré.";Navigate(page);
        }),true));panel.Children.Add(Button("Annuler",()=>dialog.Close()));dialog.ShowDialog();
    }
    private void Failure()
    {
        var area=Select(new[]{"Non renseignée"}.Concat(model.Areas.Select(a=>a.Name)));var bait=Input(model.Store.Get("last-bait",""));var cost=Input("0");var energy=Input("1");var duration=Input("0");
        var panel=Column(Text("Une tentative sans capture est une observation distincte."),Text("Zone"),area,Text("Appât"),bait,Text("Coût total (FB)"),cost,Text("Énergie consommée (0 en tournoi si applicable)"),energy,Text("Durée en secondes (0 = inconnue)"),duration);var dialog=Dialog(this,"Enregistrer un échec",panel);
        panel.Children.Add(Button("Enregistrer",()=>Safe(()=>{long c=Integer(cost.Text,"Coût");int e=(int)Integer(energy.Text,"Énergie",0,100000);double sec=(double)Number(duration.Text,"Durée",0,1000000);model.StartSession();model.Store.AddFailure(new(Guid.NewGuid().ToString(),model.CurrentSession!.Id,area.SelectedItem!.ToString()!,bait.Text,false,c,e,sec,DateTimeOffset.UtcNow));model.Reload();dialog.Close();Navigate(page);}),true));dialog.ShowDialog();
    }
    private void SaleForm(string id)
    {
        var item=model.Catches.Single(c=>c.Id==id);var value=Input();var kind=Select(["Vente manuelle","Échange","Utilisation","Correction d'inventaire"]);
        var panel=Column(Text(model.Name(item.FishId),22,bold:true),Text("Revenu effectivement reçu (FB, 0 si aucun)"),value,Text("Motif de sortie"),kind,Text("Cette action modifie seulement votre registre personnel. Aucun ordre n'est envoyé au jeu.",12,"#A8B9CA"));var dialog=Dialog(this,"Déclarer une sortie",panel);
        panel.Children.Add(Button("Confirmer la sortie du registre",()=>Safe(()=>{long revenue=Integer(value.Text,"Revenu");if(!Confirm($"Sortir ce poisson de l'inventaire déclaré et enregistrer {revenue:N0} FB encaissés ?"))return;model.Store.DisposeCatch(id,revenue,kind.SelectedItem!.ToString()!);model.Reload();dialog.Close();Navigate("Inventaire");}),true));dialog.ShowDialog();
    }
    private void SimulationForm()
    {
        string[] labels=["Nombre de lancers","Taux de réussite saisi (%)","Valeur moyenne d'une capture (FB)","XP moyenne par capture","Appât par lancer (FB)","Usure canne par lancer (FB)","Énergie par lancer (FB)","Booster amorti par lancer (FB)","Radar amorti par lancer (FB)","Frais fixes de session (FB)","Durée de session (minutes)","Fishcoins dépensés (séparés)"];
        var fields=labels.Select((_,i)=>Input(i==0?"100":i==10?"60":"0")).ToArray();var panel=Column(Text("Toutes les hypothèses ci-dessous sont saisies manuellement. Aucun taux n'est déduit de la rareté. Les résultats ne sont pas des prévisions garanties.",13,"#FFD873"));
        for(int i=0;i<labels.Length;i++){panel.Children.Add(Text(labels[i]));panel.Children.Add(fields[i]);}
        var results=new StackPanel();var dialog=Dialog(this,"Simulateur de session",panel,600);
        panel.Children.Add(Button("Calculer et ajouter à la comparaison",()=>Safe(()=>{
            double[] v=fields.Select((f,i)=>(double)Number(f.Text,labels[i],0,1000000000)).ToArray();int casts=(int)Integer(fields[0].Text,labels[0],1,1000000);var result=Simulator.Calculate(new(casts,v[1]/100,v[2],v[3],v[4],v[5],v[6],v[7],v[8],v[9],v[10],v[11]));
            results.Children.Add(Card(Text($"Scénario {results.Children.Count+1}",19,bold:true),Text($"{casts} lancers · réussite saisie {v[1]:N1} % · {v[10]} minutes",12,"#A8B9CA"),Text($"Captures attendues : {result.Captures:N1}\nRevenu brut : {result.Gross:N1} FB\nCoûts : {result.Costs:N1} FB\nBénéfice net : {result.Net:N1} FB\nNet par heure : {result.PerHour:N1} FB\nNet par énergie (hypothèse 1/lancer) : {result.PerEnergy:N2} FB\nXP : {result.Xp:N1}\nSeuil de réussite : {(result.BreakEvenRate is double rate?$"{rate*100:N1} %":"non défini")}\nFishcoins : {result.Fishcoins:N0}, non convertis",14,"#64DED4"),Text("Incertitude non quantifiée : aucune distribution vérifiée n'est disponible.",12,"#A8B9CA")));
        }),true));panel.Children.Add(results);dialog.ShowDialog();
    }
    private void AlertForm()
    {
        var fish=FishSelector();var variant=Select(["Normale","Shiny"]);var above=Select(["Supérieur ou égal","Inférieur ou égal"]);var threshold=Input();var body=Column(Text("Espèce"),fish,Text("Variante"),variant,Text("Condition"),above,Text("Seuil Fishbucks"),threshold);var dialog=Dialog(this,"Créer une alerte locale",body);
        body.Children.Add(Button("Enregistrer",()=>Safe(()=>{if(fish.SelectedItem is not Fish f)throw new ArgumentException("Choisissez un poisson.");model.Store.SaveAlert(new(Guid.NewGuid().ToString(),f.Id,variant.SelectedIndex==1?Variant.Shiny:Variant.Normal,Integer(threshold.Text,"Seuil"),above.SelectedIndex==0));model.Reload();dialog.Close();Navigate("Alertes");}),true));dialog.ShowDialog();
    }
    private string? SavePath(string title,string filter,string filename){var d=new SaveFileDialog{Title=title,Filter=filter,FileName=filename,AddExtension=true};return d.ShowDialog(HostWindow)==true?d.FileName:null;}
    private string? OpenPath(string title,string filter){var d=new OpenFileDialog{Title=title,Filter=filter,CheckFileExists=true};return d.ShowDialog(HostWindow)==true?d.FileName:null;}
    private void ExportReference()=>Safe(()=>{var path=SavePath("Exporter le référentiel","JSON|*.json","fishao-referentiel.json");if(path!=null){Exchange.ExportJson(model.Store,path);model.Status="Référentiel exporté : "+path;}});
    private void ExportPrices()=>Safe(()=>{var path=SavePath("Exporter les observations réelles","CSV|*.csv","fishao-prix.csv");if(path!=null){Exchange.ExportCsv(model.Prices,path);model.Status="Historique exporté : "+path;}});
    private void ExportPersonal()=>Safe(()=>{var path=SavePath("Exporter les données personnelles","JSON|*.json","fishao-personnel.json");if(path!=null){File.WriteAllText(path,JsonSerializer.Serialize(model.Store.ExportPersonal(),Store.Json));model.Status="Données personnelles exportées.";}});
    private void Import()=>Safe(()=>{
        var path=OpenPath("Importer des données FISHAO.net","Données compatibles|*.json;*.csv;*.html;*.htm");if(path==null)return;
        DataBundle bundle;string ext=System.IO.Path.GetExtension(path).ToLowerInvariant();
        if(ext==".json")bundle=Exchange.ReadJson(path);
        else if(ext==".csv")bundle=new(1,[],[],[],Exchange.ReadCsv(path));
        else {
            var body=Column(Text("Type de page publique enregistrée"),Text("Pour un catalogue complet, cliquez « Show all » sur le wiki puis enregistrez la page affichée. Aucune permission d'OCR en jeu n'en découle.",12,"#A8B9CA"));var type=Select(["Catalogue de poissons","Marché","Zones","Équipements / appâts"]);body.Children.Add(type);
            var observed=Input(DateTimeOffset.UtcNow.ToString("O"));body.Children.Add(Text("Pour le marché : date/heure réelle de récupération (ISO 8601, UTC). Ne pas attribuer la date du jour à une ancienne page."));body.Children.Add(observed);
            var dialog=Dialog(this,"Importer une page HTML",body);body.Children.Add(Button("Valider le type et la date",()=>Safe(()=>{if(type.SelectedIndex==1&&!DateTimeOffset.TryParse(observed.Text,out _))throw new ArgumentException("Horodatage invalide.");dialog.DialogResult=true;}),true));if(dialog.ShowDialog()!=true)return;
            string html=File.ReadAllText(path);if(html.Length>15_000_000)throw new InvalidDataException("Page trop volumineuse.");
            bundle=type.SelectedIndex switch{0=>new(1,WikiParser.Fish(html),[],[],[]),1=>WikiParser.Combine([],WikiParser.Market(html,DateTimeOffset.Parse(observed.Text)),[],[],model.Fish),2=>new(1,[],WikiParser.Areas(html),[],[]),_=>new(1,[],[],WikiParser.Gear(html),[])};
        }
        model.Store.Validate(bundle);if(!Confirm($"Importer {bundle.Fish.Length} poissons, {bundle.Areas.Length} zones, {bundle.Gear.Length} équipements/appâts et {bundle.Prices.Length} prix ? Les données existantes sont conservées ; les corrections de prix sont journalisées."))return;
        model.Store.Backup();model.Store.Import(bundle);model.Reload();Navigate(page);model.Status="Import validé et enregistré sans suppression des anciennes données.";
    });
    private void Backup()=>Safe(()=>{var path=SavePath("Sauvegarder SQLite (fichiers annexes non inclus)","Base SQLite|*.db",$"fishao-{DateTime.Now:yyyyMMdd-HHmmss}.db");if(path!=null){model.Store.Backup(path);model.Status="Base SQLite sauvegardée et vérifiée · fichiers annexes non inclus : "+path;}});
    private void Restore()=>Safe(()=>{if(model.Busy)throw new InvalidOperationException("Attendez ou annulez la synchronisation avant de restaurer.");((OverlayWindow)HostWindow).RequireRestoreMaintenance();var path=OpenPath("Restaurer SQLite","Base SQLite|*.db");if(path!=null&&Confirm("Remplacer la base SQLite actuelle par cette sauvegarde ? Paramètres et calibrations présents seront remplacés. Les images annexes ne sont pas incluses. Une copie de sécurité vérifiée sera conservée.")){model.Store.Restore(path);((OverlayWindow)HostWindow).FinishMaintenanceRestore();}});
    private void ExportSettings()=>Safe(()=>{var path=SavePath("Exporter les paramètres","JSON|*.json","fishao-parametres.json");if(path!=null)File.WriteAllText(path,JsonSerializer.Serialize(new SettingsExport(1,model.Profile,model.Store.Get("backup-retention",14),model.Store.Get("personal-goals","")),Store.Json));});
    private void ImportSettings()=>Safe(()=>{var path=OpenPath("Importer les paramètres","JSON|*.json");if(path==null)return;var settings=JsonSerializer.Deserialize<SettingsExport>(File.ReadAllText(path),Store.Json)??throw new InvalidDataException("Paramètres invalides.");if(settings.Version!=1||settings.Profile.Level<1||settings.Retention is <1 or >365)throw new InvalidDataException("Paramètres hors limites.");if(!string.IsNullOrWhiteSpace(settings.Profile.ServerTimeZone))TimeZoneInfo.FindSystemTimeZoneById(settings.Profile.ServerTimeZone);if(!Confirm("Remplacer le profil et les préférences par ce fichier ? Les captures et historiques sont conservés."))return;model.SaveProfile(settings.Profile);model.Store.Set("backup-retention",settings.Retention);model.Store.Set("personal-goals",settings.Notes);model.Reload();Navigate(page);});
    private async Task ManualOcr()
    {
        using var operation=model.BeginDataOperation();
        var path=OpenPath("Sélectionner une image autorisée","Image|*.png;*.jpg;*.jpeg;*.bmp");if(path==null)return;
        try {
            model.Status="OCR local de l'image fournie…";
            var result=await ImageOcr.Recognize(path);
            var text=Input(result);text.AcceptsReturn=true;text.Height=220;
            var panel=Column(Text("Reconnaissance sur image manuelle uniquement",18,bold:true),Text("Résultat brut à vérifier. Aucun score de fiabilité calibré n'est annoncé. Aucun enregistrement automatique de capture.",13,"#FFD873"),text);
            var matches=new StackPanel();panel.Children.Add(Button("Chercher les espèces dans le texte",()=>{matches.Children.Clear();var found=model.Fish.Where(f=>Search.Normalize(text.Text).Contains(Search.Normalize(f.Name))).ToArray();foreach(var f in found)matches.Children.Add(Text(f.Name,16,"#64DED4"));if(found.Length==0)matches.Children.Add(Text("Aucune correspondance exacte : corrigez le texte puis saisissez manuellement la capture."));}));panel.Children.Add(matches);
            var dialog=Dialog(this,"Résultat OCR local à valider",panel,650);panel.Children.Add(Button("Saisir manuellement une capture",()=>{dialog.Close();CaptureForm();},true));dialog.ShowDialog();model.Status="OCR terminé. Image non conservée par l'application.";
        }catch(Exception ex){model.Status="OCR indisponible : "+ex.Message;Ui.Message(this,model.Status,"OCR local",MessageBoxButton.OK,MessageBoxImage.Information);}
    }
    private record SettingsExport(int Version,Profile Profile,int Retention,string Notes);
}
