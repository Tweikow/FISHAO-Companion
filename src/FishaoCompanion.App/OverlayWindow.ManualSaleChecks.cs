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
