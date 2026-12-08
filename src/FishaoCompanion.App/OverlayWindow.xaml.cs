using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;
using FishaoCompanion.Core;
using FishaoCompanion.Infrastructure;
using static FishaoCompanion.App.Ui;

namespace FishaoCompanion.App;
public partial class OverlayWindow : Window
{
    private readonly Workspace model;
    private NativeOverlayHost? native;
    private ToolsView? tools;
    private bool ready;
    private bool finishingClose;
    private bool settingsVisible;
    private volatile bool calibratingCatch;
    private volatile bool autoCloseCatch=false;
    private CancellationTokenSource? catchCalibrationCancellation;
    private readonly LiveCatchMonitor monitor=new();
    private readonly LiveLevelMonitor levelMonitor=new();
    private readonly bool levelServices;
    private bool maintenanceRestored;
    internal void RequireRestoreMaintenance(){if(levelServices)throw new InvalidOperationException("Restauration refusée pendant les services de pêche. Fermez normalement le Companion puis ouvrez-le avec --maintenance : capture, OCR, ventes, niveau, QTE et réseau restent arrêtés. Les prises déjà en attente sont conservées sur disque.");if(model.HasPendingDataOperations)throw new InvalidOperationException("Une lecture, OCR ou synchronisation est encore en cours. Terminez-la ou annulez-la avant la restauration.");}
    internal void FinishMaintenanceRestore(bool showMessage=true){RequireRestoreMaintenance();maintenanceRestored=true;ready=false;model.Reload();if(showMessage)Ui.Message(this,"Base SQLite restaurée et vérifiée. Le Companion va se fermer pour préserver les paramètres restaurés. Relancez-le normalement pour reprendre les services. Les fichiers annexes n’ont pas été remplacés.","Restauration terminée",MessageBoxButton.OK,MessageBoxImage.Information);Close();}
    internal Func<CancellationToken,Task<LevelObservation?>>? FarmLevelReader;
    internal async Task<LevelObservation?> VerifyFarmLevel(CancellationToken token)
    {
        if(FarmLevelReader!=null)return await FarmLevelReader(token);
        if(!levelServices)return null;
        nint overlay=new System.Windows.Interop.WindowInteropHelper(this).Handle,game=GameVisualCapture.FindGame();
        if(game==0||GameVisualCapture.ClientGeometry(game) is not {} geometry||GameVisualCapture.LevelHudBounds(geometry.Width,geometry.Height,geometry.Dpi) is not {} bounds)return null;
        var context=new CapturedPixels([],bounds.Width,bounds.Height,bounds.X,0,game,geometry.Width,geometry.Height,geometry.Dpi);
        bool Valid()=>GameVisualCapture.LevelHudContext(context,overlay);
        var result=await levelMonitor.Verify(overlay,token,Valid);
        token.ThrowIfCancellationRequested();
        return Valid()?result:null;
    }
    private readonly LiveManualSaleMonitor saleMonitor=new();
    private readonly LiveFishingQteMonitor qteMonitor=new();
    private string recognitionStatus="Connexion automatique au jeu…";
    private readonly CancellationTokenSource lifetime=new();
    public OverlayWindow(Workspace workspace,bool startServices=true)
    {
        InitializeComponent();levelServices=startServices;layoutAnimations=startServices;model=workspace;InitializePortraits(startServices);InitializeDashboards();InitializeBackgroundOpacity();
        ((Panel)SettingsContent.Parent).Children.Remove(SettingsContent);SettingsContent.Visibility=Visibility.Visible;
        var geometry=model.Store.Get("overlay-bounds",new double[]{440,760,double.NaN,double.NaN});
        WindowStartupLocation=WindowStartupLocation.Manual;var work=CurrentWorkArea;
        SetDisplayBounds(440,760,work.Right-440-18,work.Top+48);
        if(geometry.Length==4)SetDisplayBounds(geometry[0],geometry[1],geometry[2],geometry[3]);
        OpacitySlider.Value=Math.Clamp(model.Store.Get("overlay-opacity",96d),35,100);
        TopmostCheck.IsChecked=model.Store.Get("overlay-topmost",true)&&Compliance.GameOverlayAuthorized;
        CloseCatchCheck.IsChecked=model.Store.Get<bool?>("catch-auto-close",false)==true;autoCloseCatch=CloseCatchCheck.IsChecked==true;
        AutoQteCheck.IsChecked=model.Store.Get<bool?>("fishing-auto-qte",false)==true;
        HistoryCheck.IsChecked=model.Store.Get("overlay-history",true);SessionCheck.IsChecked=model.Store.Get("overlay-session",true);
        SourceInitialized+=(_,_)=>{
            native=new(this){RecoveryAnchor=PinButton};native.ExitThrough=()=>Safe(()=>SetThrough(false));
            native.StopQte=StopAutoQte;
            if(!native.QteStopShortcut){bool previousReady=ready;if(!startServices)ready=false;try{AutoQteCheck.IsEnabled=false;AutoQteCheck.IsChecked=false;QteHint.Text="Auto-QTE indisponible : raccourci d’arrêt Ctrl + Alt + F9 déjà utilisé.";}finally{ready=previousReady;}}
            if(!startServices){AutoQteCheck.IsEnabled=false;QteHint.Text="Mode maintenance/aperçu : Auto-QTE inactif · préférence conservée.";}
            var anchor=model.Store.Get("overlay-position-pixels",Array.Empty<double>());
            if(anchor.Length==2&&anchor.All(double.IsFinite)){
                fittingDisplay=true;try{OverlayDisplay.MoveToPixels(new System.Windows.Interop.WindowInteropHelper(this).Handle,anchor[0],anchor[1]);}finally{fittingDisplay=false;}
            }
            CheckDisplayProfile();ConstrainToDisplay();
            RecoveryHelp.Text="Cliquez sur l’épingle à côté des paramètres pour activer/désactiver le mode traversant. Elle reste cliquable.";
            OverlayStatus.ToolTip=(native.HideShortcut?"Ctrl + Alt + F8 : afficher / masquer. ":"Raccourci F8 indisponible. ")+RecoveryHelp.Text;
        };
        Activated+=(_,_)=>{if(ready)model.Reload();};
        SizeChanged+=(_,_)=>{ConstrainToDisplay();if(ready)UpdateBannerScale();};LocationChanged+=(_,_)=>ConstrainToDisplay();
        Loaded+=(_,_)=>{
            CheckDisplayProfile();ConstrainToDisplay();QueueHomeFit();
            if(!startServices)return;
            if(native?.QteStopShortcut==true)try{
                qteMonitor.Start(message=>Dispatcher.BeginInvoke(()=>{if(ready){StopAutoQte();QteHint.Text=message;}}));
                qteMonitor.SetEnabled(AutoQteCheck.IsChecked==true);
            }catch(Exception ex){StopAutoQte();AutoQteCheck.IsEnabled=false;QteHint.Text="Auto-QTE indisponible : "+ex.Message;}
            LiveServicesStarted=true;
            monitor.Failures.Accepted=(id,utc,title,context)=>Dispatcher.Invoke(()=>{if(!ready||!monitor.Failures.Enabled)return;var session=model.StartSession(utc);bool recorded=model.Store.RecordEscapedResult(id,utc,session.Id,title,context);monitor.Failures.Diagnostics.Record(DateTimeOffset.UtcNow,recorded);if(recorded)model.Reload();});
            if(Compliance.LiveOcrAuthorized)monitor.Start(()=>model.Fish,model.Store.Get<string?>("ocr-last-panel",null),item=>Dispatcher.Invoke(()=>{if(!ready)return false;model.RecordAutomatic(item);return true;}),message=>Dispatcher.BeginInvoke(()=>{if(!ready)return;recognitionStatus=message;if(native?.IsClickThrough!=true)OverlayStatus.Text=message;SessionBadge.Text=message.StartsWith("En ")?"EN VEILLE":"AUTO ACTIF";}),()=>!calibratingCatch&&autoCloseCatch,model.Store,ConfirmCatchName);
            levelMonitor.Start(value=>Dispatcher.Invoke(()=>{if(ready)model.RecordObservedLevel(value);}),message=>model.Store.Log("level-visual-error",message),new System.Windows.Interop.WindowInteropHelper(this).Handle);
            try{saleMonitor.Start(()=>model.Fish,(sale,valid)=>{Dispatcher.Invoke(()=>ApplyObservedManualSale(sale,valid));},message=>Dispatcher.BeginInvoke(()=>{if(ready){model.Store.Set("john-last-issue",new ManualSaleIssue(DateTimeOffset.UtcNow,message));model.Store.Log("manual-sale-issue",message);model.Status=message;OverlayStatus.Text=message;}}),model.Store.Get("manual-sale-diagnostics",false)?(kind,data)=>model.Store.Log("sale-"+kind,System.Text.Json.JsonSerializer.Serialize(data)):null,pending=>model.Store.SaveUnresolvedSale(pending),System.IO.Path.Combine(model.Store.Root,"sale-review"));}
            catch(Exception ex){model.Status="Observation des ventes indisponible : "+ex.Message;}
            _=MaintainPrices();
        };
        Closing+=async(_,e)=>{
            if(finishingClose)return;
            ending=true;while(dialogs.Count>0)dialogs[^1].Close();
            var bounds=maintenanceRestored?CurrentBounds():SaveOverlayGeometry();
            ready=false;qteMonitor.Dispose();lifetime.Cancel();portraitCancellation?.Cancel();portraits.Dispose();monitor.Dispose();levelMonitor.Dispose();saleMonitor.Dispose();tools?.Dispose();
            native?.Dispose();native=null;
            if(!maintenanceRestored){double scale=OverlayDisplay.Scale(new System.Windows.Interop.WindowInteropHelper(this).Handle);model.Store.Set("overlay-position-pixels",new[]{bounds[2]*scale,bounds[3]*scale});}
            if(!monitor.Completion.IsCompleted){
                e.Cancel=true;finishingClose=true;
                try{await monitor.Completion;}catch(Exception ex){model.Store.Log("capture-shutdown-error",ex.Message);}
                _=Dispatcher.BeginInvoke(()=>Close());
            }
        };
        Closed+=(_,_)=>{model.PropertyChanged-=ModelChanged;model.FishDexDiscovered-=ShowFishDexDiscovery;fishDexToastTimer?.Stop();fishDexToastSurface?.Dispose();model.Dispose();};
        model.PropertyChanged+=ModelChanged;model.FishDexDiscovered+=ShowFishDexDiscovery;InitializeAppearance();ready=true;ApplyAppearance(false);ApplyOptions();RefreshState();UpdateActionBar();InitializeHomeNavigation();
    }
    private void QteOptionChanged(object sender,RoutedEventArgs e)
    {
        if(!ready)return;
        bool value=AutoQteCheck.IsChecked==true&&AutoQteCheck.IsEnabled;
        qteMonitor.SetEnabled(value);model.Store.Set("fishing-auto-qte",value);
    }
    private void StopAutoQte()
    {
        qteMonitor.SetEnabled(false);
        if(!ready)return;
        AutoQteCheck.IsChecked=false;model.Store.Set("fishing-auto-qte",false);
    }
    private void StopQteClick(object sender,RoutedEventArgs e)=>StopAutoQte();
    private bool ApplyObservedManualSale(ObservedManualSale sale,Func<bool> valid)
    {
        if(!ready||!valid()){model.Store.SaveUnresolvedSale(new(sale,"Contexte perdu avant enregistrement"));return false;}
        try{if(!model.Store.RecordObservedSale(sale))return false;}
        catch(Exception ex){model.Store.SaveUnresolvedSale(new(sale,ex.Message));throw;}
        model.Reload();model.Status=$"Vente observée : {sale.Quantity} × {model.Name(sale.FishId)} · "+(sale.UnitPrice is long price?$"{checked(price*sale.Quantity):N0} FB":"montant inconnu");OverlayStatus.Text=model.Status;return true;
    }
    private async Task<FishNameChoice?> ConfirmCatchName(CatchNameQuestion question,CancellationToken token)
    {
        // Wait for an existing form instead of replacing its content.
        while(await Dispatcher.InvokeAsync(()=>dialogs.Count>0||calibratingCatch)){await Task.Delay(150,token);}
        return await Dispatcher.InvokeAsync(()=>{
            token.ThrowIfCancellationRequested();if(!ready)return null;
            var frame=question.Frame;var t=question.Target;double scale=t.Radius/16d;
            int x=Math.Max(0,t.X-(int)(690*scale)),y=Math.Max(0,t.Y-(int)(15*scale));
            int width=Math.Min(frame.Width-x,(int)(715*scale)),height=Math.Min(frame.Height-y,(int)(480*scale));
            if(width<=0||height<=0)return null;
            var pixels=new byte[width*height*4];for(int row=0;row<height;row++)Buffer.BlockCopy(frame.Bgra,((y+row)*frame.Width+x)*4,pixels,row*width*4,width*4);
            var image=System.Windows.Media.Imaging.BitmapSource.Create(width,height,96,96,System.Windows.Media.PixelFormats.Bgra32,null,pixels,width*4);
            var choice=FishNameConfirmation.Show(this,model,image,"Confirmer un poisson pêché","Le nom n’a pas été reconnu. Choisissez le poisson présent sur la capture.","Une seule prise sera ajoutée à votre inventaire.","La taille et l’XP ne sont pas utilisées pour reconnaître le poisson.",question.Text.Split(Environment.NewLine),[],token,true,question.Variant);
            if(choice!=null&&IsActive)GameVisualCapture.ReturnToGame(GameVisualCapture.FindGame());
            return choice;
        });
    }
    private void RefreshCatchCalibrationHint()
    {
        bool escape=CatchCloseMethod.SelectedIndex!=1;
        CatchCalibrationButton.Visibility=escape?Visibility.Collapsed:Visibility.Visible;
        if(escape){CatchCalibrationHint.Text="Échap après sauvegarde de l’image · 0 s pour fermer au plus tôt. La reconnaissance continue ensuite.";return;}
        var point=model.Store.Get<CatchClickCalibration?>("catch-close-calibration-v1",null);
        CatchCalibrationHint.Text=point?.IsValid==true?$"{CloseDelaySlider.Value:N1} s · point mémorisé" : $"{CloseDelaySlider.Value:N1} s · point automatique ou calibrage en un clic";
    }
    private async void CalibrateCatchClick(object sender,RoutedEventArgs e)
    {
        if(catchCalibrationCancellation!=null){catchCalibrationCancellation.Cancel();return;}
        var game=GameVisualCapture.FindGame();
        if(game==0){Ui.Message(this,"Ouvrez FISHAO pour calibrer le point de fermeture.","Calibrer la croix");return;}
        using var cancellation=CancellationTokenSource.CreateLinkedTokenSource(lifetime.Token);cancellation.CancelAfter(TimeSpan.FromMinutes(3));catchCalibrationCancellation=cancellation;
        calibratingCatch=true;monitor.SuppressCurrentPopupClose();CatchCalibrationButton.Content="Annuler";
        CatchCalibrationHint.Text="Pêchez si nécessaire, puis cliquez sur la croix de la fiche. Ce point sera mémorisé.";
        try{
            using var calibration=new GameClickCalibration(game,cancellation.Token);GameVisualCapture.ReturnToGame(game);
            var point=await calibration.Result;await monitor.SaveManualCalibration(point,model.Store);
            if(ready)CatchCalibrationHint.Text=$"Point enregistré · fermeture après {CloseDelaySlider.Value:N1} s";
        }catch(OperationCanceledException){if(ready)CatchCalibrationHint.Text="Calibrage annulé. Le point précédent est conservé.";}
        catch(Exception ex){if(ready)Ui.Message(this,ex.Message,"Calibrage indisponible");}
        finally{monitor.SuppressCurrentPopupClose();calibratingCatch=false;catchCalibrationCancellation=null;if(ready)CatchCalibrationButton.Content="Calibrer";}
    }
    private async Task MaintainPrices()
    {
        using var timer=new PeriodicTimer(TimeSpan.FromMinutes(1));DateTimeOffset? attempted=null;
        try{do{
            var now=DateTimeOffset.UtcNow;var success=model.Store.Get<DateTimeOffset?>("market-sync-success",null);
            if(!MarketSchedule.ShouldAttempt(success,attempted,now))continue;
            attempted=now;
            try{await model.UpdateMarket(new System.Windows.Interop.WindowInteropHelper(this).Handle,lifetime.Token);if(ready){model.Reload();FreshPriceLabel();}}
            catch(OperationCanceledException){throw;}catch(Exception ex){model.Store.Log("automatic-sync-error",ex.Message);}
        }while(await timer.WaitForNextTickAsync(lifetime.Token));}
        catch(OperationCanceledException)when(lifetime.IsCancellationRequested){}
    }
    private void FreshPriceLabel(){PriceAge.ToolTip="Actualisation automatique du wiki ; les anciennes données restent disponibles hors connexion.";}
    private void ModelChanged(object? sender,PropertyChangedEventArgs e){if(e.PropertyName==nameof(Workspace.CurrentSession))RefreshState();}
    private void RefreshState()
    {
        if(!ready)return;
        var last=model.Catches.OrderByDescending(c=>c.Utc).FirstOrDefault();var fish=last==null?null:model.Fish.FirstOrDefault(f=>f.Id==last.FishId);var price=last==null?null:model.Latest(last.FishId,last.Variant);
        FishName.Text=fish?.Name??"Votre premier poisson ?";FishStars.Text=fish==null?"":new string('★',fish.Stars);
        FishMeta.Text=last==null?"Le prochain poisson sera ajouté automatiquement.":$"{(last.SizeCm is double size?$"{size:N1} cm":"Taille non renseignée")} · {(last.Variant==Variant.Shiny?"Shiny":last.Variant==Variant.Normal?"Normal":"Variante inconnue")}";
        FishOwned.Text=$"Possédé : {(last==null?0:model.Inventory.Count(c=>c.FishId==last.FishId&&c.Variant==last.Variant))}";
        CaptureOrigin.Text=last==null?"Rien à démarrer · pêchez normalement":$"{(last.Origin=="Ocr"?"Détecté automatiquement":"Enregistrement manuel")} · {last.Utc.ToLocalTime():dd/MM à HH:mm}";
        FishValue.Text=price==null?"— FB":$"{price.Value:N0} FB";
        PriceChange.Text=price?.PublishedChange is double change?$"{change:+0;-0;0} %":"";
        PriceChange.Foreground=Ui.Color(price?.PublishedChange is <0?"#FF7F89":price?.PublishedChange is >0?"#72DEB6":"#A8B9CA");
        PriceAge.Text=price==null?"Le prix apparaîtra dès qu’il sera connu.":$"Prix observé le {price.ObservedUtc.ToLocalTime():dd/MM à HH:mm}";
        if(last!=null&&price!=null){var history=model.History(last.FishId,last.Variant);var summary=MarketMath.Summarize(history,price.Value,model.MarketClosed())!;PriceMin.Text=$"{summary.Min:N0} FB";PriceMean.Text=$"{summary.Mean:N0} FB";PriceMax.Text=$"{summary.Max:N0} FB";Recommendation.Text=summary.Recommendation;Recommendation.ToolTip=summary.Reason;HistoryCount.Text=$"{summary.Count} journée(s) observée(s) · {summary.Confidence.ToLowerInvariant()}";}
        else{PriceMin.Text=PriceMean.Text=PriceMax.Text="—";Recommendation.Text="En attente d’un poisson et d’un prix.";HistoryCount.Text="Aucun historique de démonstration.";}
        var held=model.Inventory.ToArray();long value=held.Sum(c=>model.Latest(c.FishId,c.Variant)?.Value??0);int unknown=held.Count(c=>model.Latest(c.FishId,c.Variant)==null);
        InventoryValue.Text=$"{(unknown>0?"≥ ":"")}{value:N0} FB";
        InventoryValue.ToolTip=$"Valeur globale de l’inventaire · {held.Length} poisson(s)"+(unknown>0?$" · {unknown} sans prix connu : total partiel.":" · derniers prix observés.");
        SetFishPortrait(fish?.Id);
        var current=model.Catches.Where(c=>c.Utc.ToLocalTime().Date==DateTime.Today).ToArray();SessionBadge.Text="AUTOMATIQUE";SessionCount.Text=current.Length.ToString();int unknownCaptures=current.Count(c=>c.ValueAtCatch==null);SessionValue.Text=$"{(unknownCaptures>0?"≥ ":"")}{current.Sum(c=>c.ValueAtCatch??0):N0} FB";
        SessionValue.ToolTip=SessionValueLabel.ToolTip="Valeur brute des prises enregistrées aujourd’hui, aux prix connus au moment de la capture. Inclut les poissons déjà vendus ou retirés. Ce montant n’est ni un revenu encaissé ni un bénéfice."+(unknownCaptures>0?$" Total partiel : {unknownCaptures} prise(s) sans prix connu.":"");SessionCosts.Text=current.Select(c=>c.FishId).Distinct().Count().ToString();
        RefreshZone();RefreshDashboards();RefreshHeaderLayout();
        if(native?.IsClickThrough!=true)OverlayStatus.Text=recognitionStatus;
        QueueHomeFit();
    }
    private void Safe(Action action){try{action();}catch(Exception ex){OverlayStatus.Text=ex.Message;Ui.Message(this,ex.Message,"FISHAO Companion",MessageBoxButton.OK,MessageBoxImage.Information);}}
    private void DragHeader(object sender,MouseButtonEventArgs e){if(e.ChangedButton==MouseButton.Left&&e.OriginalSource is not System.Windows.Controls.Button){if(e.ClickCount==2)SetHomePreset(1);else{native?.BeginInteraction();try{DragMove();}finally{native?.EndInteraction();}}}}
    private void SettingsClick(object sender,RoutedEventArgs e){if(settingsVisible)ShowHome();else OpenPlayerSettings();}
    private void SettingsLayoutChanged(object sender,SizeChangedEventArgs e)
    {
        if(FishingSettingsCard==null)return;bool narrow=e.NewSize.Width<720;
        SettingsCards.ColumnDefinitions[1].Width=narrow?new GridLength(0):new GridLength(1,GridUnitType.Star);
        Grid.SetColumn(FishingSettingsCard,narrow?0:1);Grid.SetRow(FishingSettingsCard,narrow?1:0);
        AppearanceSettingsCard.Margin=narrow?new Thickness(0,0,0,14):new Thickness(0,0,14,0);
    }
    private void MinimizeClick(object sender,RoutedEventArgs e)=>WindowState=WindowState.Minimized;
    private void CloseClick(object sender,RoutedEventArgs e)=>Close();
    private void OpacityChanged(object sender,RoutedPropertyChangedEventArgs<double> e){if(!ready)return;ApplyBackgroundOpacity();model.Store.Set("overlay-opacity",OpacitySlider.Value);}
    private void ApplyOptions(){if(!ready)return;Topmost=TopmostCheck.IsChecked==true&&Compliance.GameOverlayAuthorized;HistoryPanel.Visibility=HistoryCheck.IsChecked==true?Visibility.Visible:Visibility.Collapsed;SessionCard.Visibility=SessionCheck.IsChecked==true?Visibility.Visible:Visibility.Collapsed;ApplyBackgroundOpacity();if(compactDashboard!=null){compactDashboard.Change("history",x=>x with{Visible=HistoryCheck.IsChecked==true});compactDashboard.Change("today",x=>x with{Visible=SessionCheck.IsChecked==true});}QueueHomeFit();}
    private void OptionsChanged(object sender,RoutedEventArgs e){if(!ready)return;ApplyOptions();autoCloseCatch=CloseCatchCheck.IsChecked==true;model.Store.Set("catch-auto-close",autoCloseCatch);model.Store.Set("overlay-topmost",TopmostCheck.IsChecked==true);model.Store.Set("overlay-history",HistoryCheck.IsChecked==true);model.Store.Set("overlay-session",SessionCheck.IsChecked==true);}
    private void SetThrough(bool enabled){if(!Compliance.GameOverlayAuthorized)throw new InvalidOperationException(Compliance.Reason);if(native==null)throw new InvalidOperationException("Fenêtre en cours d’initialisation.");native.SetClickThrough(enabled);PinButton.Background=Ui.Color(enabled?"#286965":"Transparent");PinButton.ToolTip=enabled?"Désactiver le mode traversant":"Activer le mode traversant";if(enabled){if(settingsVisible)SettingsClick(this,new RoutedEventArgs());OverlayStatus.Text="Mode traversant · cliquez sur l’épingle pour reprendre";}else{OverlayStatus.Text="Mode interactif · vous pouvez déplacer le panneau";Activate();}}
    private void ThroughClick(object sender,RoutedEventArgs e)=>Safe(()=>SetThrough(native?.IsClickThrough!=true));
    private void SmallSizeClick(object sender,RoutedEventArgs e)=>SetHomePreset(.8);
    private void MediumSizeClick(object sender,RoutedEventArgs e)=>SetHomePreset(1);
    private void LargeSizeClick(object sender,RoutedEventArgs e)=>SetHomePreset(1.25);
    private void SessionClick(object sender,RoutedEventArgs e)=>Safe(()=>{if(model.CurrentSession==null)model.StartSession();else model.EndSession();});
    private void ToolsClick(object sender,RoutedEventArgs e)=>OpenTools("FishDex");
    private void AdvancedClick(object sender,RoutedEventArgs e)=>OpenTools("Paramètres");
    private void InventoryClick(object sender,RoutedEventArgs e)=>OpenInventoryPanel();
    private void MarketClick(object sender,RoutedEventArgs e)=>OpenMarketPanel();
    internal void OpenTools(string target)
    {
        if(target=="FishDex"){OpenFishDexPanel();return;}
        if(target=="Inventaire"){OpenInventoryPanel();return;}
        if(target=="Marché"){OpenMarketPanel();return;}
        tools??=new ToolsView(model,this);tools.Navigate(target);OpenPage("Outils",tools,false,760);
    }
    private void CaptureClick(object sender,RoutedEventArgs e)=>Safe(()=>{
        if(model.Fish.Length==0){OpenTools("Paramètres");return;}
        var search=Input();var fish=new ComboBox{ItemsSource=model.Fish.OrderBy(f=>f.Name).ToArray(),DisplayMemberPath="Name",SelectedIndex=0};search.TextChanged+=(_,_)=>{fish.ItemsSource=Search.Find(model.Fish,search.Text).OrderBy(f=>f.Name).ToArray();fish.SelectedIndex=fish.Items.Count>0?0:-1;};
        var size=Input();var shiny=new CheckBox{Content="Poisson Shiny"};var cost=Input("0");var bait=Input(model.Store.Get("last-bait",""));var area=Select(new[]{"Non renseignée"}.Concat(model.Areas.Select(a=>a.Name)),model.Store.Get("last-area","Non renseignée"));
        var panel=Column(Text("Quel poisson venez-vous de pêcher ?",15,"#64DED4"),Text("Rechercher"),search,Text("Poisson"),fish,shiny,Text("Taille en cm (facultative)"),size);
        var extra=Column(Text("Zone"),area,Text("Appât"),bait,Text("Coût de cette tentative (FB)"),cost);panel.Children.Add(new Expander{Header="Détails de pêche (facultatifs)",Foreground=Color("#B6C5D4"),Content=extra,Margin=new Thickness(0,5,0,16)});
        var dialog=Dialog(this,"Ajouter un poisson",panel,430);dialog.Height=580;
        panel.Children.Add(Button("Ajouter à mon inventaire",()=>Safe(()=>{
            if(fish.SelectedItem is not Fish f)throw new ArgumentException("Choisissez une espèce.");double? cm=string.IsNullOrWhiteSpace(size.Text)?null:(double)Number(size.Text,"Taille",.01m,100000);long spent=Integer(cost.Text,"Coût");
            if(cm!=null&&(cm<f.MinCm||cm>f.MaxCm)&&Ui.Message(dialog,"Cette taille sort de la plage connue. Conserver votre mesure ?","Vérifier la taille",MessageBoxButton.YesNo,MessageBoxImage.Question)!=MessageBoxResult.Yes)return;
            model.StartSession();var variant=shiny.IsChecked==true?Variant.Shiny:Variant.Normal;string areaName=area.SelectedItem!.ToString()!;var item=new Catch(Guid.NewGuid().ToString(),model.CurrentSession!.Id,f.Id,variant,cm,areaName,bait.Text.Trim(),DateTimeOffset.UtcNow,model.Latest(f.Id,variant)?.Value,spent,null);
            model.Store.AddCatch(item,new(Guid.NewGuid().ToString(),item.SessionId,item.Area,item.Bait,true,spent,1,0,item.Utc,item.Id));model.Store.Set("last-bait",item.Bait);model.Store.Set("last-area",areaName);model.Reload();dialog.Close();RefreshState();
        }),true));panel.Children.Add(Button("Annuler",()=>dialog.Close()));dialog.ShowDialog();
    });
}

