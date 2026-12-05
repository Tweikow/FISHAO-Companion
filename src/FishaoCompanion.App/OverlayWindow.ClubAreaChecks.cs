using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using FishaoCompanion.Core;
using FishaoCompanion.Infrastructure;
namespace FishaoCompanion.App;
public partial class OverlayWindow
{
    internal async Task<object> CheckClubAreas(string report)
    {
        var checks=new List<string>();void Check(bool ok,string label){if(!ok)throw new InvalidOperationException(label);checks.Add(label);}
        async Task Idle()=>await Dispatcher.InvokeAsync(()=>{},DispatcherPriority.ApplicationIdle);
        IEnumerable<DependencyObject> Descendants(DependencyObject node){for(int i=0;i<VisualTreeHelper.GetChildrenCount(node);i++){var c=VisualTreeHelper.GetChild(node,i);yield return c;foreach(var n in Descendants(c))yield return n;}}
        int stock=model.Inventory.Length,sales=model.Sales.Length;var market=new MarketView(this,model);OpenPage("Marché",market,false,1000,900);await Idle();
        var zone=Descendants(market).OfType<ComboBox>().Single(c=>c.ToolTip?.ToString()=="Afficher tous les poissons de cette zone");
        var variant=Descendants(market).OfType<ComboBox>().Single(c=>c.Items.Contains("Normal")&&c.Items.Contains("✦ Shiny"));
        var counts=new Dictionary<string,int>();
        Check(zone.Items.Contains("Club area"),"Club area global conservé");
        foreach(var area in new[]{"Club area (Fresh water pond)","Club area (Salt water pond)"}){
            Check(zone.Items.Contains(area),"Choix distinct : "+area);var expected=model.Fish.Where(f=>f.Areas.Contains(area)).Select(f=>f.Id).Order().ToArray();counts[area]=expected.Length;
            for(int v=0;v<2;v++){
                variant.SelectedIndex=v;market.SetFilters("",area,null);await Idle();Check(zone.SelectedItem?.ToString()==area,"Sous-zone sélectionnée "+area+v);
                Check(market.VisibleRows.Select(r=>r.Fish.Id).Order().SequenceEqual(expected),"Appartenance exacte "+area+v);Check(market.VisibleRows.All(r=>r.Variant==(v==0?Variant.Normal:Variant.Shiny)),"Variante conservée "+area+v);
                SaveInventoryScreenshot(Path.ChangeExtension(report,null)+(area.Contains("Fresh")?"-fresh":"-salt")+(v==0?"-normal":"-shiny")+".png");
                market.SetFilters("",area,"Dough");Check(market.VisibleRows.All(r=>r.Fish.Areas.Contains(area)&&r.Fish.Baits.Contains("Dough")),"Appât combiné "+area+v);
            }
        }
        market.SetFilters("","Club area",null);Check(market.VisibleRows.Length==model.Fish.Count(f=>f.Areas.Any(a=>a=="Club area"||a.StartsWith("Club area ("))),"Filtre parent reste agrégé");
        Check(stock==model.Inventory.Length&&sales==model.Sales.Length,"Inventaire et ventes inchangés");
        return new{Count=checks.Count,Checks=checks,Species=counts,ServicesStarted=false};
    }
}
