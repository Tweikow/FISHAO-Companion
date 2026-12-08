using System.Diagnostics;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Automation;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using FishaoCompanion.Core;
using FishaoCompanion.Infrastructure;

namespace FishaoCompanion.App;

public partial class App
{
    private async Task Phase6ProfileCheck(string[] args)
    {
        ShutdownMode=ShutdownMode.OnExplicitShutdown;
        string report=Path.GetFullPath(args[Array.IndexOf(args,"--report")+1]);OverlayWindow? window=null;
        try{
            string root=Path.GetFullPath(args[Array.IndexOf(args,"--test-profile")+1]);
            if(!root.StartsWith(Path.GetFullPath(".tools")+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase))throw new ArgumentException("Profil de test .tools obligatoire");
            var store=new Store(root);var before=Store.VerifyDatabase(store.DatabasePath);var catches=store.Read<Catch>("Catches");var settings=store.Get("phase6-persist",0);using var model=new Workspace(store);window=new OverlayWindow(model,false);MainWindow=window;window.Show();await Dispatcher.InvokeAsync(()=>{},DispatcherPriority.ApplicationIdle);
            bool version=window.DisplayedVersion==AppVersion.Display,services=window.LiveServicesStarted;window.Close();window=null;
            var reopened=new Store(root);if(services||!version||!catches.SequenceEqual(reopened.Read<Catch>("Catches"))||reopened.Get("phase6-persist",0)!=settings)throw new InvalidOperationException("Persistance de profil ou version incorrecte");
            string backup=reopened.Backup();var after=Store.VerifyDatabase(reopened.DatabasePath);if(before.SchemaVersion!=after.SchemaVersion)throw new InvalidOperationException("Migration silencieuse");
            File.WriteAllText(report,JsonSerializer.Serialize(new{Success=true,Version=AppVersion.Display,SchemaBefore=before.SchemaVersion,SchemaAfter=after.SchemaVersion,NoSilentMigration=true,CatchIdentitiesAndValuesPreserved=true,SettingsPreserved=true,Backup=Store.VerifyDatabase(backup),Services=services},Store.Json));Shutdown();
        }catch(Exception e){File.WriteAllText(report,JsonSerializer.Serialize(new{Success=false,Error=e.ToString()},Store.Json));window?.Close();Shutdown(1);}
    }
    private async Task Phase6Checks(string[] args)
    {
        ShutdownMode=ShutdownMode.OnExplicitShutdown;
        string report=Path.GetFullPath(args[Array.IndexOf(args,"--report")+1]);
        Directory.CreateDirectory(Path.GetDirectoryName(report)!);
        OverlayWindow? overlay=null;
        try {
            var startup=Stopwatch.StartNew();
            int profileArg=Array.IndexOf(args,"--test-profile");
            string root=profileArg>=0?Path.GetFullPath(args[profileArg+1]):Path.Combine(Environment.CurrentDirectory,".tools","phase6-ui-"+Guid.NewGuid().ToString("N"));
            if(!root.StartsWith(Path.GetFullPath(Path.Combine(Environment.CurrentDirectory,".tools"))+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase))throw new ArgumentException("Profil de test .tools obligatoire");
            var source=new Store(Path.Combine(root,"v1"));
            if(source.Read<Fish>("Fish").Length==0){
                var seed=Exchange.ReadJson(Path.Combine(AppContext.BaseDirectory,"assets","seed.json"));source.Import(seed with{Prices=[]});
                var now=DateTimeOffset.UtcNow;var fish=seed.Fish.First(f=>f.Name=="Goldfish");
                source.SaveSession(new("fixture",now.AddHours(-2)));
                foreach(var variant in new[]{Variant.Normal,Variant.Shiny}){
                    source.Import(new(1,[],[],[],Enumerable.Range(0,3).Select(i=>new Price(fish.Id,variant,DateOnly.FromDateTime(now.AddDays(-i).UtcDateTime),i==2?100:variant==Variant.Normal?95:90,null,now.AddDays(-i),fish.Source)).ToArray()));
                    for(int i=0;i<6;i++){string id=$"fixture-{variant}-{i}";source.AddCatch(new(id,"fixture",fish.Id,variant,i==0?null:19,"Pinheira Beach","Dough",now.AddMinutes(-60+i),95,0,null,Origin:"Ocr"),new("attempt/"+id,"fixture","Pinheira Beach","Dough",true,0,0,0,now.AddMinutes(-60+i),id,CostKnown:false));}
                }
                source.Set("profile",new Profile(40));source.Set("player-level-observation",new LevelObservation(40,72,now));source.Set("overlay-motion",false);source.Set("overlay-layout-v4",1);source.Set("farm-rarities-v1",new[]{1,2,3,4,5});source.Set("farm-line-level",20);source.CreateManualBackup();
            }
            var results=new List<object>();
            foreach(bool v2 in new[]{false,true}){
                var store=v2?(Directory.Exists(Path.Combine(root,"v2"))?new Store(Path.Combine(root,"v2")):source.MigrateIsolatedCopy(Path.Combine(root,"v2"))):source;
                if(v2&&store.FishingSessions().All(x=>x.Kind=="LegacyDaily")){
                    for(int i=0;i<2;i++){var start=DateTimeOffset.UtcNow.AddHours(-4+i*2);var session=store.BeginFishingSession(start,true,"Session synthétique "+i);store.EndFishingSession(session.Id,start.AddHours(1));}
                    store.RecordManualFinancial(new("fixture-fb",DateTimeOffset.UtcNow,"FB","In","Reward",100,Description:"Synthétique"));
                    store.RecordManualFinancial(new("fixture-fc",DateTimeOffset.UtcNow,"FC","Out","Other",null,Description:"Montant inconnu synthétique"));
                }
                if(store.BackupHistory().Length==0)store.CreateManualBackup();
                using var model=new Workspace(store);overlay=new OverlayWindow(model,false);MainWindow=overlay;overlay.Show();await Dispatcher.InvokeAsync(()=>{},DispatcherPriority.ApplicationIdle);
                results.Add(await overlay.CheckPhase6Views(Path.GetDirectoryName(report)!,v2?"v2":"v1",args.Contains("--measure"),startup.Elapsed.TotalMilliseconds));overlay.Close();overlay=null;
            }
            File.WriteAllText(report,JsonSerializer.Serialize(new{Success=true,Version=AppVersion.Display,Root=root,Services=false,GameInput=false,Network=false,SyntheticData=true,Results=results},Store.Json));Shutdown();
        }catch(Exception e){File.WriteAllText(report,JsonSerializer.Serialize(new{Success=false,Error=e.ToString()},Store.Json));overlay?.Close();Shutdown(1);}
    }
}

