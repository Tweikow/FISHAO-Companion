using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using FishaoCompanion.Core;
using FishaoCompanion.Infrastructure;

namespace FishaoCompanion.App;

public partial class App
{
    private async Task ManualSaleChecks(string[] args)
    {
        string report=args[Array.IndexOf(args,"--report")+1];
        var images=new List<object>();var screens=new List<JohnSaleScreen>();OverlayWindow? overlay=null;
        try{
            var fish=Exchange.ReadJson(Path.Combine(AppContext.BaseDirectory,"assets","seed.json")).Fish;
            var numeric=args.Contains("--numeric")?await ManualSaleNumericChecks(Path.GetDirectoryName(Path.GetFullPath(report))!):null;
            if(args.Contains("--live-frame")){
                var frame=GameVisualCapture.CaptureResultRegion(GameVisualCapture.FindGame())??throw new InvalidOperationException("Jeu absent ou hors premier plan.");
                var passes=new List<object>();var engine=InventoryVisualReader.Engine();var reading=await ManualSaleVisualReader.Read(engine,frame,fish,(pass,words)=>passes.Add(new{Pass=pass,Words=words}));
                images.Add(new{File="live-game-frame",Engine=engine.RecognizerLanguage.LanguageTag,frame.Width,frame.Height,frame.ClientX,frame.ClientY,Screen=reading,Passes=passes});
            }
            int input=Array.IndexOf(args,"--images");
            if(input>=0)foreach(string path in args.Skip(input+1).Take(3)){
                var bitmap=new BitmapImage();bitmap.BeginInit();bitmap.CacheOption=BitmapCacheOption.OnLoad;bitmap.UriSource=new Uri(Path.GetFullPath(path));bitmap.EndInit();
                BitmapSource source=bitmap;
                int cropIndex=Array.IndexOf(args,"--image-region");if(cropIndex>=0){var c=args[cropIndex+1].Split(',').Select(int.Parse).ToArray();source=new CroppedBitmap(source,new Int32Rect(c[0],c[1],c[2],c[3]));}
                int scaleIndex=Array.IndexOf(args,"--image-scale");if(scaleIndex>=0){double scale=double.Parse(args[scaleIndex+1],System.Globalization.CultureInfo.InvariantCulture);source=new TransformedBitmap(source,new ScaleTransform(scale,scale));}
                var converted=new FormatConvertedBitmap(source,PixelFormats.Bgra32,null,0);var pixels=new byte[converted.PixelWidth*converted.PixelHeight*4];converted.CopyPixels(pixels,converted.PixelWidth*4,0);
                var passes=new List<object>();var watch=System.Diagnostics.Stopwatch.StartNew();var screen=await ManualSaleVisualReader.Read(InventoryVisualReader.Engine(),new(pixels,converted.PixelWidth,converted.PixelHeight),fish,(pass,words)=>passes.Add(new{Pass=pass,Words=words}));
                images.Add(new{File=Path.GetFileName(path),Screen=screen,Passes=passes,ProcessingMs=watch.Elapsed.TotalMilliseconds});
                int expectedIndex=Array.IndexOf(args,"--expect-fish");
                if(expectedIndex>=0&&(screen.Kind!=JohnScreenKind.Success||screen.SuccessFishId!=fish.Single(f=>f.Name==args[expectedIndex+1]).Id))throw new InvalidOperationException("Confirmation fournie non reconnue.");
                screens.Add(screen);
            }
            object? reference=null;
            if(args.Contains("--reference-sequence")){
                var row=screens[0].Rows.Single(r=>r.FishId==fish.Single(f=>f.Name=="Blackfin Dartfish").Id);
                if(row.Owned!=2||row.UnitPrice!=12||screens[1].Quantity!=2||screens[1].Ok==null||screens[2].SuccessFishId!=row.FishId)throw new InvalidOperationException("Une lecture des trois images de référence ne correspond pas aux valeurs visibles.");
                var tracker=new ManualSaleTracker();var now=DateTimeOffset.UtcNow;tracker.Click(screens[0],row.Sell.X+row.Sell.Width/2,row.Sell.Y+row.Sell.Height/2,now);
                var ok=screens[1].Ok!;tracker.Click(screens[1],ok.X+ok.Width/2,ok.Y+ok.Height/2,now);tracker.Observe(screens[2],now);var sale=tracker.Observe(screens[2],now)??throw new InvalidOperationException("La séquence des images n’a pas confirmé la vente simulée.");
                reference=new{Sale=sale,ExpectedTotal=24,RealObservation=false};
            }
            object? ui=null;
            if(args.Contains("--ui")){
                string isolated=Path.Combine(Environment.CurrentDirectory,".tools","john-sale-ui-"+Guid.NewGuid().ToString("N"));
                var store=new Store(isolated);store.Import(Exchange.ReadJson(Path.Combine(AppContext.BaseDirectory,"assets","seed.json")));
                var model=new Workspace(store);overlay=new OverlayWindow(model,false);overlay.Show();
                ui=await overlay.RunManualSaleUiChecks(Path.ChangeExtension(report,"png"));
            }
            File.WriteAllText(report,JsonSerializer.Serialize(new{Success=numeric?.Success!=false,Images=images,ReferenceSequence=reference,Numeric=numeric,Ui=ui},Store.Json));overlay?.Close();Shutdown(numeric?.Success==false?1:0);
        }catch(Exception ex){File.WriteAllText(report,JsonSerializer.Serialize(new{Success=false,Error=ex.ToString(),Images=images},Store.Json));overlay?.Close();Shutdown(1);}
    }
}
