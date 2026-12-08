using System.Diagnostics;
using System.IO;
using System.Reflection;
using System.Text.Json;
using System.Windows;
using System.Windows.Threading;
using System.Windows.Markup;
using System.Xml.Linq;
using FishaoCompanion.App;
using FishaoCompanion.Infrastructure;

internal static class Program
{
    [STAThread] private static void Main(string[] args)
    {
        string root=Path.GetFullPath(args[0]),report=Path.GetFullPath(args[1]);
        if(!root.StartsWith(Path.GetFullPath(".tools")+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase)||Directory.Exists(root))throw new ArgumentException("Fresh isolated .tools profile required");
        Directory.CreateDirectory(root);File.Copy(args[2],Path.Combine(root,"companion.db"));
        // A plain Application has no product startup/default-profile path.
        var app=new Application{ShutdownMode=ShutdownMode.OnExplicitShutdown};
        XNamespace presentation="http://schemas.microsoft.com/winfx/2006/xaml/presentation";
        var resources=XDocument.Load("src/FishaoCompanion.App/App.xaml").Root!.Element(presentation+"Application.Resources")!.Element(presentation+"ResourceDictionary")!;
        resources.SetAttributeValue(XNamespace.Xmlns+"x","http://schemas.microsoft.com/winfx/2006/xaml");
        app.Resources=(ResourceDictionary)XamlReader.Parse(resources.ToString());
        using var model=new Workspace(new Store(root));var window=new OverlayWindow(model,false);app.MainWindow=window;window.Show();
        const BindingFlags flags=BindingFlags.Instance|BindingFlags.Public|BindingFlags.NonPublic;
        object NewView(string name)=>Activator.CreateInstance(typeof(App).Assembly.GetType("FishaoCompanion.App."+name)!,flags,null,name=="GuidesView"?[window,model,null]:[window,model],null)!;
        void Call(object obj,string method,params object[] values)=>obj.GetType().GetMethod(method,flags)!.Invoke(obj,values);
        void Idle()=>Dispatcher.CurrentDispatcher.Invoke(()=>{},DispatcherPriority.ApplicationIdle);
        void Pause(int ms){var frame=new DispatcherFrame();var timer=new DispatcherTimer(DispatcherPriority.Background){Interval=TimeSpan.FromMilliseconds(ms)};timer.Tick+=(_,_)=>{timer.Stop();frame.Continue=false;};timer.Start();Dispatcher.PushFrame(frame);}
        var inventory=NewView("InventoryView");Call(window,"OpenPage","Inventaire",inventory,false,1000d,900d);Idle();Pause(1000);
        var timings=new List<object>();for(int repeat=0;repeat<3;repeat++)foreach(int value in new[]{80,100,95,90,95}){var timer=Stopwatch.StartNew();Call(inventory,"SetThreshold",value);Idle();timings.Add(new{Threshold=value,Repeat=repeat,Milliseconds=timer.Elapsed.TotalMilliseconds});}
        var guides=NewView("GuidesView");Call(window,"OpenPage","Guides",guides,false,900d,900d);Call(guides,"OpenArticle","fb-opportunities");Idle();Pause(5000);
        var samples=new List<object>();using var process=Process.GetCurrentProcess();for(int i=0;i<5;i++){var cpu=process.TotalProcessorTime;var timer=Stopwatch.StartNew();Pause(1000);process.Refresh();double seconds=timer.Elapsed.TotalSeconds,ms=(process.TotalProcessorTime-cpu).TotalMilliseconds;samples.Add(new{Seconds=seconds,CpuMs=ms,OneCorePercent=ms/seconds/10,MachinePercent=ms/seconds/10/Environment.ProcessorCount,process.PrivateMemorySize64});}
        window.Close();File.WriteAllText(report,JsonSerializer.Serialize(new{Success=true,SyntheticOnly=true,Services=false,GameInput=false,LogicalCores=Environment.ProcessorCount,ThresholdTimings=timings,GuidesSettlingSeconds=5,GuidesSamples=samples,Note="Existing WPF views and internal methods; reflection/Dispatcher/layout included. Not a physical click latency."},Store.Json));app.Shutdown();
    }
}
