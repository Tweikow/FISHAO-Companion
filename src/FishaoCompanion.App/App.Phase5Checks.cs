using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using FishaoCompanion.Infrastructure;
namespace FishaoCompanion.App;
public partial class App
{
 private async Task Phase5Checks(string[] args){ShutdownMode=ShutdownMode.OnExplicitShutdown;string report=Path.GetFullPath(args[Array.IndexOf(args,"--report")+1]);Directory.CreateDirectory(Path.GetDirectoryName(report)!);OverlayWindow? window=null;try{var source=new Store(Path.Combine(Environment.CurrentDirectory,".tools","phase5-ui-"+Guid.NewGuid().ToString("N")));source.Import(Exchange.ReadJson(Path.Combine(AppContext.BaseDirectory,"assets","seed.json")));
 var fish=source.Read<FishaoCompanion.Core.Fish>("Fish").First();var now=DateTimeOffset.UtcNow;source.SaveSession(new("fixture",now));source.Import(new(1,[],[],[],Enumerable.Range(0,3).Select(i=>new FishaoCompanion.Core.Price(fish.Id,FishaoCompanion.Core.Variant.Normal,DateOnly.FromDateTime(now.AddDays(-i).UtcDateTime),i==2?10000:i==1?8000:9500,null,now.AddDays(-i),fish.Source)).ToArray()));source.AddCatch(new("fixture-catch","fixture",fish.Id,FishaoCompanion.Core.Variant.Normal,null,"Fixture","Fixture",now,9500,0,null,Origin:"Ocr"),new("fixture-attempt","fixture","Fixture","Fixture",true,0,0,0,now,"fixture-catch",CostKnown:false));
 var results=new List<object>();foreach(bool v2 in new[]{false,true}){var s=v2?source.MigrateIsolatedCopy(source.Root+"-v2"):source;using var m=new Workspace(s);window=new OverlayWindow(m,false);MainWindow=window;window.Show();results.Add(await window.CheckPhase5(Path.GetDirectoryName(report)!,v2?"v2":"v1"));window.Close();}File.WriteAllText(report,JsonSerializer.Serialize(new{Success=true,Services=false,GameInput=false,SyntheticData=true,Results=results},Store.Json));Shutdown();}catch(Exception e){File.WriteAllText(report,JsonSerializer.Serialize(new{Success=false,Error=e.ToString()},Store.Json));window?.Close();Shutdown(1);}}
}
public partial class OverlayWindow
{
 internal async Task<object> CheckPhase5(string output,string profile){var checks=new List<string>();void Check(bool valid,string name){if(!valid)throw new InvalidOperationException(name);checks.Add(name);}async Task Idle()=>await Dispatcher.InvokeAsync(()=>{},DispatcherPriority.ApplicationIdle);
 void Capture(string name,double dpi=96){UpdateLayout();var b=new RenderTargetBitmap((int)Math.Ceiling(ActualWidth*dpi/96),(int)Math.Ceiling(ActualHeight*dpi/96),dpi,dpi,PixelFormats.Pbgra32);b.Render(this);var e=new PngBitmapEncoder();e.Frames.Add(BitmapFrame.Create(b));using var f=File.Create(Path.Combine(output,profile+"-"+name+".png"));e.Save(f);}
 ShowHome();SetNavigationExpanded(true);await Idle();var card=Descendants(homeNavigation!).OfType<Button>().Single(b=>System.Windows.Automation.AutomationProperties.GetAutomationId(b)=="HomeCard-6");card.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));await Idle();Check(currentPage.View is GuidesView,"Carte Guides fonctionnelle");var view=(GuidesView)currentPage.View!;Check(view.Library.Articles.Length==25,"25 articles hors connexion");Capture("home");
 foreach(int c in new[]{0,1,2,3,6,9}){view.OpenCategory(c);await Idle();Capture("category-"+c);Check(Descendants(view).OfType<Button>().Count()>3,"Catégorie "+c);}
 foreach(string id in new[]{"fb-opportunities","fc-earn","zones-catalogue","gear-rods","dex-shiny","companion-safety"}){view.OpenArticle(id);await Idle();Capture(id);Check(view.ArticleId==id,"Article "+id);}
 if(view.IsFavorite("fb-opportunities"))view.ToggleFavorite("fb-opportunities");view.ToggleFavorite("fb-opportunities");Check(view.IsFavorite("fb-opportunities"),"Favori ajouté");var reopened=new GuidesView(this,model);Check(reopened.IsFavorite("fb-opportunities"),"Favori persisté après recréation de la vue");using(var restarted=new Workspace(new Store(model.Store.Root))){var restored=new GuidesView(this,restarted);Check(restored.IsFavorite("fb-opportunities"),"Favori conservé après réouverture SQLite");}view.ToggleFavorite("fb-opportunities");Check(!view.IsFavorite("fb-opportunities"),"Favori retiré");view.ToggleFavorite("fb-opportunities");
 Descendants(view).OfType<Button>().Single(b=>b.Content?.ToString()=="☆ Favoris").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));await Idle();Capture("favorites");
 view.Query("ÉQUIPEMENTS");await Idle();Capture("search");Check(view.Library.SearchArticles("équipements").Length>0,"Recherche accents et casse");view.Query("xyznotaguide123");await Idle();Check(Descendants(view).OfType<TextBlock>().Any(x=>x.Text=="Aucun article trouvé."),"Recherche sans résultat");view.Query("");
 view.OpenArticle("fb-opportunities");await Idle();Descendants(view).OfType<Button>().Single(b=>b.Content?.ToString()==GuidesView.ActionLabel("sales")).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));await Idle();Check(currentPage.View is InventoryView i&&i.ActiveTab==3,"Navigation À vendre");BackToPreviousPage();await Idle();Check(currentPage.View==view,"Retour conserve l’article");
 view.OpenArticle("dex-shiny");await Idle();Descendants(view).OfType<Button>().Single(b=>b.Content?.ToString()==GuidesView.ActionLabel("shiny")).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));await Idle();Check(currentPage.View is FishDexView d&&d.SelectedVariantFilter==FishaoCompanion.Core.FishDexVariantFilter.Shiny,"Navigation Shiny exacte");BackToPreviousPage();await Idle();
 foreach(double width in new[]{620d,900d}){view.Query("");OpenPage("Guides",view,false,900,900);SetDisplayBounds(width,850,Left,Top);await Idle();Capture("width-"+width);Capture("width-"+width+"-144dpi",144);Check(Width<=CurrentWorkArea.Width,"Largeur bornée "+width);}
 Check(!LiveServicesStarted,"Aucun service de jeu");return new{Profile=profile,Checks=checks};}
}
