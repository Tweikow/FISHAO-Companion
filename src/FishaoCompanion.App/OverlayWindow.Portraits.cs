using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Media.Imaging;
using FishaoCompanion.Infrastructure;

namespace FishaoCompanion.App;

public partial class OverlayWindow
{
    private FishPortraitCache portraits=null!;
    private CancellationTokenSource? portraitCancellation;
    private string? portraitId;
    private bool portraitNetwork;
    private void InitializePortraits(bool allowNetwork)
    {
        var ids=JsonSerializer.Deserialize<string[]>(File.ReadAllText(Path.Combine(AppContext.BaseDirectory,"assets","fish-images.json")))??[];
        portraits=new(model.Store.Root,ids);portraitNetwork=allowNetwork;
    }
    private void SetFishPortrait(string? id)
    {
        if(portraitId==id)return;
        portraitId=id;portraitCancellation?.Cancel();portraitCancellation?.Dispose();portraitCancellation=null;
        FishPortrait.Source=null;FishPortraitFallback.Visibility=Visibility.Visible;
        if(id==null)return;
        portraitCancellation=CancellationTokenSource.CreateLinkedTokenSource(lifetime.Token);
        _=ReadPortrait(id,portraitCancellation.Token);
    }
    private readonly Dictionary<string,System.Windows.Media.ImageSource> decodedPortraits=[];
    internal async Task<System.Windows.Media.ImageSource?> GetFishPortrait(string id,CancellationToken cancellation)
    {
        using var linked=CancellationTokenSource.CreateLinkedTokenSource(lifetime.Token,cancellation);
        if(decodedPortraits.TryGetValue(id,out var cached))return cached;
        var data=await portraits.Get(id,portraitNetwork,linked.Token);linked.Token.ThrowIfCancellationRequested();
        if(data==null)return null;
        using var stream=new MemoryStream(data);var bitmap=new BitmapImage();bitmap.BeginInit();bitmap.CacheOption=BitmapCacheOption.OnLoad;bitmap.StreamSource=stream;bitmap.DecodePixelWidth=240;bitmap.EndInit();bitmap.Freeze();
        if(bitmap.PixelWidth>4096||bitmap.PixelHeight>4096)return null;
        var pixels=new FormatConvertedBitmap(bitmap,System.Windows.Media.PixelFormats.Bgra32,null,0);
        int width=pixels.PixelWidth,height=pixels.PixelHeight,stride=width*4;var dataPixels=new byte[stride*height];pixels.CopyPixels(dataPixels,stride,0);
        int left=width,top=height,right=-1,bottom=-1;
        for(int y=0;y<height;y++)for(int x=0;x<width;x++)if(dataPixels[y*stride+x*4+3]>16){left=Math.Min(left,x);top=Math.Min(top,y);right=Math.Max(right,x);bottom=Math.Max(bottom,y);}
        if(right<left)return null;
        var portrait=new CroppedBitmap(bitmap,new Int32Rect(left,top,right-left+1,bottom-top+1));portrait.Freeze();
        if(decodedPortraits.Count>=128)decodedPortraits.Remove(decodedPortraits.Keys.First());decodedPortraits[id]=portrait;return portrait;
    }
    internal void LogPortraitError(Exception error){if(ready)model.Store.Log("fish-portrait-error",error.Message);}
    private async Task ReadPortrait(string id,CancellationToken cancellation)
    {
        try{
            var image=await GetFishPortrait(id,cancellation);cancellation.ThrowIfCancellationRequested();
            if(image==null||!ready||portraitId!=id)return;
            FishPortrait.Source=image;FishPortraitFallback.Visibility=Visibility.Collapsed;
        }catch(OperationCanceledException){}
        catch(Exception ex){if(ready)model.Store.Log("fish-portrait-error",ex.Message);}
    }
}
