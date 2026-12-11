using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using FishaoCompanion.Core;
using static FishaoCompanion.App.Ui;

namespace FishaoCompanion.App;
internal sealed record FishNameChoice(Fish Fish,Variant Variant,int? Quantity=null);

// Shared by inventory synchronization and automatic catches, inside the same overlay.
internal static class FishNameConfirmation
{
    internal static FishNameChoice? Show(DependencyObject owner,Workspace model,ImageSource screenshot,string title,string prompt,string context,string evidence,string[] headers,IEnumerable<Fish> suggestions,CancellationToken token,bool chooseVariant=false,Variant variant=Variant.Normal,bool rememberChoice=true,string? memoryMessage=null,bool confirmInventory=false,int? inventoryQuantity=null,InventoryStack[]? alreadyRead=null)
    {
        token.ThrowIfCancellationRequested();
        var image=new Image{Source=screenshot,MaxHeight=215,Stretch=Stretch.Uniform,Margin=new Thickness(0,0,0,12)};
        var query=Input();var choices=Table(Array.Empty<Fish>(),("Poisson","Name",0));choices.Height=210;
        var suggested=suggestions.Select(f=>f.Id).ToHashSet();
        void FilterNames(){choices.ItemsSource=model.Fish.Where(f=>string.IsNullOrWhiteSpace(query.Text)||Search.Normalize(f.Name).Contains(Search.Normalize(query.Text))).OrderByDescending(f=>suggested.Contains(f.Id)).ThenBy(f=>f.Name).ToArray();}
        query.TextChanged+=(_,_)=>FilterNames();FilterNames();FishNameChoice? chosen=null;
        var details=new Expander{Header="Détails de la lecture",Margin=new Thickness(0,0,0,8),Content=Column(Text(evidence,12),Text("Texte lu : "+string.Join(" / ",headers),12,"#A8B9CA"))};
        var body=Column(Text(prompt,14),image,details,Text(memoryMessage??(rememberChoice?"Ce choix sera retenu pour les prochaines lectures de ce poisson.":"Ce choix est utilisé uniquement pour cette fiche du scan."),12,"#64DED4"),Text(context,12,"#A8B9CA"));
        var shiny=new CheckBox{Content="Poisson Shiny",IsChecked=variant==Variant.Shiny};if(chooseVariant||confirmInventory)body.Children.Add(shiny);
        var quantity=Input();quantity.Text=inventoryQuantity?.ToString(System.Globalization.CultureInfo.InvariantCulture)??"";
        var issue=Text("",12,"#FFD873");
        if(confirmInventory){body.Children.Add(Text("Quantité réelle (1 à 100 000)",12));body.Children.Add(quantity);body.Children.Add(issue);}
        body.Children.Add(Text("Rechercher le poisson",12));body.Children.Add(query);body.Children.Add(choices);
        var dialog=Ui.Dialog(owner,title,body,760);
        Variant SelectedVariant()=>chooseVariant||confirmInventory?(shiny.IsChecked==true?Variant.Shiny:Variant.Normal):variant;
        InventoryStack? ValidStack()=>choices.SelectedItem is Fish f&&InventoryScanRecovery.TryQuantity(quantity.Text,out int count)&&InventoryScanRecovery.IsValid(new(f.Id,SelectedVariant(),count),alreadyRead??[],model.Fish)?new(f.Id,SelectedVariant(),count):null;
        var accept=Button(chooseVariant?"Confirmer et enregistrer":"Confirmer et continuer",()=>{
            if(choices.SelectedItem is Fish fish){
                var stack=confirmInventory?ValidStack():null;
                if(confirmInventory&&stack==null)return;
                chosen=new(fish,SelectedVariant(),stack?.Quantity);dialog.DialogResult=true;
            }
        },true);accept.IsEnabled=false;
        void UpdateAccept(){
            accept.IsEnabled=choices.SelectedItem is Fish&&(!confirmInventory||ValidStack()!=null);
            if(confirmInventory)issue.Text=choices.SelectedItem is Fish&&!accept.IsEnabled?"Quantité invalide ou espèce/variante déjà lue. Vérifiez la fiche.":"";
        }
        choices.SelectionChanged+=(_,_)=>UpdateAccept();quantity.TextChanged+=(_,_)=>UpdateAccept();shiny.Checked+=(_,_)=>UpdateAccept();shiny.Unchecked+=(_,_)=>UpdateAccept();
        body.Children.Add(Row(accept,Button(chooseVariant?"Ignorer cette prise":"Annuler la synchronisation",()=>dialog.Close())));
        using var registration=token.Register(()=>owner.Dispatcher.BeginInvoke(()=>dialog.Close()));
        Ui.OwnerWindow(owner)?.Activate();dialog.ShowDialog();return chosen;
    }
}
