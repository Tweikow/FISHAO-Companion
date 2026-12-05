using System.Collections;
using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;
using FishaoCompanion.Infrastructure;

namespace FishaoCompanion.App;

public partial class App
{
    private async Task ConsolidationProfile(string[] args)
    {
        ShutdownMode=ShutdownMode.OnExplicitShutdown;
        string report=Path.GetFullPath(args[Array.IndexOf(args,"--report")+1]);OverlayWindow? overlay=null;
        try{
            string root=Path.Combine(Environment.CurrentDirectory,".tools","consolidation-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(root);
            File.Copy(Path.GetFullPath(args[Array.IndexOf(args,"--snapshot")+1]),Path.Combine(root,"companion.db"));
            var store=new Store(root);using var model=new Workspace(store);overlay=new OverlayWindow(model,false);MainWindow=overlay;overlay.Show();
            File.WriteAllText(report+".pid",Environment.ProcessId.ToString());
            var result=args.Contains("--safety-checks")?await overlay.CheckConsolidationSafety():args.Contains("--navigation-bench")?await overlay.BenchmarkNavigation():await overlay.ProfileConsolidation(report);
            File.WriteAllText(report,JsonSerializer.Serialize(new{Success=true,GameInput=false,Services=false,Network=false,Result=result},Store.Json));if(overlay.IsVisible)overlay.Close();Shutdown();
        }catch(Exception e){File.WriteAllText(report,JsonSerializer.Serialize(new{Success=false,Error=e.ToString()},Store.Json));overlay?.Close();Shutdown(1);}
    }
}

public partial class OverlayWindow
{
    internal async Task<object> BenchmarkNavigation()
    {
        var measurements=new List<object>();using var tools=new ToolsView(model,this);var process=Process.GetCurrentProcess();var cpu=process.TotalProcessorTime;
        async Task Idle()=>await Dispatcher.InvokeAsync(()=>{},DispatcherPriority.ApplicationIdle);
        for(int repeat=0;repeat<10;repeat++){
            foreach(var (name,open) in new (string,Action)[]{("inventory",OpenInventoryPanel),("market",OpenMarketPanel),("fishdex",OpenFishDexPanel),("farm",OpenFarmPanel),("statistics",()=>{tools.Navigate("Statistiques");OpenPage("Statistiques",tools,false,1100,850);}),("settings",OpenPlayerSettings)}){
                var cycle=Stopwatch.StartNew();ShowHome();await Idle();double home=cycle.Elapsed.TotalMilliseconds;await Task.Delay(200);var watch=Stopwatch.StartNew();open();await Idle();watch.Stop();measurements.Add(new{Page=name,Repeat=repeat,Cold=repeat==0,Warmup=repeat<2,HomeMs=home,SettlingMs=200,OpenMs=watch.Elapsed.TotalMilliseconds,CombinedWorkMs=home+watch.Elapsed.TotalMilliseconds});
            }
        }
        ShowHome();await Idle();process.Refresh();return new{Measurements=measurements,CpuMs=(process.TotalProcessorTime-cpu).TotalMilliseconds,process.PrivateMemorySize64,process.WorkingSet64};
    }
    internal async Task<object> CheckConsolidationSafety()
    {
        var checks=new List<string>();void Check(bool valid,string name){if(!valid)throw new InvalidOperationException(name);checks.Add(name);}
        async Task Idle()=>await Dispatcher.InvokeAsync(()=>{},DispatcherPriority.ApplicationIdle);
        RequireRestoreMaintenance();Check(true,"Services arrêtés pour la restauration");
        using(model.BeginDataOperation()){try{RequireRestoreMaintenance();throw new InvalidOperationException("Opération en attente ignorée");}catch(InvalidOperationException e)when(e.Message.Contains("encore en cours")){checks.Add("OCR/synchronisation en attente bloque la restauration");}}
        var capture=model.Inventory.First();var previous=model.Latest(capture.FishId,capture.Variant)!;
        OpenInventoryPanel();await Idle();var inventory=(InventoryView)currentPage.View!;
        int built=inventory.RefreshCount;inventory.RaiseEvent(new RoutedEventArgs(LoadedEvent));await Idle();Check(inventory.RefreshCount==built,"Chargement répété sans reconstruction du même snapshot");
        int quantity=inventory.GroupedRows.Single(r=>r.FishId==capture.FishId&&r.Variant==capture.Variant).Quantity;
        var replaced=previous with{Value=previous.Value+7,ObservedUtc=DateTimeOffset.UtcNow};
        model.Store.Import(new(1,[],[],[],[replaced]));model.Reload();await Idle();
        Check(model.Latest(capture.FishId,capture.Variant)?.Value==replaced.Value,"Index de prix invalidé après Reload");
        Check(inventory.GroupedRows.Single(r=>r.FishId==capture.FishId&&r.Variant==capture.Variant).UnitPrice==replaced.Value,"Inventaire visible actualisé après changement de prix");
        var history=model.History(capture.FishId,capture.Variant);history[0]=history[0] with{Value=long.MaxValue};
        Check(model.History(capture.FishId,capture.Variant)[0].Value!=long.MaxValue,"Historique retourné indépendant du cache");
        model.Store.DisposeCatch(capture.Id,0,"Diagnostic isolé");model.Reload();await Idle();
        Check((inventory.GroupedRows.SingleOrDefault(r=>r.FishId==capture.FishId&&r.Variant==capture.Variant)?.Quantity??0)==quantity-1,"Inventaire actualisé après variation du stock");
        ShowHome();await Idle();OpenInventoryPanel();await Idle();
        int detachedBuilds=inventory.RefreshCount;model.Reload();await Idle();Check(inventory.RefreshCount==detachedBuilds,"Vue Inventaire déchargée désabonnée des notifications");
        Check((((InventoryView)currentPage.View!).GroupedRows.SingleOrDefault(r=>r.FishId==capture.FishId&&r.Variant==capture.Variant)?.Quantity??0)==quantity-1,"Réouverture sans stock périmé");
        var build=new List<double>();for(int i=0;i<5;i++){var watch=Stopwatch.StartNew();InventoryItem.Build(model);watch.Stop();build.Add(watch.Elapsed.TotalMilliseconds);}
        var timer=Stopwatch.StartNew();var constructed=new InventoryView(this,model);timer.Stop();double construction=timer.Elapsed.TotalMilliseconds;
        timer.Restart();OpenPage("Inventaire · mesure isolée",constructed,false,1000,900);await Idle();timer.Stop();
        double attach=timer.Elapsed.TotalMilliseconds;for(int i=0;i<40;i++)OpenPage("Diagnostic historique",new StackPanel());await Idle();Check(pageHistory.Count<=16,"Historique de navigation borné à seize vues");ShowHome();await Idle();
        var restoredBounds=new[]{600d,150,44,55};var calibration=FishaoCompanion.Core.CatchClickCalibration.FromClientPoint(10,20,1920,1080,96,true);
        model.Store.Set("overlay-bounds",restoredBounds);model.Store.Set("catch-close-calibration-v1",calibration);model.Store.Set("fishing-auto-qte",true);string backup=model.Store.Backup();model.Store.Set("overlay-bounds",new[]{1d,1,0,0});model.Store.Restore(backup);FinishMaintenanceRestore(false);
        var reopened=new Store(model.Store.Root);Check(reopened.Get("overlay-bounds",Array.Empty<double>()).SequenceEqual(restoredBounds),"Fermeture de maintenance sans écraser la géométrie restaurée");Check(reopened.Get("fishing-auto-qte",false),"Préférence QTE restaurée conservée sans activation");Check(reopened.Get<FishaoCompanion.Core.CatchClickCalibration?>("catch-close-calibration-v1",null)==calibration,"Calibration restaurée conservée à la fermeture");
        return new{Checks=checks,InventoryBuildMs=build,InventoryConstructionMs=construction,InventoryAttachLayoutMs=attach,PortraitNetwork=false};
    }
    internal async Task<object> ProfileConsolidation(string report)
    {
        var samples=new List<object>();var openings=new List<object>();var process=Process.GetCurrentProcess();
        int posted=0,completed=0,properties=0;
        DispatcherHookEventHandler post=(_,_)=>Interlocked.Increment(ref posted),done=(_,_)=>Interlocked.Increment(ref completed);
        System.ComponentModel.PropertyChangedEventHandler changed=(_,_)=>Interlocked.Increment(ref properties);
        Dispatcher.Hooks.OperationPosted+=post;Dispatcher.Hooks.OperationCompleted+=done;model.PropertyChanged+=changed;
        Dictionary<int,double> Threads(){var values=new Dictionary<int,double>();foreach(ProcessThread thread in process.Threads)try{values[thread.Id]=thread.TotalProcessorTime.TotalMilliseconds;}catch(InvalidOperationException){}return values;}
        int? TimerCount(){var field=typeof(Dispatcher).GetField("_timers",BindingFlags.NonPublic|BindingFlags.Instance);return field?.GetValue(Dispatcher) is ICollection list?list.Count:null;}
        async Task Idle()=>await Dispatcher.InvokeAsync(()=>{},DispatcherPriority.ApplicationIdle);
        async Task Measure(string name,Action open){
            File.WriteAllText(report+".phase",name);var opening=Stopwatch.StartNew();open();await Idle();opening.Stop();openings.Add(new{Name=name,OpenMs=opening.Elapsed.TotalMilliseconds});
            await Task.Delay(3000);
            for(int i=0;i<3;i++){
                process.Refresh();var cpu=process.TotalProcessorTime;long allocation=GC.GetTotalAllocatedBytes(),reads=Store.DatabaseOpenCount;int p=posted,d=completed,n=properties;int[] gc=Enumerable.Range(0,3).Select(GC.CollectionCount).ToArray();var threads=Threads();var watch=Stopwatch.StartNew();
                await Task.Delay(2000);process.Refresh();double seconds=watch.Elapsed.TotalSeconds;
                double measuredCpu=(process.TotalProcessorTime-cpu).TotalMilliseconds/seconds,measuredAllocations=(GC.GetTotalAllocatedBytes()-allocation)/seconds;
                long measuredReads=Store.DatabaseOpenCount-reads;int[] measuredGc=Enumerable.Range(0,3).Select(g=>GC.CollectionCount(g)-gc[g]).ToArray();
                int measuredPosted=posted-p,measuredCompleted=completed-d,measuredProperties=properties-n;
                string ThreadModule(int id){try{var thread=process.Threads.Cast<ProcessThread>().Single(t=>t.Id==id);long address=thread.StartAddress.ToInt64();return process.Modules.Cast<ProcessModule>().FirstOrDefault(m=>address>=m.BaseAddress.ToInt64()&&address<m.BaseAddress.ToInt64()+m.ModuleMemorySize)?.ModuleName??"Native address unresolved";}catch(Exception e)when(e is InvalidOperationException or System.ComponentModel.Win32Exception or NotSupportedException){return "Unavailable";}}
                var hot=Threads().Select(t=>new{Id=t.Key,CpuMs=t.Value-threads.GetValueOrDefault(t.Key,t.Value)}).Where(t=>t.CpuMs>0).OrderByDescending(t=>t.CpuMs).Take(8).Select(t=>new{t.Id,t.CpuMs,StartModule=ThreadModule(t.Id)}).ToArray();
                samples.Add(new{Page=name,Window=i,Seconds=seconds,CpuMsPerSecond=measuredCpu,AllocatedBytesPerSecond=measuredAllocations,
                    GcCollections=measuredGc,process.WorkingSet64,process.PrivateMemorySize64,DatabaseOpens=measuredReads,DispatcherPosted=measuredPosted,DispatcherCompleted=measuredCompleted,PropertyChanged=measuredProperties,DispatcherTimerCount=TimerCount(),HotThreads=hot,IsActive,IsVisible,WindowState});
            }
        }
        using var tools=new ToolsView(model,this);Window? inactive=null;
        try{
            await Measure("home",ShowHome);await Measure("inventory-first",OpenInventoryPanel);await Measure("inventory-reopen",OpenInventoryPanel);await Measure("market",OpenMarketPanel);await Measure("fishdex",OpenFishDexPanel);await Measure("farm",OpenFarmPanel);
            await Measure("statistics",()=>{tools.Navigate("Statistiques");OpenPage("Statistiques · diagnostic",tools,false,1100,850);});
            await Measure("settings",OpenPlayerSettings);
            await Measure("inactive",()=>{ShowHome();inactive=new Window{Title="Diagnostic inactif · sans jeu",Width=220,Height=80,ShowInTaskbar=false};inactive.Show();inactive.Activate();});inactive?.Close();
            await Measure("minimized",()=>WindowState=WindowState.Minimized);WindowState=WindowState.Normal;
            await Measure("navigation",()=>{ShowHome();OpenInventoryPanel();ShowHome();OpenMarketPanel();ShowHome();OpenFishDexPanel();ShowHome();});
            return new{Samples=samples,Openings=openings,Measurement="3s settle + 3x2s windows per state; no CompositionTarget.Rendering subscriber, no game services",RenderingCounter="Not subscribed: subscribing itself can request rendering. Managed stacks sampled separately with dotnet-trace."};
        }finally{inactive?.Close();Dispatcher.Hooks.OperationPosted-=post;Dispatcher.Hooks.OperationCompleted-=done;model.PropertyChanged-=changed;}
    }
}
