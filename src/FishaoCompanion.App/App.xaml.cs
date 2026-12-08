using System.IO;
using System.Windows;
using System.Windows.Threading;
using FishaoCompanion.Infrastructure;
using FishaoCompanion.Core;
using System.Text.Json;

namespace FishaoCompanion.App;
public partial class App : System.Windows.Application
{
    private Mutex? instanceMutex;
    protected override void OnExit(ExitEventArgs e){instanceMutex?.ReleaseMutex();instanceMutex?.Dispose();base.OnExit(e);}
    protected override async void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);
        DispatcherUnhandledException+=OnUnhandled;
        try {
            string root=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"FishaoCompanion");
            if(e.Args.Contains("--escaped-consolidation-checks")){await EscapedConsolidationChecks(e.Args);return;}
            if(e.Args.Contains("--escaped-checks")){await EscapedChecks(e.Args);return;}
            if(e.Args.Contains("--phase6-profile-check")){await Phase6ProfileCheck(e.Args);return;}
            if(e.Args.Contains("--phase6-checks")){await Phase6Checks(e.Args);return;}
            if(e.Args.Contains("--phase5-checks")){await Phase5Checks(e.Args);return;}
            if(e.Args.Contains("--phase4-checks")){await Phase4Checks(e.Args);return;}
            if(e.Args.Contains("--phase3-checks")){await Phase3Checks(e.Args);return;}
            if(e.Args.Contains("--phase2-checks")){await Phase2Checks(e.Args);return;}
            if(e.Args.Contains("--phase1-checks")){await Phase1Checks(e.Args);return;}
            if(e.Args.Contains("--phase1-migrate-copy")){MigratePhase1Copy(e.Args);return;}
            if(e.Args.Contains("--phase0bis-profile")){await ConsolidationProfile(e.Args);return;}
            if(e.Args.Contains("--phase0-audit-checks")){await Phase0AuditChecks(e.Args);return;}
            if(e.Args.Contains("--capture-transition-analyze")){await CaptureTransitionAnalyze(e.Args);return;}
            if(e.Args.Contains("--capture-transition-study")){await CaptureTransitionStudy(e.Args);return;}
            if(e.Args.Contains("--capture-live-check")){await CaptureLiveCheck(e.Args);return;}
            if(e.Args.Contains("--capture-performance")){await CapturePerformance(e.Args);return;}
            if(e.Args.Contains("--capture-qte-checks")){await CaptureQteChecks(e.Args);return;}
            if(e.Args.Contains("--qte-pipeline-checks")){await QtePipelineChecks(e.Args);return;}
            if(e.Args.Contains("--qte-live-check")){await QteLiveCheck(e.Args);return;}
            if(e.Args.Contains("--qte-series")){await QteSeries(e.Args);return;}
            if(e.Args.Contains("--farm-level-checks")){await FarmLevelChecks(e.Args);return;}
            if(e.Args.Contains("--fishdex-checks")){await FishDexChecks(e.Args);return;}
            if(e.Args.Contains("--inventory-market-checks")){await InventoryMarketChecks(e.Args);return;}
            if(e.Args.Contains("--manual-sale-checks")){await ManualSaleChecks(e.Args);return;}
            if(e.Args.Contains("--smoke-test")){SmokeTest(e.Args);Shutdown();return;}
            if(e.Args.Contains("--farm-evaluate")){
                int output=Array.IndexOf(e.Args,"--report");var seed=Exchange.ReadJson(Path.Combine(AppContext.BaseDirectory,"assets","seed.json"));
                var data=JsonSerializer.Deserialize<FarmPlanData>(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"assets","farm-plans.json")),Store.Json)!;
                string market=Path.Combine(Environment.CurrentDirectory,".tools","farm-market-current.html");var observed=new DateTimeOffset(File.GetLastWriteTimeUtc(market));
                var prices=MarketPublicPage.Parse(File.ReadAllText(market),MarketPublicPage.Url,observed,seed.Fish).Prices;
                int levelArgument=Array.IndexOf(e.Args,"--player-level"),lineArgument=Array.IndexOf(e.Args,"--line-cm");int playerLevel=levelArgument>=0?int.Parse(e.Args[levelArgument+1]):1;int? lineCm=lineArgument>=0?int.Parse(e.Args[lineArgument+1]):null;
                object[] Plans(string? bait,bool coins)=>FarmPlanner.Rank(seed.Fish,prices,seed.Areas,data,new(playerLevel),DateTimeOffset.UtcNow,bait,coins,100,lineCm).Take(5).Select(p=>(object)new{p.Name,Bait=p.Bait.Name,Rod=p.Rod.Name,p.Gross,p.CostFb,p.CostFc,p.Net,p.RequiredLineCm,Fish=p.Zone.Fish.Select(f=>new{f.Name,Price=f.Price?.Value,f.Probability})}).ToArray();
                var result=new{Success=true,Level=playerLevel,LineCm=lineCm,observed,Best=Plans(null,false),Dough=Plans("Dough",false),WithCoins=Plans(null,true)};
                if(output>=0)File.WriteAllText(e.Args[output+1],JsonSerializer.Serialize(result,Store.Json));Shutdown();return;
            }
            if(e.Args.Contains("--level-read-test")||e.Args.Contains("--level-image-test")){
                int output=Array.IndexOf(e.Args,"--report");object result;
                try{CapturedPixels frame;int input=Array.IndexOf(e.Args,"--level-image-test");
                    if(input>=0){LevelVisualReader.DebugPath=Path.Combine(Environment.CurrentDirectory,"TestResults","star-mask.png");var image=new System.Windows.Media.Imaging.BitmapImage();image.BeginInit();image.CacheOption=System.Windows.Media.Imaging.BitmapCacheOption.OnLoad;image.UriSource=new Uri(Path.GetFullPath(e.Args[input+1]));image.EndInit();var converted=new System.Windows.Media.Imaging.FormatConvertedBitmap(image,System.Windows.Media.PixelFormats.Bgra32,null,0);var pixels=new byte[converted.PixelWidth*converted.PixelHeight*4];converted.CopyPixels(pixels,converted.PixelWidth*4,0);frame=new(pixels,converted.PixelWidth,converted.PixelHeight);}
                    else frame=GameVisualCapture.CaptureHudRegion(GameVisualCapture.FindGame())??throw new InvalidOperationException("Jeu non au premier plan.");var reading=await LevelVisualReader.Read(InventoryVisualReader.Engine(),frame);result=new{Success=reading!=null,Reading=reading,LevelVisualReader.Diagnostics};}
                catch(Exception ex){result=new{Success=false,Error=ex.ToString()};}
                if(output>=0)File.WriteAllText(e.Args[output+1],JsonSerializer.Serialize(result,Store.Json));Shutdown();return;
            }
            if(e.Args.Contains("--inventory-read-test")){
                int output=Array.IndexOf(e.Args,"--report");
                InventoryWord[] words=[];
                if(e.Args.Contains("--debug-crops"))InventoryVisualReader.DebugDirectory=Path.Combine(Environment.CurrentDirectory,"TestResults","inventory-crops");
                try{
                    for(int wait=0;wait<100&&!GameVisualCapture.IsForegroundGame(GameVisualCapture.FindGame());wait++)await Task.Delay(200);
                    var frame=GameVisualCapture.CaptureResultRegion(GameVisualCapture.FindGame())??throw new InvalidOperationException("Jeu non au premier plan.");
                    words=await InventoryVisualReader.Words(InventoryVisualReader.Engine(),frame,e.Args.Contains("--thorough"));
                    var fish=Exchange.ReadJson(Path.Combine(AppContext.BaseDirectory,"assets","seed.json")).Fish;
                    var reading=InventoryVisualReader.Parse(frame,words,fish);
                    if(output>=0)File.WriteAllText(e.Args[output+1],JsonSerializer.Serialize(new{Success=true,frame.Width,frame.Height,reading.Screen,reading.Layout},Store.Json));
                }catch(Exception ex){if(output>=0)File.WriteAllText(e.Args[output+1],JsonSerializer.Serialize(new{Success=false,Error=ex.ToString(),Words=words,Diagnostics=InventoryVisualReader.Diagnostics},Store.Json));}
                Shutdown();return;
            }
            if(e.Args.Contains("--inventory-scan-test")){
                int report=Array.IndexOf(e.Args,"--report");var messages=new List<string>();
                try{
                    var catalogue=Exchange.ReadJson(Path.Combine(AppContext.BaseDirectory,"assets","seed.json")).Fish;
                    var scanner=new InventoryGameSync(catalogue,CancellationToken.None,message=>{lock(messages)messages.Add(message);});
                    var snapshot=await Task.Run(()=>scanner.Scan());
                    if(report>=0)File.WriteAllText(e.Args[report+1],JsonSerializer.Serialize(new{Success=true,scanner.ElapsedMs,scanner.ReadCount,Snapshot=snapshot,Species=snapshot.Validate(catalogue).Length,Count=snapshot.Validate(catalogue).Sum(s=>s.Quantity),Messages=messages},Store.Json));
                }catch(Exception ex){if(report>=0)File.WriteAllText(e.Args[report+1],JsonSerializer.Serialize(new{Success=false,Error=ex.ToString(),Messages=messages},Store.Json));}
                Shutdown();return;
            }
            if(e.Args.Contains("--catch-image-test")){
                int input=Array.IndexOf(e.Args,"--catch-image-test"),output=Array.IndexOf(e.Args,"--report");
                var image=new System.Windows.Media.Imaging.BitmapImage();image.BeginInit();image.CacheOption=System.Windows.Media.Imaging.BitmapCacheOption.OnLoad;image.UriSource=new Uri(Path.GetFullPath(e.Args[input+1]));image.EndInit();
                System.Windows.Media.Imaging.BitmapSource source=image;
                int crop=Array.IndexOf(e.Args,"--crop");if(crop>=0){var c=e.Args[crop+1].Split(',').Select(int.Parse).ToArray();source=new System.Windows.Media.Imaging.CroppedBitmap(source,new Int32Rect(c[0],c[1],c[2],c[3]));}
                var converted=new System.Windows.Media.Imaging.FormatConvertedBitmap(source,System.Windows.Media.PixelFormats.Bgra32,null,0);var pixels=new byte[converted.PixelWidth*converted.PixelHeight*4];converted.CopyPixels(pixels,converted.PixelWidth*4,0);
                var frame=new CapturedPixels(pixels,converted.PixelWidth,converted.PixelHeight);var text=await LiveCatchMonitor.RecognizePixels(InventoryVisualReader.Engine(),frame);var fish=Exchange.ReadJson(Path.Combine(AppContext.BaseDirectory,"assets","seed.json")).Fish;
                if(output>=0)File.WriteAllText(e.Args[output+1],JsonSerializer.Serialize(new{Text=text,StrictReading=CatchRecognition.Parse(text,fish),Reading=CatchRecognition.Parse(text,fish,allowUnknownSize:true,ignoreXp:true)},Store.Json));Shutdown();return;
            }
            if(e.Args.Contains("--catch-close-test")){
                int output=Array.IndexOf(e.Args,"--report");object result;
                using var monitor=new LiveCatchMonitor();
                var testRoot=Path.Combine(Environment.CurrentDirectory,".tools","catch-close-live-"+Guid.NewGuid().ToString("N"));
                var testStore=new Store(testRoot);testStore.Import(Exchange.ReadJson(Path.Combine(AppContext.BaseDirectory,"assets","seed.json")));
                using var testModel=new Workspace(testStore);var completed=new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);var messages=new System.Collections.Concurrent.ConcurrentQueue<string>();var savedSignal=new TaskCompletionSource<bool>(TaskCreationOptions.RunContinuationsAsynchronously);
                int saved=0;int speciesIndex=Array.IndexOf(e.Args,"--species");string? species=speciesIndex>=0?e.Args[speciesIndex+1]:null;
                monitor.Start(()=>testModel.Fish.Where(f=>species==null||f.Name==species).ToArray(),null,item=>{testModel.RecordAutomatic(item);Interlocked.Increment(ref saved);savedSignal.TrySetResult(true);return true;},message=>{messages.Enqueue(message);if(message.Contains("Fiche fermée"))completed.TrySetResult(true);},()=>true,testStore);
                var finished=Task.WhenAll(completed.Task,savedSignal.Task);bool closed=await Task.WhenAny(finished,Task.Delay(60000))==finished;monitor.Dispose();await Task.Delay(350);
                var after=GameVisualCapture.CaptureResultRegion(GameVisualCapture.FindGame());
                result=new{Success=closed&&saved==1&&monitor.LastSavedObservationId==monitor.LastClosedObservationId&&after!=null&&!ResultPanelVisual.IsCaptureResult(after.Bgra,after.Width,after.Height),Closed=closed,Saved=saved,CloseLatencyMs=monitor.LastCloseDelayMs,ClosingFrom="PopupAppearance",monitor.LastClosedObservationId,monitor.LastSavedObservationId,monitor.LastCloseIssue,Species=species,PanelAbsent=after!=null&&!ResultPanelVisual.IsCaptureResult(after.Bgra,after.Width,after.Height),Root=testRoot,Messages=messages.TakeLast(20).ToArray()};
                if(output>=0)File.WriteAllText(e.Args[output+1],JsonSerializer.Serialize(result,Store.Json));Shutdown();return;
            }
            if(e.Args.Contains("--catch-close-probe")){
                int output=Array.IndexOf(e.Args,"--report");object result;
                try{
                    for(int wait=0;wait<100&&!GameVisualCapture.IsForegroundGame(GameVisualCapture.FindGame());wait++)await Task.Delay(200);
                    var frame=GameVisualCapture.CaptureResultRegion(GameVisualCapture.FindGame())??throw new InvalidOperationException("Jeu non au premier plan.");
                    var target=CatchCloseVisual.Locate(frame.Bgra,frame.Width,frame.Height);
                    var catalogue=Exchange.ReadJson(Path.Combine(AppContext.BaseDirectory,"assets","seed.json")).Fish;
                    var reading=CatchRecognition.Parse(await LiveCatchMonitor.RecognizePixels(InventoryVisualReader.Engine(),frame),catalogue,allowUnknownSize:true,ignoreXp:true);
                    result=new{Success=target!=null&&reading.Catch!=null,Target=target,Reading=reading,frame.Width,frame.Height,frame.ClientX,frame.ClientY};
                }catch(Exception ex){result=new{Success=false,Error=ex.ToString()};}
                if(output>=0)File.WriteAllText(e.Args[output+1],JsonSerializer.Serialize(result,Store.Json));Shutdown();return;
            }
            if(e.Args.Contains("--recognition-test")){
                var game=GameVisualCapture.FindGame();var engine=global::Windows.Media.Ocr.OcrEngine.TryCreateFromLanguage(new global::Windows.Globalization.Language("en-US"))??global::Windows.Media.Ocr.OcrEngine.TryCreateFromUserProfileLanguages();
                var fish=Exchange.ReadJson(Path.Combine(AppContext.BaseDirectory,"assets","seed.json")).Fish;var readings=new List<object>();var gate=new CaptureEventGate();int events=0;var timer=System.Diagnostics.Stopwatch.StartNew();
                for(int i=0;i<4;i++){var frame=GameVisualCapture.CaptureResultRegion(game);if(frame==null||engine==null){readings.Add(new{Issue="Jeu absent, non au premier plan, ou moteur OCR absent"});break;}var text=await LiveCatchMonitor.RecognizePixels(engine,frame);var reading=CatchRecognition.Parse(text,fish);if(gate.Observe(reading,acceptExactSingleFrame:true))events++;readings.Add(new{Text=text,Reading=reading,VisualPanel=ResultPanelVisual.IsCaptureResult(frame.Bgra,frame.Width,frame.Height)});await Task.Delay(160);}
                int output=Array.IndexOf(e.Args,"--report");if(output>=0&&output+1<e.Args.Length)File.WriteAllText(e.Args[output+1],JsonSerializer.Serialize(new{Events=events,ElapsedMs=timer.ElapsedMilliseconds,Readings=readings},Store.Json));Shutdown();return;
            }
            int ocr=Array.IndexOf(e.Args,"--ocr-test");
            if(ocr>=0&&ocr+1<e.Args.Length){var watch=System.Diagnostics.Stopwatch.StartNew();var text=await ImageOcr.Recognize(e.Args[ocr+1]);int report=Array.IndexOf(e.Args,"--report");if(report>=0&&report+1<e.Args.Length)File.WriteAllText(e.Args[report+1],JsonSerializer.Serialize(new{Success=true,ElapsedMs=watch.ElapsedMilliseconds,Text=text},Store.Json));Shutdown();return;}
            int custom=Array.IndexOf(e.Args,"--data-dir");if(custom>=0 && custom+1<e.Args.Length)root=Path.GetFullPath(e.Args[custom+1]);
            int inventoryImport=Array.IndexOf(e.Args,"--inventory-import");
            if(inventoryImport>=0){
                int report=Array.IndexOf(e.Args,"--report");
                try{
                    var snapshot=JsonSerializer.Deserialize<InventorySnapshot>(File.ReadAllText(e.Args[inventoryImport+1]),Store.Json)??throw new InvalidDataException("Lecture vide.");
                    var target=new Store(root);target.ReplaceInventory(snapshot);
                    if(report>=0)File.WriteAllText(e.Args[report+1],JsonSerializer.Serialize(new{Success=true,Count=target.Read<Catch>("Catches").Count(c=>c.Held),snapshot.ObservedUtc},Store.Json));
                }catch(Exception ex){if(report>=0)File.WriteAllText(e.Args[report+1],JsonSerializer.Serialize(new{Success=false,Error=ex.ToString()},Store.Json));Shutdown(1);return;}
                Shutdown();return;
            }
            string instanceKey=Convert.ToHexString(System.Security.Cryptography.SHA256.HashData(System.Text.Encoding.UTF8.GetBytes(root.ToUpperInvariant())))[..16];
            instanceMutex=new Mutex(true,"Local\\FishaoCompanion-"+instanceKey,out bool firstInstance);if(!firstInstance){instanceMutex.Dispose();instanceMutex=null;Shutdown();return;}
            var store=new Store(root);
            if(store.Get("seed-revision",0)<3) {
                var seed=Path.Combine(AppContext.BaseDirectory,"assets","seed.json");
                if(File.Exists(seed)){store.Backup();store.Import(Exchange.ReadJson(seed));store.Set("seed-imported",true);store.Set("seed-revision",3);}
            }
            // Backup creation never implies permission to delete older backups.
            store.Backup();
            var workspace=new Workspace(store);
            var overlay=new OverlayWindow(workspace,!e.Args.Contains("--maintenance")&&!e.Args.Contains("--overlay-preview")&&!e.Args.Contains("--inventory-preview")&&!e.Args.Contains("--market-preview")&&!e.Args.Contains("--farm-preview")&&!e.Args.Contains("--settings-preview")&&!e.Args.Contains("--overlay-ui-test")&&!e.Args.Contains("--market-browser-test"));MainWindow=overlay;
            if(e.Args.Contains("--settings-preview"))overlay.Loaded+=(_,_)=>overlay.OpenPlayerSettings();
            if(e.Args.Contains("--inventory-preview"))overlay.Loaded+=(_,_)=>overlay.OpenInventoryPanel();
            if(e.Args.Contains("--farm-preview")||e.Args.Contains("--farm"))overlay.Loaded+=(_,_)=>overlay.OpenFarmPanel();
            if(e.Args.Contains("--market-preview"))overlay.Loaded+=(_,_)=>overlay.OpenMarketPanel();
            MainWindow.Show();
            if(e.Args.Contains("--market-browser-test")){
                var market=new MarketView(overlay,workspace);overlay.OpenPage("Marché",market,false,1000,900);
                market.SetFilters("nase","Laketown","Dough");int before=market.VisibleCount;
                string? error=null;try{await workspace.UpdateMarket(new System.Windows.Interop.WindowInteropHelper(overlay).Handle);workspace.Reload();}catch(Exception ex){error=ex.ToString();}
                int count=workspace.Prices.Count(p=>p.Day==DateOnly.FromDateTime(DateTime.UtcNow));
                int report=Array.IndexOf(e.Args,"--report");if(report>=0)File.WriteAllText(e.Args[report+1],JsonSerializer.Serialize(new{Success=error==null&&count>0,Count=count,Error=error,Latest=workspace.Prices.Max(p=>p.ObservedUtc),SingleWindow=Windows.Cast<Window>().Count(w=>w.IsVisible)==1,MarketRemainedVisible=market.IsLoaded&&Window.GetWindow(market)==overlay,FiltersPreserved=market.VisibleCount==before},Store.Json));
                overlay.Close();Shutdown(error==null&&count>0?0:1);return;
            }
            if(e.Args.Contains("--overlay-ui-test")){
                int report=Array.IndexOf(e.Args,"--report");string? path=report>=0&&report+1<e.Args.Length?e.Args[report+1]:null;
                try{var result=await overlay.RunUiSmoke();if(path!=null)File.WriteAllText(path,JsonSerializer.Serialize(result,Store.Json));overlay.Close();Shutdown();}
                catch(Exception ex){if(path!=null)File.WriteAllText(path,JsonSerializer.Serialize(new{Success=false,Error=ex.ToString()},Store.Json));overlay.Close();Shutdown(1);}
            }
        }catch(Exception ex){MessageBox.Show("Impossible de démarrer : "+ex.Message,"FISHAO Companion",MessageBoxButton.OK,MessageBoxImage.Error);Shutdown(1);}
    }
    private void OnUnhandled(object sender,DispatcherUnhandledExceptionEventArgs e)
    {
        string root=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"FishaoCompanion");Directory.CreateDirectory(root);
        File.AppendAllText(Path.Combine(root,"errors.log"),DateTimeOffset.UtcNow.ToString("O")+" "+e.Exception+Environment.NewLine);
        if(MainWindow is OverlayWindow overlay&&overlay.IsVisible)Ui.Message(overlay,e.Exception.Message,"L'opération n'a pas abouti",MessageBoxButton.OK,MessageBoxImage.Warning);
        else MessageBox.Show(e.Exception.Message,"L'opération n'a pas abouti",MessageBoxButton.OK,MessageBoxImage.Warning);e.Handled=true;
    }
    private static void SmokeTest(string[] args)
    {
        string root=Path.Combine(Path.GetTempPath(),"FishaoCompanion-Smoke-"+Guid.NewGuid());var store=new Store(root);
        store.Import(Exchange.ReadJson(Path.Combine(AppContext.BaseDirectory,"assets","seed.json")));
        var fish=store.Read<Fish>("Fish").First();var session=new Session(Guid.NewGuid().ToString(),DateTimeOffset.UtcNow);store.SaveSession(session);
        var item=new Catch(Guid.NewGuid().ToString(),session.Id,fish.Id,Variant.Normal,fish.MinCm??1,"Manuel","Manuel",DateTimeOffset.UtcNow,10,2,1);
        store.AddCatch(item,new(Guid.NewGuid().ToString(),session.Id,"Manuel","Manuel",true,2,1,60,DateTimeOffset.UtcNow,item.Id));
        store.Set("smoke",42);var reopened=new Store(root);if(reopened.Read<Catch>("Catches").Length!=1||reopened.Get("smoke",0)!=42)throw new Exception("Persistance échouée.");
        string backup=reopened.Backup();reopened.DisposeCatch(item.Id,8,"Vente manuelle");reopened.Restore(backup);
        if(!reopened.Read<Catch>("Catches").Single().Held)throw new Exception("Restauration échouée.");
        var report=new{Success=true,Fish=store.Read<Fish>("Fish").Length,Prices=store.Read<Price>("Prices").Length,Persistence=true,BackupRestore=true,Root=root};
        int output=Array.IndexOf(args,"--report");if(output>=0&&output+1<args.Length)File.WriteAllText(args[output+1],JsonSerializer.Serialize(report,Store.Json));
    }
}

