using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using FishaoCompanion.Core;
using FishaoCompanion.Infrastructure;
namespace FishaoCompanion.App;
public partial class App
{
    private async Task EscapedConsolidationChecks(string[] args)
    {
        ShutdownMode=ShutdownMode.OnExplicitShutdown;
        string report=Path.GetFullPath(args[Array.IndexOf(args,"--report")+1]);Directory.CreateDirectory(Path.GetDirectoryName(report)!);OverlayWindow? overlay=null;
        try{
            var store=new Store(Path.Combine(Environment.CurrentDirectory,".tools","escaped160-ui-"+Guid.NewGuid().ToString("N")));
            var seed=Exchange.ReadJson(Path.Combine(AppContext.BaseDirectory,"assets","seed.json"));store.Import(seed with{Prices=[]});
            var now=DateTimeOffset.UtcNow;var fish=seed.Fish.First();store.SaveSession(new("fixture",now));
            store.Import(new(1,[],[],[],Enumerable.Range(0,3).Select(i=>new Price(fish.Id,Variant.Normal,DateOnly.FromDateTime(now.AddDays(-i).UtcDateTime),100-i*10,null,now.AddDays(-i),fish.Source)).ToArray()));
            store.AddCatch(new("fixture","fixture",fish.Id,Variant.Normal,20,"Fixture","Fixture",now,100,0,null,Origin:"Ocr"),new("fixture-attempt","fixture","Fixture","Fixture",true,0,0,0,now,"fixture",CostKnown:false));
            using var model=new Workspace(store);overlay=new OverlayWindow(model,false);MainWindow=overlay;overlay.Show();
            var checks=await overlay.CheckEscapedConsolidation(Path.GetDirectoryName(report)!);
            File.WriteAllText(report,JsonSerializer.Serialize(new{Success=true,Version=AppVersion.Display,Services=false,GameInput=false,SyntheticOnly=true,Checks=checks},Store.Json));overlay.Close();Shutdown();
        }catch(Exception e){File.WriteAllText(report,JsonSerializer.Serialize(new{Success=false,Error=e.ToString()},Store.Json));overlay?.Close();Shutdown(1);}
    }
}
public partial class OverlayWindow
{
    internal async Task<string[]> CheckEscapedConsolidation(string output)
    {
        var checks=new List<string>();void Check(bool valid,string label){if(!valid)throw new InvalidOperationException(label);checks.Add(label);}
        async Task Idle()=>await Dispatcher.InvokeAsync(()=>{},DispatcherPriority.ApplicationIdle);
        void Capture(string name){UpdateLayout();var bitmap=new RenderTargetBitmap((int)ActualWidth,(int)ActualHeight,96,96,PixelFormats.Pbgra32);bitmap.Render(this);var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(bitmap));using var file=File.Create(Path.Combine(output,name+".png"));png.Save(file);}
        Check(!LiveServicesStarted,"Services et entrées de jeu désactivés");
        Check(AppVersion.Display=="v1.0.61","Version 1.0.61");
        var view=new InventoryView(this,model);OpenPage("Inventaire",view,false,1000,900);await Idle();view.ToggleDetails(view.GroupedRows.First());await Idle();
        var texts=Descendants(view).OfType<TextBlock>().Select(x=>x.Text).ToArray();
        foreach(string label in new[]{"Minimum","Moyenne","Maximum","Écart au max.","Valeur du stock","Historique des prix"})Check(texts.Contains(label),"Fiche visuelle conservée : "+label);
        Check(!texts.Any(x=>x.Contains("Tailles connues")||x.Contains("Dernière observation")||x.Contains("Couverture complète")),"Paragraphes techniques retirés conservés");
        Check(Descendants(view).OfType<PriceHistoryChart>().Count()==1,"Graphique existant unique");
        Check(Descendants(view).OfType<ScrollViewer>().Any(x=>x.MaxHeight==350),"Défilement compact de la fiche conservé");Capture("inventory-160");
        var blank=new DiagnosticsView(this,model);Check(blank.Entries.Single(x=>x.Service=="Échec enregistré").State=="Non vérifié","Pas de faux enregistrement au démarrage");
        var now=DateTimeOffset.UtcNow;FailureDiagnostics.Read(now,true,true,false);
        var partial=new DiagnosticsView(this,model);
        Check(partial.Entries.Single(x=>x.Service=="Échec · panneau détecté").State=="Oui"&&partial.Entries.Single(x=>x.Service=="Échec · titre reconnu").State=="Oui"&&partial.Entries.Single(x=>x.Service=="Échec · explication reconnue").State=="Non","Étapes de reconnaissance indépendantes");
        var beforeSettings=model.Store.Read<Catch>("Catches").Length;var lastWrite=File.GetLastWriteTimeUtc(model.Store.DatabasePath);
        for(int i=0;i<100;i++)FailureDiagnostics.Read(now,true,true,true);
        _=new DiagnosticsView(this,model);
        Check(File.GetLastWriteTimeUtc(model.Store.DatabasePath)==lastWrite,"Actualisations diagnostiques sans écriture SQLite");
        string id=Guid.NewGuid().ToString("N");FailureDiagnostics.Record(now,model.Store.RecordEscapedResult(id,now,"fixture","THE FISH ESCAPED!","isolated"));
        var saved=new DiagnosticsView(this,model);Check(saved.Entries.Single(x=>x.Service=="Échec enregistré").State=="Oui"&&saved.Entries.Single(x=>x.Service=="Échec déjà enregistré").State=="Non","Diagnostic d’un enregistrement effectif");
        FailureDiagnostics.Record(now,model.Store.RecordEscapedResult(id,now,"fixture","THE FISH ESCAPED!","isolated"));
        var duplicate=new DiagnosticsView(this,model);Check(duplicate.Entries.Single(x=>x.Service=="Échec déjà enregistré").State=="Oui"&&duplicate.Entries.Single(x=>x.Service=="Échec enregistré").State=="Non","Diagnostic du doublon retourné par Store");
        Check(duplicate.Entries.Single(x=>x.Service=="Demande de fermeture simulée").State=="Non demandée","Enregistrement distinct de la fermeture");
        var gate=new EscapedResultGate();EscapedReading Read(int ms)=>new("test",now.AddMilliseconds(ms),"THE FISH ESCAPED!",true,true,true);gate.Observe(Read(0));string accepted=gate.Observe(Read(10))!;int sends=0;
        bool Emit(string _){sends++;return true;}
        if(gate.TryEscape(accepted,Read(10),Read(20),now.AddMilliseconds(25),true,Emit))FailureDiagnostics.Simulated(now);
        Check(!gate.TryEscape(accepted,Read(10),Read(30),now.AddMilliseconds(35),true,Emit)&&sends==1,"Une seule demande au transport simulé");
        var simulated=new DiagnosticsView(this,model);Check(simulated.Entries.Single(x=>x.Service=="Demande de fermeture simulée").State=="Simulation uniquement"&&simulated.Entries.Single(x=>x.Service=="Fermeture native des échecs").State=="Indisponible","Simulation et absence de fermeture native distinctes");
        Check(model.Store.Read<Catch>("Catches").Length==beforeSettings&&model.Store.Read<Sale>("Sales").Length==0,"Aucune capture ou vente créée par l’échec");
        Check(!simulated.ExportJson().Contains(model.Store.Root),"Export diagnostique sans chemin privé");
        OpenPage("Diagnostics",simulated,false,1000,1000);await Idle();Capture("diagnostics-160");return checks.ToArray();
    }
}

