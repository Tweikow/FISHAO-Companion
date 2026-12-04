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
    private async Task CaptureQteChecks(string[] args)
    {
        ShutdownMode=ShutdownMode.OnExplicitShutdown;
        string report=args[Array.IndexOf(args,"--report")+1];var images=new List<object>();var checks=new List<string>();
        try{
            void Check(bool value,string label){if(!value)throw new InvalidOperationException(label);checks.Add(label);}
            CapturedPixels Load(string path){var image=new BitmapImage();image.BeginInit();image.CacheOption=BitmapCacheOption.OnLoad;image.UriSource=new Uri(Path.GetFullPath(path));image.EndInit();var converted=new FormatConvertedBitmap(image,PixelFormats.Bgra32,null,0);var bytes=new byte[converted.PixelWidth*converted.PixelHeight*4];converted.CopyPixels(bytes,converted.PixelWidth*4,0);return new(bytes,converted.PixelWidth,converted.PixelHeight);}
            int input=Array.IndexOf(args,"--images");
            int escapedImage=Array.IndexOf(args,"--escape-image");
            if(escapedImage>=0){
                var escaped=Load(args[escapedImage+1]);var text=await LiveCatchMonitor.RecognizePixels(InventoryVisualReader.Engine(),escaped);
                Check(QteOutcomeEvidence.IsEscape(text),"Image utilisateur THE FISH ESCAPED : échec explicite confirmé");
                Check(!ResultPanelVisual.IsCaptureResult(escaped.Bgra,escaped.Width,escaped.Height),"Panneau d’échec : aucune capture créée");
                images.Add(new{Kind="Escape",Text=text,Loss=true});
            }
            if(input>=0){
                var calendar=Load(args[input+1]);var qte=Load(args[input+2]);
                string text=await LiveCatchMonitor.RecognizePixels(InventoryVisualReader.Engine(),calendar);
                bool rejected=CapturePanelEvidence.IsAdventCalendar(text);
                images.Add(new{Kind="Calendar",calendar.Width,calendar.Height,RejectedByText=rejected,Result=ResultPanelVisual.IsCaptureResult(calendar.Bgra,calendar.Width,calendar.Height),Text=text});
                Check(rejected,"Calendrier réel : plusieurs libellés OCR cohérents");
                Check(!ResultPanelVisual.IsCaptureResult(calendar.Bgra,calendar.Width,calendar.Height),"Calendrier réel : rejet visuel");
                Check(FishingQteVisual.Read(calendar.Bgra,calendar.Width,calendar.Height)==null,"Calendrier réel : aucune commande QTE possible");
                var reading=FishingQteVisual.Read(qte.Bgra,qte.Width,qte.Height);images.Add(new{Kind="QTE",Reading=reading});
                Check(reading!=null,"QTE fourni : détection visuelle");
                Check(reading!.Position is >.39 and <.51,"QTE fourni : position de l’indicateur bleu");
                // Compress only the gauge's colour gradient in memory; keep the real
                // blue tips and all other controls. This models a harder fish, not a
                // claim that one was encountered during the live trial.
                var narrow=(byte[])qte.Bgra.Clone();
                for(int yy=34;yy<=48;yy++)for(int xx=14;xx<=200;xx++){
                    int at=(yy*qte.Width+xx)*4;int r=qte.Bgra[at+2],g=qte.Bgra[at+1],b=qte.Bgra[at];
                    if(b>r+35&&b>g+20)continue;
                    double t=(xx-14)/187d,source=t<.48?t/.48*.33:t>.52?.66+(t-.52)/.48*.34:.33+(t-.48)/.04*.33;
                    int sx=14+(int)Math.Clamp(Math.Round(source*187),0,186);Buffer.BlockCopy(qte.Bgra,(40*qte.Width+sx)*4,narrow,at,4);
                }
                var narrowReading=FishingQteVisual.Read(narrow,qte.Width,qte.Height);
                Check(narrowReading!=null,"Jauge synthétique difficile : détection conservée");
                Check(narrowReading!.GreenRight-narrowReading.GreenLeft<(reading.GreenRight-reading.GreenLeft)/2,"Jauge synthétique difficile : rétrécissement mesuré");
                Check(Math.Abs(narrowReading.Position-reading.Position)<.02,"Jauge synthétique difficile : indicateur distinct des couleurs");
                foreach(double scale in new[]{.75,1,1.25,1.5,2}){
                    int w=(int)(qte.Width*scale),h=(int)(qte.Height*scale),fw=w+350,fh=h+180;var pixels=new byte[fw*fh*4];
                    for(int y=0;y<h;y++)for(int x=0;x<w;x++)Buffer.BlockCopy(qte.Bgra,((int)(y/scale)*qte.Width+(int)(x/scale))*4,pixels,((y+70)*fw+x+130)*4,4);
                    Check(FishingQteVisual.Read(pixels,fw,fh)!=null,$"QTE déplacé et mis à l’échelle {scale}");
                }
                // The gauge alone, without the two control buttons/progress, is never enough.
                var incomplete=(byte[])qte.Bgra.Clone();Array.Clear(incomplete,qte.Width*56*4,incomplete.Length-qte.Width*56*4);
                Check(FishingQteVisual.Read(incomplete,qte.Width,qte.Height)==null,"Jauge seule rejetée");
                var large=new byte[3440*1392*4];
                for(int y=0;y<qte.Height;y++)Buffer.BlockCopy(qte.Bgra,y*qte.Width*4,large,((y+1000)*3440+2300)*4,qte.Width*4);
                var timer=System.Diagnostics.Stopwatch.StartNew();var largeReading=FishingQteVisual.Read(large,3440,1392);timer.Stop();
                images.Add(new{Kind="QTE-LargeClient",ElapsedMs=timer.Elapsed.TotalMilliseconds,Reading=largeReading});
                Check(largeReading!=null,"QTE localisé dans un client 3440×1392");
            }
            if(args.Contains("--images-only")){
                File.WriteAllText(report,JsonSerializer.Serialize(new{Success=true,Checks=checks,Images=images,RealGameInputSent=false},Store.Json));Shutdown();return;
            }
            string isolated=Path.Combine(Environment.CurrentDirectory,".tools","capture-qte-ui-"+Guid.NewGuid().ToString("N"));var store=new Store(isolated);
            var overlay=new OverlayWindow(new Workspace(store),false);overlay.Show();await Task.Delay(150);
            overlay.CheckFastCaptureOptions(Check);
            if(args.Contains("--capture-only")){
                overlay.OpenPlayerSettings();await Task.Delay(150);overlay.SaveCaptureQteScreenshot(Path.ChangeExtension(report,"png"));overlay.Close();
                overlay=new OverlayWindow(new Workspace(new Store(isolated)),false);overlay.Show();await Task.Delay(100);overlay.CheckFastCaptureOptions(Check);overlay.Close();
                File.WriteAllText(report,JsonSerializer.Serialize(new{Success=true,CaptureOnly=true,Checks=checks,RealGameInputSent=false},Store.Json));Shutdown();return;
            }
            overlay.CheckCaptureQteOptions(Check,false,false);
            overlay.CheckCaptureQteStop(Check);overlay.Close();
            store.Set("catch-auto-close",true);store.Set("fishing-auto-qte",true);
            overlay=new OverlayWindow(new Workspace(new Store(isolated)),false);overlay.Show();await Task.Delay(150);
            overlay.CheckCaptureQteOptions(Check,true,true);overlay.CheckCaptureQteStop(Check);overlay.Close();
            overlay=new OverlayWindow(new Workspace(new Store(isolated)),false);overlay.Show();await Task.Delay(150);
            overlay.CheckCaptureQteOptions(Check,true,false);
            overlay.OpenPlayerSettings();await Task.Delay(150);overlay.CheckCaptureQteOptions(Check,true,false);
            overlay.SaveCaptureQteScreenshot(Path.ChangeExtension(report,"png"));overlay.Close();
            store.Set("catch-auto-close",false);store.Set<bool?>("fishing-auto-qte",null);
            overlay=new OverlayWindow(new Workspace(new Store(isolated)),false);overlay.Show();await Task.Delay(100);overlay.CheckCaptureQteOptions(Check,false,false);overlay.Close();
            store.Set<bool?>("catch-auto-close",null);
            overlay=new OverlayWindow(new Workspace(new Store(isolated)),false);overlay.Show();await Task.Delay(100);overlay.CheckCaptureQteOptions(Check,false,false);overlay.Close();
            File.WriteAllText(report,JsonSerializer.Serialize(new{Success=true,Checks=checks,Images=images,RealGameInputSent=false},Store.Json));Shutdown();
        }catch(Exception ex){File.WriteAllText(report,JsonSerializer.Serialize(new{Success=false,Error=ex.ToString(),Checks=checks,Images=images},Store.Json));Shutdown(1);}
    }
}

