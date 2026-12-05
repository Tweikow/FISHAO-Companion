using System.Diagnostics;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using FishaoCompanion.Core;
using FishaoCompanion.Infrastructure;

namespace FishaoCompanion.App;
public partial class App
{
    private async Task FarmLevelChecks(string[] args)
    {
        ShutdownMode=ShutdownMode.OnExplicitShutdown;
        string report=Path.GetFullPath(args[Array.IndexOf(args,"--report")+1]);OverlayWindow? overlay=null;
        try{
            var root=Path.Combine(Environment.CurrentDirectory,".tools","farm-level-check-"+Guid.NewGuid().ToString("N"));
            var store=new Store(root);store.Import(Exchange.ReadJson(Path.Combine(AppContext.BaseDirectory,"assets","seed.json")));
            store.Set("profile",new Profile(39));store.Set("farm-rarities-v1",new[]{1,4,5});store.Set("farm-line-level",6);
            using var model=new Workspace(store);overlay=new OverlayWindow(model,false);overlay.Show();
            var result=await overlay.CheckFarmLevel();
            object? imageResult=null;
            int imageIndex=Array.IndexOf(args,"--image");
            if(imageIndex>=0){
                var image=new BitmapImage(new Uri(Path.GetFullPath(args[imageIndex+1])));
                var crop=new CroppedBitmap(image,new Int32Rect(image.PixelWidth-500,0,500,Math.Min(125,image.PixelHeight)));
                var converted=new FormatConvertedBitmap(crop,PixelFormats.Bgra32,null,0);var pixels=new byte[500*crop.PixelHeight*4];converted.CopyPixels(pixels,500*4,0);
                var times=new List<double>();LevelObservation? reading=null;
                var resolutions=new List<object>();
                for(int i=0;i<3;i++){var watch=Stopwatch.StartNew();reading=await LevelVisualReader.Read(InventoryVisualReader.Engine(),new(pixels,500,crop.PixelHeight));watch.Stop();times.Add(watch.Elapsed.TotalMilliseconds);if(reading?.Level!=40)throw new InvalidOperationException("Image utilisateur non reconnue : "+LevelVisualReader.Diagnostics);}
                foreach(double scale in new[]{1.5,2d}){
                    var scaled=new TransformedBitmap(crop,new ScaleTransform(scale,scale));var formatted=new FormatConvertedBitmap(scaled,PixelFormats.Bgra32,null,0);
                    var buffer=new byte[formatted.PixelWidth*formatted.PixelHeight*4];formatted.CopyPixels(buffer,formatted.PixelWidth*4,0);
                    var level=await LevelVisualReader.Read(InventoryVisualReader.Engine(),new(buffer,formatted.PixelWidth,formatted.PixelHeight));
                    if(level?.Level!=40)throw new InvalidOperationException("Échelle OCR "+scale+" : "+LevelVisualReader.Diagnostics);
                    resolutions.Add(new{Scale=scale,Level=level.Level,level.Percent});
                }
                var consensusWatch=Stopwatch.StartNew();int readCount=0;var engine=InventoryVisualReader.Engine();
                var consensus=await LevelVerification.Run(async token=>{readCount++;return await LevelVisualReader.Read(engine,new(pixels,500,crop.PixelHeight));},CancellationToken.None);
                consensusWatch.Stop();if(consensus?.Level!=40)throw new InvalidOperationException("Consensus image utilisateur non obtenu");
                imageResult=new{Reading=reading,OcrMeanMs=times.Average(),OcrMaxMs=times.Max(),ConsensusMs=consensusWatch.Elapsed.TotalMilliseconds,ConsensusReads=readCount,ScaledImages=resolutions,LevelVisualReader.Diagnostics};
            }
            File.WriteAllText(report,JsonSerializer.Serialize(new{Success=true,Result=result,Image=imageResult,PersonalProfileModified=false},Store.Json));overlay.Close();Shutdown();
        }catch(Exception ex){File.WriteAllText(report,JsonSerializer.Serialize(new{Success=false,Error=ex.ToString()},Store.Json));overlay?.Close();Shutdown(1);}
    }
}
public partial class OverlayWindow
{
    internal async Task<object> CheckFarmLevel()
    {
        var checks=new List<string>();void Check(bool ok,string name){if(!ok)throw new InvalidOperationException(name);checks.Add(name);}
        async Task Idle()=>await Dispatcher.InvokeAsync(()=>{},DispatcherPriority.ApplicationIdle);
        foreach(var (w,h,dpi) in new[]{(1920,1080,96),(2560,1440,144),(3840,2160,192),(1280,720,96)}){
            var bounds=GameVisualCapture.LevelHudBounds(w,h,dpi);Check(bounds!=null&&bounds.Value.X+bounds.Value.Width==w&&bounds.Value.Height==100*dpi/96,"ROI physique résolution/DPI "+w+"/"+dpi);
        }
        Check(GameVisualCapture.LevelHudBounds(200,20,96)==null,"Petite géométrie refusée");
        int calls=0,next=40;
        FarmLevelReader=token=>{calls++;return Task.FromResult<LevelObservation?>(new(next,1,DateTimeOffset.UtcNow));};
        OpenFarmPanel();await Idle();var farm=(FarmView)currentPage.View!;
        Check(calls==1&&model.Profile.Level==40&&farm.LevelStatus.StartsWith("Niveau 40"),"Ouverture 39 → 40");
        Check(farm.Plans.All(p=>PlayerProgress.CanFarm(p.Zone.Area,model.Profile)&&p.Rod.Level<=40&&p.Bait.Level<=40),"Accès et équipements recalculés");
        Check(model.Store.Get("farm-rarities-v1",Array.Empty<int>()).SequenceEqual(new[]{1,4,5})&&model.Store.Get("farm-line-level",0)==6,"Options et raretés conservées");
        model.Reload();await Idle();Check(calls==1,"Rafraîchissement sans OCR supplémentaire");
        OpenFarmPanel();await Idle();Check(calls==2&&model.Profile.Level==40,"Ouverture successive sans changement");
        next=41;OpenFarmPanel();await Idle();farm=(FarmView)currentPage.View!;
        Check(calls==3&&model.Profile.Level==41,"Ouverture 40 → 41");
        model.RecordObservedLevel(new(42,0,DateTimeOffset.UtcNow));await Idle();
        Check(farm.LevelStatus.StartsWith("Niveau 42"),"Observation pendant Farm ouvert");
        var reopened=new Store(model.Store.Root);var saved=reopened.Get("profile",new Profile());Check(saved.Level==42&&reopened.Get<LevelObservation?>("player-level-observation",null)?.Level==42,"Niveau persistant après réouverture SQLite");
        FarmLevelReader=token=>Task.FromResult<LevelObservation?>(null);OpenFarmPanel();await Idle();farm=(FarmView)currentPage.View!;
        Check(model.Profile.Level==42&&farm.LevelStatus.Contains("Dernier niveau connu"),"Échec conserve niveau et signale statut");
        var pending=new TaskCompletionSource<LevelObservation?>();CancellationToken obsolete=default;
        FarmLevelReader=token=>{obsolete=token;return pending.Task;};OpenFarmPanel();await Idle();
        Check(((FarmView)currentPage.View!).LevelStatus.Contains("Vérification en cours"),"Statut en cours");
        ShowHome();await Idle();Check(obsolete.IsCancellationRequested,"Départ annule la vérification");
        pending.SetResult(new(43,0,DateTimeOffset.UtcNow));await Idle();Check(model.Profile.Level==42,"Ancien résultat ignoré après navigation");
        FarmLevelReader=token=>Task.FromResult<LevelObservation?>(new(41,0,DateTimeOffset.UtcNow));OpenFarmPanel();await Idle();
        Check(model.Profile.Level==42,"Lecture inférieure refusée");
        FarmLevelReader=token=>Task.FromResult<LevelObservation?>(new(43,0,DateTimeOffset.UtcNow));OpenFarmPanel();await Idle();
        Check(model.Profile.Level==43,"Nouvelle vérification après annulation");
        Width=1050;Height=800;await Idle();
        var render=new RenderTargetBitmap((int)ActualWidth,(int)ActualHeight,96,96,PixelFormats.Pbgra32);render.Render(this);var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(render));using(var file=File.Create(Path.Combine(Environment.CurrentDirectory,"TestResults","farm-level-ui.png")))png.Save(file);
        return new{Count=checks.Count,Checks=checks,SyntheticUi=true,LiveServices=false};
    }
}
