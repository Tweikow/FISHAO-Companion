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
    private async Task Phase4Checks(string[] args)
    {
        ShutdownMode=ShutdownMode.OnExplicitShutdown;string report=Path.GetFullPath(args[Array.IndexOf(args,"--report")+1]);Directory.CreateDirectory(Path.GetDirectoryName(report)!);OverlayWindow? overlay=null;
        try{
            var results=new List<object>();string root=Path.Combine(Environment.CurrentDirectory,".tools","phase4-ui-"+Guid.NewGuid().ToString("N"));var source=new Store(Path.Combine(root,"v1"));var seed=Exchange.ReadJson(Path.Combine(AppContext.BaseDirectory,"assets","seed.json"));source.Import(seed with{Prices=[]});var now=DateTimeOffset.UtcNow;var fish=seed.Fish.Take(4).ToArray();source.SaveSession(new("fixture",now));
            foreach(var f in fish)foreach(var variant in new[]{Variant.Normal,Variant.Shiny}){source.Import(new(1,fish,[],[],Enumerable.Range(0,3).Select(i=>new Price(f.Id,variant,DateOnly.FromDateTime(now.AddDays(-i).UtcDateTime),i==2?100:i==1?80:variant==Variant.Shiny?90:95,null,now.AddDays(-i),f.Source)).ToArray()));for(int i=0;i<8;i++){string id=$"{f.Id}-{variant}-{i}";source.AddCatch(new(id,"fixture",f.Id,variant,20,"Fixture","Fixture",now,95,0,null,Origin:"Ocr"),new("attempt/"+id,"fixture","Fixture","Fixture",true,0,0,0,now,id,CostKnown:false));}}
            foreach(bool v2 in new[]{false,true}){var store=v2?source.MigrateIsolatedCopy(Path.Combine(root,"v2")):source;store.Set("overlay-motion",false);store.Set("profile",new Profile(40));store.Set("player-level-observation",new LevelObservation(40,72,now));store.CreateManualBackup();using var model=new Workspace(store);overlay=new OverlayWindow(model,false);MainWindow=overlay;overlay.Show();await Dispatcher.InvokeAsync(()=>{},DispatcherPriority.ApplicationIdle);results.Add(await overlay.CheckPhase4Views(Path.GetDirectoryName(report)!,v2?"v2":"v1"));overlay.Close();}
            File.WriteAllText(report,JsonSerializer.Serialize(new{Success=true,SyntheticData=true,Services=false,GameInput=false,Results=results},Store.Json));Shutdown();
        }catch(Exception e){File.WriteAllText(report,JsonSerializer.Serialize(new{Success=false,Error=e.ToString()},Store.Json));overlay?.Close();Shutdown(1);}
    }
}
public partial class OverlayWindow
{
    internal async Task<object> CheckPhase4Views(string output,string profile)
    {
        var checks=new List<string>();void Check(bool valid,string name){if(!valid)throw new InvalidOperationException(name);checks.Add(name);}async Task Idle()=>await Dispatcher.InvokeAsync(()=>{},DispatcherPriority.ApplicationIdle);
        void Capture(string name,double dpi=96){UpdateLayout();var bitmap=new RenderTargetBitmap((int)Math.Ceiling(ActualWidth*dpi/96),(int)Math.Ceiling(ActualHeight*dpi/96),dpi,dpi,PixelFormats.Pbgra32);bitmap.Render(this);var encoder=new PngBitmapEncoder();encoder.Frames.Add(BitmapFrame.Create(bitmap));using var file=File.Create(Path.Combine(output,$"{profile}-{name}.png"));encoder.Save(file);}
        Check(!LiveServicesStarted,"Services réels désactivés");Check(AppVersion.Format(new(1,0,56,0))=="v1.0.56"&&AppVersion.Format(new(1,0,57,2))=="v1.0.57.2","Format de version dynamique");
        ShowHome();navigationSizing=true;SetDisplayBounds(900,170,CurrentWorkArea.Left+10,CurrentWorkArea.Top+10);compactNavigationHeight=170;navigationSizing=false;ApplyNavigationLayout();SetNavigationExpanded(false);await Idle();Capture("home-collapsed");SetNavigationExpanded(true);await Idle();Capture("home-expanded");Check(NavigationExpanded,"Accueil dépliable conservé");
        var view=new InventoryView(this,model);OpenPage("Inventaire",view,false,1000,900);await Idle();
        Check(ApplicationVersion.Text==AppVersion.Display,"Version officielle dans l’en-tête");Check(view.SelectionTable.EnableRowVirtualization,"Liste virtualisée");Check(view.SelectionTable.Columns.Count==8,"Sept colonnes compactes et sélection multiple");
        for(int tab=0;tab<4;tab++){view.SetTab(tab);await Idle();Check(Descendants(view).OfType<Button>().Single(x=>x.Content?.ToString()=="↻ Synchroniser").IsVisible,"Synchroniser visible onglet "+tab);Check(view.VisibleSortedRows.All(x=>tab switch{1=>x.Variant==Variant.Normal,2=>x.Variant==Variant.Shiny,3=>x.Recommendation.Recommended,_=>true}),"Filtre exact "+tab);Capture("inventory-"+tab);}
        foreach(int threshold in new[]{80,90,95,100}){view.SetThreshold(threshold);await Idle();Check(view.VisibleSortedRows.All(x=>x.Proximity>=threshold),"Seuil inclusif "+threshold);}
        view.SetThreshold(95);view.SetTab(0);view.GroupedRows[0].IsSelected=true;view.SetTab(view.GroupedRows[0].Variant==Variant.Normal?2:1);Check(view.SelectedCaptureIds.Length==0,"Sélection masquée protégée");
        view.SetTab(0);var item=view.GroupedRows.First();view.ToggleDetails(item);await Idle();Check(Descendants(view).OfType<PriceHistoryChart>().Count()==1,"Une seule fiche détaillée à la demande");Capture("inventory-details");var detailScroll=Descendants(view).OfType<ScrollViewer>().Single(x=>x.MaxHeight==350);detailScroll.ScrollToBottom();await Idle();Capture("inventory-details-history");Check(Descendants(view).OfType<PriceHistoryChart>().Single().PointCount==3,"Graphique réel chargé à la demande");view.ToggleDetails(item);Check(!Descendants(view).OfType<PriceHistoryChart>().Any(),"Fiche refermable sans graphique caché");
        view.SortByHeader("Proximity");Check(view.VisibleSortedRows.Select(x=>x.Proximity).SequenceEqual(view.VisibleSortedRows.Select(x=>x.Proximity).Order()),"Tri numérique proximité");
        view.OpenMarket(item);await Idle();Check(currentPage.View is MarketFishView m&&m.FishId==item.FishId&&m.SelectedVariant==item.Variant,"Navigation Market exacte");BackToPreviousPage();await Idle();if(currentPage.View is MarketView){BackToPreviousPage();await Idle();}Check(currentPage.View==view,"Retour à la même liste");
        int before=view.RefreshCount;var c=model.Inventory.First();model.Store.RemoveInventory([c.Id]);model.Reload();await Idle();Check(view.RefreshCount>before&&view.GroupedRows.Sum(x=>x.Quantity)==model.Inventory.Length,"Actualisation après événement de stock");model.Store.UndoInventoryRemoval();model.Reload();await Idle();Check(view.GroupedRows.Sum(x=>x.Quantity)==model.Inventory.Length,"Actualisation après annulation");
        int count=view.RecommendationCount;decimal value=view.RecommendationValue;var p=new ProfileView(this,model);OpenPage("Profil",p,false,850,900);await Idle();Capture("profile");Check(Descendants(p).OfType<Button>().Any(x=>x.Content?.ToString()?.Contains($"{count} variantes")==true),"Profil et Inventaire recommandations communes");
        Descendants(p).OfType<Button>().Single(x=>x.Content?.ToString()?.Contains($"{count} variantes")==true).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));await Idle();Check(currentPage.View is InventoryView saleView&&saleView.ActiveTab==3&&saleView.RecommendationValue==value,"Profil ouvre À vendre avec la même valeur");BackToPreviousPage();await Idle();
        Descendants(p).OfType<Button>().Single(x=>x.Content?.ToString()?.StartsWith("Shiny ·")==true).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));await Idle();Check(currentPage.View is FishDexView dex&&dex.SelectedVariantFilter==FishDexVariantFilter.Shiny,"Profil ouvre le FishDex Shiny");BackToPreviousPage();await Idle();
        ((ScrollViewer)p.Content).ScrollToBottom();await Idle();Capture("profile-services");
        var diagnostics=new DiagnosticsView(this,model);OpenPage("Diagnostics",diagnostics,false,900,900);await Idle();Capture("diagnostics");Descendants(diagnostics).OfType<Button>().Single(x=>x.Content?.ToString()=="Vérifier SQLite").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));Check(diagnostics.Entries.Single(x=>x.Service=="Base SQLite").State=="Opérationnel","Contrôle SQLite explicite sur copie");string json=diagnostics.ExportJson();Check(!json.Contains(model.Store.Root,StringComparison.OrdinalIgnoreCase)&&!json.Contains(model.Fish[0].Id)&&!json.Contains(Environment.UserName,StringComparison.OrdinalIgnoreCase),"Export anonymisé par liste blanche");Check(diagnostics.Entries.All(x=>x.CheckedUtc<=DateTimeOffset.UtcNow),"Diagnostics datés");Check(diagnostics.Entries.Any(x=>x.State=="Non vérifié"),"Inconnus explicites");
        var backup=new BackupManagementView(this,model);OpenPage("Sauvegardes",backup,false,1000,850);await Idle();Capture("backups");Check(backup.History.Items.Count>0,"Gestionnaire de sauvegardes conservé");
        OpenPage("Inventaire",view,false,1000,900);foreach(double width in new[]{620d,900d}){SetDisplayBounds(width,Math.Min(900,CurrentWorkArea.Height),Left,Top);await Idle();Check(Descendants(view).OfType<Button>().Single(x=>x.Content?.ToString()=="↻ Synchroniser").ActualWidth>0,"Synchroniser largeur "+width);Capture("inventory-width-"+width);Capture("inventory-width-"+width+"-144dpi",144);}
        Check(model.TryBeginInventorySync(),"Première synchronisation admise");Check(!model.TryBeginInventorySync(),"Synchronisation concurrente refusée");model.EndInventorySync();Check(model.TryBeginInventorySync(),"Verrou libéré après fin");model.EndInventorySync();
        var scrollTimes=new List<double>();int stressRows=0;
        if(model.Store.HasJournal){
            var first=model.Inventory.First();int original=model.Inventory.Length;var now=DateTimeOffset.UtcNow;
            string complete=model.Store.ReconcileInventory(new("phase4-full",now,[new(1,1,[new(first.FishId,Variant.Normal,5)])]),false,model.Store.InventoryVersion());model.Reload();await Idle();Check(view.GroupedRows.Sum(x=>x.Quantity)==5&&view.RecommendationValue==475,"Synchronisation complète : quantités et cartes actualisées");
            model.Store.CompensateEvent(complete);model.Reload();await Idle();Check(view.GroupedRows.Sum(x=>x.Quantity)==original,"Compensation de synchronisation complète");
            int oldNormal=model.Inventory.Count(x=>x.FishId==first.FishId&&x.Variant==Variant.Normal);string partial=model.Store.ReconcileInventory(new("phase4-partial",DateTimeOffset.UtcNow,[new(1,2,[new(first.FishId,Variant.Normal,6)])]),true,model.Store.InventoryVersion());model.Reload();await Idle();Check(view.GroupedRows.Sum(x=>x.Quantity)==original-oldNormal+6,"Synchronisation partielle conserve les lots absents");
            model.Store.CompensateEvent(partial);model.Reload();await Idle();Check(view.GroupedRows.Sum(x=>x.Quantity)==original,"Compensation de synchronisation partielle");
            var existing=model.Inventory.Select(x=>x.FishId).ToHashSet();foreach(var f in model.Fish.Where(x=>!existing.Contains(x.Id)).Take(400)){string id="stress/"+f.Id;model.Store.AddCatch(new(id,"fixture",f.Id,Variant.Normal,null,"Fixture","Fixture",DateTimeOffset.UtcNow,null,0,null,Origin:"Ocr"),new("attempt/"+id,"fixture","Fixture","Fixture",true,0,0,0,DateTimeOffset.UtcNow,id,CostKnown:false));}model.Reload();view.SetTab(0);await Idle();stressRows=view.VisibleSortedRows.Length;
            for(int i=0;i<view.SelectionTable.Items.Count;i+=20){var watch=System.Diagnostics.Stopwatch.StartNew();view.SelectionTable.ScrollIntoView(view.SelectionTable.Items[i]);view.SelectionTable.UpdateLayout();watch.Stop();scrollTimes.Add(watch.Elapsed.TotalMilliseconds);}
            Check(stressRows>=400,"Liste de plus de 400 variantes synthétiques");Check(view.SelectionTable.Items.Cast<object>().Count(x=>view.SelectionTable.ItemContainerGenerator.ContainerFromItem(x)!=null)<60,"Nombre de lignes réalisées borné par la virtualisation");Check(!Descendants(view).OfType<PriceHistoryChart>().Any(),"Aucun graphique par ligne invisible");Capture("inventory-stress");
        }
        return new{Profile=profile,Checks=checks,RecommendationValue=value,SyntheticOnly=true,StressRows=stressRows,ScrollSamples=scrollTimes.Count,ScrollMeanMs=scrollTimes.Count>0?scrollTimes.Average():0,ScrollMaxMs=scrollTimes.Count>0?scrollTimes.Max():0};
    }
}

