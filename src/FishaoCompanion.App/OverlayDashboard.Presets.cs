using System.Windows;
using System.Windows.Controls;
using FishaoCompanion.Core;

namespace FishaoCompanion.App;

internal sealed partial class OverlayDashboard
{
    internal ContextMenu CreateBlocksMenu()
    {
        var menu=new ContextMenu();
        foreach(var spec in layout){
            string id=spec.Id;var entry=new MenuItem{Header=Labels[id]};
            var toggle=new MenuItem{Header="Afficher",IsCheckable=true,IsChecked=spec.Visible};toggle.Click+=(_,_)=>Change(id,x=>x with{Visible=toggle.IsChecked});entry.Items.Add(toggle);
            Add(entry.Items,"Dimensions et style…",()=>EditProperties(id));
            Add(entry.Items,"Ramener dans le cadre",()=>Change(id,x=>x with{X=Math.Clamp(x.X,0,.8),Y=Math.Clamp(x.Y,0,.8),Width=Math.Min(x.Width,1),Height=Math.Min(x.Height,1)}));
            menu.Items.Add(entry);
        }
        return menu;
    }
    private static void Add(ItemCollection items,string label,Action action){var item=new MenuItem{Header=label};item.Click+=(_,_)=>action();items.Add(item);}
    internal ContextMenu CreatePresetsMenu()
    {
        var menu=new ContextMenu();
        Add(menu.Items,"Enregistrer cette disposition…",SavePresetDialog);
        var previous=new MenuItem{Header="Revenir à la disposition précédente",IsEnabled=owner.PreviousCustomPreset is not null};
        previous.Click+=(_,_)=>{if(owner.PreviousCustomPreset is {} preset)owner.LoadCustomPreset(preset);};menu.Items.Add(previous);
        menu.Items.Add(new Separator());
        foreach(var preset in owner.BuiltInCustomPresets)Add(menu.Items,preset.Name,()=>owner.LoadCustomPreset(preset));
        menu.Items.Add(new Separator());
        var saved=owner.CustomPresets;
        if(saved.Length==0)menu.Items.Add(new MenuItem{Header="Aucun preset enregistré",IsEnabled=false});
        foreach(var preset in saved){
            var entry=new MenuItem{Header=preset.Name,ToolTip=$"{preset.Width:0} × {preset.Height:0} · {preset.Widgets.Count(w=>w.Visible)} blocs"};
            Add(entry.Items,"Charger",()=>owner.LoadCustomPreset(preset));
            Add(entry.Items,"Remplacer par la disposition actuelle…",()=>{
                if(Ui.Message(owner,$"Remplacer le preset « {preset.Name} » ?","Presets",MessageBoxButton.YesNo)==MessageBoxResult.Yes)owner.SaveCustomPreset(preset.Name);
            });
            Add(entry.Items,"Supprimer…",()=>{
                if(Ui.Message(owner,$"Supprimer le preset « {preset.Name} » ? La disposition affichée est conservée.","Presets",MessageBoxButton.YesNo)==MessageBoxResult.Yes)owner.DeleteCustomPreset(preset.Name);
            });
            menu.Items.Add(entry);
        }
        return menu;
    }
    internal void SavePresetDialog()
    {
        var name=Ui.Input(owner.ActualWidth>owner.ActualHeight*2?"Ma bannière":"Mon panneau");name.MaxLength=64;
        var error=Ui.Text("",12,"#FF7F89");
        var body=Ui.Column(Ui.Text("Conserve la taille de l’overlay, les blocs, leurs positions, couleurs, polices et dimensions. Retrouve cette disposition dans Presets."),Ui.Text("Nom du preset"),name,error);
        var dialog=Ui.Dialog(owner,"Enregistrer un preset",body,480);
        body.Children.Add(Ui.Row(Ui.Button("Enregistrer",()=>{
            try{
                if(owner.CustomPresets.Any(p=>p.Name.Equals(name.Text.Trim(),StringComparison.OrdinalIgnoreCase))&&Ui.Message(owner,$"Remplacer le preset « {name.Text.Trim()} » ?","Presets",MessageBoxButton.YesNo)!=MessageBoxResult.Yes)return;
                owner.SaveCustomPreset(name.Text);dialog.Close();
            }catch(ArgumentException ex){error.Text=ex.Message;}
        },true),Ui.Button("Annuler",dialog.Close)));
        dialog.ShowDialog();
    }
}
