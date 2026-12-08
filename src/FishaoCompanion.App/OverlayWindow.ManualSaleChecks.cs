using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using FishaoCompanion.Core;

namespace FishaoCompanion.App;

public partial class OverlayWindow
{
    internal async Task<object> RunManualSaleUiChecks(string screenshot)
    {
        await Dispatcher.InvokeAsync(()=>{},System.Windows.Threading.DispatcherPriority.ApplicationIdle);
        var checks=new List<string>();
        void Check(string name,bool valid){if(!valid)throw new InvalidOperationException(name);checks.Add(name);}
        var fish=model.Fish.Single(f=>f.Name=="Blackfin Dartfish");var now=DateTimeOffset.UtcNow;
        model.StartSession();
        for(int i=0;i<3;i++){var item=new Catch("sale-ui-"+i,model.CurrentSession!.Id,fish.Id,Variant.Normal,10,"Non observée","Non observé",now,12,0,null);model.Store.AddCatch(item,new("attempt-ui-"+i,item.SessionId,item.Area,item.Bait,true,0,0,0,now,item.Id));}
        model.Reload();RefreshState();
        var view=new InventoryView(this,model);OpenPage("Inventaire",view,false,1050);
        await Dispatcher.InvokeAsync(()=>{},System.Windows.Threading.DispatcherPriority.ApplicationIdle);
        Check("Stock initial affiché",view.VisibleSortedRows.Sum(r=>r.Quantity)==3);
        var observation=new ObservedManualSale("ui-observation",fish.Id,Variant.Normal,2,12,now);
        Check("Premier plan perdu : aucune vente appliquée",!ApplyObservedManualSale(observation,()=>false)&&model.Inventory.Length==3&&model.Sales.Length==0);
        // A separate test surface owns activation; the inventory remains visible/loaded.
        var other=new Window{Title="Surface factice du test de vente",Width=200,Height=100,ShowInTaskbar=false,WindowStartupLocation=WindowStartupLocation.Manual,Left=Left+Width+10,Top=Top};
        try{
            other.Show();other.Activate();await Dispatcher.InvokeAsync(()=>{},System.Windows.Threading.DispatcherPriority.ApplicationIdle);
            Check("Inventaire visible pendant que l’overlay est inactif",view.IsLoaded&&view.IsVisible&&!IsActive);
            Check("Vente du service appliquée sur le Dispatcher",await Task.Run(()=>Dispatcher.Invoke(()=>ApplyObservedManualSale(observation,()=>true))));
            Check("Inventaire inactif actualisé sans réactivation",!IsActive&&view.VisibleSortedRows.Sum(r=>r.Quantity)==1);
        }finally{other.Close();Activate();}
        Check("Inventaire visible immédiatement actualisé",view.VisibleSortedRows.Sum(r=>r.Quantity)==1);
        Check("Montant unitaire multiplié par quantité finale",model.Sales.Sum(s=>s.Revenue)==24);
        Check("Historique de captures préservé",model.Catches.Length==3);
        Check("Double enregistrement refusé",!model.Store.RecordObservedSale(observation));
        IEnumerable<DependencyObject> Descendants(DependencyObject node){for(int i=0;i<VisualTreeHelper.GetChildrenCount(node);i++){var child=VisualTreeHelper.GetChild(node,i);yield return child;foreach(var nested in Descendants(child))yield return nested;}}
        Descendants(view).OfType<System.Windows.Controls.Expander>().Single(x=>x.Header?.ToString()=="Gestion du stock et historique").IsExpanded=true;
        await Dispatcher.InvokeAsync(()=>{},System.Windows.Threading.DispatcherPriority.ApplicationIdle);
        Check("Correction de vente disponible",Descendants(view).OfType<System.Windows.Controls.Button>().Any(b=>b.Content?.ToString()=="Corriger la dernière vente détectée"));
        UpdateLayout();var render=new RenderTargetBitmap((int)ActualWidth,(int)ActualHeight,96,96,PixelFormats.Pbgra32);render.Render(this);var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(render));using(var stream=File.Create(screenshot))png.Save(stream);
        foreach(bool accept in new[]{false,true}){
            UpdateLayout();
            Exception? dialogError=null;
            var correction=Descendants(view).OfType<System.Windows.Controls.Button>().Single(b=>b.Content?.ToString()=="Corriger la dernière vente détectée");
            _=Dispatcher.BeginInvoke(()=>{
                try{
                    Check("Confirmation intégrée à l’overlay",dialogs.Count==1);
                    var body=(System.Windows.Controls.StackPanel)((System.Windows.Controls.ScrollViewer)PageHost.Content).Content;
                    body.Children.OfType<System.Windows.Controls.Button>().Single(b=>b.Content?.ToString()==(accept?"Confirmer":"Annuler")).RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Button.ClickEvent));
                }catch(Exception ex){dialogError=ex;if(dialogs.Count>0)dialogs[^1].Close();}
            });
            correction.RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Button.ClickEvent));
            if(dialogError!=null)throw dialogError;
            Check(accept?"Correction confirmée restaure deux poissons":"Correction annulée préserve le stock",model.Inventory.Length==(accept?3:1));
        }
        Check("Inventaire rafraîchi après correction",view.VisibleSortedRows.Sum(r=>r.Quantity)==3);
        Check("Historique conservé après correction",model.Catches.Length==3&&model.Sales.Length==0);
        var review=observation with{Id=Guid.NewGuid().ToString("N"),Quantity=1};
        string archive=Path.Combine(model.Store.Root,"sale-review");var sample=new CapturedPixels(Enumerable.Repeat((byte)255,64*64*4).ToArray(),64,64);
        string? proof=ManualSaleEvidence.Save(archive,review.Id,sample);
        Check("Image ambiguë conservée dans le profil isolé",proof!=null&&File.Exists(proof));
        Check("Identité de fichier hors archive refusée",ManualSaleEvidence.Save(archive,"../escape",sample)==null);
        Check("Même image archivée une seule fois",ManualSaleEvidence.Save(archive,review.Id,sample)==proof&&Directory.GetFiles(archive).Length==1);
        model.Store.SaveUnresolvedSale(new(review,"Réussite non confirmée dans le diagnostic","Confirmation factice · Blackfin Dartfish","Blackfin Dartfish",proof));
        Exception? reviewError=null;
        _=Dispatcher.BeginInvoke(()=>{
            try{
                Check("Revue des ventes intégrée",dialogs.Count==1);
                UpdateLayout();
                Check("Confirmation reconnue visible dans la revue",Descendants(PageHost).OfType<System.Windows.Controls.TextBlock>().Any(t=>t.Text.Contains("Confirmation factice")));
                Check("Image privée visible dans la revue",Descendants(PageHost).OfType<System.Windows.Controls.Image>().Any(i=>i.Source!=null));
                SaveInventoryScreenshot(Path.ChangeExtension(screenshot,null)+"-review.png");
                Descendants(PageHost).OfType<System.Windows.Controls.TextBox>().Single().Text="2";
                _=Dispatcher.BeginInvoke(()=>{
                    try{UpdateLayout();Check("Confirmation de revue intégrée",dialogs.Count==2);Descendants(PageHost).OfType<System.Windows.Controls.Button>().Single(b=>b.Content?.ToString()=="Confirmer").RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Button.ClickEvent));}
                    catch(Exception ex){reviewError=ex;if(dialogs.Count>1)dialogs[^1].Close();}
                });
                Descendants(PageHost).OfType<System.Windows.Controls.Button>().Single(b=>b.Content?.ToString()=="Confirmer la vente").RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Button.ClickEvent));
                if(reviewError!=null)throw reviewError;
                Check("Quantité corrigée explicitement : exactement deux poissons",model.Inventory.Length==1&&model.Store.UnresolvedSales().Length==0);
                Check("Revue répétée ne retire aucun autre poisson",!model.Store.RecordObservedSale(review)&&model.Inventory.Length==1);
                UpdateLayout();Descendants(PageHost).OfType<System.Windows.Controls.Button>().Single(b=>b.Content?.ToString()=="Fermer").RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Button.ClickEvent));
            }catch(Exception ex){reviewError=ex;while(dialogs.Count>0)dialogs[^1].Close();}
        });
        Descendants(view).OfType<System.Windows.Controls.Button>().Single(b=>b.Content?.ToString()=="Ventes à vérifier").RaiseEvent(new RoutedEventArgs(System.Windows.Controls.Button.ClickEvent));
        if(reviewError!=null)throw reviewError;
        model.Store.UndoObservedSale();model.Reload();Check("Correction après revue restaure le stock",model.Inventory.Length==3&&model.Sales.Length==0);
        ShowHome();Check("Total accueil actualisé",InventoryValue.Text==$"{model.Inventory.Sum(c=>model.Latest(c.FishId,c.Variant)?.Value??0):N0} FB");
        OpenTools("Statistiques");await Dispatcher.InvokeAsync(()=>{},System.Windows.Threading.DispatcherPriority.ApplicationIdle);
        model.Store.RecordObservedSale(observation with{Id="ui-unknown-revenue",Quantity=1,UnitPrice=null});model.Reload();UpdateLayout();
        Check("Statistiques signalent immédiatement le montant inconnu",Descendants(tools!).OfType<System.Windows.Controls.TextBlock>().Any(t=>t.Text.Contains("montant inconnu")));
        model.Store.UndoObservedSale();model.Reload();UpdateLayout();
        Check("Statistiques actualisées après correction",!Descendants(tools!).OfType<System.Windows.Controls.TextBlock>().Any(t=>t.Text.Contains("montant inconnu")));
        using(var observer=new ManualSaleClickObserver((_,_,_,_)=>{})){long before=observer.Epoch;observer.Invalidate();Check("Observateur natif installé et invalidation vérifiée",observer.Epoch>before);}
        return new{Checks=checks,Count=checks.Count,Isolated=true,RealSalePerformed=false};
    }
}
