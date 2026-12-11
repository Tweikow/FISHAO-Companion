using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Automation;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using FishaoCompanion.Core;
using FishaoCompanion.Infrastructure;
namespace FishaoCompanion.App;
public partial class App
{
    private async Task Phase3Checks(string[] args)
    {
        ShutdownMode=ShutdownMode.OnExplicitShutdown;string report=Path.GetFullPath(args[Array.IndexOf(args,"--report")+1]);Directory.CreateDirectory(Path.GetDirectoryName(report)!);OverlayWindow? overlay=null;
        try{
            string root=Path.Combine(Environment.CurrentDirectory,".tools","phase3-ui-"+Guid.NewGuid().ToString("N"));var source=new Store(Path.Combine(root,"v1"));source.Import(Exchange.ReadJson(Path.Combine(AppContext.BaseDirectory,"assets","seed.json")));var f=source.Read<Fish>("Fish").First(x=>x.Name=="Goldfish");var now=DateTimeOffset.UtcNow;source.SaveSession(new("fixture",now));source.AddCatch(new("fixture-catch","fixture",f.Id,Variant.Normal,19,"Pinheira Beach","Dough",now,54,0,null,Origin:"Ocr"),new("fixture-attempt","fixture","Pinheira Beach","Dough",true,0,0,0,now,"fixture-catch",CostKnown:false));
            var store=source.MigrateIsolatedCopy(Path.Combine(root,"v2"));store.Set("profile",new Profile(40));store.Set("overlay-layout-v4",1);store.Set("overlay-motion",false);store.Set("farm-rarities-v1",new[]{1,2,3,4,5});store.Set("farm-line-level",20);using var model=new Workspace(store);overlay=new OverlayWindow(model,false);MainWindow=overlay;overlay.Show();await Dispatcher.InvokeAsync(()=>{},DispatcherPriority.ApplicationIdle);
            object ui=await overlay.CheckPhase3Views(Path.GetDirectoryName(report)!);overlay.Close();using(var restarted=new Workspace(new Store(store.Root))){overlay=new OverlayWindow(restarted,false);MainWindow=overlay;overlay.Show();await Dispatcher.InvokeAsync(()=>{},DispatcherPriority.ApplicationIdle);if(!overlay.NavigationExpanded)throw new InvalidOperationException("État de navigation non restauré à la réouverture.");}
            File.WriteAllText(report,JsonSerializer.Serialize(new{Success=true,SyntheticData=true,Services=false,GameInput=false,Ui=ui},Store.Json));overlay.Close();Shutdown();
        }catch(Exception e){File.WriteAllText(report,JsonSerializer.Serialize(new{Success=false,Error=e.ToString()},Store.Json));overlay?.Close();Shutdown(1);}
    }
}
public partial class OverlayWindow
{
    internal async Task<object> CheckPhase3Views(string output)
    {
        var checks=new List<string>();void Check(bool valid,string name){if(!valid)throw new InvalidOperationException(name);checks.Add(name);}async Task Idle()=>await Dispatcher.InvokeAsync(()=>{},DispatcherPriority.ApplicationIdle);
        void Capture(string name,double dpi=96){UpdateLayout();var bitmap=new RenderTargetBitmap((int)Math.Ceiling(ActualWidth*dpi/96),(int)Math.Ceiling(ActualHeight*dpi/96),dpi,dpi,PixelFormats.Pbgra32);bitmap.Render(this);var encoder=new PngBitmapEncoder();encoder.Frames.Add(BitmapFrame.Create(bitmap));using var file=File.Create(Path.Combine(output,name+".png"));encoder.Save(file);}
        navigationSizing=true;SetDisplayBounds(900,170,CurrentWorkArea.Left+20,CurrentWorkArea.Top+20);compactNavigationHeight=170;navigationSizing=false;ApplyNavigationLayout();await Idle();OverlayStatus.Text="Données synthétiques · aucun service de jeu";Capture("phase3-collapsed");var before=BannerPortrait.PointToScreen(new Point());double width=Width,left=Left,top=Top;var snapshot=model.Statistics;
        SetNavigationExpanded(true);await Idle();Check(NavigationExpanded,"Poignée : déploiement");Check(Math.Abs(Width-width)<.1&&Math.Abs(Left-left)<.1&&Math.Abs(Top-top)<.1,"Largeur et position conservées");var after=BannerPortrait.PointToScreen(new Point());Check((before-after).Length<1,"Dernier poisson immobile au déploiement");Check(ReferenceEquals(snapshot,model.Statistics),"Aucun rechargement du Workspace sur le changement de mode");Capture("phase3-expanded");Capture("phase3-expanded-144dpi",144);
        var cards=Descendants(homeNavigation!).OfType<Button>().Where(x=>AutomationProperties.GetAutomationId(x).StartsWith("HomeCard-")).ToArray();Check(cards.Length==8,"Huit cartes et descriptions");
        for(int i=0;i<8;i++){ShowHome();SetNavigationExpanded(true);await Idle();cards=Descendants(homeNavigation!).OfType<Button>().Where(x=>AutomationProperties.GetAutomationId(x).StartsWith("HomeCard-")).ToArray();cards.Single(x=>AutomationProperties.GetAutomationId(x)=="HomeCard-"+i).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));await Idle();Check(currentPage.View!=null,"Destination intégrée "+i);BackToPreviousPage();await Idle();Check(currentPage.View==null&&NavigationExpanded,"Retour normal conserve l’état "+i);}
        foreach(double w in new[]{620d,900d}){ShowHome();navigationSizing=true;SetDisplayBounds(w,188,CurrentWorkArea.Left+20,CurrentWorkArea.Top+20);compactNavigationHeight=170;navigationSizing=false;ApplyNavigationLayout();SetNavigationExpanded(true);await Idle();Check(Width==w&&Height<=CurrentWorkArea.Height,"Disposition bornée à l’écran · "+w);}
        ShowHome();SetNavigationExpanded(false);navigationSizing=true;SetDisplayBounds(900,188,CurrentWorkArea.Right-900,CurrentWorkArea.Bottom-240);compactNavigationHeight=170;navigationSizing=false;ApplyNavigationLayout();double edgeTop=Top;SetNavigationExpanded(true);await Idle();Check(Math.Abs(Top-edgeTop)<1&&homeNavigation!.ScrollableHeight>0,"Bord d’écran : bannière stable et navigation défilante");Capture("phase3-edge");
        ShowHome();SetNavigationExpanded(false);Check(!NavigationExpanded&&model.Store.Get("home-navigation-expanded-v1",true)==false,"Retour compact et persistance");
        var farm=new FarmView(this,model);OpenPage("Farm intelligent",farm,false,1100,900);await Idle();farm.SetRarities([1,2,3,4,5]);
        farm.SelectBait("Meilleur appât");farm.SetAllowCoins(false);
        foreach(int count in new[]{50,100,250,500,1000,2000}){farm.SetEstimatedCasts(count);await Idle();Check(farm.EstimatedCasts==count&&farm.Plans.All(x=>x.Casts==count&&x.CostFc==0),"Lancers Farm "+count);Check(farm.Plans.Select(x=>x.Net).SequenceEqual(farm.Plans.Select(x=>x.Net).OrderDescending()),"Classement net "+count);Check(farm.BestPlanDisplayed,"Meilleur plan affiché "+count);}
        farm.SetEstimatedCasts(0);Check(farm.EstimatedCasts==2000,"Saisie invalide conserve le calcul");farm.SetEstimatedCasts(1000);
        farm.SetLineLevel(7);Check(farm.Plans.All(x=>x.LineCm==100),"Ligne appliquée");
        farm.SetRarities([4,5]);Check(farm.VisibleFish.All(x=>x.Fish.Stars>=4),"Raretés filtrées");farm.SetRarities([1,2,3,4,5]);
        OverlayStatus.Text="Données synthétiques · services de jeu désactivés";Capture("phase3-farm-profit");
        Check(!Descendants(farm).OfType<Button>().Any(x=>x.Content?.ToString() is "Fiche Marché" or "Fiche FishDex" or "Informations de zone"),"Boutons Farm obsolètes absents");
        var grid=Descendants(farm).OfType<DataGrid>().Single();if(grid.Items.Count>0){grid.SelectedIndex=0;var row=(FarmFishEntry)grid.SelectedItem;Check(row.ProbabilityKnown,"Probabilité Normal documentée");farm.OpenFish();await Idle();Check(currentPage.View is MarketFishView detail&&detail.FishId==row.Fish.Id&&detail.SelectedVariant==Variant.Normal,"Navigation Market exacte Normal");BackToPreviousPage();await Idle();}
        ShowHome();SetNavigationExpanded(true);await Idle();Check(model.Store.Get("home-navigation-expanded-v1",false),"Préférence dépliée persistée");
        return new{Checks=checks,InputSent=false,OffscreenRenderDpi=new[]{96,144},Note="Rendu natif inspecté ; coordonnées WPF en DIP. Pas de validation sur tous les moniteurs physiques."};
    }
}