public partial class OverlayWindow
{
    internal string DisplayedVersion=>ApplicationVersion.Text;
    internal async Task<object> CheckPhase6Views(string output,string profile,bool measure,double startupMs)
    {
        var checks=new List<string>();var timings=new List<object>();var cpuSamples=new List<object>();var memory=new List<object>();
        void Check(bool value,string name){if(!value)throw new InvalidOperationException(name);checks.Add(name);}
        async Task Idle()=>await Dispatcher.InvokeAsync(()=>{},DispatcherPriority.ApplicationIdle);
        void Capture(string name,double dpi=96){UpdateLayout();var b=new RenderTargetBitmap((int)Math.Ceiling(ActualWidth*dpi/96),(int)Math.Ceiling(ActualHeight*dpi/96),dpi,dpi,PixelFormats.Pbgra32);b.Render(this);var e=new PngBitmapEncoder();e.Frames.Add(BitmapFrame.Create(b));using var f=File.Create(Path.Combine(output,$"{profile}-{name}.png"));e.Save(f);}
        void Mem(string stage){using var p=Process.GetCurrentProcess();p.Refresh();memory.Add(new{Stage=stage,p.WorkingSet64,p.PrivateMemorySize64,ManagedBytes=GC.GetTotalMemory(false)});}
        async Task Timed(string name,Action action){var t=Stopwatch.StartNew();action();await Idle();timings.Add(new{Action=name,Ms=t.Elapsed.TotalMilliseconds});}
        async Task Sample(string state,Action? step=null){if(!measure)return;await Task.Delay(1000);for(int i=0;i<4;i++){using var p=Process.GetCurrentProcess();var cpu=p.TotalProcessorTime;var t=Stopwatch.StartNew();if(step!=null){step();await Idle();}await Task.Delay(500);p.Refresh();double seconds=t.Elapsed.TotalSeconds,ms=(p.TotalProcessorTime-cpu).TotalMilliseconds;cpuSamples.Add(new{State=state,Seconds=seconds,CpuMs=ms,OneCorePercent=ms/seconds/10,MachinePercent=ms/seconds/10/Environment.ProcessorCount});}}
        Mem("startup");Check(!LiveServicesStarted,"Services et commandes de jeu désactivés");
        ShowHome();navigationSizing=true;SetDisplayBounds(900,170,CurrentWorkArea.Left+10,CurrentWorkArea.Top+10);compactNavigationHeight=170;navigationSizing=false;ApplyNavigationLayout();SetNavigationExpanded(false);await Idle();
        Capture("home-collapsed");var point=BannerPortrait.PointToScreen(new Point());await Sample("compact");
        SetNavigationExpanded(true);await Idle();Capture("home-expanded");Check((BannerPortrait.PointToScreen(new Point())-point).Length<1,"Bannière immobile au déploiement");await Sample("expanded");Mem("settled");
        string[] names=["Profil","Inventaire","Marché","FishDex","Farm","Statistiques","Guides","Paramètres"];
        for(int i=0;i<8;i++){
            ShowHome();SetNavigationExpanded(true);await Idle();int index=i;
            await Timed("cold-"+names[i],()=>Descendants(homeNavigation!).OfType<Button>().Single(b=>AutomationProperties.GetAutomationId(b)=="HomeCard-"+index).RaiseEvent(new RoutedEventArgs(Button.ClickEvent)));
            Check(currentPage.View!=null&&Application.Current.Windows.OfType<OverlayWindow>().Count()==1,"Destination interne "+names[i]);Capture("page-"+i);
            await Timed("home-"+names[i],ShowHome);Check(currentPage.View==null,"Retour pêche "+names[i]);
        }
        Mem("eight-pages");
        var inventory=new InventoryView(this,model);OpenPage("Inventaire",inventory,false,1000,900);await Idle();inventory.SetThreshold(95);inventory.SetTab(3);await Idle();Check(inventory.RecommendationCount==1,"Référence 95 % : Normal seul");Capture("inventory-sales");
        var second=new InventoryView(this,model);OpenPage("Inventaire",second,false,1000,900);await Idle();second.SetThreshold(100);ShowHome();await Idle();
        OpenPage("Inventaire",inventory,false,1000,900);await Idle();Check(inventory.RecommendationCount==0,"Retour inventaire : seuil commun actualisé");
        inventory.SetThreshold(95);ShowHome();await Idle();OpenPage("Inventaire",inventory,false,1000,900);await Idle();
        // The same snapshot must expire without a Reload; the injected clock is only used by this diagnostic.
        inventory.RefreshRecommendations(DateTimeOffset.UtcNow.AddHours(7));Check(inventory.RecommendationCount==0,"Expiration 6 h sans nouveau snapshot");inventory.RefreshRecommendations();Check(inventory.RecommendationCount==1,"Recalcul frais du même snapshot");
        var item=inventory.GroupedRows.First();inventory.SetTab(0);Capture("inventory-all");await Timed("fish-details",()=>inventory.ToggleDetails(item));Capture("fish-details");
        Descendants(inventory).OfType<ScrollViewer>().Single(x=>x.MaxHeight==350).ScrollToBottom();await Idle();Capture("price-history");inventory.ToggleDetails(item);Mem("details-closed");
        await Sample("inventory");
        inventory.SetTab(2);var before=inventory.VisibleSortedRows.Select(x=>x.FishId+"/"+x.Variant).ToArray();inventory.OpenMarket(item);await Idle();Capture("market-fish");BackToPreviousPage();await Idle();if(currentPage.View is MarketView){BackToPreviousPage();await Idle();}Check(currentPage.View==inventory&&inventory.VisibleSortedRows.Select(x=>x.FishId+"/"+x.Variant).SequenceEqual(before),"Retour Market conserve filtre inventaire");
        ShowHome();await Idle();var rows=InventoryItem.Build(model);int recommended=rows.Count(x=>x.Recommendation.Recommended);
        var pv=new ProfileView(this,model);OpenPage("Profil",pv,false,900,900);await Idle();Check(Descendants(pv).OfType<Button>().Any(b=>b.Content?.ToString()?.Contains($"{recommended} variantes")==true),"Profil : recommandations cohérentes");
        var guides=new GuidesView(this,model);OpenPage("Guides",guides,false,900,900);await Idle();guides.OpenArticle("fb-opportunities");await Idle();Capture("guide-article");if(!guides.IsFavorite("fb-opportunities"))guides.ToggleFavorite("fb-opportunities");Check(guides.IsFavorite("fb-opportunities"),"Favori persisté");
        await Timed("guide-search",()=>guides.Query("ÉQUIPEMENTS"));Capture("guides-search");await Sample("guides");Check(guides.Library.Articles.Length==25&&guides.Library.Categories.Length==10,"Guides locaux 25 / 10");
        foreach(string path in new[]{Path.Combine(model.Store.Root,"missing-guides.json"),Path.Combine(model.Store.Root,"invalid-guides.json")}){if(Path.GetFileName(path).StartsWith("invalid"))File.WriteAllText(path,"{}");var missing=new GuidesView(this,model,path);OpenPage("Guides",missing,false,900,900);await Idle();Check(Descendants(missing).OfType<TextBlock>().Any(x=>x.Text.StartsWith("Guides indisponibles"))&&missing.IsFavorite("fb-opportunities"),"Catalogue absent/invalide : erreur locale et favoris conservés "+Path.GetFileName(path));}
        foreach(var variant in new[]{FishDexVariantFilter.Normal,FishDexVariantFilter.Shiny}){var dex=new FishDexView(this,model);dex.SetVariantFilter(variant);OpenPage("FishDex",dex,false,1000,900);await Idle();Capture("fishdex-"+variant);Check(dex.SelectedVariantFilter==variant,"FishDex "+variant);}
        OpenMarketPanel();await Idle();Capture("market");
        OpenFarmPanel();await Idle();Capture("farm");await Sample("farm");
        OpenStatisticsPanel();await Idle();var statistics=(StatisticsView)currentPage.View!;statistics.Period.SelectedIndex=3;Capture("statistics");statistics.SetSection("Finances");await Idle();Capture("finances");statistics.SetSection("Sessions");await Idle();
        if(model.Store.HasJournal){var sessions=statistics.SessionsTable!.Items.Cast<StatisticsView.SessionRow>().Where(x=>x.Source.Kind!="LegacyDaily").Take(2).ToArray();Check(sessions.Length==2,"Deux sessions synthétiques comparables");foreach(var s in sessions)statistics.SessionsTable.SelectedItems.Add(s);Descendants(statistics).OfType<Button>().Single(b=>b.Content?.ToString()=="Comparer les sélections").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));await Idle();Capture("session-comparison");BackToPreviousPage();await Idle();}
        await Sample("statistics");
        var diag=new DiagnosticsView(this,model);OpenPage("Diagnostics",diag,false,900,900);await Idle();Capture("diagnostics");Check(diag.Entries.Any(x=>x.State=="Non vérifié"),"Service non prouvé reste non vérifié");
        var backups=new BackupManagementView(this,model);OpenPage("Sauvegardes",backups,false,1000,900);await Idle();Capture("backups");Check(backups.History.Items.Count>0,"Sauvegardes disponibles");
        foreach(double width in new[]{620d,900d}){OpenPage("Inventaire",inventory,false,1000,900);SetDisplayBounds(width,850,Left,Top);await Idle();foreach(double dpi in new[]{96d,120d,144d,192d})Capture($"inventory-{width}-{dpi}dpi",dpi);Check(Width<=CurrentWorkArea.Width&&Left>=CurrentWorkArea.Left,"Largeur et limites moniteur "+width);}
        for(int repeat=0;repeat<3;repeat++)foreach(var (name,open) in new (string,Action)[]{("inventory",OpenInventoryPanel),("market",OpenMarketPanel),("fishdex",OpenFishDexPanel),("farm",OpenFarmPanel),("statistics",OpenStatisticsPanel),("guides",()=>OpenPage("Guides",new GuidesView(this,model),false,900,900)),("settings",OpenPlayerSettings)}){ShowHome();await Idle();await Task.Delay(100);await Timed("warm-"+name,open);}
        Mem("repeated-navigation");await Sample("navigation",()=>{ShowHome();OpenInventoryPanel();ShowHome();OpenStatisticsPanel();});ShowHome();SetNavigationExpanded(false);await Idle();Mem("home-return");WindowState=WindowState.Minimized;await Sample("standby-minimized");WindowState=WindowState.Normal;
        Check(ApplicationVersion.Text=="v1.0.58","Version dynamique finale");Check(!LiveServicesStarted,"Aucun service de jeu démarré par navigation");
        return new{Profile=profile,Checks=checks,StartupToWindowMs=startupMs,LogicalCores=Environment.ProcessorCount,CpuSamples=cpuSamples,Memory=memory,Timings=timings,OffscreenDpi=new[]{96,120,144,192},PhysicalDpiChange=false};
    }
}
