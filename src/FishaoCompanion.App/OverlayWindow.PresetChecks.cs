using System.IO;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using FishaoCompanion.Core;

namespace FishaoCompanion.App;

public partial class OverlayWindow
{
    private async Task CheckCustomPresets(Action<bool,string> check,Func<Task> settle)
    {
        var original=CaptureCustomPreset("Avant le test");
        Exception? saveError=null;
        _=Dispatcher.BeginInvoke(()=>{try{
            var body=(StackPanel)((ScrollViewer)PageHost.Content).Content;body.Children.OfType<TextBox>().Single().Text="Panneau test";
            Descendants(body).OfType<Button>().Single(b=>b.Content?.ToString()=="Enregistrer").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        }catch(Exception ex){saveError=ex;if(dialogs.Count>0)dialogs[^1].Close();}});
        customDashboard.SavePresetDialog();await settle();
        var saved=CustomPresets.SingleOrDefault(p=>p.Name=="Panneau test");
        check(saveError==null&&saved!=null,"Formulaire d’enregistrement de preset non fonctionnel.");
        check(saved!.Width==original.Width&&saved.Height==original.Height,"Le preset enregistre la taille du formulaire au lieu de l’overlay.");
        check(saved.Widgets.SequenceEqual(original.Widgets),"Les styles/positions du preset sont incomplets.");
        var menu=customDashboard.CreatePresetsMenu();menu.Items.OfType<MenuItem>().Single(i=>i.Header?.ToString()=="Bannière · modèle").RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));await settle();
        check(customDashboard.Editing&&Height==150&&customDashboard.Layout.Where(w=>w.Visible).All(w=>w.Height==1),"Modèle Bannière non chargé dans l’éditeur.");
        check(PreviousCustomPreset?.Widgets.SequenceEqual(original.Widgets)==true,"Disposition précédente non conservée.");
        customDashboard.Change("price",w=>w with{Color="#FFEEDD",TextScale=1.3});SaveCustomPreset("Bannière test");var banner=CustomPresets.Single(p=>p.Name=="Bannière test");
        menu=customDashboard.CreatePresetsMenu();var panel=menu.Items.OfType<MenuItem>().Single(i=>i.Header?.ToString()=="Panneau test");panel.Items.OfType<MenuItem>().Single(i=>i.Header?.ToString()=="Charger").RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));await settle();
        check(Width==original.Width&&Height==original.Height&&customDashboard.Layout.SequenceEqual(original.Widgets),"Le chargement ne restaure pas taille et disposition.");
        check(CustomPresets.Length==2&&CustomPresets.Single(p=>p.Name=="Bannière test").Widgets.SequenceEqual(banner.Widgets),"Charger un preset modifie les autres presets.");
        customDashboard.CreatePresetsMenu().Items.OfType<MenuItem>().Single(i=>i.Header?.ToString()=="Revenir à la disposition précédente").RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));await settle();
        check(Height==banner.Height&&customDashboard.Layout.SequenceEqual(banner.Widgets),"Retour à la disposition précédente non fonctionnel.");
        LoadCustomPreset(original);await settle();

        int theme=ThemeChoice.SelectedIndex;
        foreach(int choice in new[]{0,1,2,3}){
            ThemeChoice.SelectedIndex=choice;
            var blocks=customDashboard.CreateBlocksMenu();blocks.PlacementTarget=customDashboard.Surface;blocks.IsOpen=true;await settle();
            try{
                check(blocks.Background is SolidColorBrush root&&root.Color==((SolidColorBrush)Application.Current.Resources["Surface"]).Color&&root.Opacity==1,"Fond du menu Blocs incorrect.");
                var entry=blocks.Items.OfType<MenuItem>().First();entry.IsSubmenuOpen=true;await settle();
                var popup=(Popup)entry.Template.FindName("PART_Popup",entry);var border=(Border)popup.Child;
                check(popup.IsOpen&&border.Background is SolidColorBrush sub&&sub.Color==((SolidColorBrush)blocks.Background).Color,"Sous-menu blanc ou non ouvert.");
                check(entry.Foreground is SolidColorBrush ink&&ink.Color.R>200&&ink.Color.G>200&&entry.FontSize>=13,"Texte du menu illisible.");
                var toggle=entry.Items.OfType<MenuItem>().First();bool was=customDashboard.Layout[0].Visible;toggle.IsChecked=!was;toggle.RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));
                check(customDashboard.Layout[0].Visible==!was,"Commande Afficher inopérante avec le nouveau thème.");customDashboard.Change("portrait",w=>w with{Visible=was});
                if(choice==0){
                    SavePopup(blocks,"TestResults/editor-blocks-menu.png");SavePopup(border,"TestResults/editor-blocks-submenu.png");
                }
            }finally{blocks.IsOpen=false;}
        }
        ThemeChoice.SelectedIndex=theme;
    }
    private static void SavePopup(FrameworkElement element,string path)
    {
        element.UpdateLayout();var bitmap=new RenderTargetBitmap((int)Math.Ceiling(element.ActualWidth),(int)Math.Ceiling(element.ActualHeight),96,96,PixelFormats.Pbgra32);bitmap.Render(element);
        var encoder=new PngBitmapEncoder();encoder.Frames.Add(BitmapFrame.Create(bitmap));using var file=File.Create(path);encoder.Save(file);
    }
}
