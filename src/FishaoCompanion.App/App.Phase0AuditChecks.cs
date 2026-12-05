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
using Microsoft.Data.Sqlite;

namespace FishaoCompanion.App;

public partial class App
{
    // Isolated, offline audit. The supplied snapshot is copied before Store is constructed.
    private async Task Phase0AuditChecks(string[] args)
    {
        ShutdownMode=ShutdownMode.OnExplicitShutdown;
        string report=Path.GetFullPath(args[Array.IndexOf(args,"--report")+1]);
        OverlayWindow? overlay=null;
        try{
            var process=Process.GetCurrentProcess();var cpu=process.TotalProcessorTime;
            var watch=Stopwatch.StartNew();
            string root=Path.Combine(Environment.CurrentDirectory,".tools","phase0-ui-"+Guid.NewGuid().ToString("N"));Directory.CreateDirectory(root);
            File.Copy(Path.GetFullPath(args[Array.IndexOf(args,"--snapshot")+1]),Path.Combine(root,"companion.db"));
            var store=new Store(root);var model=new Workspace(store);
            overlay=new OverlayWindow(model,false);MainWindow=overlay;overlay.Show();
            await Dispatcher.InvokeAsync(()=>{},DispatcherPriority.ApplicationIdle);
            double snapshotCopyToHomeMs=watch.Elapsed.TotalMilliseconds;
            double processAgeAtHomeMs=(DateTime.UtcNow-process.StartTime.ToUniversalTime()).TotalMilliseconds;
            var result=await overlay.MeasurePhase0(report);
            var backupTimes=new List<double>();string? backup=null;
            for(int i=0;i<5;i++){watch.Restart();backup=store.Backup();backupTimes.Add(watch.Elapsed.TotalMilliseconds);}
            object Check(string path){using var c=new SqliteConnection(new SqliteConnectionStringBuilder{DataSource=path,Mode=SqliteOpenMode.ReadOnly,Pooling=false}.ToString());c.Open();using var q=c.CreateCommand();q.CommandText="PRAGMA integrity_check";string? integrity=q.ExecuteScalar()?.ToString();q.CommandText="SELECT COUNT(*) FROM pragma_foreign_key_check";long foreignKeyErrors=Convert.ToInt64(q.ExecuteScalar());return new{Integrity=integrity,ForeignKeyErrors=foreignKeyErrors};}
            var verification=Check(backup!);watch.Restart();store.Restore(backup!);double restoreMs=watch.Elapsed.TotalMilliseconds;
            var restored=Check(store.DatabasePath);
            await Task.Delay(2000); // Let deferred layout and closing work settle first.
            var idleWatch=Stopwatch.StartNew();var beforeIdle=process.TotalProcessorTime;await Task.Delay(5000);double idleCpuMs=(process.TotalProcessorTime-beforeIdle).TotalMilliseconds/(idleWatch.Elapsed.TotalSeconds);
            process.Refresh();
            File.WriteAllText(report,JsonSerializer.Serialize(new{Success=true,CopyOnly=true,RealGameInputSent=false,GameServicesStarted=false,NetworkEnabled=false,
                SnapshotCopyToHomeMs=snapshotCopyToHomeMs,ProcessAgeAtHomeMs=processAgeAtHomeMs,Result=result,BackupTimesMs=backupTimes,BackupBytes=new FileInfo(backup!).Length,BackupVerification=verification,
                IsolatedRestoreMs=restoreMs,RestoredVerification=restored,CpuMs=(process.TotalProcessorTime-cpu).TotalMilliseconds,IdleCpuMsPerSecond=idleCpuMs,
                WorkingSetBytes=process.WorkingSet64,PrivateMemoryBytes=process.PrivateMemorySize64,PeakWorkingSetBytes=process.PeakWorkingSet64},Store.Json));
            if(args.Contains("--inspect")){overlay.OpenPage("Protection des données · copie isolée",new ToolsView(model,overlay),false,1100,850);((ToolsView)overlay.Phase0CurrentView!).Navigate("Paramètres");ShutdownMode=ShutdownMode.OnMainWindowClose;return;}
            overlay.Close();model.Dispose();Shutdown();
        }catch(Exception ex){File.WriteAllText(report,JsonSerializer.Serialize(new{Success=false,Error=ex.ToString()},Store.Json));overlay?.Close();Shutdown(1);}
    }
}

public partial class OverlayWindow
{
    internal UIElement? Phase0CurrentView=>currentPage.View;
    internal async Task<object> MeasurePhase0(string report)
    {
        async Task Idle()=>await Dispatcher.InvokeAsync(()=>{},DispatcherPriority.ApplicationIdle);
        void Screenshot(string suffix){UpdateLayout();var image=new RenderTargetBitmap((int)ActualWidth,(int)ActualHeight,96,96,PixelFormats.Pbgra32);image.Render(this);var encoder=new PngBitmapEncoder();encoder.Frames.Add(BitmapFrame.Create(image));using var file=File.Create(Path.ChangeExtension(report,null)+"-"+suffix+".png");encoder.Save(file);}
        var pages=new List<object>();var timer=new Stopwatch();var home=CurrentBounds();Screenshot("home");
        async Task Page(string name,Action open){timer.Restart();open();await Idle();timer.Stop();pages.Add(new{Name=name,OpenMs=timer.Elapsed.TotalMilliseconds,Width,Height});Screenshot(name);ShowHome();await Idle();}
        await Page("inventory",OpenInventoryPanel);await Page("market",OpenMarketPanel);await Page("fishdex",OpenFishDexPanel);await Page("farm",OpenFarmPanel);await Page("settings",OpenPlayerSettings);
        using(var tools=new ToolsView(model,this)){
            await Page("statistics",()=>{tools.Navigate("Statistiques");OpenPage("Statistiques existantes",tools,false,1100,850);});
            await Page("backups",()=>{tools.Navigate("Paramètres");OpenPage("Sauvegardes existantes",tools,false,1100,850);});
        }
        var farms=new List<double>();for(int i=0;i<12;i++){timer.Restart();_ = FarmPlanner.Rank(model.Fish,model.Prices,model.Areas,model.FarmPlans,model.Profile,DateTimeOffset.UtcNow);timer.Stop();farms.Add(timer.Elapsed.TotalMilliseconds);}
        OpenInventoryPanel();await Idle();var inventory=(InventoryView)currentPage.View!;var scrolling=new List<double>();
        for(int i=0;i<20&&inventory.SelectionTable.Items.Count>0;i++){int index=i*(inventory.SelectionTable.Items.Count-1)/19;timer.Restart();inventory.SelectionTable.ScrollIntoView(inventory.SelectionTable.Items[index]);await Idle();timer.Stop();scrolling.Add(timer.Elapsed.TotalMilliseconds);}
        ShowHome();await Idle();var returned=CurrentBounds();
        return new{Pages=pages,FarmRankTimesMs=farms,ScrollMs=scrolling,HomeBoundsBefore=home,HomeBoundsAfter=returned,HomeGeometryPreserved=home.SequenceEqual(returned),Dpi=VisualTreeHelper.GetDpi(this).PixelsPerInchX,
            Data=new{Fish=model.Fish.Length,Catches=model.Catches.Length,Held=model.Inventory.Length,Sales=model.Sales.Length},GameServicesStarted=false};
    }
}
