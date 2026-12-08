using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using FishaoCompanion.Core;
namespace FishaoCompanion.App;
public partial class App
{
    private async Task EscapedChecks(string[] args)
    {
        ShutdownMode=ShutdownMode.OnExplicitShutdown;
        string report=args[Array.IndexOf(args,"--report")+1];var results=new List<object>();
        try{
            foreach(string path in args.Skip(Array.IndexOf(args,"--images")+1)){
                var bitmap=new BitmapImage();bitmap.BeginInit();bitmap.CacheOption=BitmapCacheOption.OnLoad;bitmap.UriSource=new Uri(Path.GetFullPath(path));bitmap.EndInit();
                foreach(double factor in new[]{.75,1,1.5,2}){
                    BitmapSource scaled=factor==1?bitmap:new TransformedBitmap(bitmap,new ScaleTransform(factor,factor));
                    var image=new FormatConvertedBitmap(scaled,PixelFormats.Bgra32,null,0);var bytes=new byte[image.PixelWidth*image.PixelHeight*4];image.CopyPixels(bytes,image.PixelWidth*4,0);
                    var frame=new CapturedPixels(bytes,image.PixelWidth,image.PixelHeight);
                    var evidence=await EscapedResultObserver.ReadPanel(frame);
                    if(factor==1&&!evidence.Panel)throw new InvalidOperationException("Panneau natif non reconnu : "+evidence.Text);
                    if(factor==1){
                        int paddedWidth=frame.Width+260,paddedHeight=frame.Height+280;
                        var padded=new byte[paddedWidth*paddedHeight*4];
                        for(int row=0;row<frame.Height;row++)Buffer.BlockCopy(bytes,row*frame.Width*4,padded,((row+140)*paddedWidth+110)*4,frame.Width*4);
                        if(!(await EscapedResultObserver.ReadPanel(new(padded,paddedWidth,paddedHeight))).Panel)throw new InvalidOperationException("Panneau déplacé refusé");
                        int stripHeight=Math.Min(65,frame.Height);var strip=new byte[frame.Width*stripHeight*4];Buffer.BlockCopy(bytes,0,strip,0,strip.Length);
                        if((await EscapedResultObserver.ReadPanel(new(strip,frame.Width,stripHeight))).Panel)throw new InvalidOperationException("Titre seul accepté");
                        var gate=new EscapedResultGate();var now=DateTimeOffset.UtcNow;
                        EscapedReading Read(int ms)=>new("isolated-window",now.AddMilliseconds(ms),evidence.Title,evidence.Candidate,true,evidence.Panel);
                        if(gate.Observe(Read(0))!=null)throw new InvalidOperationException("Une seule lecture acceptée");
                        string id=gate.Observe(Read(10))??throw new InvalidOperationException("Deux lectures refusées");
                        for(int n=2;n<10;n++)if(gate.Observe(Read(n*10))!=null)throw new InvalidOperationException("Doublon");
                        int emitted=0;
                        if(!gate.TryEscape(id,Read(10),Read(110),now.AddMilliseconds(120),true,_=>{emitted++;return true;}))throw new InvalidOperationException("Transport simulé refusé");
                        if(gate.TryEscape(id,Read(10),Read(130),now.AddMilliseconds(140),true,_=>{emitted++;return true;})||emitted!=1)throw new InvalidOperationException("Transport répété");
                        string root=Path.Combine(Environment.CurrentDirectory,".tools","escaped-check-"+Guid.NewGuid().ToString("N"));
                        var source=new Infrastructure.Store(root);source.SaveSession(new("isolated",now));
                        foreach(var store in new[]{source,source.MigrateIsolatedCopy(root+"-v2")}){
                            if(!store.RecordEscapedResult(id,now,"isolated",evidence.Title,"isolated")||store.RecordEscapedResult(id,now,"isolated",evidence.Title,"isolated"))throw new InvalidOperationException("Persistance non idempotente");
                            if(store.Read<Catch>("Catches").Length!=0||store.Read<Sale>("Sales").Length!=0||store.ReadFishDex().Length!=0)throw new InvalidOperationException("Mutation inattendue");
                        }
                    }
                    results.Add(new{Image=Path.GetFileName(path),Scale=factor,OldPanel=ResultPanelVisual.LocatePanel(bytes,image.PixelWidth,image.PixelHeight)!=null,OldClose=CatchCloseVisual.Locate(bytes,image.PixelWidth,image.PixelHeight)!=null,NewBounds=EscapedPanelVisual.Locate(bytes,image.PixelWidth,image.PixelHeight),evidence.Panel,evidence.Title,evidence.Text,SuccessfulCapture=ResultPanelVisual.IsCaptureResult(bytes,image.PixelWidth,image.PixelHeight)});
                }
            }
            File.WriteAllText(report,JsonSerializer.Serialize(new{Success=true,Services=false,GameInput=false,Results=results},Infrastructure.Store.Json));Shutdown();
        }catch(Exception e){File.WriteAllText(report,JsonSerializer.Serialize(new{Success=false,Error=e.ToString(),Results=results},Infrastructure.Store.Json));Shutdown(1);}
    }
}
