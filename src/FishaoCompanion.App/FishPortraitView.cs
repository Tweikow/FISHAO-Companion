using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace FishaoCompanion.App;

// Fetch only realized tiles. Recycling and leaving a page cancel obsolete requests.
public sealed class FishPortraitView:Border
{
    public static readonly DependencyProperty FishIdProperty=DependencyProperty.Register(nameof(FishId),typeof(string),typeof(FishPortraitView),new PropertyMetadata(null,Changed));
    public static readonly DependencyProperty HostProperty=DependencyProperty.Register(nameof(Host),typeof(OverlayWindow),typeof(FishPortraitView),new PropertyMetadata(null,Changed));
    public string? FishId {get=>(string?)GetValue(FishIdProperty);set=>SetValue(FishIdProperty,value);}
    public OverlayWindow? Host {get=>(OverlayWindow?)GetValue(HostProperty);set=>SetValue(HostProperty,value);}
    private readonly Image image=new(){Stretch=Stretch.Uniform};
    private readonly TextBlock fallback=new(){Text="◈",FontSize=22,Foreground=Ui.Color("#A8B9CA"),HorizontalAlignment=HorizontalAlignment.Center,VerticalAlignment=VerticalAlignment.Center};
    private CancellationTokenSource? pending;
    internal ImageSource? DisplayedSource=>image.Source;
    public FishPortraitView()
    {
        Background=Ui.Color("#183B48");CornerRadius=new CornerRadius(8);Padding=new Thickness(4);VerticalAlignment=VerticalAlignment.Center;
        var content=new Grid();content.Children.Add(image);content.Children.Add(fallback);Child=content;
        ToolTip="Illustration de l’espèce · wiki public FISHAO";
        Loaded+=(_,_)=>Refresh();Unloaded+=(_,_)=>{Cancel();image.Source=null;fallback.Visibility=Visibility.Visible;};
    }
    private static void Changed(DependencyObject sender,DependencyPropertyChangedEventArgs args)=>((FishPortraitView)sender).Refresh();
    private void Cancel(){pending?.Cancel();pending?.Dispose();pending=null;}
    private void Refresh()
    {
        Cancel();image.Source=null;fallback.Visibility=Visibility.Visible;
        if(!IsLoaded||Host==null||string.IsNullOrEmpty(FishId))return;
        pending=new CancellationTokenSource();_=Load(Host,FishId,pending);
    }
    private async Task Load(OverlayWindow owner,string id,CancellationTokenSource request)
    {
        var token=request.Token;
        try{
            var source=await owner.GetFishPortrait(id,token);token.ThrowIfCancellationRequested();
            if(!IsLoaded||pending!=request||FishId!=id||Host!=owner||source==null)return;
            image.Source=source;fallback.Visibility=Visibility.Collapsed;
        }catch(OperationCanceledException){}
        catch(Exception ex){if(!token.IsCancellationRequested)owner.LogPortraitError(ex);}
    }
}
