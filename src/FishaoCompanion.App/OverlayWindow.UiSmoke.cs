using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace FishaoCompanion.App;

public partial class OverlayWindow
{
    internal async Task<object> RunPreviousUiSmoke()
    {
        await Dispatcher.InvokeAsync(UpdateLayout,DispatcherPriority.Loaded);
        if(CloseCatchCheck.IsChecked==true)throw new InvalidOperationException("Fermeture automatique active sur un profil neuf.");
        using(var cancelCalibration=new CancellationTokenSource()){
            using var observer=new GameClickCalibration(0,cancelCalibration.Token);
            if(!observer.IsListening)throw new InvalidOperationException("Observation du clic de calibrage indisponible.");
            cancelCalibration.Cancel();bool cancelled=false;try{await observer.Result;}catch(OperationCanceledException){cancelled=true;}
            if(!cancelled)throw new InvalidOperationException("Annulation du calibrage ignorée.");
        }
        var ownedFish=model.Fish.First();var ownedSession="ui-owned-"+Guid.NewGuid().ToString("N");var ownedCapture="ui-owned-catch-"+Guid.NewGuid().ToString("N");
        model.Store.SaveSession(new(ownedSession,DateTimeOffset.UtcNow));
        var ownedSample=new Core.Catch(ownedCapture,ownedSession,ownedFish.Id,Core.Variant.Normal,12,"Test","Test",DateTimeOffset.UtcNow,null,0,null);
        model.Store.AddCatch(ownedSample,new("ui-owned-attempt-"+Guid.NewGuid().ToString("N"),ownedSession,"Test","Test",true,0,0,0,ownedSample.Utc,ownedCapture));model.Reload();
        var stableObservation=new Core.RecognizedCatch(ownedFish.Id,ownedFish.Name,Core.Variant.Normal,null,null,"visual-ui-"+Guid.NewGuid().ToString("N"),DateTimeOffset.UtcNow.AddDays(-1));
        int beforeStable=model.Catches.Length;model.RecordAutomatic(stableObservation);model.RecordAutomatic(stableObservation);
        if(model.Catches.Length!=beforeStable+1||model.Catches.Single(c=>c.Id==stableObservation.ObservationId).Utc!=stableObservation.ObservedUtc||model.Catches.Single(c=>c.Id==stableObservation.ObservationId).SessionId!="auto-"+stableObservation.ObservedUtc!.Value.UtcDateTime.ToString("yyyy-MM-dd"))throw new InvalidOperationException("Reprise de capture dupliquée ou date observée perdue.");
        int historyCount=model.Catches.Length,attempts=model.Attempts.Length;var importedFish=model.Fish.First();
        model.Store.ReplaceInventory(new("ui-stock-"+Guid.NewGuid().ToString("N"),DateTimeOffset.UtcNow,[new(1,1,[new(importedFish.Id,Core.Variant.Normal,2)])]));model.Reload();
        if(model.Inventory.Length!=2||model.Catches.Length!=historyCount||model.Attempts.Length!=attempts)throw new InvalidOperationException("Le stock importé a modifié l’historique des captures.");
        int catchNameChecks=2;
        foreach(bool acceptName in new[]{false,true}){
            Exception? catchNameError=null;
            _=Dispatcher.BeginInvoke(()=>{try{
                UpdateLayout();if(dialogs.Count!=1||Application.Current.Windows.Cast<Window>().Count(w=>w.IsVisible)!=1)throw new InvalidOperationException("Confirmation capture hors overlay.");
                var body=(StackPanel)((ScrollViewer)PageHost.Content).Content;
                if(body.Children.OfType<System.Windows.Controls.Image>().Single().Source==null)throw new InvalidOperationException("Capture absente de la confirmation.");
                var table=body.Children.OfType<DataGrid>().Single();var selected=model.Fish.First();body.Children.OfType<TextBox>().Single().Text=selected.Name;table.SelectedItem=selected;
                body.Children.OfType<CheckBox>().Single().IsChecked=true;
                body.Children.OfType<WrapPanel>().Single().Children.OfType<Button>().Single(b=>b.Content?.ToString()==(acceptName?"Confirmer et enregistrer":"Ignorer cette prise")).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            }catch(Exception ex){catchNameError=ex;if(dialogs.Count>0)dialogs[^1].Close();}});
            var screenshot=System.Windows.Media.Imaging.BitmapSource.Create(2,2,96,96,System.Windows.Media.PixelFormats.Bgra32,null,new byte[16],8);
            var choice=FishNameConfirmation.Show(this,model,screenshot,"Confirmer un poisson pêché","Choisissez le poisson présent sur la capture.","Une seule prise sera ajoutée.","Taille et XP ignorées.",[],[],CancellationToken.None,true);
            if(catchNameError!=null)throw new InvalidOperationException("Confirmation de capture incorrecte.",catchNameError);
            if(acceptName?(choice?.Fish.Id!=model.Fish.First().Id||choice.Variant!=Core.Variant.Shiny):choice!=null)throw new InvalidOperationException("Choix du poisson ou annulation incorrect.");
            catchNameChecks++;
        }
        VerifyInventoryLayout();
        TrimHomeWhitespace();
        double width=Width,height=Height;OpacitySlider.Value=73;TopmostCheck.IsChecked=false;int checkedViews=catchNameChecks;
        void Check(string name)
        {
            UpdateLayout();
            if(dialogs.Count>0&&(FishingShortcut.IsEnabled||InventoryShortcut.IsEnabled||MarketShortcut.IsEnabled||FishDexShortcut.IsEnabled||FarmShortcut.IsEnabled||PinButton.IsEnabled))throw new InvalidOperationException("Navigation autorisée pendant une confirmation.");
            if(Application.Current.Windows.Cast<Window>().Count(w=>w.IsVisible)!=1)throw new InvalidOperationException(name+" : fenêtre supplémentaire visible.");
            if(currentPage.View!=null&&Window.GetWindow(currentPage.View)!=this)throw new InvalidOperationException(name+" : contenu extérieur à l'overlay.");
            if(WindowStyle!=WindowStyle.None||!AllowsTransparency||Opacity!=.73||Topmost)throw new InvalidOperationException(name+" : propriétés de l'overlay modifiées.");
            var actual=OverlayDisplay.WindowBoundsPixels(new System.Windows.Interop.WindowInteropHelper(this).Handle);
            if(actual.IsEmpty||!OverlayDisplay.WorkAreaPixels(new System.Windows.Interop.WindowInteropHelper(this).Handle).Contains(actual))throw new InvalidOperationException(name+" : l’overlay dépasse l’écran de droite.");
            checkedViews++;
        }
        ShowHome();Check("Accueil compact et navigation haute");
        var lastForOwned=model.Catches.OrderByDescending(c=>c.Utc).FirstOrDefault();
        if(FishOwned.Text!=$"Possédé : {(lastForOwned==null?0:model.Inventory.Count(c=>c.FishId==lastForOwned.FishId&&c.Variant==lastForOwned.Variant))}")throw new InvalidOperationException("Quantité possédée du dernier poisson incorrecte.");
        if(FindName("InventoryCard")!=null||InventoryValue.Text!=$"{model.Inventory.Sum(c=>model.Latest(c.FishId,c.Variant)?.Value??0):N0} FB")throw new InvalidOperationException("Ancien encadré inventaire présent ou total d’en-tête incorrect.");
        InventoryShortcut.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));if(currentPage.View is not InventoryView)throw new InvalidOperationException("Raccourci Inventaire inactif.");Check("Raccourci Inventaire");var inventoryDimensions=new Size(Width,Height);FishingShortcut.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));if(currentPage.View!=null)throw new InvalidOperationException("Raccourci Pêche inactif.");
        MarketShortcut.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));if(currentPage.View is not MarketView)throw new InvalidOperationException("Raccourci Marché inactif.");Check("Raccourci Marché");if(new Size(Width,Height)!=inventoryDimensions)throw new InvalidOperationException("Dimensions par défaut Inventaire/Marché différentes.");ShowHome();
        var originalProfile=model.Profile;model.SaveProfile(model.Profile with{Level=200});
        FarmShortcut.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
        await Dispatcher.InvokeAsync(()=>{},DispatcherPriority.Loaded);
        if(currentPage.View is not FarmView farm||farm.Ranking.Length==0||farm.FishCount==0||!farm.RodLabel.Contains("Canne conseillée"))throw new InvalidOperationException("Farm absent ou vide.");Check("Farm : classement et canne");
        farm.ExportPreview(System.IO.Path.Combine(Environment.CurrentDirectory,"TestResults","farm-clean-preview.png"));
        if(!farm.TwoCardsAligned||!farm.BestPlanDisplayed||!farm.RaritiesFit())throw new InvalidOperationException("Cartes Farm mal alignées ou étoiles tronquées : "+farm.LayoutDetails);Check("Farm : deux encadrés et étoiles complètes");
        if(model.Store.Get<object?>("farm-fish-sort",null)==null&&!farm.VisibleFish.Select(f=>f.Price!.Value).SequenceEqual(farm.VisibleFish.Select(f=>f.Price!.Value).OrderDescending()))throw new InvalidOperationException("Tri initial Farm différent de Prix décroissant.");Check("Farm : Prix décroissant par défaut");
        farm.SortFishByHeader("Price.Value");model.Reload();var fishPrices=farm.VisibleFish.Select(f=>f.Price!.Value).ToArray();
        if(!fishPrices.SequenceEqual(fishPrices.Order())||!farm.BestPlanDisplayed)throw new InvalidOperationException("Tri Farm perdu au rechargement.");
        farm.SortFishByHeader("Price.Value");if(!farm.VisibleFish.Select(f=>f.Price!.Value).SequenceEqual(fishPrices.OrderDescending()))throw new InvalidOperationException("Tri décroissant Farm incorrect.");Check("Farm : tri numérique conservé");
        int farmCasts=model.Store.Get("farm-casts",100),farmLine=model.Store.Get("farm-line-level",0);
        foreach(bool apply in new[]{false,true}){
            Exception? optionsError=null;
            _=Dispatcher.BeginInvoke(()=>{try{
                Check("Options Farm intégrées");if(dialogs.Count!=1)throw new InvalidOperationException("Options hors overlay.");
                var content=(StackPanel)((ScrollViewer)PageHost.Content).Content;
                content.Children.OfType<TextBox>().Single().Text="150";content.Children.OfType<ComboBox>().Single().SelectedIndex=4;
                var buttons=content.Children.OfType<WrapPanel>().Single().Children.OfType<Button>();buttons.Single(b=>b.Content?.ToString()==(apply?"Appliquer":"Annuler")).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            }catch(Exception ex){optionsError=ex;if(dialogs.Count>0)dialogs[^1].Close();}});
            farm.ShowOptions();if(optionsError!=null)throw new InvalidOperationException("Options Farm incorrectes.",optionsError);
            if(model.Store.Get("farm-casts",100)!=(apply?150:farmCasts))throw new InvalidOperationException("Annulation ou application des coûts perdue.");
        }
        model.Store.Set("farm-casts",farmCasts);model.Store.Set("farm-line-level",farmLine);model.Reload();
        double farmWidth=Width,farmHeight=Height;Width=700;Height=800;await Dispatcher.InvokeAsync(UpdateLayout,DispatcherPriority.Loaded);
        if(!farm.CardsStacked)throw new InvalidOperationException("Farm ne s’adapte pas à une petite fenêtre.");Check("Farm : disposition étroite");Width=farmWidth;Height=farmHeight;await Dispatcher.InvokeAsync(UpdateLayout,DispatcherPriority.Loaded);
        farm.SelectBait("Dough");if(farm.Plans.Length==0||farm.Plans.Any(p=>p.Bait.Name!="Dough"||p.CostFc!=0))throw new InvalidOperationException("Filtre Dough ou budget FC incorrect.");Check("Farm : filtre appât et coûts");
        model.Reload();if(farm.Plans.Any(p=>p.Bait.Name!="Dough"))throw new InvalidOperationException("Appât perdu après rechargement.");farm.SelectBait("Meilleur appât");Check("Farm : meilleur appât et choix conservé");
        string? selectedFarm=farm.SelectedSpot;model.Reload();if(farm.SelectedSpot!=selectedFarm)throw new InvalidOperationException("Sélection Farm perdue au rechargement.");Check("Farm : sélection conservée");
        new PlayerSettingsView(model).SaveValues(1,5,100);if(farm.Ranking.Any(z=>!Core.PlayerProgress.CanFarm(z.Area,model.Profile)))throw new InvalidOperationException("Filtre de niveau Farm incorrect.");Check("Farm : accès par niveau");model.SaveProfile(originalProfile);farm.SetNowOnly(false);Check("Farm : horaires et journée");ShowHome();
        PinButton.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));UpdateLayout();
        if(native?.HasExclusiveRecoveryTarget!=true)throw new InvalidOperationException("Épingle de récupération absente ou overlay non traversant.");Check("Épingle seule interactive");
        native.InvokeRecoveryPin();if(native.IsClickThrough||native.RecoveryHandle!=0)throw new InvalidOperationException("L’épingle ne restaure pas le mode interactif.");Check("Retour interactif par épingle");
        model.SaveProfile(model.Profile with{Level=16});model.Store.Set<Core.LevelObservation?>("player-level-observation",null);
        model.RecordObservedLevel(new(17,75,DateTimeOffset.UtcNow.AddMilliseconds(-10)));
        if(model.Profile.Level!=17)throw new InvalidOperationException("Niveau actuel non appliqué.");
        model.RecordObservedLevel(new(18,0,DateTimeOffset.UtcNow.AddMilliseconds(-1)));
        if(model.Profile.Level!=18||model.Profile.RequiredXp!=null)throw new InvalidOperationException("Passage de niveau non appliqué ou seuil XP inventé.");Check("Niveau observé et progression");
        model.SaveProfile(originalProfile);
        double fixedBarWidth=0;
        foreach(double barWidth in new[]{350d,440d,1000d}){
            Width=barWidth;UpdateLayout();var buttons=new[]{FishingShortcut,InventoryShortcut,MarketShortcut,FishDexShortcut,FarmShortcut};
            if(ActionBar.Children.Count!=5||buttons.Any(b=>b.ActualHeight<30||b.ActualHeight>32||b.ActualWidth<45))throw new InvalidOperationException("Barre d’action trop petite.");
            if(ActionBar.ActualWidth>368.5)throw new InvalidOperationException("Navigation étirée sur une vue large.");if(barWidth==440)fixedBarWidth=ActionBar.ActualWidth;if(barWidth==1000&&Math.Abs(ActionBar.ActualWidth-fixedBarWidth)>1)throw new InvalidOperationException("Dimensions de navigation différentes entre accueil et pages larges.");
            double badgeCenter=SessionBadge.TranslatePoint(new Point(0,SessionBadge.ActualHeight/2),this).Y;
            if(buttons.Any(b=>Math.Abs(b.TranslatePoint(new Point(0,b.ActualHeight/2),this).Y-badgeCenter)>1))throw new InvalidOperationException("Boutons non alignés avec le statut.");
            foreach(var button in buttons){var text=new System.Windows.Media.FormattedText(button.Content.ToString(),System.Globalization.CultureInfo.CurrentCulture,FlowDirection.LeftToRight,new System.Windows.Media.Typeface(button.FontFamily,button.FontStyle,button.FontWeight,button.FontStretch),button.FontSize,System.Windows.Media.Brushes.White,1);if(text.WidthIncludingTrailingWhitespace+button.Padding.Left+button.Padding.Right+2>button.ActualWidth+1)throw new InvalidOperationException("Libellé de navigation tronqué.");}
            if(buttons.Select(b=>b.TranslatePoint(new Point(),ActionBar).X).Zip(buttons.Skip(1).Select(b=>b.TranslatePoint(new Point(),ActionBar).X),(a,b)=>a<b).Any(ordered=>!ordered))throw new InvalidOperationException("Ordre de la barre d’action incorrect.");
        }
        Width=width;Height=height;UpdateLayout();Check("Barre d’action compacte et alignée");
        var todayCaptures=model.Catches.Where(c=>c.Utc.ToLocalTime().Date==DateTime.Today).ToArray();
        string gross=$"{(todayCaptures.Any(c=>c.ValueAtCatch==null)?"≥ ":"")}{todayCaptures.Sum(c=>c.ValueAtCatch??0):N0} FB";
        if(FishingShortcut.Content.ToString()!="⌂ Accueil"||SessionValueLabel.Text!="Valeur des prises"||SessionValue.Text!=gross||!SessionValue.ToolTip.ToString()!.Contains("moment de la capture"))throw new InvalidOperationException("Accueil ou valeur des prises incorrects.");
        var imageDirectory=System.IO.Path.Combine(model.Store.Root,"fish-portraits");System.IO.Directory.CreateDirectory(imageDirectory);
        var imageBytes=Convert.FromBase64String("iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mP8/x8AAwMCAO+a0N8AAAAASUVORK5CYII=");
        await System.IO.File.WriteAllBytesAsync(System.IO.Path.Combine(imageDirectory,"17.png"),imageBytes);
        await System.IO.File.WriteAllBytesAsync(System.IO.Path.Combine(imageDirectory,"20.png"),imageBytes);
        SetFishPortrait("17");for(int wait=0;wait<50&&FishPortrait.Source==null;wait++)await Task.Delay(20);
        if(FishPortrait.Source==null||FishPortraitFallback.Visibility!=Visibility.Collapsed)throw new InvalidOperationException("Image locale du poisson non affichée.");
        SetFishPortrait("unlisted");await Task.Delay(20);if(FishPortrait.Source!=null||FishPortraitFallback.Visibility!=Visibility.Visible)throw new InvalidOperationException("Une ancienne image reste associée à un autre poisson.");SetFishPortrait(null);
        Height=Math.Min(MaxHeight,Height+120);UpdateLayout();TrimHomeWhitespace();UpdateLayout();
        double bottomGap=StatusFooter.TranslatePoint(new Point(),this).Y-NormalContent.TranslatePoint(new Point(0,NormalContent.ActualHeight),this).Y;
        if(bottomGap>10&&Height>MinHeight+1)throw new InvalidOperationException("Un espace inutile subsiste sous les boutons de l’accueil.");
        double headingCenter=LastFishHeading.TranslatePoint(new Point(0,LastFishHeading.ActualHeight/2),this).Y;
        double valueCenter=InventoryValue.TranslatePoint(new Point(0,InventoryValue.ActualHeight/2),this).Y;
        if(Math.Abs(headingCenter-valueCenter)>1||FishPortraitTile.Width<104||FishPortraitTile.Height<90)throw new InvalidOperationException("En-tête désaligné ou image trop petite.");
        height=Height;Check("Accueil compact et titre aligné");
        OpenInventoryPanel();Check("Inventaire");
        var inventory=(InventoryView)currentPage.View!;
        await Dispatcher.InvokeAsync(()=>{},DispatcherPriority.Loaded);
        inventory.VerifyCompactLayout();Check("Inventaire étendu sans retour inférieur");
        if(inventory.GroupedRows.Length!=1||inventory.GroupedRows[0].Quantity!=2)throw new InvalidOperationException("Les poissons identiques ne sont pas regroupés.");
        inventory.GroupedRows[0].IsSelected=true;
        if(inventory.SelectedCaptureIds.Length!=2)throw new InvalidOperationException("La sélection du lot oublie des poissons.");
        model.Reload();if(inventory.SelectedCaptureIds.Length!=2)throw new InvalidOperationException("La sélection du lot se perd au rafraîchissement.");
        inventory.GroupedRows[0].IsSelected=false;
        var groupStock=new Core.InventorySnapshot("ui-group-"+Guid.NewGuid().ToString("N"),DateTimeOffset.UtcNow,[new(1,1,[new(importedFish.Id,Core.Variant.Normal,12),new(importedFish.Id,Core.Variant.Shiny,3)])]);
        model.Store.ReplaceInventory(groupStock);model.Reload();
        if(inventory.GroupedRows.Length!=2||inventory.GroupedRows.Single(r=>r.Captures[0].Variant==Core.Variant.Normal).Quantity!=12||inventory.GroupedRows.Sum(r=>r.Quantity)!=15)throw new InvalidOperationException("Quantités ou séparation Normal/Shiny incorrectes.");
        var selectionTable=inventory.SelectionTable;
        if(selectionTable.SelectionMode!=DataGridSelectionMode.Extended||selectionTable.SelectionUnit!=DataGridSelectionUnit.FullRow)throw new InvalidOperationException("Sélection étendue de lignes inactive.");
        selectionTable.SelectedItem=inventory.GroupedRows.Single(r=>r.Captures[0].Variant==Core.Variant.Normal);
        if(inventory.SelectedCaptureIds.Length!=12||!inventory.CanSellSelection)throw new InvalidOperationException("Une ligne sélectionnée n’est pas utilisée par les actions.");
        selectionTable.SelectedItems.Add(inventory.GroupedRows.Single(r=>r.Captures[0].Variant==Core.Variant.Shiny));
        if(inventory.SelectedCaptureIds.Length!=15)throw new InvalidOperationException("La sélection multiple ignore un lot.");
        model.Reload();if(inventory.SelectedCaptureIds.Length!=15||selectionTable.SelectedItems.Count!=2)throw new InvalidOperationException("La sélection visuelle se perd à l’actualisation.");
        selectionTable.SelectedItem=inventory.GroupedRows.Single(r=>r.Captures[0].Variant==Core.Variant.Shiny);
        if(inventory.SelectedCaptureIds.Length!=3||inventory.GroupedRows.Count(r=>r.IsSelected)!=1)throw new InvalidOperationException("La sélection unique ne remplace pas la sélection multiple.");
        selectionTable.SelectedItems.Clear();if(inventory.SelectedCaptureIds.Length!=0)throw new InvalidOperationException("La désélection n’efface pas les actions.");Check("Sélection des lignes et sélection multiple");
        if(FishOwned.Text!="Possédé : 12")throw new InvalidOperationException("La quantité possédée mélange les variantes ou ne suit pas le stock.");
        foreach(var row in inventory.GroupedRows)if(row.Price!=row.UnitPrice*row.Quantity)throw new InvalidOperationException("Valeur totale du lot incorrecte.");
        foreach(var member in new[]{"Quantity","Price","MarketChange"}){
            inventory.SortByHeader(member);var beforeSort=inventory.VisibleSortedRows.Select(r=>(r.Captures[0].FishId,r.Captures[0].Variant)).ToArray();var header=inventory.ActiveSortHeader;
            model.Reload();if(inventory.ActiveSortHeader!=header||!inventory.VisibleSortedRows.Select(r=>(r.Captures[0].FishId,r.Captures[0].Variant)).SequenceEqual(beforeSort)||!header.EndsWith("▲"))throw new InvalidOperationException("Tri inventaire perdu au rafraîchissement.");
            inventory.SortByHeader(member);if(!inventory.ActiveSortHeader.EndsWith("▼"))throw new InvalidOperationException("Flèche descendante du tri absente.");
        }
        var savedSortHeader=inventory.ActiveSortHeader;OpenMarketPanel();OpenInventoryPanel();inventory=(InventoryView)currentPage.View!;
        await Dispatcher.InvokeAsync(()=>{},DispatcherPriority.Loaded);
        if(inventory.ActiveSortHeader!=savedSortHeader)throw new InvalidOperationException("Tri inventaire perdu après changement de vue.");Check("Tri inventaire persistant et flèches");
        var sample=inventory.GroupedRows[0].Captures[0];
        var mixed=new InventoryItem{Captures=[sample with{SizeCm=8},sample with{SizeCm=12},sample with{SizeCm=null}],Name="Test",VariantLabel="Normal",UnitPrice=5,MarketChange=-45};
        if(mixed.Price!=15||!mixed.Size.Contains("8")||!mixed.Size.Contains("12")||!mixed.Size.EndsWith(" *")||mixed.MarketPercent!="-45 %"||mixed.MarketColor.ToString()!="#FFFF7F89")throw new InvalidOperationException("Tailles, total ou pourcentage négatif incorrects.");
        var positive=new InventoryItem{Captures=[sample],Name="Test",VariantLabel="Normal",MarketChange=25};
        if(positive.MarketPercent!="+25 %"||positive.MarketColor.ToString()!="#FF72DEB6"||positive.Price!=null)throw new InvalidOperationException("Pourcentage positif ou valeur inconnue incorrects.");
        var unknown=new InventoryItem{Captures=[sample],Name="Test",VariantLabel="Normal"};
        if(unknown.MarketPercent!="—"||unknown.MarketColor.ToString()!="#FFA8B9CA")throw new InvalidOperationException("Variation absente affichée comme une valeur connue.");
        model.Store.ReplaceInventory(new("ui-reset-"+Guid.NewGuid().ToString("N"),DateTimeOffset.UtcNow,[new(1,1,[new(importedFish.Id,Core.Variant.Normal,2)])]));model.Reload();
        model.Store.ReplaceInventory(new("ui-multisale-"+Guid.NewGuid().ToString("N"),DateTimeOffset.UtcNow,[new(1,1,[new(importedFish.Id,Core.Variant.Normal,2),new(importedFish.Id,Core.Variant.Shiny,3)])]));model.Reload();
        foreach(bool acceptSale in new[]{false,true}){
            foreach(var selectedLot in inventory.GroupedRows)selectedLot.IsSelected=true;
            if(!inventory.CanSellSelection||inventory.SelectedCaptureIds.Length!=5)throw new InvalidOperationException("Vente multi-lots indisponible.");
            int stockBefore=model.Inventory.Length,salesBefore=model.Sales.Length;long expectedSale=inventory.GroupedRows.Sum(r=>r.Price!.Value);Exception? saleError=null;
            _=Dispatcher.BeginInvoke(()=>{
                try{
                    Check(acceptSale?"Vente calculée confirmée":"Vente calculée annulée");
                    var saleBody=(StackPanel)((ScrollViewer)PageHost.Content).Content;
                    var buttons=saleBody.Children.OfType<WrapPanel>().Single().Children.OfType<Button>().ToArray();
                    if(buttons.Length!=2||saleBody.Children.OfType<TextBox>().Any())throw new InvalidOperationException("La vente demande encore une saisie.");
                    buttons.Single(b=>b.Content.ToString()==(acceptSale?"Confirmer la vente":"Annuler")).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                }catch(Exception error){saleError=error;if(dialogs.Count>0)dialogs[^1].Close();}
            });
            inventory.BeginSale();if(saleError!=null)throw new InvalidOperationException("Confirmation de vente incorrecte.",saleError);
            if(!acceptSale&&(model.Inventory.Length!=stockBefore||model.Sales.Length!=salesBefore))throw new InvalidOperationException("Annuler a modifié le registre.");
            if(acceptSale&&(model.Inventory.Length!=0||model.Sales.Skip(salesBefore).Sum(s=>s.Revenue)!=expectedSale))throw new InvalidOperationException("Vente calculée incorrecte.");
        }
        model.Store.ReplaceInventory(new("ui-postsale-"+Guid.NewGuid().ToString("N"),DateTimeOffset.UtcNow,[new(1,1,[new(importedFish.Id,Core.Variant.Normal,2)])]));model.Reload();
        Check("Lots inventaire et pourcentages marché");
        await Dispatcher.InvokeAsync(()=>{},DispatcherPriority.Loaded);inventory.VerifyRowTheme();Check("Thème sombre des lignes inventaire");
        var question=new InventoryNameQuestion(new(new byte[1000*700*4],1000,700),new(1,1,null,1,[],Quantity:2),new(500,100,1),0);
        var visualBefore=InventoryVisualKey.From(question.Frame,question.Layout);
        int quantityPixel=(160*1000+750)*4;question.Frame.Bgra[quantityPixel]=255;
        if(InventoryVisualKey.From(question.Frame,question.Layout)!=visualBefore)throw new InvalidOperationException("La quantité invalide la mémoire visuelle du nom.");
        int titlePixel=(150*1000+400)*4;question.Frame.Bgra[titlePixel]=255;
        if(InventoryVisualKey.From(question.Frame,question.Layout).Title==visualBefore.Title)throw new InvalidOperationException("Un titre différent conserve la même empreinte.");
        question.Frame.Bgra[titlePixel]=0;int thumbnailPixel=(180*1000+320)*4;question.Frame.Bgra[thumbnailPixel]=255;
        if(InventoryVisualKey.From(question.Frame,question.Layout).Thumbnail==visualBefore.Thumbnail)throw new InvalidOperationException("Une vignette différente conserve la même empreinte.");
        question.Frame.Bgra[thumbnailPixel]=0;
        var patterned=new byte[1000*700*4];for(int i=0;i<patterned.Length;i++)patterned[i]=(byte)(i*17+i/4000);
        var patternedFrame=new CapturedPixels(patterned,1000,700);var patternKey=InventoryVisualKey.From(patternedFrame,question.Layout);
        var remembered=new Core.InventoryVisualConfirmation(importedFish.Id,Core.Variant.Normal,patternKey.Thumbnail,patternKey.Title,DateTimeOffset.UtcNow);
        if(Core.InventoryVisualMemory.ResolvePositions([remembered],InventoryVisualKey.Positions(patternedFrame,question.Layout with{X=501,Y=101}),Core.Variant.Normal,model.Fish)?.Id!=importedFish.Id)throw new InvalidOperationException("Une variation mineure du repère empêche de rappeler la confirmation.");
        var guardCopy=new CapturedPixels(patterned.ToArray(),1000,700);
        if(!InventoryVisualReader.SamePanel(patternedFrame,guardCopy,question.Layout))throw new InvalidOperationException("Repères identiques refusés.");
        foreach(var (gx,gy) in new[]{(410,90),(150,260),(730,560)}){
            var changed=patterned.ToArray();changed[(gy*1000+gx)*4]^=128;
            if(InventoryVisualReader.SamePanel(patternedFrame,new(changed,1000,700),question.Layout))throw new InvalidOperationException("Changement de titre, onglet ou pagination ignoré.");
        }
        var changedCard=patterned.ToArray();changedCard[(160*1000+750)*4]^=128;changedCard[(150*1000+400)*4]^=128;
        if(!InventoryVisualReader.SamePanel(patternedFrame,new(changedCard,1000,700),question.Layout))throw new InvalidOperationException("Une nouvelle fiche invalide inutilement les repères statiques.");
        if(InventoryVisualReader.SamePanel(patternedFrame,guardCopy with{ClientX=1},question.Layout)||InventoryVisualReader.SamePanel(patternedFrame,guardCopy with{Window=123},question.Layout))throw new InvalidOperationException("Le cache accepte une fenêtre déplacée ou remplacée.");
        var anchorWords=InventoryVisualReader.Anchors(new(1,1,null,1,[new("INVENTORY",450,90,100,20),new("Fish",170,270,30,20),new("1 of 1",730,560,50,20),new("DAB",400,150,90,20),new("53",750,160,40,20),new("THE DAB",300,250,100,20)]),question.Layout);
        if(anchorWords.Length!=3||anchorWords.Any(w=>w.Text is "DAB" or "53" or "THE DAB"))throw new InvalidOperationException("Des données de poisson périmées entrent dans le cache structurel.");
        Exception? nameError=null;
        _=Dispatcher.BeginInvoke(()=>{
            try{
                Check("Confirmation ciblée inventaire");
                var body=(StackPanel)((ScrollViewer)PageHost.Content).Content;
                var choices=body.Children.OfType<DataGrid>().Single();choices.SelectedItem=choices.Items.Cast<Core.Fish>().Single(f=>f.Id==importedFish.Id);
                if(choices.SelectedItem is not Core.Fish)throw new InvalidOperationException("Poisson de confirmation non sélectionné.");
                var confirm=body.Children.OfType<WrapPanel>().SelectMany(p=>p.Children.OfType<Button>()).Single(b=>b.Content?.ToString()=="Confirmer et continuer");
                confirm.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
            }catch(Exception ex){nameError=ex;if(dialogs.Count>0)dialogs[^1].Close();}
        });
        if(inventory.ConfirmName(question,CancellationToken.None)?.Id!=importedFish.Id||nameError!=null)throw new InvalidOperationException("Confirmation ciblée incorrecte.",nameError);
        using(var cancelName=new CancellationTokenSource()){
            _=Dispatcher.BeginInvoke(()=>{try{Check("Annulation confirmation inventaire");}catch(Exception ex){nameError=ex;}finally{cancelName.Cancel();}});
            if(inventory.ConfirmName(question,cancelName.Token)!=null)throw new InvalidOperationException("La confirmation annulée a inventé un choix.");
        }
        if(model.Inventory.Length!=2)throw new InvalidOperationException("Une confirmation seule a remplacé l’inventaire.");
        ShowHome();
        OpenMarketPanel();Check("Marché filtrable");var market=(MarketView)currentPage.View!;
        market.SetFilters("Bluegill","Laketown","Dough");if(market.VisibleCount!=1)throw new InvalidOperationException("Filtres zone/appât du marché incorrects.");
        market.SetFilters("Bluegill","Laketown","Shark Bait");if(market.VisibleCount!=0)throw new InvalidOperationException("Le marché ignore le filtre d’appât.");
        market.SetFilters("Bluegill","Laketown","Dough");
        await Dispatcher.InvokeAsync(()=>{},DispatcherPriority.Loaded);
        var marketTiles=market.RealizedPortraits();
        for(int wait=0;wait<50&&marketTiles.Any(t=>t.DisplayedSource==null);wait++)await Task.Delay(20);
        if(marketTiles.Length!=1||marketTiles[0].FishId!="20"||marketTiles[0].DisplayedSource==null)throw new InvalidOperationException("Vignette du poisson absente ou incorrecte dans le marché.");
        var recycled=marketTiles[0];recycled.FishId="unlisted";await Task.Delay(20);if(recycled.DisplayedSource!=null)throw new InvalidOperationException("Une ligne recyclée conserve l’image du précédent poisson.");recycled.FishId="20";
        Check("Vignettes du marché et recyclage");
        market.OpenFirst();Check("Fiche poisson du marché");
        await Dispatcher.InvokeAsync(()=>{},DispatcherPriority.Loaded);
        var fishDetail=(MarketFishView)currentPage.View!;
        for(int wait=0;wait<50&&fishDetail.Portrait.DisplayedSource==null;wait++)await Task.Delay(20);
        if(fishDetail.Portrait.FishId!="20"||fishDetail.Portrait.DisplayedSource==null||fishDetail.Portrait.Width<150)throw new InvalidOperationException("Portrait détaillé du poisson absent.");
        Check("Portrait de la fiche du marché");BackToPreviousPage();
        if(!ReferenceEquals(currentPage.View,market)||market.VisibleCount!=1)throw new InvalidOperationException("Les filtres du marché sont perdus au retour.");Check("Retour aux filtres du marché");
        market.SetFilters("",null,null);
        foreach(var member in new[]{nameof(Core.MarketEntry.CurrentValue),nameof(Core.MarketEntry.Minimum),nameof(Core.MarketEntry.Maximum)}){
            market.SortByHeader(member);var ascending=market.VisibleRows;
            long? Value(Core.MarketEntry e)=>member==nameof(Core.MarketEntry.Minimum)?e.Minimum:member==nameof(Core.MarketEntry.Maximum)?e.Maximum:e.CurrentValue;
            var actual=ascending.Where(e=>Value(e)!=null).Select(e=>Value(e)!.Value).ToArray();
            if(!actual.SequenceEqual(actual.Order()))throw new InvalidOperationException("Le tri numérique croissant du marché est incorrect.");
            market.SortByHeader(member);var descending=market.VisibleRows.Where(e=>Value(e)!=null).Select(e=>Value(e)!.Value).ToArray();
            if(!descending.SequenceEqual(descending.OrderDescending()))throw new InvalidOperationException("Le tri numérique décroissant du marché est incorrect.");
            Check("Tri numérique "+member);
        }
        foreach(var member in new[]{nameof(Core.MarketEntry.Name),nameof(Core.MarketEntry.Places),nameof(Core.MarketEntry.BaitNames)}){
            market.SortByHeader(member);var rows=market.VisibleRows;
            string Value(Core.MarketEntry e)=>member==nameof(Core.MarketEntry.Places)?e.Places:member==nameof(Core.MarketEntry.BaitNames)?e.BaitNames:e.Name;
            var actual=rows.Select(Value).ToArray();if(!actual.SequenceEqual(actual.Order(StringComparer.CurrentCultureIgnoreCase)))throw new InvalidOperationException("Le tri texte du marché est incorrect.");
            Check("Tri texte "+member);
        }
        string first=market.VisibleRows.First().Fish.Id;market.OpenFirst();BackToPreviousPage();
        if(market.VisibleRows.First().Fish.Id!=first)throw new InvalidOperationException("Le tri du marché est perdu au retour de la fiche.");ShowHome();
        var today=DateOnly.FromDateTime(DateTime.UtcNow);
        Core.Price ChartPrice(int offset,long value)=>new(importedFish.Id,Core.Variant.Normal,today.AddDays(offset),value,null,DateTimeOffset.UtcNow,"https://www.fishao.net/wiki/market");
        foreach(var samples in new[]{Array.Empty<Core.Price>(),new[]{ChartPrice(0,5)},new[]{ChartPrice(-3,5),ChartPrice(-2,9),ChartPrice(0,4)}}){
            var chart=new PriceHistoryChart(samples);OpenPage("Courbe de test isolée",chart,false,900,800);Check("Graphique "+samples.Length+" points");
            if(chart.PointCount!=samples.Length||chart.ConnectionCount!=(samples.Length==3?1:0))throw new InvalidOperationException("Le graphique invente des points ou relie des dates manquantes.");ShowHome();
        }
        SettingsClick(this,new RoutedEventArgs());Check("Paramètres épurés");
        if(CatchCalibrationButton.Content?.ToString()!="Calibrer"||!CatchCalibrationHint.Text.Contains("0,3"))throw new InvalidOperationException("Calibrage de fermeture absent.");Check("Paramètres : calibrage de la fermeture");
        if(FindName("PlayerSettingsHost")!=null||AppearanceSettingsCard.ActualWidth<300||Grid.GetColumn(FishingSettingsCard)!=1)throw new InvalidOperationException("Cartes des paramètres incorrectes ou bloc joueur présent.");
        bool closeBefore=CloseCatchCheck.IsChecked==true;CloseCatchCheck.IsChecked=!closeBefore;
        if(model.Store.Get("catch-auto-close",true)==closeBefore)throw new InvalidOperationException("Préférence fermeture non enregistrée.");CloseCatchCheck.IsChecked=closeBefore;Check("Paramètres : fermeture configurable");
        double settingsWidth=Width;Width=700;UpdateLayout();
        if(Grid.GetRow(FishingSettingsCard)!=1||Grid.GetColumn(FishingSettingsCard)!=0)throw new InvalidOperationException("Paramètres étroits non empilés.");Check("Paramètres : cartes empilées");Width=settingsWidth;UpdateLayout();ShowHome();
        foreach(string page in new[]{"Tableau de bord","Marché","FishDex","Optimiseur","Zones","Appâts","Équipements","Inventaire","Progression","Calendrier","Statistiques","Assistant","Alertes","Paramètres"}){OpenTools(page);Check(page);ShowHome();}
        OpenTools("FishDex");
        var body=Ui.Column(Ui.Text("Formulaire de test, sans modification de données."));var dialog=Ui.Dialog(this,"Formulaire intégré",body);Exception? error=null;
        _=Dispatcher.BeginInvoke(()=>{
            try{
                Check("Formulaire");if(dialogs.Count!=1)throw new InvalidOperationException("Formulaire non intégré.");
                Dispatcher.BeginInvoke(()=>{
                    try{Check("Confirmation imbriquée");if(dialogs.Count!=2)throw new InvalidOperationException("Confirmation non intégrée.");
                        var content=(StackPanel)((ScrollViewer)PageHost.Content).Content;
                        var confirm=content.Children.OfType<Button>().Single(b=>b.Content?.ToString()=="Confirmer");confirm.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
                    }catch(Exception ex){error=ex;if(dialogs.Count>1)dialogs[^1].Close();}
                });
                if(Ui.Message(dialog,"Confirmer ce test sans suppression ?","Confirmation de test",MessageBoxButton.YesNo)!=MessageBoxResult.Yes)throw new InvalidOperationException("Réponse de confirmation perdue.");
                dialog.DialogResult=true;
            }catch(Exception ex){error??=ex;dialog.Close();}
        });
        if(dialog.ShowDialog()!=true||error!=null)throw new InvalidOperationException("Échec formulaire/confirmation",error);
        if(Application.Current.Windows.Count!=1)throw new InvalidOperationException("Fenêtres auxiliaires non libérées.");
        ShowHome();Check("Retour pêche");
        if(Width!=width||Height!=height)throw new InvalidOperationException("Dimensions initiales non restaurées.");
        SettingsClick(this,new RoutedEventArgs());SmallSizeClick(this,new RoutedEventArgs());ShowHome();
        if(Width!=365||Height!=580)throw new InvalidOperationException("Préférence de taille perdue au retour à la pêche.");Check("Préférence de taille");Width=width;Height=height;
        var handle=new System.Windows.Interop.WindowInteropHelper(this).Handle;
        var screens=OverlayDisplay.WorkAreasPixels();
        foreach(var screen in screens){
            ShowHome();native!.BeginInteraction();fittingDisplay=true;
            try{OverlayDisplay.MoveToPixels(handle,screen.Left+32,screen.Top+32);}finally{fittingDisplay=false;native.EndInteraction();}
            await Dispatcher.InvokeAsync(UpdateLayout,DispatcherPriority.Loaded);
            SetDisplayBounds(440,650,Left,Top,CurrentWorkArea);Check("Déplacement vers écran "+screen.Left);
            var actual=OverlayDisplay.WindowBoundsPixels(handle);
            if(!screen.Contains(actual))throw new InvalidOperationException("Le changement d’écran est bloqué.");
            double anchor=Left;var work=CurrentWorkArea;OpenMarketPanel();Check("Marché agrandi vers la droite");
            double expected=Math.Clamp(anchor,work.Left,work.Right-Width);
            if(Math.Abs(Left-expected)>.5)throw new InvalidOperationException("Le marché ne garde pas son ancrage gauche.");
            if(screens.Length>1){
                var destination=screens.First(s=>s!=screen);native.BeginInteraction();fittingDisplay=true;
                try{OverlayDisplay.MoveToPixels(handle,destination.Left+32,destination.Top+32);}finally{fittingDisplay=false;native.EndInteraction();}
                ShowHome();Check("Retour compact sur le nouvel écran");
                if(!destination.Contains(OverlayDisplay.WindowBoundsPixels(handle)))throw new InvalidOperationException("Retour sur l’ancien écran après déplacement du marché.");
            }else ShowHome();
        }
        checkedViews+=await RunAppearanceChecks();
        return new{Success=true,CheckedViews=checkedViews,AppearancePersonalization=true,ZoneReset=true,BannerLayout=true,CloseDefaultOff=true,SingleWindow=true,FormsInline=true,ConfirmationsInline=true,CatchNameConfirmation=true,CatchNameCancellation=true,GeometryRestored=true,SizePreferencePreserved=true,TransparencyPreserved=true,ImportedStockExcludedFromCatchHistory=true,InventoryVisualGuards=true,QuestAnnotationsIgnored=true,InventoryGrouped=true,InventoryExtendedSelection=true,SelectionActionsSynchronized=true,InventoryDarkRows=true,InventoryMarketPercent=true,HeaderInventoryValue=true,HeaderShortcuts=true,FishingShortcut=true,CompactActionBar=true,StatusAlignedNavigation=true,FixedNavigationWidth=true,AutomaticWikiSale=true,MultiLotSale=true,InventorySortPersistent=true,InventorySortArrows=true,DailyCatchValueExplained=true,MatchingCatalogueSize=true,LastFishOwned=true,CompactHome=true,AlignedHomeHeading=true,InventoryExpanded=true,PrivateFishPortrait=true,MarketThumbnails=true,MarketFishPortrait=true,MarketFiltersPreserved=true,MarketHeaderSorting=true,MarketSortPreserved=true,MarketChartRealPointsOnly=true,CurrentMonitorContained=true,RightwardExpansion=true,MonitorTransfers=true,MonitorCount=screens.Length};
    }
    private void VerifyInventoryLayout()
    {
        var bytes=new byte[1000*700*4];
        void Paint(int x,int y,byte r,byte g,byte b){int p=(y*1000+x)*4;bytes[p]=b;bytes[p+1]=g;bytes[p+2]=r;bytes[p+3]=255;}
        var layout=new InventoryLayout(526,92,1);Paint(201,274,255,140,0);Paint(851,582,240,230,200);
        for(int i=0;i<6;i++){var point=layout.Card(i);foreach(var (dx,dy) in new[]{(-28,-28),(28,-28),(-28,28),(28,28)})Paint(point.X+dx,point.Y+dy,248,240,220);}
        var known=model.Fish.Single(f=>f.Name=="Common Nase");
        var words=new[]{new InventoryWord("INVENTORY",452,78,148,28),new("Fish",200,262,40,20),new("COMMON",412,145,80,20),new("NASE",500,145,60,20),new("68",788,154,25,20),new("1",760,560,10,20),new("of",775,560,15,20),new("1",795,560,10,20)};
        var (reading,_)=InventoryVisualReader.Parse(new(bytes,1000,700),words,model.Fish);
        if(reading.Page!=1||reading.TotalPages!=1||reading.Slots!=6||reading.Selected!=new Core.InventoryStack(known.Id,Core.Variant.Normal,68))throw new InvalidOperationException("Lecture visuelle synthétique invalide.");
        foreach(string npc in new[]{"(Herb)","(Bluegill)","(Shiny)"}){
            var withQuest=words.Append(new InventoryWord(npc,572,145,110,20)).ToArray();
            var quest=InventoryVisualReader.Parse(new(bytes,1000,700),withQuest,model.Fish).Screen;
            if(quest.Selected!=new Core.InventoryStack(known.Id,Core.Variant.Normal,68))throw new InvalidOperationException("Une annotation PNJ modifie l’espèce, la quantité ou la variante.");
        }
        var shinyQuest=words.Append(new InventoryWord("Shiny",405,180,60,20)).Append(new InventoryWord("(Herb)",572,145,110,20)).ToArray();
        if(InventoryVisualReader.Parse(new(bytes,1000,700),shinyQuest,model.Fish).Screen.Selected!=new Core.InventoryStack(known.Id,Core.Variant.Shiny,68))throw new InvalidOperationException("La vraie variante Shiny hors parenthèses a été perdue.");
        Paint(201,274,0,0,0);bool rejected=false;try{InventoryVisualReader.Parse(new(bytes,1000,700),words,model.Fish);}catch(InvalidOperationException){rejected=true;}
        if(!rejected)throw new InvalidOperationException("Un onglet non Fish a été accepté.");
    }
}


