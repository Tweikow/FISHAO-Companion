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
    internal async Task<object> RunUiSmoke()
    {
        int checks=0;
        void Check(bool condition,string message){if(!condition)throw new InvalidOperationException(message);checks++;}
        async Task Settle(){await Task.Delay(240);UpdateLayout();}
        void Bounds(){var rect=Frame.TransformToAncestor(this).TransformBounds(new Rect(0,0,Frame.ActualWidth,Frame.ActualHeight));Check(rect.Left>=-.5&&rect.Top>=-.5&&rect.Right<=ActualWidth+1&&rect.Bottom<=ActualHeight+1,$"Contenu coupé : {rect}, fenêtre {ActualWidth} × {ActualHeight}.");}
        void Image(string name){UpdateLayout();var bitmap=new RenderTargetBitmap((int)Math.Ceiling(ActualWidth),(int)Math.Ceiling(ActualHeight),96,96,PixelFormats.Pbgra32);bitmap.Render(this);var encoder=new PngBitmapEncoder();encoder.Frames.Add(BitmapFrame.Create(bitmap));Directory.CreateDirectory("TestResults");using var file=File.Create("TestResults/responsive-"+name+".png");encoder.Save(file);}
        var fish=model.Fish.First(f=>f.Name=="Blue Striped Grunt");model.RecordAutomatic(new(fish.Id,fish.Name,Variant.Normal,19,null,"responsive-sample-"+Guid.NewGuid().ToString("N"),DateTimeOffset.UtcNow));
        Check(customDashboard.Layout.Length==31,"Champs personnalisables incomplets.");
        foreach(var dashboard in new[]{compactDashboard,customDashboard}){
            Check(!dashboard.Layout.Any(x=>x.Id=="history-count"),"Le nombre de journées reste proposé à l’accueil.");
            var history=DashboardContent("history");Check(!Descendants(history).OfType<TextBlock>().Any(t=>System.Windows.Data.BindingOperations.GetBinding(t,TextBlock.TextProperty)?.Source==HistoryCount),"Journées encore affichées dans Min/Moy/Max.");
            var priceSources=new[]{PriceMin,PriceMean,PriceMax};
            foreach(var source in priceSources)Check(Descendants(history).OfType<TextBlock>().Any(t=>System.Windows.Data.BindingOperations.GetBinding(t,TextBlock.TextProperty)?.Source==source&&t.Foreground is SolidColorBrush brush&&source.Foreground is SolidColorBrush expected&&brush.Color==expected.Color),"Couleurs/bindings Min/Moy/Max absents.");
            Check(Descendants(history).OfType<TextBlock>().Any(t=>t.Text=="Minimum")&&Descendants(history).OfType<TextBlock>().Any(t=>t.Text=="Maximum"),"Libellés d’historique non structurés.");
            var today=DashboardContent("today");Check(Descendants(today).OfType<TextBlock>().SelectMany(t=>t.Inlines.OfType<System.Windows.Documents.Run>()).Any(r=>System.Windows.Data.BindingOperations.GetBinding(r,System.Windows.Documents.Run.TextProperty)?.Source==SessionCosts&&r.Foreground is SolidColorBrush cyan&&cyan.Color==((SolidColorBrush)Application.Current.Resources["Cyan"]).Color),"Couleur des espèces du jour absente.");
            Check(Descendants(DashboardContent("price")).OfType<TextBlock>().Any(t=>t.FontSize==15&&System.Windows.Data.BindingOperations.GetBinding(t,TextBlock.TextProperty)?.Source==PriceChange),"Pourcentage du prix trop petit.");
        }
        Check(CloseCatchCheck.IsChecked!=true,"Fermeture activée sur un nouveau profil.");
        ShowHome();await Settle();Bounds();Check(Height<=430&&Width<=380,"Accueil par défaut trop grand.");Check(CompactHost.IsVisible&&!BodyScroll.IsVisible,"Accueil compact absent.");Image("panel");
        OpenPlayerSettings();double opacityBefore=OpacitySlider.Value;
        foreach(double level in new[]{35d,70d,100d,35d}){
            OpacitySlider.Value=level;await Settle();
            Check(Opacity==1&&Frame.Opacity==1,"L’opacité réduit encore toute la fenêtre.");
            Check(Frame.Background is Brush background&&Math.Abs(background.Opacity-level/100)<.001,"L’opacité du fond n’est pas appliquée.");
            Check(FishingShortcut.Opacity==1&&FishingShortcut.Background.Opacity==1&&FishingShortcut.Foreground.Opacity==1&&ThemeChoice.Background.Opacity==1,"Les boutons sont atténués.");
            Check(FishName.Opacity==1&&FishName.Foreground.Opacity==1&&Descendants(compactDashboard).OfType<System.Windows.Controls.Image>().All(i=>i.Opacity==1),"Les textes ou images sont atténués.");
        }
        var capture=new RenderTargetBitmap((int)Math.Ceiling(ActualWidth),(int)Math.Ceiling(ActualHeight),96,96,PixelFormats.Pbgra32);capture.Render(this);var pixels=new byte[capture.PixelWidth*capture.PixelHeight*4];capture.CopyPixels(pixels,capture.PixelWidth*4,0);
        int Alpha(Point point)=>pixels[4*((int)Math.Clamp(point.Y,0,capture.PixelHeight-1)*capture.PixelWidth+(int)Math.Clamp(point.X,0,capture.PixelWidth-1))+3];
        Check(Alpha(new Point(ActualWidth/2,ActualHeight-4)) is >=80 and <=100,"Le fond rendu ne devient pas transparent.");
        Check(Alpha(FishingShortcut.TranslatePoint(new Point(FishingShortcut.ActualWidth/2,FishingShortcut.ActualHeight/2),this))>=250,"Le bouton rendu devient transparent avec le fond.");
        Image("background-opacity-35");
        ThemeChoice.SelectedIndex=1;await Settle();Check(Math.Abs(Frame.Background.Opacity-.35)<.001,"Un thème remet le fond opaque.");ThemeChoice.SelectedIndex=0;
        OpacitySlider.Value=opacityBefore;ShowHome();await Settle();
        var daily=SessionCount.Text;ResetZoneClick(this,new RoutedEventArgs());Check(ZoneCount.Text=="0"&&SessionCount.Text==daily,"Zone modifie Aujourd’hui.");
        var defaultPage=OverlayPresentation.Page(CurrentWorkArea.Width,CurrentWorkArea.Height);double settingsWidth=0,settingsHeight=0;
        foreach(int mode in new[]{0,1,2}){
            OpenPlayerSettings();LayoutChoice.SelectedIndex=mode;await Settle();
            if(mode==0){settingsWidth=Width;settingsHeight=Height;}Check(Math.Abs(Width-settingsWidth)<1&&Math.Abs(Height-settingsHeight)<1,"Paramètres changent de taille selon le mode.");
            foreach(double scale in new[]{60d,150d,100d}){ScaleSlider.Value=scale;UpdateLayout();Check(Math.Abs(Frame.Width-Width)<1&&Math.Abs(Frame.Height-Height)<1,"Les paramètres héritent de l’échelle de l’accueil.");}
            SmallSizeClick(this,new RoutedEventArgs());Check(Math.Abs(Width-settingsWidth)<1&&Math.Abs(Height-settingsHeight)<1,"Le preset Petit redimensionne les paramètres.");
            ShowHome();await Settle();var suggested=OverlayPresentation.Home(CurrentWorkArea.Width,CurrentWorkArea.Height,HomeMode);Check(Math.Abs(Width-suggested.Width*.8)<1&&Math.Abs(Height-suggested.Height*.8)<1,"Preset Petit non relatif à l’écran.");
            OpenPlayerSettings();MediumSizeClick(this,new RoutedEventArgs());Check(Math.Abs(Width-settingsWidth)<1&&Math.Abs(Height-settingsHeight)<1,"Le preset Confort redimensionne les paramètres.");
            ShowHome();await Settle();Bounds();Image("mode-"+mode);
            var home=CurrentBounds();layoutAnimations=true;
            foreach(var open in new Action[]{OpenInventoryPanel,OpenMarketPanel,OpenFarmPanel}){
                open();await Settle();Check(PanelHost.IsVisible&&Height>home[1],"Page ouverte à la taille de l’accueil.");Check(Math.Abs(Width-defaultPage.Width)<1&&Math.Abs(Height-defaultPage.Height)<1,"Page par défaut non adaptée.");
                SetDisplayBounds(Math.Min(820,MaxWidth),Math.Min(640,MaxHeight),Left,Top);ShowHome();await Settle();Check(Math.Abs(Width-home[0])<1&&Math.Abs(Height-home[1])<1,"Dimensions de retour perdues.");
                open();await Settle();Check(Math.Abs(Width-Math.Min(820,MaxWidth))<1&&Math.Abs(Height-Math.Min(640,MaxHeight))<1,"Dimensions de page non mémorisées.");ShowHome();open();await Task.Delay(25);ShowHome();await Settle();Bounds();
                // Clear test page overrides before testing the next mode's automatic defaults.
                model.Store.Set("overlay-page-v4-"+DisplayProfile+"-"+(open.Method.Name.Contains("Inventory")?"inventory":open.Method.Name.Contains("Market")?"market":"farm"),new[]{defaultPage.Width,defaultPage.Height});
            }
            layoutAnimations=false;
            foreach(var size in new[]{new[]{300d,170d},new[]{520d,72d},new[]{90d,32d}}){SetDisplayBounds(size[0],size[1],Left,Top);await Settle();Check(MinWidth==1&&MinHeight==1,"Minimum de confort encore imposé.");Bounds();}
            SetDisplayBounds(home[0],home[1],Left,Top);PersistViewGeometry();
        }
        OpenPlayerSettings();LayoutChoice.SelectedIndex=2;ShowHome();
        foreach(var placement in new[]{("portrait",0d,.13),("price",.13,.1),("identity",.23,.24),("history",.47,.2),("zone",.67,.16),("today",.83,.17)})customDashboard.Change(placement.Item1,x=>x with{X=placement.Item2,Y=0,Width=placement.Item3,Height=1});
        SetDisplayBounds(720,86,Left,Top);await Settle();
        Check(!HeaderDetails.IsVisible&&NavigationChrome.IsVisible,"Navigation pas regroupée dans l’en-tête.");
        Check(!Descendants(CustomSurfaceHost).OfType<Button>().Any(b=>b.IsVisible&&b.Content?.ToString()=="Organiser"),"Organiser encore présent sur l’accueil.");
        foreach(var button in new[]{FishingShortcut,InventoryShortcut,MarketShortcut,FarmShortcut}){
            var rendered=button.TransformToAncestor(this).TransformBounds(new Rect(button.RenderSize));
            Check(rendered.Height>=25&&button.FontSize>=12,"Navigation réduite avec le contenu.");
            Check(Math.Abs(rendered.Top-HeaderStock.TranslatePoint(new Point(),this).Y)<12,"Navigation sur une seconde ligne.");
        }
        Check(HeaderNavigation.TranslatePoint(new Point(),this).X>HeaderBrand.TranslatePoint(new Point(),this).X&&HeaderNavigation.TranslatePoint(new Point(HeaderNavigation.ActualWidth,0),this).X<=HeaderStock.TranslatePoint(new Point(),this).X+1,"Navigation pas entre le titre et le total.");
        var priceBlock=customDashboard.Surface.Children.OfType<Border>().First(x=>x.ToolTip?.ToString()==OverlayDashboard.Labels["price"]);var valueText=Descendants(priceBlock).OfType<TextBlock>().OrderByDescending(t=>t.FontSize).First();Check(valueText.TransformToAncestor(this).TransformBounds(new Rect(valueText.RenderSize)).Height>=18,"Prix principal illisible dans une disposition horizontale.");
        Image("single-row-720x86");
        OpenPlayerSettings();LayoutChoice.SelectedIndex=0;ShowHome();
        SetDisplayBounds(350,180,Left,Top);await Settle();Check(HeaderMenuButton.IsVisible&&!NavigationChrome.IsVisible&&HeaderMenuButton.FontSize>=12,"Menu compact absent ou minuscule.");
        HeaderMenuClick(this,new RoutedEventArgs());var headerMenu=HeaderMenuButton.ContextMenu;
        Check(headerMenu.Items.Count==4&&headerMenu.Items.OfType<MenuItem>().Select(item=>item.Header?.ToString()).SequenceEqual(new[]{"Accueil","Inventaire","Marché","Farm"}),"Menu compact non limité aux quatre pages.");
        await Settle();Check(headerMenu.Items.OfType<MenuItem>().Count(item=>item.IsChecked)==1&&headerMenu.Items.OfType<MenuItem>().First().IsChecked,"Page active non identifiée.");
        Check(headerMenu.Template!=null&&headerMenu.Items.OfType<MenuItem>().All(item=>item.Template!=null)&&headerMenu.Background is SolidColorBrush menuBackground&&menuBackground.Color==((SolidColorBrush)Application.Current.Resources["Surface"]).Color,"Menu de navigation hors du thème.");
        SavePopup(headerMenu,"TestResults/navigation-menu.png");headerMenu.IsOpen=false;
        Image("single-row-350x180");
        OpenPlayerSettings();LayoutChoice.SelectedIndex=1;ShowHome();SetDisplayBounds(640,76,Left,Top);await Settle();Bounds();
        Check(HeaderStock.TranslatePoint(new Point(),this).X<PinButton.TranslatePoint(new Point(),this).X&&HeaderStock.IsVisible,"Inventaire absent à gauche de l’épingle.");
        var banner=BannerContent.TransformToAncestor(this).TransformBounds(new Rect(0,0,BannerContent.ActualWidth,BannerContent.ActualHeight));Check(banner.Bottom<=ActualHeight+1,"Bannière coupée en bas.");Check(Descendants(BannerContent).OfType<TextBlock>().Where(t=>t.IsVisible&&t.ActualHeight>0).All(t=>t.TransformToAncestor(this).TransformBounds(new Rect(t.RenderSize)).Bottom<=ActualHeight+1),"Une ligne de texte dépasse de la bannière.");Image("banner-small");
        OpenPlayerSettings();LayoutChoice.SelectedIndex=2;ShowHome();SetDisplayBounds(460,360,Left,Top);OpenPlayerSettings();CustomLayoutButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));await Settle();Check(CustomHome&&customDashboard.Editing,"Éditeur inaccessible depuis les paramètres.");Check(customDashboard.Surface.ActualHeight>20&&customDashboard.Surface.ActualWidth>20,"Surface de personnalisation vide.");
        Check(!customDashboard.Layout.Any(x=>x.Id is "actions" or "recommendation" or "button-correct" or "button-tools"),"Blocs supprimés encore disponibles.");
        foreach(string id in new[]{"name","portrait"}){
            if(id=="portrait"){FishPortrait.Source=new DrawingImage(new GeometryDrawing(Brushes.Cyan,null,new RectangleGeometry(new Rect(0,0,200,80))));FishPortraitFallback.Visibility=Visibility.Collapsed;}
            customDashboard.Change(id,x=>x with{Visible=true,Width=.18,Height=.15});await Settle();
            Rect ContentBounds(){var t=customDashboard.Surface.Children.OfType<Border>().First(x=>x.ToolTip?.ToString()==OverlayDashboard.Labels[id]);var box=Descendants(t).OfType<Viewbox>().Single();return box.Child.TransformToAncestor(customDashboard.Surface).TransformBounds(new Rect(box.Child.RenderSize));}
            var small=ContentBounds();customDashboard.Change(id,x=>x with{Width=.36,Height=.3});await Settle();var big=ContentBounds();Check(big.Width>small.Width*1.8&&big.Height>small.Height*1.8,"Texte/image ne grandit pas avec le cadre : "+id);
            if(id=="portrait"){var t=customDashboard.Surface.Children.OfType<Border>().First(x=>x.ToolTip?.ToString()==OverlayDashboard.Labels[id]);var actual=Descendants(t).OfType<System.Windows.Controls.Image>().Single();Check(Math.Abs(actual.ActualWidth/actual.ActualHeight-2.5)<.01,"Portrait contraint par un cadre de proportion fixe.");FishPortrait.Source=null;FishPortraitFallback.Visibility=Visibility.Visible;}
        }
        await CheckCustomPresets(Check,Settle);
        var before=customDashboard.Layout.Single(x=>x.Id=="identity");var tile=customDashboard.Surface.Children.OfType<Border>().First(x=>x.ToolTip?.ToString()==OverlayDashboard.Labels["identity"]);
        var drag=Descendants(tile).OfType<Thumb>().First();drag.RaiseEvent(new DragDeltaEventArgs(25,15){RoutedEvent=Thumb.DragDeltaEvent});drag.RaiseEvent(new DragCompletedEventArgs(25,15,false){RoutedEvent=Thumb.DragCompletedEvent});
        Check(customDashboard.Layout.Single(x=>x.Id=="identity").X>before.X,"Glisser un bloc ne le déplace pas.");
        var resize=Descendants(tile).OfType<Thumb>().Last();resize.RaiseEvent(new DragDeltaEventArgs(20,12){RoutedEvent=Thumb.DragDeltaEvent});resize.RaiseEvent(new DragCompletedEventArgs(20,12,false){RoutedEvent=Thumb.DragCompletedEvent});Check(customDashboard.Layout.Single(x=>x.Id=="identity").Width>before.Width,"Le coin ne redimensionne pas le bloc.");
        customDashboard.Change("name",x=>x with{Visible=true,X=.12,Y=.21,Width=.4,Height=.2,Color="#FFE099",Background=.5,TextScale=1.2,Layer=9,FontFamily="Arial",Bold=true,BackgroundColor="#123456"});customDashboard.Change("identity",x=>x with{Visible=false});
        var saved=model.Store.Get("overlay-custom-widgets-v1",Array.Empty<OverlayWidget>());Check(saved.Single(x=>x.Id=="name").Color=="#FFE099"&&saved.Single(x=>x.Id=="name").BackgroundColor=="#123456"&&saved.Single(x=>x.Id=="name").Bold&&!saved.Single(x=>x.Id=="identity").Visible,"Styles ou visibilité non conservés.");
        Exception? propertyError=null;
        _=Dispatcher.BeginInvoke(()=>{try{
            var body=(StackPanel)((ScrollViewer)PageHost.Content).Content;
            var fields=body.Children.OfType<TextBox>().ToArray();fields[0].Text="12,5";fields[5].Text="#FFEEDD";
            body.Children.OfType<Button>().Single(b=>b.Content?.ToString()=="Appliquer").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        }catch(Exception ex){propertyError=ex;if(dialogs.Count>0)dialogs[^1].Close();}});
        var priceTile=customDashboard.Surface.Children.OfType<Border>().First(x=>x.ToolTip?.ToString()==OverlayDashboard.Labels["price"]);
        priceTile.ContextMenu.Items.OfType<MenuItem>().First().RaiseEvent(new RoutedEventArgs(MenuItem.ClickEvent));await Settle();
        Check(propertyError==null&&customDashboard.Layout.Single(x=>x.Id=="price").Color=="#FFEEDD"&&Math.Abs(customDashboard.Layout.Single(x=>x.Id=="price").X-.125)<.001,"Formulaire de dimensions/style non appliqué.");
        Image("custom-edit");EditCustomClick(this,new RoutedEventArgs());await Settle();Image("custom");PersistViewGeometry();
        SaveCustomWidgets(customDashboard.Layout.Concat(new[]{new OverlayWidget("actions",0,.9,1,.1),new OverlayWidget("recommendation",0,.8,1,.1)}).ToArray());
        Hide();var probe=new OverlayWindow(new Workspace(new FishaoCompanion.Infrastructure.Store(model.Store.Root)),false);
        try{probe.Show();await Settle();probe.UpdateLayout();Check(probe.CustomHome&&Math.Abs(probe.Width-460)<1&&Math.Abs(probe.Height-360)<1,"Dimensions personnalisées perdues au redémarrage.");Check(probe.CustomPresets.Length==2&&probe.CustomPresets.Any(p=>p.Name=="Panneau test")&&probe.PreviousCustomPreset is not null,"Presets perdus au redémarrage.");Check(probe.customDashboard.Layout.Single(x=>x.Id=="name").Layer==9,"Disposition perdue au redémarrage.");Check(!probe.model.Store.Get("overlay-custom-widgets-v1",Array.Empty<OverlayWidget>()).Any(x=>x.Id is "actions" or "recommendation"),"Anciennes préférences réintroduisent les blocs supprimés.");probe.OpenPlayerSettings();probe.UpdateLayout();Check(Math.Abs(probe.Width-settingsWidth)<1&&Math.Abs(probe.Height-settingsHeight)<1,"Paramètres différents après redémarrage.");}finally{probe.Close();Show();}
        OpenPlayerSettings();await Settle();Image("settings");ShowHome();
        var handle=new System.Windows.Interop.WindowInteropHelper(this).Handle;
        foreach(var screen in OverlayDisplay.WorkAreasPixels()){
            native!.BeginInteraction();fittingDisplay=true;try{OverlayDisplay.MoveToPixels(handle,screen.Left+24,screen.Top+24);}finally{fittingDisplay=false;native.EndInteraction();}await Settle();
            Check(screen.Contains(OverlayDisplay.WindowBoundsPixels(handle)),"Overlay hors du moniteur courant.");Bounds();
        }
        OpenPlayerSettings();OpacitySlider.Value=35;OpenMarketPanel();await Settle();
        var transparentTable=Descendants(PageHost).OfType<DataGrid>().FirstOrDefault();
        Check(transparentTable!=null&&transparentTable.Background.Opacity<=.351,"Les nouveaux fonds de page restent opaques.");
        if(transparentTable!=null){transparentTable.ScrollIntoView(transparentTable.Items[transparentTable.Items.Count-1]);await Settle();var row=Descendants(transparentTable).OfType<DataGridRow>().FirstOrDefault();Check(row?.Background==null||Math.Abs(row.Background.Opacity-.35)<.001,"Les lignes recyclées sont atténuées plusieurs fois.");}
        OpacitySlider.Value=opacityBefore;ShowHome();await Settle();
        layoutAnimations=true;OpenPlayerSettings();MotionCheck.IsChecked=true;
        for(int i=0;i<8;i++){OpenFarmPanel();await Task.Delay(15);OpenMarketPanel();await Task.Delay(15);ShowHome();}
        var finalBounds=CurrentBounds();await Settle();
        Check(!HasAnimatedProperties&&Frame.RenderTransform.Value.IsIdentity,"La fenêtre ou le cadre sont encore animés.");
        Check(CurrentBounds().Zip(finalBounds).All(pair=>Math.Abs(pair.First-pair.Second)<.01),"Une transition tardive modifie la géométrie.");
        Check(Frame.Opacity==1&&PageHost.Opacity==1&&OverlayHeader.Opacity==1,"Transition qui fait clignoter l’interface.");
        OpenPlayerSettings();MotionCheck.IsChecked=false;OpenFarmPanel();await Settle();
        Check(movingPage==null&&PageHost.RenderTransform.Value.IsIdentity,"Transitions désactivées non respectées.");
        var farm=(FarmView)currentPage.View!;
        var originalProfile=model.Profile;model.SaveProfile(originalProfile with{Level=1});await Settle();
        Check(farm.Plans.All(p=>p.Rod.Level<=1&&PlayerProgress.CanFarm(p.Zone.Area,model.Profile)),"Farm ne réagit pas au niveau.");
        model.SaveProfile(originalProfile with{Level=200});await Settle();Check(farm.BestPlanDisplayed,"Meilleur plan non réactualisé.");
        Exception? farmOptionsError=null;
        _=Dispatcher.BeginInvoke(()=>{try{
            var panel=(StackPanel)((ScrollViewer)PageHost.Content).Content;
            var fields=panel.Children.OfType<TextBox>().ToArray();fields[0].Text="100";fields[1].Text="80";fields[2].Text="20";fields[3].Text="50";fields[4].Text="2";panel.Children.OfType<DatePicker>().Single().SelectedDate=new DateTime(2026,12,20);
            Descendants(panel).OfType<Button>().Single(b=>b.Content?.ToString()=="Appliquer").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        }catch(Exception ex){farmOptionsError=ex;if(dialogs.Count>0)dialogs[^1].Close();}});
        farm.ShowOptions();await Settle();
        var farmBudget=model.Store.Get("farm-budget-v1",new FarmBudget());
        Check(farmOptionsError==null&&farmBudget.SuccessRate==.8&&farmBudget.AvailableEnergy==20&&farmBudget.MaxFishcoins==50&&farmBudget.Visits==2,"Options Farm non enregistrées.");
        Check(farmBudget.PalmPassUntil?.ToLocalTime().Date==new DateTime(2026,12,21),"Fin exclusive du pass incorrecte.");
        bool passDateStable=false;_=Dispatcher.BeginInvoke(()=>{
            var panel=(StackPanel)((ScrollViewer)PageHost.Content).Content;passDateStable=panel.Children.OfType<DatePicker>().Single().SelectedDate==new DateTime(2026,12,20);
            Descendants(panel).OfType<Button>().Single(b=>b.Content?.ToString()=="Annuler").RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        });farm.ShowOptions();Check(passDateStable,"Le formulaire prolonge le pass à chaque ouverture.");
        Check(farm.Plans.All(p=>p.SuccessRate==.8)&&farm.BestPlanDisplayed,"Options non appliquées au classement.");
        farm.ExportPreview("TestResults/farm-economics-preview.png");model.SaveProfile(originalProfile);OpenPlayerSettings();MotionCheck.IsChecked=true;ShowHome();await Settle();
        var visualOriginal=CaptureCustomPreset("Disposition avant aperçu");
        var visualWidgets=Core.OverlayWidgetDefaults.Create();
        var visualSlots=new[]{("portrait",0d,0d,.24,.25),("identity",.25,0d,.48,.25),("price",.74,0d,.26,.25),("history",0d,.29,1d,.28),("zone",0d,.62,.48,.38),("today",.52,.62,.48,.38)};
        visualWidgets=visualWidgets.Select(w=>{var slot=visualSlots.FirstOrDefault(x=>x.Item1==w.Id);return slot.Item1==null?w with{Visible=false}:w with{X=slot.Item2,Y=slot.Item3,Width=slot.Item4,Height=slot.Item5,Visible=true};}).ToArray();
        LoadCustomPreset(new("Aperçu visuel",300,390,visualWidgets));await Settle();Image("visual-cards");LoadCustomPreset(visualOriginal);await Settle();
        await CheckMonitorPresentation(Check,Settle);
        Check(Application.Current.Windows.Count==1,"Fenêtre auxiliaire persistante.");
        return new{Success=true,CheckedViews=checks,ResponsiveDefaults=true,CustomWidgets=true,DragResize=true,WidgetStylesPersisted=true,RestartRestored=true,SettingsIndependent=true,BannerNotClipped=true,HeaderStockBeforePin=true,MonitorCount=OverlayDisplay.WorkAreasPixels().Length};
    }
}
