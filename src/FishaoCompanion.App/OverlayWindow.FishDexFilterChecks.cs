using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using FishaoCompanion.Core;
using FishaoCompanion.Infrastructure;
namespace FishaoCompanion.App;
public partial class App
{
    private static DataBundle FishDexFilterFixture(DataBundle seed)
    {
        var fish=seed.Fish.OrderBy(f=>f.Name).Take(6).ToArray();
        string[][] places=[["Pinheira Beach","Club area (Fresh water pond)"],["Pinheira Beach"],["Club area (Fresh water pond)"],["Pinheira Beach"],["Cool Mountain"],["Laketown"]];
        for(int i=0;i<6;i++)fish[i]=fish[i] with{Areas=places[i]};var shiny=fish.Take(4).Select(f=>f.Id).ToHashSet();var ids=fish.Select(f=>f.Id).ToHashSet();
        return seed with{Fish=fish,Areas=seed.Areas.Where(a=>new[]{"Pinheira Beach","Club area","Cool Mountain","Laketown"}.Contains(a.Name)).ToArray(),Prices=seed.Prices.Where(p=>ids.Contains(p.FishId)&&(p.Variant==Variant.Normal||shiny.Contains(p.FishId))).ToArray()};
    }
}
public partial class OverlayWindow
{
    internal async Task<object> CheckFishDexFilters(string report)
    {
        var checks=new List<string>();void Check(bool ok,string label){if(!ok)throw new InvalidOperationException(label);checks.Add(label);}
        async Task Idle()=>await Dispatcher.InvokeAsync(()=>{},DispatcherPriority.ApplicationIdle);
        IEnumerable<DependencyObject> Descendants(DependencyObject node){for(int i=0;i<VisualTreeHelper.GetChildrenCount(node);i++){var c=VisualTreeHelper.GetChild(node,i);yield return c;foreach(var n in Descendants(c))yield return n;}}
        OpenFishDexPanel();Width=1050;Height=900;await Idle();var view=(FishDexView)currentPage.View!;var ids=model.Store.Get<string[]>("filter-fixture-ids",[]);var fish=ids.Select(id=>model.Fish.Single(f=>f.Id==id)).ToArray();
        void Click(string kind,string value)=>Descendants(view).OfType<Button>().Single(b=>AutomationProperties.GetAutomationId(b)=="FishDex-"+kind+"-"+value).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        foreach(var z in model.FishDex.Zones)view.ToggleZone(z.Name);await Idle();
        var proofBefore=JsonSerializer.Serialize(model.Store.ReadFishDex(),Store.Json);var itemSource=view.List.ItemsSource;var keys=view.List.Items.OfType<FishDexRow>().Where(r=>r.Fish!=null).Select(r=>(r.Zone.Name,r.Fish!.Id)).ToArray();Check(keys.Distinct().Count()==keys.Length,"Aucun doublon par espèce et zone");
        bool[][] expected=[ [true,true,true,false,false,false,true,true,true], [true,true,true,true,true,false,true,false,true], [true,true,true,true,false,true,true,true,false], [true,true,true,true,true,true,false,false,false], [true,true,false,false,false,false,true,true,false], [true,true,false,true,true,false,false,false,false] ];
        foreach(var collection in Enum.GetValues<FishDexCollectionFilter>())foreach(var variant in Enum.GetValues<FishDexVariantFilter>()){
            Click("Collection",collection.ToString());Click("Variant",variant.ToString());await Idle();int cell=(int)collection*3+(int)variant;
            var wanted=ids.Where((id,i)=>expected[i][cell]).Order().ToArray();Check(view.MatchingFishIds.SequenceEqual(wanted),"Matrice d’espèces "+collection+"/"+variant);
            foreach(var (id,i) in ids.Select((id,i)=>(id,i)))Check(view.MatchingFishIds.Contains(id)==expected[i][cell],"État "+i+" : "+collection+"/"+variant);
            Check(view.List.Items.OfType<FishDexRow>().Where(r=>r.Fish!=null).Select(r=>r.Fish!.Id).Distinct().Order().SequenceEqual(wanted),"Lignes et regroupement "+collection+"/"+variant);
            Check(view.List.Items.OfType<FishDexRow>().Where(r=>r.Fish==null).All(r=>r.Zone.Fish.Any(f=>wanted.Contains(f.Id))),"Aucune zone vide "+collection+"/"+variant);
            var first=view.List.Items.OfType<FishDexRow>().FirstOrDefault(r=>r.Fish!=null);if(first!=null)view.List.ScrollIntoView(first);await Idle();
            foreach(var line in Descendants(view.List).OfType<FishDexLine>().Where(l=>l.DataContext is FishDexRow r&&r.Fish!=null)){
                var row=(FishDexRow)line.DataContext;int index=Array.IndexOf(ids,row.Fish!.Id);var boxes=Descendants(line).OfType<CheckBox>().ToArray();Check(boxes.Any(b=>b.Content?.ToString()=="Normal")== (variant!=FishDexVariantFilter.Shiny),"Colonne Normal "+collection+variant+index);Check(boxes.Any(b=>b.Content?.ToString()=="✦ Shiny")== (variant!=FishDexVariantFilter.Normal&&index<4),"Colonne Shiny "+collection+variant+index);
            }
            var p=view.SelectedProgress;Check((p.Total,p.Unlocked,p.Remaining)==(variant==FishDexVariantFilter.All?10:variant==FishDexVariantFilter.Normal?6:4,variant==FishDexVariantFilter.All?5:variant==FishDexVariantFilter.Normal?3:2,variant==FishDexVariantFilter.All?5:variant==FishDexVariantFilter.Normal?3:2),"Compteurs sélectionnés hors filtre de collection "+collection+variant);
            Check(model.FishDex.Progress().Total==10&&model.FishDex.Progress().Unlocked==5,"Global invariant "+collection+variant);
            Check(ReferenceEquals(itemSource,view.List.ItemsSource),"Source observable conservée "+collection+variant);
        }
        Check(proofBefore==JsonSerializer.Serialize(model.Store.ReadFishDex(),Store.Json)&&model.Inventory.Length==0&&model.Sales.Length==0,"Filtrer ne modifie aucune preuve ni quantité");
        Click("Collection","Missing");Click("Variant","Normal");await Idle();Check(view.MatchingVariantCount==3,"Trois variantes Normal restantes sans doublon multi-zone");SaveInventoryScreenshot(Path.ChangeExtension(report,null)+"-missing-normal.png");
        Click("Variant","Shiny");await Idle();Check(view.MatchingVariantCount==2&&!view.MatchingFishIds.Contains(ids[4])&&!view.MatchingFishIds.Contains(ids[5]),"Deux Shiny restantes, variantes inexistantes exclues");SaveInventoryScreenshot(Path.ChangeExtension(report,null)+"-missing-shiny.png");
        Click("Variant","All");await Idle();Check(view.MatchingVariantCount==5&&view.MatchingFishIds.Length==4,"Toutes variantes : cinq variantes, quatre espèces");SaveInventoryScreenshot(Path.ChangeExtension(report,null)+"-missing-all.png");
        var search=Descendants(view).OfType<TextBox>().Single();var rarity=Descendants(view).OfType<ComboBox>().Single(c=>c.Items.Contains("Toutes les raretés"));
        Click("Variant","Shiny");search.Text=fish[1].Name.ToUpperInvariant();rarity.SelectedIndex=fish[1].Stars;await Idle();Check(view.MatchingFishIds.SequenceEqual(new[]{ids[1]}),"Recherche et rareté combinées");
        Click("Variant","Normal");await Idle();Check(view.MatchingFishIds.Length==0&&view.SelectedProgress.Remaining==0,"Normal déjà débloqué exclu malgré Shiny manquant");
        rarity.SelectedIndex=fish[1].Stars==1?2:1;Check(view.MatchingFishIds.Length==0,"Rareté incompatible exclue");view.SetFilters("",0,0);await Idle();
        var accessible=Descendants(view).OfType<CheckBox>().Single(c=>c.Content?.ToString()=="Zones accessibles");accessible.IsChecked=true;accessible.RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent));await Idle();Check(view.MatchingFishIds.Order().SequenceEqual(new[]{ids[0],ids[1],ids[3],ids[5]}.Order()),"Accès selon niveau et confirmations combiné");accessible.IsChecked=false;accessible.RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent));
        view.ToggleZone("Pinheira Beach");model.Reload();await Idle();Check(!view.IsZoneExpanded("Pinheira Beach")&&view.List.Items.OfType<FishDexRow>().Where(r=>r.Zone.Name=="Pinheira Beach").All(r=>r.Fish==null),"Zone repliée conservée au rechargement");view.ToggleZone("Pinheira Beach");await Idle();
        var scroll=Descendants(view.List).OfType<ScrollViewer>().First();scroll.ScrollToEnd();await Idle();double offset=scroll.VerticalOffset;Check(offset>0,"Fixture défilante");model.Reload();await Idle();Check(Math.Abs(scroll.VerticalOffset-offset)<.01,"Position de défilement conservée au rechargement");
        Click("Collection","Missing");Click("Variant","Normal");await Idle();view.OpenMarket(ids[0],Variant.Normal);await Idle();var market=(MarketFishView)currentPage.View!;
        var normal=Descendants(market).OfType<CheckBox>().Single(c=>c.Content?.ToString()=="Normal");normal.IsChecked=true;normal.RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent));BackToPreviousPage();BackToPreviousPage();await Idle();
        Check(ReferenceEquals(currentPage.View,view)&&view.SelectedCollectionFilter==FishDexCollectionFilter.Missing&&view.SelectedVariantFilter==FishDexVariantFilter.Normal,"Retour Market conserve les deux filtres");
        Check(!view.MatchingFishIds.Contains(ids[0])&&!view.List.Items.OfType<FishDexRow>().Any(r=>r.Zone.Name=="Pinheira Beach"),"Déblocage Market retire poisson et zone Normal complétée");Check(model.Inventory.Length==0&&model.Sales.Length==0,"Validation Market sans inventaire ni vente fictive");
        Click("Collection","Unlocked");await Idle();var manualRow=view.List.Items.OfType<FishDexRow>().First(r=>r.Fish?.Id==ids[0]);view.List.ScrollIntoView(manualRow);await Idle();
        var line0=Descendants(view.List).OfType<FishDexLine>().First(l=>l.DataContext is FishDexRow r&&r.Fish?.Id==ids[0]);normal=Descendants(line0).OfType<CheckBox>().Single(c=>c.Content?.ToString()=="Normal");normal.IsChecked=false;normal.RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Primitives.ButtonBase.ClickEvent));await Idle();Check(!view.MatchingFishIds.Contains(ids[0]),"Correction FishDex actualise Débloqués immédiatement");
        Click("Collection","Missing");await Idle();Check(view.MatchingFishIds.Contains(ids[0])&&view.IsZoneExpanded("Pinheira Beach")&&view.List.Items.OfType<FishDexRow>().Any(r=>r.Zone.Name=="Pinheira Beach"&&r.Fish!=null),"Zone réapparaît avec son état développé");
        model.RecordAutomatic(new(ids[2],fish[2].Name,Variant.Normal,null,null,"filter-automatic",DateTimeOffset.UtcNow));await Idle();Check(!view.MatchingFishIds.Contains(ids[2])&&view.SelectedCollectionFilter==FishDexCollectionFilter.Missing&&view.SelectedVariantFilter==FishDexVariantFilter.Normal,"Capture validée disparaît sans réinitialiser les filtres");Check(view.SelectedProgress.Remaining==2,"Compteur Normal décrémenté immédiatement");
        Click("Variant","Shiny");await Idle();Check(view.SelectedProgress.Remaining==2&&view.MatchingFishIds.Order().SequenceEqual(new[]{ids[0],ids[1]}.Order()),"Déblocage Normal ne modifie pas les manquants Shiny");
        Check(model.Store.ReadFishDex().Select(p=>p.Reference).Distinct().Count()==model.Store.ReadFishDex().Length,"Preuves sans doublons");HideFishDexDiscovery(null,EventArgs.Empty);
        Width=600;await Idle();SaveInventoryScreenshot(Path.ChangeExtension(report,null)+"-compact.png");
        var focused=model.Fish.Single(f=>f.Id==ids[0]);var extended=focused with{Areas=focused.Areas.Concat("ABCDEFGH".Select(c=>"Palm island (zone "+c+")")).ToArray()};model.Store.Import(new(1,[extended],[],[],[]));model.Reload();view.FocusFish(ids[0],Variant.Normal);await Idle();scroll.ScrollToEnd();await Idle();offset=scroll.VerticalOffset;Check(offset>0,"Navigation ciblée avec plusieurs sous-zones défilantes");model.Reload();await Idle();Check(Math.Abs(scroll.VerticalOffset-offset)<.01,"Actualisation ciblée conserve aussi le défilement");
        return new{Count=checks.Count,Checks=checks,MatrixStates=6,FilterCombinations=9,ServicesStarted=false};
    }
}
