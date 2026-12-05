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
    private async Task InventoryMarketChecks(string[] args)
    {
        ShutdownMode=ShutdownMode.OnExplicitShutdown;
        string report=Path.GetFullPath(args[Array.IndexOf(args,"--report")+1]);OverlayWindow? overlay=null;
        try{
            var seed=Exchange.ReadJson(Path.Combine(AppContext.BaseDirectory,"assets","seed.json"));
            var fish=seed.Fish.Take(300).ToArray();var today=DateOnly.FromDateTime(DateTime.UtcNow);var now=DateTimeOffset.UtcNow;
            var prices=fish.SelectMany((f,i)=>new[]{Variant.Normal,Variant.Shiny}.SelectMany(v=>Enumerable.Range(0,30).Where(d=>d!=12).Select(d=>new Price(f.Id,v,today.AddDays(d-29),10+i+(v==Variant.Shiny?200:0)+((i%4) switch{0=>d,1=>30-d,2=>0,_=>d%7*3}),d==29?i%3-1:null,now.AddDays(d-29),f.Source)))).ToArray();
            var store=new Store(Path.Combine(Environment.CurrentDirectory,".tools","inventory-market-check-"+Guid.NewGuid().ToString("N")));
            int portraitArgument=Array.IndexOf(args,"--portrait-cache");
            if(portraitArgument>=0){var source=Path.GetFullPath(args[portraitArgument+1]);var destination=Path.Combine(store.Root,"fish-portraits");Directory.CreateDirectory(destination);foreach(var id in seed.Fish.Select(f=>f.Id)){string path=Path.Combine(source,id+".png");if(File.Exists(path))File.Copy(path,Path.Combine(destination,id+".png"));}}
            store.Import(seed with{Prices=prices});
            var stacks=fish.SelectMany(f=>new[]{new InventoryStack(f.Id,Variant.Normal,2),new InventoryStack(f.Id,Variant.Shiny,1)}).ToArray();
            store.ReplaceInventory(new("inventory-market-fixture",now,stacks.Chunk(10).Select((rows,i)=>new InventoryPage(i+1,stacks.Length/10,rows)).ToArray()));
            using var model=new Workspace(store);overlay=new OverlayWindow(model,false);overlay.Show();
            var result=args.Contains("--club-areas")?await overlay.CheckClubAreas(report):args.Contains("--experience-checks")?await overlay.CheckExperience(report):args.Contains("--market-redesign")?await overlay.MeasureMarketRedesign(report,args.Contains("--baseline")):await overlay.MeasureInventoryMarket(report,args.Contains("--baseline"));
            File.WriteAllText(report,JsonSerializer.Serialize(new{Success=true,SyntheticData=true,Rows=stacks.Length,Prices=prices.Length,Result=result},Store.Json));
            overlay.Close();Shutdown();
        }catch(Exception ex){File.WriteAllText(report,JsonSerializer.Serialize(new{Success=false,Error=ex.ToString()},Store.Json));overlay?.Close();Shutdown(1);}
    }
}
public partial class OverlayWindow
{
    internal async Task<object> MeasureInventoryMarket(string report,bool baseline)
    {
        async Task Idle()=>await Dispatcher.InvokeAsync(()=>{},DispatcherPriority.ApplicationIdle);
        var builds=new List<double>();for(int n=0;n<8;n++){var watch=Stopwatch.StartNew();InventoryItem.Build(model);watch.Stop();if(n>1)builds.Add(watch.Elapsed.TotalMilliseconds);}
        var timer=Stopwatch.StartNew();var view=new InventoryView(this,model);OpenPage("Mon inventaire",view,false,1100,900);await Idle();timer.Stop();double opening=timer.Elapsed.TotalMilliseconds;
        var scrolling=new List<double>();for(int i=0;i<20;i++){var watch=Stopwatch.StartNew();view.SelectionTable.ScrollIntoView(view.SelectionTable.Items[i*29]);await Idle();watch.Stop();scrolling.Add(watch.Elapsed.TotalMilliseconds);}
        view.SelectionTable.ScrollIntoView(view.SelectionTable.Items[0]);await Idle();
        int realized=Enumerable.Range(0,view.SelectionTable.Items.Count).Count(i=>view.SelectionTable.ItemContainerGenerator.ContainerFromIndex(i) is DataGridRow);
        SaveInventoryScreenshot(Path.ChangeExtension(report,"png"));
        if(!baseline)await CheckInventoryMarketFeature(view,report);
        return new{BuildMeanMs=builds.Average(),OpenMs=opening,ScrollMeanMs=scrolling.Average(),ScrollMaxMs=scrolling.Max(),RealizedRows=realized,TotalRows=view.SelectionTable.Items.Count,Dpi=VisualTreeHelper.GetDpi(this).PixelsPerInchX};
    }
    private void SaveInventoryScreenshot(string path)
    {
        UpdateLayout();var render=new RenderTargetBitmap((int)ActualWidth,(int)ActualHeight,96,96,PixelFormats.Pbgra32);render.Render(this);var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(render));using var stream=File.Create(path);png.Save(stream);
    }
    private async Task CheckInventoryMarketFeature(InventoryView view,string report)
    {
        var checks=new List<string>();
        void Check(bool value,string label){if(!value)throw new InvalidOperationException(label);checks.Add(label);}
        async Task Idle()=>await Dispatcher.InvokeAsync(()=>{},DispatcherPriority.ApplicationIdle);
        IEnumerable<DependencyObject> Descendants(DependencyObject node){for(int i=0;i<VisualTreeHelper.GetChildrenCount(node);i++){var child=VisualTreeHelper.GetChild(node,i);yield return child;foreach(var nested in Descendants(child))yield return nested;}}
        Check(view.GroupedRows.Length==600,"600 lots normal/Shiny");
        foreach(var row in view.GroupedRows){var entry=MarketCatalogue.Build([model.Fish.Single(f=>f.Id==row.FishId)],model.Prices,row.Variant).Single();Check(row.UnitPrice==entry.CurrentValue&&row.MarketChange==entry.Current?.PublishedChange,"Prix et % publié cohérents "+row.FishId+row.Variant);}
        view.GroupedRows[0].IsSelected=true;var ids=view.SelectedCaptureIds;
        for(int period=0;period<4;period++){view.SetHistoryPeriod(period);Check(view.GroupedRows.All(r=>r.Trend.Points.Length==(period==0?7:29)),"Période "+period);Check(view.SelectedCaptureIds.SequenceEqual(ids),"Sélection conservée "+period);}
        view.SortByHeader(nameof(InventoryItem.PeriodChange));Check(view.VisibleSortedRows.Select(r=>r.PeriodChange).SequenceEqual(view.VisibleSortedRows.OrderBy(r=>r.PeriodChange).Select(r=>r.PeriodChange)),"Tri par variation de période");
        var search=Descendants(view).OfType<TextBox>().First();search.Text=view.GroupedRows[0].Name;Check(view.VisibleSortedRows.All(r=>Search.Normalize(r.Name).Contains(Search.Normalize(search.Text))),"Recherche conservée");search.Clear();
        view.SortByHeader(nameof(InventoryItem.Name));view.SortByHeader(nameof(InventoryItem.Name));await Idle();
        var first=view.VisibleSortedRows[0];view.SelectionTable.ScrollIntoView(first);await Idle();
        var button=Descendants(view).OfType<Button>().First(b=>b.ToolTip?.ToString()=="Voir ce poisson dans le Market");
        var target=(InventoryItem)button.DataContext;button.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));await Idle();
        Check(currentPage.View is MarketFishView detail&&detail.FishId==target.FishId&&detail.SelectedVariant==target.Variant,"Clic bouton ouvre la fiche exacte");
        BackToPreviousPage();Check(currentPage.View is MarketView,"Retour au Marché");BackToPreviousPage();Check(ReferenceEquals(currentPage.View,view),"Retour à l’inventaire conservé");
        foreach(var row in view.GroupedRows.Take(4)){view.OpenMarket(row);await Idle();Check(currentPage.View is MarketFishView d&&d.FishId==row.FishId&&d.SelectedVariant==row.Variant,"Navigation successive "+row.FishId+row.Variant);BackToPreviousPage();BackToPreviousPage();}
        var market=new MarketView(this,model);OpenPage("Marché",market,false,1000,900);await Idle();
        Descendants(market).OfType<TextBox>().First().Text="aucun-poisson-test";
        Check(market.VisibleRows.Length==0,"Filtre bloquant actif");
        var shiny=view.GroupedRows.First(r=>r.Variant==Variant.Shiny);Check(market.OpenFish(shiny.FishId,shiny.Variant),"Accès malgré filtres");await Idle();
        Check(currentPage.View is MarketFishView sh&&sh.FishId==shiny.FishId&&sh.SelectedVariant==Variant.Shiny,"Fiche Shiny exacte");BackToPreviousPage();Check(market.VisibleRows.Any(r=>r.Fish.Id==shiny.FishId&&r.Variant==Variant.Shiny),"Liste et variante sélectionnées après filtre");
        Check(!market.OpenFish("absent",Variant.Normal)&&!market.OpenFish(shiny.FishId,Variant.Unknown),"Identifiant/variante invalides refusés");BackToPreviousPage();
        var old=model.Latest(first.FishId,first.Variant)!;var changed=old with{Value=old.Value+17,ObservedUtc=DateTimeOffset.UtcNow,PublishedChange=12};model.Store.Import(new(1,[],[],[],[changed]));model.Reload();await Idle();
        var refreshed=view.GroupedRows.Single(r=>r.FishId==first.FishId&&r.Variant==first.Variant);
        Check(refreshed.UnitPrice==changed.Value&&refreshed.MarketChange==12&&refreshed.Trend.Points[^1].Value==changed.Value,"Rafraîchissement commun immédiat");
        Check(model.Inventory.Length==900&&model.Sales.Length==0,"Stock et ventes inchangés");
        var unknown=new InventoryItem{Captures=first.Captures,Name="Inconnu",VariantLabel="Inconnue"};Check(!unknown.CanOpenMarket&&unknown.UnitPrice==null&&unknown.Trend.Label=="Aucun relevé","Données indisponibles explicites");
        var extras=model.Fish.Where(f=>!view.GroupedRows.Any(r=>r.FishId==f.Id)).Take(2).ToArray();
        model.StartSession();
        foreach(var f in extras){var c=new Catch("edge-"+f.Id,model.CurrentSession!.Id,f.Id,Variant.Normal,null,"Non observée","Non observé",DateTimeOffset.UtcNow,null,0,null);model.Store.AddCatch(c,new("attempt-"+f.Id,c.SessionId,c.Area,c.Bait,true,0,0,0,c.Utc,c.Id));}
        var single=new Price(extras[0].Id,Variant.Normal,DateOnly.FromDateTime(DateTime.UtcNow).AddDays(-8),25,null,DateTimeOffset.UtcNow.AddDays(-8),extras[0].Source);model.Store.Import(new(1,[],[],[],[single]));model.Reload();view.SetHistoryPeriod(3);await Idle();
        var one=view.GroupedRows.Single(r=>r.FishId==extras[0].Id);var missing=view.GroupedRows.Single(r=>r.FishId==extras[1].Id);
        Check(one.Trend.Points.Length==1&&one.PeriodChange==null&&one.MarketChange==null&&one.HistoryDetails.Contains("Relevé ancien"),"Relevé unique et ancien explicites");
        Check(missing.UnitPrice==null&&missing.Trend.Points.Length==0&&missing.PeriodChange==null&&missing.CanOpenMarket,"Poisson du catalogue sans prix navigable");
        view.SetHistoryPeriod(0);Check(view.GroupedRows.Single(r=>r.FishId==extras[0].Id).Trend.Points.Length==0,"Prix ancien conservé mais période récente vide");view.SetHistoryPeriod(3);
        for(int theme=0;theme<4;theme++){
            ThemeChoice.SelectedIndex=theme;
            foreach(var width in new[]{720d,1100d}){
                Width=width;Height=800;await Idle();
                Check(view.SelectionTable.ActualWidth>0&&view.SelectionTable.ActualHeight>0,"Tableau visible thème/taille "+theme+"/"+width);
                Check(view.SelectionTable.RowHeight==43,"Hauteur de ligne constante");
                Check(view.SelectionTable.Columns.All(c=>!c.Width.IsAbsolute||c.ActualWidth>=c.MinWidth-1),"Largeurs lisibles préservées");
                var scroll=Descendants(view.SelectionTable).OfType<ScrollViewer>().First();scroll.ScrollToLeftEnd();await Idle();
                SaveInventoryScreenshot(Path.ChangeExtension(report,null)+$"-theme{theme}-{width}.png");
                if(width==720){scroll.ScrollToRightEnd();await Idle();Check(Descendants(view).OfType<Button>().Any(b=>b.ToolTip?.ToString()=="Voir ce poisson dans le Market"&&b.IsVisible),"Bouton accessible par défilement horizontal");SaveInventoryScreenshot(Path.ChangeExtension(report,null)+$"-theme{theme}-720-right.png");}
            }
        }
        ThemeChoice.SelectedIndex=0;Width=1100;await Idle();
        SaveInventoryScreenshot(Path.ChangeExtension(report,"png"));
        File.WriteAllText(Path.ChangeExtension(report,null)+"-checks.json",JsonSerializer.Serialize(new{Success=true,Count=checks.Count,Checks=checks},Store.Json));
    }
}


