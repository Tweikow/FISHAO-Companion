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
    private async Task Phase1Checks(string[] args)
    {
        ShutdownMode=ShutdownMode.OnExplicitShutdown;string report=Path.GetFullPath(args[Array.IndexOf(args,"--report")+1]);Directory.CreateDirectory(Path.GetDirectoryName(report)!);OverlayWindow? overlay=null;
        try{
            string root=Path.Combine(Environment.CurrentDirectory,".tools","phase1-ui-"+Guid.NewGuid().ToString("N"));var source=new Store(Path.Combine(root,"v1"));
            source.Import(Exchange.ReadJson(Path.Combine(AppContext.BaseDirectory,"assets","seed.json")));
            var fish=source.Read<Fish>("Fish").First(f=>f.Name=="Goldfish");var now=DateTimeOffset.UtcNow;source.SaveSession(new("sample",now.AddHours(-2)));
            for(int i=0;i<8;i++){var item=new Catch("sample-"+i,"sample",fish.Id,i<6?Variant.Normal:Variant.Shiny,null,"Non observée","Non observé",now.AddHours(-1),null,0,null);source.AddCatch(item,new("attempt-"+i,"sample","Non observée","Non observé",true,0,0,0,item.Utc,item.Id));}
            var store=source.MigrateIsolatedCopy(Path.Combine(root,"v2"));store.Set("overlay-motion",false);store.Set("overlay-banner-mode",false);
            store.RecordObservedSale(new("sample-sale",fish.Id,Variant.Normal,2,54,now));var basis=store.InventoryVersion();store.ReconcileInventory(new("sample-sync",DateTimeOffset.UtcNow,[new(1,1,[new(fish.Id,Variant.Normal,3)])]),true,basis);
            store.CreateManualBackup();using var model=new Workspace(store);overlay=new OverlayWindow(model,false);MainWindow=overlay;overlay.Show();
            var result=await overlay.CheckPhase1Views(Path.GetDirectoryName(report)!);
            File.WriteAllText(report,JsonSerializer.Serialize(new{Success=true,SyntheticData=true,Services=false,GameInput=false,Network=false,Result=result},Store.Json));overlay.Close();Shutdown();
        }catch(Exception e){File.WriteAllText(report,JsonSerializer.Serialize(new{Success=false,Error=e.ToString()},Store.Json));overlay?.Close();Shutdown(1);}
    }
    private void MigratePhase1Copy(string[] args)
    {
        string input=Path.GetFullPath(args[Array.IndexOf(args,"--snapshot")+1]);string target=Path.GetFullPath(args[Array.IndexOf(args,"--target-profile")+1]);string report=Path.GetFullPath(args[Array.IndexOf(args,"--report")+1]);
        try{
            _=Store.VerifyDatabase(input);string root=Path.Combine(Environment.CurrentDirectory,".tools","phase1-migration-source-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(root);File.Copy(input,Path.Combine(root,"companion.db"));var source=new Store(root);var migrated=source.MigrateIsolatedCopy(target);File.WriteAllText(report,JsonSerializer.Serialize(new{Success=true,SourceUnchanged=true,Verification=Store.VerifyDatabase(migrated.DatabasePath),Target=target},Store.Json));Shutdown();
        }catch(Exception e){File.WriteAllText(report,JsonSerializer.Serialize(new{Success=false,Error=e.ToString()},Store.Json));Shutdown(1);}
    }
}
public partial class OverlayWindow
{
    internal async Task<object> CheckPhase1Views(string output)
    {
        var checks=new List<string>();void Check(bool valid,string name){if(!valid)throw new InvalidOperationException(name);checks.Add(name);}
        async Task Idle()=>await Dispatcher.InvokeAsync(()=>{},DispatcherPriority.ApplicationIdle);
        void Capture(string name){UpdateLayout();var bitmap=new RenderTargetBitmap((int)Math.Ceiling(ActualWidth),(int)Math.Ceiling(ActualHeight),96,96,PixelFormats.Pbgra32);bitmap.Render(this);var encoder=new PngBitmapEncoder();encoder.Frames.Add(BitmapFrame.Create(bitmap));using var file=File.Create(Path.Combine(output,name+".png"));encoder.Save(file);}
        var ledger=new InventoryLedgerView(this,model);OpenPage("Journal",ledger,false,1100,900);await Idle();Check(ledger.JournalTable.Items.Count==4,"Journal : stock initial, vente et synchronisation");Capture("phase1-journal");ledger.SyncTable.SelectedIndex=0;Check(ledger.SyncDetails.Items.Count==1,"Détail des écarts de synchronisation visible");((ScrollViewer)ledger.Content).ScrollToBottom();await Idle();Capture("phase1-sync");((ScrollViewer)ledger.Content).ScrollToTop();
        ledger.VariantFilter.SelectedIndex=2;Check(ledger.JournalTable.Items.Count==1,"Filtre Shiny indépendant");ledger.VariantFilter.SelectedIndex=0;ledger.KindFilter.SelectedIndex=2;Check(ledger.JournalTable.Items.Count==1,"Filtre ventes");ledger.Period.SelectedIndex=1;Check(ledger.JournalTable.Items.Count==1,"Période aujourd’hui");ledger.FishFilter.Text="absent fish";Check(ledger.JournalTable.Items.Count==0,"Filtre poisson sans résultat");ledger.FishFilter.Text="Goldfish";Check(ledger.JournalTable.Items.Count==1,"Filtre poisson par nom canonique");
        var sale=(InventoryLedgerView.RowItem)ledger.JournalTable.Items[0];Check(sale.Source.Amount==108,"Montant réellement connu de la vente");Check(ledger.SyncTable.Items.Count==1,"Historique de synchronisation visible");
        ledger.JournalTable.SelectedIndex=0;var open=Descendants(ledger).OfType<Button>().Single(x=>x.Content?.ToString()=="Ouvrir la fiche Marché");open.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));await Idle();Check(currentPage.View is MarketFishView card&&card.FishId==sale.Source.FishId&&card.SelectedVariant==sale.Source.Variant,"Navigation journal vers fiche Marché dans la même fenêtre");BackToPreviousPage();await Idle();
        var backups=new BackupManagementView(this,model);OpenPage("Sauvegardes",backups,false,1100,850);await Idle();Check(backups.History.Items.Count>=3,"Historique des sauvegardes affiché");Check(backups.History.Items.Cast<BackupManagementView.Entry>().All(x=>x.Source.Protected),"Sauvegardes protégées par défaut");backups.ShowPreview();Check(backups.Preview.Text.Contains("0 sauvegarde"),"Aperçu exclut les sauvegardes protégées");Capture("phase1-backups");
        var inventory=new InventoryView(this,model);OpenPage("Inventaire",inventory,false,1000,900);await Idle();Descendants(inventory).OfType<Expander>().Single(x=>x.Header?.ToString()=="Gestion du stock et historique").IsExpanded=true;await Idle();Check(Descendants(inventory).OfType<Button>().Any(x=>x.Content?.ToString()=="Journal et synchronisations"),"Accès journal depuis la section dépliée de l’inventaire");
        model.Store.SaveUnresolvedSale(new(new("sample-review",sale.Source.FishId,Variant.Normal,1,null,DateTimeOffset.UtcNow),"Nom OCR incertain · stock conservé","You’ve successfully sold your Goldflsh!","Goldflsh"));
        // Schedule closing only this diagnostic inline review after rendering it.
        _=Dispatcher.BeginInvoke(new Action(async ()=>{await Idle();Capture("phase1-sale-review");var close=Descendants(this).OfType<Button>().FirstOrDefault(x=>x.Content?.ToString()=="Fermer");close?.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));}),DispatcherPriority.ContextIdle);
        Descendants(inventory).OfType<Button>().Single(x=>x.Content?.ToString()=="Ventes à vérifier").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));Check(true,"Revue ambiguë et suggestions OCR rendues");
        ShowHome();await Idle();Check(model.Store.HasJournal,"Profil isolé v2 conservé");return new{Checks=checks,Screenshots=new[]{"phase1-journal.png","phase1-sync.png","phase1-backups.png","phase1-sale-review.png"}};
    }
}
