using System.Diagnostics;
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
    private async Task FishDexChecks(string[] args)
    {
        ShutdownMode=ShutdownMode.OnExplicitShutdown;string report=Path.GetFullPath(args[Array.IndexOf(args,"--report")+1]);OverlayWindow? overlay=null;
        try{
            var seed=Exchange.ReadJson(Path.Combine(AppContext.BaseDirectory,"assets","seed.json"));
            var root=Path.Combine(Environment.CurrentDirectory,".tools","fishdex-check-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(root);
            object? recovery=null;int copy=Array.IndexOf(args,"--personal-copy");
            if(copy>=0){var personalRoot=Path.Combine(root,"personal-copy");Directory.CreateDirectory(personalRoot);File.Copy(Path.GetFullPath(args[copy+1]),Path.Combine(personalRoot,"companion.db"));var personal=new Store(personalRoot);var fish=personal.Read<Fish>("Fish");var catches=personal.Read<Catch>("Catches");var sales=personal.Read<Sale>("Sales");var watch=Stopwatch.StartNew();var proofs=personal.SynchronizeFishDex(fish,catches,sales);watch.Stop();var dex=new FishDexCatalogue(fish,personal.Read<Area>("Areas"),personal.Read<Price>("Prices"),proofs);
                var personalAreas=personal.Read<Area>("Areas");var personalPrices=personal.Read<Price>("Prices");double init=watch.Elapsed.TotalMilliseconds;var timings=new List<double>();for(int i=0;i<8;i++){watch.Restart();personal.SynchronizeFishDex(fish,catches,sales,proofs);_ = new FishDexCatalogue(fish,personalAreas,personalPrices,proofs);watch.Stop();if(i>1)timings.Add(watch.Elapsed.TotalMilliseconds);}
                recovery=new{CopyOnly=true,DownstreamCachedMeanMs=timings.Average(),Catches=catches.Length,Sales=sales.Length,Progress=dex.Progress(),Sources=proofs.Where(p=>p.Active).GroupBy(p=>p.Source).Select(g=>new{Source=g.Key,Variants=g.DistinctBy(p=>(p.FishId,p.Variant)).Count(),Proofs=g.Count()}).ToArray(),InitializationMs=init};
            }
            if(args.Contains("--filters-only"))seed=FishDexFilterFixture(seed);
            var store=new Store(root);store.Import(seed);store.SaveSession(new("fixture",DateTimeOffset.UtcNow));
            var fixture=seed.Fish.OrderBy(f=>f.Name).Take(120).ToArray();
            if(args.Contains("--filters-only")){store.Set("filter-fixture-ids",seed.Fish.Select(f=>f.Id).ToArray());foreach(int i in new[]{1,3,5})store.SetFishDexManual(seed.Fish[i].Id,Variant.Normal,true);foreach(int i in new[]{2,3})store.SetFishDexManual(seed.Fish[i].Id,Variant.Shiny,true);}
            else foreach(var (f,i) in fixture.Select((f,i)=>(f,i))){var c=new Catch("fixture-"+f.Id,"fixture",f.Id,i%3==0?Variant.Shiny:Variant.Normal,null,"Non observée","Non observé",DateTimeOffset.UtcNow.AddDays(-i-1),null,0,null,Origin:"Ocr");store.AddCatch(c,new("attempt-"+f.Id,c.SessionId,c.Area,c.Bait,true,0,0,0,c.Utc,c.Id));}
            int portrait=Array.IndexOf(args,"--portrait-cache");if(portrait>=0){var source=Path.GetFullPath(args[portrait+1]);var destination=Path.Combine(root,"fish-portraits");Directory.CreateDirectory(destination);foreach(var f in seed.Fish){string file=Path.Combine(source,f.Id+".png");if(File.Exists(file))File.Copy(file,Path.Combine(destination,f.Id+".png"));}}
            using var model=new Workspace(store);overlay=new OverlayWindow(model,false);overlay.Show();
            var result=args.Contains("--filters-only")?await overlay.CheckFishDexFilters(report):args.Contains("--toast-only")?await overlay.CheckFishDexToast(report):await overlay.CheckFishDex(report);
            File.WriteAllText(report,JsonSerializer.Serialize(new{Success=true,SyntheticUi=true,Recovery=recovery,Result=result},Store.Json));overlay.Close();Shutdown();
        }catch(Exception ex){File.WriteAllText(report,JsonSerializer.Serialize(new{Success=false,Error=ex.ToString()},Store.Json));overlay?.Close();Shutdown(1);}
    }
}
public partial class OverlayWindow
{
    internal async Task<object> CheckFishDex(string report)
    {
        var checks=new List<string>();void Check(bool ok,string label){if(!ok)throw new InvalidOperationException(label);checks.Add(label);}
        async Task Idle()=>await Dispatcher.InvokeAsync(()=>{},DispatcherPriority.ApplicationIdle);
        IEnumerable<DependencyObject> Descendants(DependencyObject node){for(int i=0;i<VisualTreeHelper.GetChildrenCount(node);i++){var c=VisualTreeHelper.GetChild(node,i);yield return c;foreach(var n in Descendants(c))yield return n;}}
        void Save(string suffix,double dpi=96){UpdateLayout();var render=new RenderTargetBitmap((int)(ActualWidth*dpi/96),(int)(ActualHeight*dpi/96),dpi,dpi,PixelFormats.Pbgra32);render.Render(this);var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(render));using var output=File.Create(Path.ChangeExtension(report,null)+suffix+".png");png.Save(output);}
        var watch=Stopwatch.StartNew();OpenFishDexPanel();await Idle();watch.Stop();double open=watch.Elapsed.TotalMilliseconds;var view=(FishDexView)currentPage.View!;
        Check(model.FishDex.Progress().Unlocked==120,"Historique initial importé sans doublon");Check(model.FishDex.Progress().Total==model.Fish.Length*2,"Disponibilités issues du référentiel");
        Width=1050;Height=900;await Idle();Save("-zones");
        foreach(var zone in model.FishDex.Zones)view.ToggleZone(zone.Name);await Idle();
        int total=view.List.Items.Count,realized=Enumerable.Range(0,total).Count(i=>view.List.ItemContainerGenerator.ContainerFromIndex(i)!=null);Check(realized<total/2,"Liste virtualisée : "+realized+" / "+total);
        Save("-rows");
        string id=model.Fish.OrderBy(f=>f.Name).First().Id;
        Check(view.FocusFish(id,Variant.Shiny),"Sélection par identifiant et variante");await Idle();
        var firstRow=view.List.Items.OfType<FishDexRow>().First(r=>r.Fish?.Id==id);Check(firstRow.Fish!=null,"Poisson multi-zone ciblé");
        // Drive the actual checkbox callback, then verify both interfaces.
        var target=model.Fish.Where(f=>!model.FishDex.State(f.Id,Variant.Normal).Unlocked&&!model.FishDex.State(f.Id,Variant.Shiny).Unlocked).OrderBy(f=>f.Name).First();
        view.FocusFish(target.Id,Variant.Normal);await Idle();
        var normal=Descendants(view).OfType<CheckBox>().First(c=>c.Content?.ToString()=="Normal");normal.IsChecked=true;normal.RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent));await Idle();
        Check(model.FishDex.State(target.Id,Variant.Normal).Unlocked,"Validation manuelle depuis FishDex");Check(!model.FishDex.State(target.Id,Variant.Shiny).Unlocked,"Shiny indépendant");
        Check(model.Inventory.Length==120&&model.Sales.Length==0,"Validations sans inventaire ni vente fictive");
        view.OpenMarket(target.Id,Variant.Shiny);await Idle();Check(currentPage.View is MarketFishView detail&&detail.FishId==target.Id&&detail.SelectedVariant==Variant.Shiny,"FishDex vers Market avec variante");
        var market=(MarketFishView)currentPage.View!;var marketNormal=Descendants(market).OfType<CheckBox>().Single(c=>c.Content?.ToString()=="Normal");Check(marketNormal.IsChecked==true,"Market synchronisé immédiatement");
        marketNormal.IsChecked=false;marketNormal.RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent));await Idle();Check(!model.FishDex.State(target.Id,Variant.Normal).Unlocked,"Correction manuelle depuis Market");
        var shiny=Descendants(market).OfType<CheckBox>().Single(c=>c.Content?.ToString()=="✦ Shiny");shiny.IsChecked=true;shiny.RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent));await Idle();Check(model.FishDex.State(target.Id,Variant.Shiny).Unlocked,"Déblocage Shiny depuis Market");
        Save("-market");
        Descendants(market).OfType<Button>().Single(b=>b.Content?.ToString()=="Voir dans le FishDex").RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent));await Idle();
        Check(currentPage.View is FishDexView fd&&fd.FocusVariant==Variant.Shiny&&fd.VisibleFishCount>0,"Market vers FishDex ciblé");
        view=(FishDexView)currentPage.View!;view.SetFilters("inexistant-123",0,0);Check(view.VisibleFishCount==0,"Recherche vide cohérente");view.FocusFish(target.Id,Variant.Shiny);Check(view.VisibleFishCount>0,"Navigation neutralise le filtre bloquant");
        int stock=model.Inventory.Length,sales=model.Sales.Length,attempts=model.Attempts.Length;int events=0;model.FishDexDiscovered+=(_,_)=>events++;
        var fresh=model.Fish.First(f=>!model.FishDex.State(f.Id,Variant.Normal).Unlocked);var recognized=new RecognizedCatch(fresh.Id,fresh.Name,Variant.Normal,null,null,"fishdex-live-fixture",DateTimeOffset.UtcNow);
        watch.Restart();model.RecordAutomatic(recognized);watch.Stop();double record=watch.Elapsed.TotalMilliseconds;await Idle();Check(events==1,"Une notification pour une découverte automatique");
        Check(FishDexToast.IsHitTestVisible==false&&!FishDexToast.Focusable,"Notification sans interception ni focus");model.RecordAutomatic(recognized);Check(events==1,"Rejeu idempotent sans notification répétée");
        Check(model.Inventory.Length==stock+1&&model.Sales.Length==sales&&model.Attempts.Length==attempts+1,"Seule la vraie capture ajoute stock et tentative");
        model.SetFishDexManual(fresh.Id,Variant.Normal,false);Check(model.FishDex.State(fresh.Id,Variant.Normal).Confirmed,"Décocher ne supprime pas une capture confirmée");
        var backup=model.Store.Backup();var reopen=new Store(model.Store.Root);Check(reopen.ReadFishDex().Any(p=>p.FishId==target.Id&&p.Variant==Variant.Shiny&&p.Active),"Persistance après réouverture");model.Store.Restore(backup);model.Reload();Check(model.FishDex.State(target.Id,Variant.Shiny).Unlocked,"Sauvegarde/restauration de la collection");
        HideFishDexDiscovery(null,EventArgs.Empty);view.SetFilters("",0,0);view.ToggleZone(model.FishDex.Zones[0].Name);await Idle();
        foreach(var width in new[]{600d,1050d}){Width=width;Height=900;await Idle();Check(view.List.ActualHeight>90,"Liste utilisable à "+width+" DIP");Save("-width"+width);}
        foreach(var dpi in new[]{144d,192d}){Save("-dpi"+dpi,dpi);Check(view.List.ActualWidth>0,"Rendu hors écran "+dpi+" DPI");}
        ShowHome();SetNavigationExpanded(true);await Idle();Check(Descendants(homeNavigation!).OfType<Button>().Where(b=>System.Windows.Automation.AutomationProperties.GetAutomationId(b).StartsWith("HomeCard-")).Select(b=>System.Windows.Automation.AutomationProperties.GetAutomationId(b)).SequenceEqual(Enumerable.Range(0,8).Select(i=>"HomeCard-"+i)),"Huit destinations dans l’ordre validé de phase 3");OpenPage("FishDex",view,false,1050,900);await Idle();
        Width=1050;await Idle();view.FocusFish(fresh.Id,Variant.Normal);await Idle();Save("-confirmed");
        Check(Descendants(view).OfType<CheckBox>().Where(c=>c.Content?.ToString()=="Normal").All(c=>!c.IsEnabled&&c.IsChecked==true),"Preuve automatique protégée dans toutes les zones");
        return new{Count=checks.Count,Checks=checks,OpenMs=open,RecordValidatedMs=record,TotalRows=total,RealizedRows=realized,NativeDpi=VisualTreeHelper.GetDpi(this).PixelsPerInchX,PersonalServicesStarted=false};
    }
}
