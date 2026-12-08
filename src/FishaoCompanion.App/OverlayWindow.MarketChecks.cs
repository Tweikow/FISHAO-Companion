using System.Diagnostics;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using Line=System.Windows.Shapes.Line;
using System.Windows.Threading;
using FishaoCompanion.Core;
using FishaoCompanion.Infrastructure;
namespace FishaoCompanion.App;
public partial class OverlayWindow
{
    internal async Task<object> MeasureMarketRedesign(string report,bool baseline)
    {
        async Task Idle()=>await Dispatcher.InvokeAsync(()=>{},DispatcherPriority.ApplicationIdle);
        var timer=Stopwatch.StartNew();var market=new MarketView(this,model);OpenPage("Marché",market,false,1100,900);await Idle();timer.Stop();double open=timer.Elapsed.TotalMilliseconds;
        var table=MarketDescendants(market).OfType<DataGrid>().Single();
        var scrolls=new List<double>();for(int i=0;i<20;i++){timer.Restart();table.ScrollIntoView(table.Items[Math.Min(table.Items.Count-1,i*15)]);await Idle();timer.Stop();scrolls.Add(timer.Elapsed.TotalMilliseconds);}
        var filters=new List<double>();foreach(string query in new[]{"Blue","a","","Shark",""}){timer.Restart();market.SetFilters(query,null,null);await Idle();timer.Stop();filters.Add(timer.Elapsed.TotalMilliseconds);}
        table.ScrollIntoView(table.Items[0]);await Idle();SaveInventoryScreenshot(Path.ChangeExtension(report,null)+"-list.png");
        int realized=Enumerable.Range(0,table.Items.Count).Count(i=>table.ItemContainerGenerator.ContainerFromIndex(i) is DataGridRow);
        timer.Restart();market.OpenFirst();await Idle();timer.Stop();double detail=timer.Elapsed.TotalMilliseconds;
        SaveInventoryScreenshot(Path.ChangeExtension(report,null)+"-detail.png");BackToPreviousPage();
        if(!baseline)await CheckMarketRedesign(market,report);
        return new{ListOpenMs=open,DetailOpenMs=detail,FilterMeanMs=filters.Average(),ScrollMeanMs=scrolls.Average(),ScrollMaxMs=scrolls.Max(),RealizedRows=realized,Rows=table.Items.Count,Dpi=VisualTreeHelper.GetDpi(this).PixelsPerInchX};
    }
    private static IEnumerable<DependencyObject> MarketDescendants(DependencyObject node)
    {
        for(int i=0;i<VisualTreeHelper.GetChildrenCount(node);i++){var child=VisualTreeHelper.GetChild(node,i);yield return child;foreach(var nested in MarketDescendants(child))yield return nested;}
    }
    private async Task CheckMarketRedesign(MarketView market,string report)
    {
        var checks=new List<string>();void Check(bool valid,string name){if(!valid)throw new InvalidOperationException(name);checks.Add(name);}
        async Task Idle()=>await Dispatcher.InvokeAsync(()=>{},DispatcherPriority.ApplicationIdle);
        void Capture(string suffix)=>SaveInventoryScreenshot(Path.ChangeExtension(report,null)+"-"+suffix+".png");
        var originalStock=model.Inventory.Select(c=>c.Id).Order().ToArray();var originalPrices=model.Prices.Length;
        Check(market.VisibleCount==model.Fish.Length,"Catalogue entier, y compris sans prix");
        foreach(var row in market.VisibleRows){var held=model.Inventory.Count(c=>c.FishId==row.Fish.Id&&c.Variant==row.Variant);Check(row.OwnedQuantity==held&&row.StockValue==(held==0?0:row.Current==null?(decimal?)null:(decimal)row.Current.Value*held),"Stock exact "+row.Fish.Id);}
        foreach(var key in new[]{nameof(MarketEntry.Name),nameof(MarketEntry.CurrentValue),nameof(MarketEntry.PublishedChange),nameof(MarketEntry.OwnedQuantity),nameof(MarketEntry.StockValue),"PeriodChange","Stars",nameof(MarketEntry.Places),nameof(MarketEntry.BaitNames),nameof(MarketEntry.Minimum),nameof(MarketEntry.Maximum)}){market.SortByHeader(key);market.SortByHeader(key);Check(market.VisibleCount==model.Fish.Length,"Tri préservé "+key);}
        foreach(int filter in Enumerable.Range(1,4)){market.SetQuickFilter(filter);Check(market.VisibleCount>0&&market.VisibleRows.All(e=>filter switch{1=>e.OwnedQuantity>0,2=>e.OwnedQuantity==0,3=>e.PublishedChange>0,_=>e.PublishedChange<0}),"Filtre rapide "+filter);}market.SetQuickFilter(0);
        var known=market.VisibleRows.First(r=>r.Current!=null&&r.Fish.Areas.Length>0&&r.Fish.Baits.Length>0);
        market.SetFilters(known.Name,known.Fish.Areas[0].Split(" (")[0],known.Fish.Baits[0]);Check(market.VisibleRows.Any(r=>r.Fish.Id==known.Fish.Id),"Recherche zone et appât conjoints");market.SetFilters("",null,null);
        market.SetPeriod(0);Check(market.VisibleRows.Where(r=>r.Current!=null).All(r=>r.Trend.Points.Length==7),"Période commune 7 jours");market.SetPeriod(3);
        var details=MarketDescendants(market).OfType<CheckBox>().Single(c=>c.Content?.ToString()=="Détails de pêche");details.IsChecked=true;
        var table=MarketDescendants(market).OfType<DataGrid>().Single();Check(table.Columns.Skip(7).All(c=>c.Visibility==Visibility.Visible),"Anciennes colonnes secondaires disponibles");details.IsChecked=false;
        market.SetQuickFilter(2);var notOwned=market.VisibleRows.First();market.OpenFish(notOwned.Fish.Id,notOwned.Variant);await Idle();
        var absent=(MarketFishView)currentPage.View!;Check(absent.Finance.Quantity==0&&absent.Finance.StockValue==0,"Fiche non possédée");
        var inverse=MarketDescendants(absent).OfType<Button>().Single(b=>b.Content?.ToString()=="Voir dans mon inventaire");Check(!inverse.IsEnabled,"Retour inventaire désactivé si non possédé");Capture("unowned");BackToPreviousPage();market.SetQuickFilter(0);
        var chosen=market.VisibleRows.First(r=>r.OwnedQuantity>0&&r.Trend.Change>0);market.OpenFish(chosen.Fish.Id,Variant.Shiny);await Idle();var detail=(MarketFishView)currentPage.View!;
        Check(detail.SelectedVariant==Variant.Shiny&&detail.Finance.Quantity==1,"Quantité Shiny seule");
        for(int p=0;p<4;p++){detail.SetPeriod(p);var expected=MarketFinance.Build(model.History(chosen.Fish.Id,Variant.Shiny),p,DateOnly.FromDateTime(DateTime.UtcNow),1,0);Check(detail.Finance.Trend.Minimum==expected.Trend.Minimum&&detail.Finance.Trend.Maximum==expected.Trend.Maximum&&detail.Finance.Trend.Mean==expected.Trend.Mean&&detail.Finance.StockPeriodChange==expected.StockPeriodChange,"Période et finances synchronisées "+p);}
        var buyCount=model.Sales.Length;
        MarketDescendants(detail).OfType<Button>().Single(b=>b.Content?.ToString()=="Voir dans mon inventaire").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));await Idle();var inv=(InventoryView)currentPage.View!;
        Check(inv.VisibleSortedRows.Length==1&&inv.VisibleSortedRows[0].FishId==chosen.Fish.Id&&inv.VisibleSortedRows[0].Variant==Variant.Shiny&&inv.SelectedCaptureIds.Length==1,"Navigation inverse par identifiant et variante");Capture("inventory-target");
        foreach(var expander in MarketDescendants(inv).OfType<Expander>().ToArray())expander.IsExpanded=true;await Idle();
        MarketDescendants(inv).OfType<Button>().Single(b=>b.Content?.ToString()=="Afficher tout l’inventaire").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));Check(inv.VisibleSortedRows.Length==600,"Effacement filtre ciblé");
        BackToPreviousPage();BackToPreviousPage();
        market.OpenFish(chosen.Fish.Id,Variant.Normal);await Idle();BackToPreviousPage();
        foreach(var criterion in new[]{"up","down","stable","rare","missing"}){
            var row=criterion switch{"up"=>market.VisibleRows.First(r=>r.Trend.Change>0),"down"=>market.VisibleRows.First(r=>r.Trend.Change<0),"stable"=>market.VisibleRows.First(r=>r.Trend.Points.Length>1&&r.Trend.Minimum==r.Trend.Maximum),"rare"=>market.VisibleRows.OrderByDescending(r=>r.Fish.Stars).First(),_=>market.VisibleRows.First(r=>r.Current==null)};
            market.OpenFish(row.Fish.Id,Variant.Normal);await Idle();var card=(MarketFishView)currentPage.View!;
            Check(card.FishId==row.Fish.Id&&card.Finance.Quantity==row.OwnedQuantity,"Fiche "+criterion);
            Check(card.Chart.PointCount==row.Trend.Points.Length,"Points réels "+criterion);
            var colored=MarketDescendants(card.Chart).OfType<Line>().Where(l=>l.StrokeThickness==2.5).ToArray();
            if(criterion is "up" or "down")Check(colored.Length>0&&colored.All(l=>((SolidColorBrush)l.Stroke).Color==(criterion=="up"?ColorsOf("#72DEB6"):ColorsOf("#FF7F89"))),"Couleur des segments "+criterion);
            Capture(criterion);BackToPreviousPage();
        }
        var old=model.Latest(chosen.Fish.Id,Variant.Shiny)!;market.OpenFish(chosen.Fish.Id,Variant.Shiny);await Idle();var live=(MarketFishView)currentPage.View!;live.SetPeriod(0);
        var corrected=old with{Value=old.Value+5,ObservedUtc=DateTimeOffset.UtcNow,PublishedChange=3};model.Store.Import(new(1,[],[],[],[corrected]));model.Reload();await Idle();Check(live.Finance.Current!.Value==corrected.Value&&live.Finance.Trend.Points.Length==7&&live.Finance.Quantity==1,"Rafraîchissement fiche sans perdre la période");BackToPreviousPage();await Idle();Check(market.VisibleRows.Single(r=>r.Fish.Id==chosen.Fish.Id).CurrentValue==corrected.Value,"Rafraîchissement de la liste au retour");
        var longFish=model.Fish.First(f=>!model.Prices.Any(p=>p.FishId==f.Id)) with{Name="Poisson de test au nom exceptionnellement long pour contrôler la lisibilité et la troncature sans perdre l’identité"};model.Store.Import(new(1,[longFish],[],[],[]));model.Reload();market.SetFilters(longFish.Name,null,null);await Idle();Capture("long-name");market.OpenFirst();await Idle();Capture("long-name-detail");BackToPreviousPage();market.SetFilters("",null,null);
        var source=market.VisibleRows.First(r=>r.Current!=null);var missingFish=model.Fish.First(f=>!model.Prices.Any(p=>p.FishId==f.Id));
        model.Store.Import(new(1,[],[],[],[new Price(missingFish.Id,Variant.Normal,DateOnly.FromDateTime(DateTime.UtcNow),25,null,DateTimeOffset.UtcNow,missingFish.Source)]));model.Reload();market.OpenFish(missingFish.Id,Variant.Normal);await Idle();var single=(MarketFishView)currentPage.View!;Check(single.Chart.PointCount==1&&single.Finance.Position==null&&single.Finance.LastDifference==null,"Relevé unique neutre");Capture("single");BackToPreviousPage();
        var portraitCache=Path.Combine(model.Store.Root,"fish-portraits");Directory.CreateDirectory(portraitCache);
        int copied=0;foreach(var f in model.Fish.OrderBy(f=>f.Name).Take(12).Concat([source.Fish])){var png=Path.Combine("C:/Users/remyd/AppData/Local/FishaoCompanion/fish-portraits",f.Id+".png");if(File.Exists(png)){File.Copy(png,Path.Combine(portraitCache,f.Id+".png"),true);copied++;}}
        Check(copied>0,"PNG wiki existants utilisés sans réseau pour le rendu");
        foreach(int theme in Enumerable.Range(0,4)){
            ThemeChoice.SelectedIndex=theme;
            foreach(double width in new[]{720d,1100d}){
                Width=width;Height=800;await Idle();Check(table.ActualHeight>0&&table.RowHeight==43,"Densité liste "+theme+"/"+width);
                foreach(var selectedCell in MarketDescendants(table).OfType<DataGridCell>().Where(c=>c.IsSelected)){Check(selectedCell.Background is SolidColorBrush b&&b.Color.R<100&&b.Color.G<100&&b.Color.B<100,"Sélection sombre et lisible "+theme+"/"+width);}
                Capture($"list-theme{theme}-{width}");
                market.OpenFish(source.Fish.Id,Variant.Normal);await Idle();var card=(MarketFishView)currentPage.View!;Width=width;await Idle();
                Check(card.Chart.ActualWidth>200&&card.Portrait.Width==80,"Graphique et portrait contenus "+theme+"/"+width);Capture($"detail-theme{theme}-{width}");
                if(theme==0&&width==1100){foreach(int dpi in new[]{144,192}){var render=new RenderTargetBitmap((int)(ActualWidth*dpi/96),(int)(ActualHeight*dpi/96),dpi,dpi,PixelFormats.Pbgra32);render.Render(this);var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(render));using var file=File.Create(Path.ChangeExtension(report,null)+$"-render-{dpi}dpi.png");png.Save(file);Check(render.PixelWidth==(int)(ActualWidth*dpi/96),"Rendu hors écran "+dpi+" DPI");}}
                BackToPreviousPage();
            }
        }
        ThemeChoice.SelectedIndex=0;Width=1100;await Idle();
        Check(model.Inventory.Select(c=>c.Id).Order().SequenceEqual(originalStock)&&model.Sales.Length==buyCount,"Navigation sans action de vente ni stock modifié");Check(model.Prices.Length==originalPrices+1,"Historique préservé, un cas unique ajouté seulement");
        var realized=Enumerable.Range(0,table.Items.Count).Count(i=>table.ItemContainerGenerator.ContainerFromIndex(i) is DataGridRow);Check(realized>0&&realized<50,"Virtualisation réelle sur plusieurs centaines de poissons");
        Capture("list-final");File.WriteAllText(Path.ChangeExtension(report,null)+"-checks.json",JsonSerializer.Serialize(new{Success=true,Count=checks.Count,Checks=checks,NativeDpi=VisualTreeHelper.GetDpi(this).PixelsPerInchX,OffscreenOnlyDpi=new[]{144,192}},Store.Json));
    }
    private static Color ColorsOf(string color)=>(Color)ColorConverter.ConvertFromString(color);
}
