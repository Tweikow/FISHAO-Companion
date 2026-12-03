using System.Windows;
using FishaoCompanion.Core;

namespace FishaoCompanion.App;

public partial class OverlayWindow
{
    private async Task CheckMonitorPresentation(Action<bool,string> check,Func<Task> settle)
    {
        var original=CaptureCustomPreset("Avant vérification écrans");
        var widgets=customDashboard.Layout;var presets=CustomPresets;
        var handle=new System.Windows.Interop.WindowInteropHelper(this).Handle;
        foreach(var size in new[]{new[]{320d,430d},new[]{650d,120d}}){
            SetDisplayBounds(size[0],size[1],Left,Top);PersistViewGeometry();
            foreach(bool pageOpen in new[]{false,true})foreach(var screen in OverlayDisplay.WorkAreasPixels().Reverse()){
                // Force the transition path even on a single-monitor test machine,
                // and plant a conflicting saved destination size to catch reloading it.
                string destination=FormattableString.Invariant($"{screen.Width/OverlayDisplay.Scale(handle):0}x{screen.Height/OverlayDisplay.Scale(handle):0}");
                model.Store.Set("overlay-home-v4-"+destination+"-custom",new[]{size[1],size[0],screen.Left,screen.Top});
                if(pageOpen)OpenMarketPanel();
                displayProfile="previous-display-test";
                native!.BeginInteraction();fittingDisplay=true;
                try{OverlayDisplay.MoveToPixels(handle,screen.Left+24,screen.Top+24);}finally{fittingDisplay=false;native.EndInteraction();}
                await settle();if(pageOpen){ShowHome();await settle();}
                check(CustomHome&&Math.Abs(Width-size[0])<1&&Math.Abs(Height-size[1])<1,$"Changement d’écran rétablit une ancienne taille : {Width} × {Height}, attendu {size[0]} × {size[1]}.");
                check(customDashboard.Layout.SequenceEqual(widgets),"Changement d’écran modifie les blocs/styles.");
                check(CustomPresets.Select(p=>p.Name).SequenceEqual(presets.Select(p=>p.Name)),"Changement d’écran modifie les presets.");
                check(screen.Contains(OverlayDisplay.WindowBoundsPixels(handle)),"Présentation hors de l’écran d’arrivée.");
                OpenInventoryPanel();ShowHome();await settle();check(Math.Abs(Width-size[0])<1&&Math.Abs(Height-size[1])<1,"Retour à l’accueil après déplacement perd la présentation.");
            }
        }
        LoadCustomPreset(original);await settle();
    }
}
