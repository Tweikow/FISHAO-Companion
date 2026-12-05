using System.Diagnostics;
using System.Globalization;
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
public partial class OverlayWindow
{
    internal async Task<object> CheckExperience(string report)
    {
        var checks=new List<string>();var examples=new List<object>();var times=new List<double>();
        void Check(bool ok,string label){if(!ok)throw new InvalidOperationException(label);checks.Add(label);}
        async Task Idle()=>await Dispatcher.InvokeAsync(()=>{},DispatcherPriority.ApplicationIdle);
        string prefix=Path.ChangeExtension(report,null);
        void Capture(string suffix)=>SaveInventoryScreenshot(prefix+"-"+suffix+".png");
        var inventory=new InventoryView(this,model);OpenPage("Mon inventaire",inventory,false,1250,900);await Idle();
        foreach(var metric in new[]{"Minimum","Mean","Maximum"}){inventory.SortByHeader(metric);var rows=inventory.VisibleSortedRows;var values=rows.Select(r=>metric=="Minimum"?(double?)r.Minimum:metric=="Mean"?r.Mean:r.Maximum);Check(values.SequenceEqual(values.Order()),"Tri numérique "+metric);}
        foreach(int period in Enumerable.Range(0,4)){inventory.SetHistoryPeriod(period);foreach(var row in inventory.GroupedRows){var finance=MarketFinance.Build(model.History(row.FishId,row.Variant),period,DateOnly.FromDateTime(DateTime.UtcNow),row.Quantity,0);Check(row.Minimum==finance.Trend.Minimum&&row.Mean==finance.Trend.Mean&&row.Maximum==finance.Trend.Maximum&&row.Position==finance.Position,"Finances communes "+period+"/"+row.FishId+row.Variant);}}
        var selected=inventory.GroupedRows.First();var tip=(ToolTip)InventoryPricePresentation.Instance.Convert(selected,typeof(object),null!,CultureInfo.CurrentCulture);
        tip.PlacementTarget=inventory;tip.IsOpen=true;await Idle();Check(tip.ActualWidth<=340&&tip.ActualHeight<520,"Infobulle compacte mesurée");
        CaptureElement(tip,prefix+"-tooltip.png",96);tip.IsOpen=false;
        Capture("inventory");
        var rowWithChange=inventory.GroupedRows.First(r=>r.MarketChange!=null);var fish=model.Fish.Single(f=>f.Id==rowWithChange.FishId);var detail=new MarketFishView(this,model,fish,rowWithChange.Variant);OpenPage(fish.Name,detail,false,1050,900);await Idle();
        var texts=MarketDescendants(detail).OfType<TextBlock>().ToArray();Check(!texts.Any(t=>t.Text.StartsWith("Variation publiée :")),"Ligne redondante supprimée");
        var price=texts.Single(t=>t.Text=="PRIX ACTUEL");var change=texts.Single(t=>t.Text==$"{rowWithChange.MarketChange:+0.##;-0.##;0} %");
        Check(change.TranslatePoint(new Point(),detail).Y>price.TranslatePoint(new Point(),detail).Y&&Math.Abs(change.TranslatePoint(new Point(),detail).X-price.TranslatePoint(new Point(),detail).X)<160,"Variation officielle sous le prix");
        foreach(string label in new[]{"Lieu de pêche","Appâts compatibles","Taille documentée"})Check(texts.Count(t=>t.Text==label)==1,"Information essentielle unique : "+label);
        Capture("market");
        foreach(int theme in Enumerable.Range(0,4)){ThemeChoice.SelectedIndex=theme;await Idle();Capture("market-theme"+theme);foreach(int dpi in new[]{144,192})CaptureElement(detail,prefix+$"-market-theme{theme}-dpi{dpi}.png",dpi);}
        ThemeChoice.SelectedIndex=0;
        // Public observed prices, distinct from the synthetic financial fixture above.
        string cache=Path.Combine(Environment.CurrentDirectory,".tools","farm-market-current.html");
        var seed=Exchange.ReadJson(Path.Combine(AppContext.BaseDirectory,"assets","seed.json"));
        var observed=new DateTimeOffset(File.GetLastWriteTimeUtc(cache));
        var prices=MarketPublicPage.Parse(File.ReadAllText(cache),MarketPublicPage.Url,observed,seed.Fish).Prices;
        var farmStore=new Store(Path.Combine(Environment.CurrentDirectory,".tools","farm-target-check-"+Guid.NewGuid().ToString("N")));farmStore.Import(seed with{Prices=prices});using var farmModel=new Workspace(farmStore);farmModel.SaveProfile(new(33));farmStore.Set("farm-casts",1000);farmStore.Set("farm-line-level",6);farmModel.Reload();
        var farm=new FarmView(this,farmModel);OpenPage("Farm du jour",farm,false,1100,900);await Idle();
        foreach(int rarity in Enumerable.Range(1,5)){
            var watch=Stopwatch.StartNew();farm.SetRarities([rarity]);await Idle();watch.Stop();times.Add(watch.Elapsed.TotalMilliseconds);
            Check(farm.Plans.All(p=>p.Zone.Fish.All(f=>f.Fish.Stars==rarity)&&PlayerProgress.CanFarm(p.Zone.Area,farmModel.Profile)),"Sélection réellement calculée "+rarity);
            Check(farm.BestPlanDisplayed,"Premier net ciblé affiché "+rarity);
            examples.Add(new{Rarity=rarity,Level=33,LineCm=90,Plans=farm.Plans.Take(3).Select(p=>new{p.Name,Bait=p.Bait.Name,Rod=p.Rod.Name,p.ExpectedTargets,p.ExpectedOthers,p.TargetProbability,p.Gross,p.OtherGross,p.CostFb,p.CostFc,p.Net,p.PotentialNet,p.CostPerTarget}).ToArray()});Capture("farm-"+rarity);
        }
        farm.SetRarities([4,5]);await Idle();Check(farm.Plans.All(p=>p.Zone.Fish.All(f=>f.Fish.Stars is 4 or 5)),"Sélection multiple 4–5");Capture("farm-45");farm.SetRarities([]);Check(farm.Plans.Length==0,"Sélection vide explicite");farm.SetRarities([1,2,3,4,5]);await Idle();Check(farm.TwoCardsAligned,"Deux colonnes Farm alignées");Capture("farm-all");
        foreach(int theme in Enumerable.Range(0,4)){ThemeChoice.SelectedIndex=theme;await Idle();Capture("farm-theme"+theme);}
        ThemeChoice.SelectedIndex=0;
        Check(model.Sales.Length==0&&model.Inventory.Length==900,"Aucune vente ou capture de test appliquée");
        File.WriteAllText(prefix+"-checks.json",JsonSerializer.Serialize(new{Success=true,Count=checks.Count,Checks=checks},Store.Json));
        return new{Checks=checks.Count,Examples=examples,FarmPriceObservedUtc=observed,FarmPriceCount=prices.Length,RecalculateMeanMs=times.Average(),RecalculateMaxMs=times.Max(),RealGameplay=false};
    }
    private static void CaptureElement(FrameworkElement element,string path,int dpi)
    {
        element.UpdateLayout();var render=new RenderTargetBitmap((int)Math.Ceiling(element.ActualWidth*dpi/96),(int)Math.Ceiling(element.ActualHeight*dpi/96),dpi,dpi,PixelFormats.Pbgra32);render.Render(element);var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(render));using var file=File.Create(path);png.Save(file);
    }
}