public partial class OverlayWindow
{
    internal void CheckFastCaptureOptions(Action<bool,string> check)
    {
        check(CatchCloseMethod.SelectedIndex==0&&CatchCalibrationButton.Visibility==Visibility.Collapsed,"Échap par défaut, calibrage masqué");
        CloseDelaySlider.Value=0;check(model.Store.Get("catch-close-delay",-1d)==0,"Fermeture au plus tôt : zéro enregistré");
        CatchCloseMethod.SelectedIndex=1;check(!model.Store.Get("catch-close-escape",true)&&CatchCalibrationButton.Visibility==Visibility.Visible,"Ancien clic et calibrage accessibles");
        CatchCloseMethod.SelectedIndex=0;check(model.Store.Get("catch-close-escape",false)&&CatchCalibrationButton.Visibility==Visibility.Collapsed,"Retour Échap conservé");
        CloseDelaySlider.Value=.3;
    }
    internal void CheckCaptureQteOptions(Action<bool,string> check,bool close,bool qte)
    {
        check(CloseCatchCheck.IsChecked==close&&autoCloseCatch==close,$"Fermeture : case et comportement = {close}");
        check(AutoQteCheck.IsChecked==qte,$"Auto-QTE : case = {qte}");
    }
    internal void CheckCaptureQteStop(Action<bool,string> check)
    {
        check(AutoQteCheck.IsEnabled,"Accès Auto-QTE : "+QteHint.Text);
        AutoQteCheck.IsChecked=true;
        check(model.Store.Get("fishing-auto-qte",false),"Choix Auto-QTE enregistré");
        StopQteButton.RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Button.ClickEvent));
        check(AutoQteCheck.IsChecked==false&&!model.Store.Get("fishing-auto-qte",true),"Bouton d’arrêt : désactivation persistée");
        AutoQteCheck.IsChecked=true;native?.StopQte?.Invoke();
        check(AutoQteCheck.IsChecked==false&&!model.Store.Get("fishing-auto-qte",true),"Callback raccourci d’arrêt : désactivation persistée");
    }
    internal void SaveCaptureQteScreenshot(string path)
    {
        UpdateLayout();var bitmap=new RenderTargetBitmap((int)ActualWidth,(int)ActualHeight,96,96,PixelFormats.Pbgra32);bitmap.Render(this);var encoder=new PngBitmapEncoder();encoder.Frames.Add(BitmapFrame.Create(bitmap));using var file=File.Create(path);encoder.Save(file);
    }
}
