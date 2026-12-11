using System.Windows;
using System.Windows.Controls;
using FishaoCompanion.Core;
using FishaoCompanion.Infrastructure;
using static FishaoCompanion.App.Ui;

namespace FishaoCompanion.App;

internal sealed class InventoryLedgerView:UserControl
{
    internal sealed record RowItem(Store.MovementRow Source,string Date,string Fish,string Variant,string Type,string Quantity,string Origin,string Amount){public System.Windows.Media.Brush QuantityColor=>Color(Source.Delta>0?"#72DEB6":"#FF7F89");}
    internal DataGrid JournalTable {get;}
    internal DataGrid SyncTable {get;}
    internal DataGrid SyncDetails {get;}
    internal ComboBox Period {get;}=Select(["Tout","Aujourd’hui","7 jours","30 jours"]);
    internal ComboBox VariantFilter {get;}=Select(["Toutes variantes","Normal","Shiny"]);
    internal ComboBox KindFilter {get;}=Select(["Tous mouvements","Captures et ajouts","Anciennes ventes","Retraits manuels","Synchronisations","Annulations","Stock initial"]);
    internal TextBox FishFilter {get;}=Input();
    private readonly OverlayWindow owner;
    private readonly Workspace model;
    internal InventoryLedgerView(OverlayWindow owner,Workspace model)
    {
        this.owner=owner;this.model=model;
        JournalTable=Table(Array.Empty<RowItem>(),("Date","Date",130),("Poisson","Fish",0),("Variante","Variant",90),("Mouvement","Type",140),("Qté","Quantity",55),("Origine","Origin",140),("Montant réel","Amount",110));JournalTable.Height=290;ConfigureTable(JournalTable);
        var quantityStyle=new Style(typeof(TextBlock));quantityStyle.Setters.Add(new Setter(TextBlock.ForegroundProperty,new System.Windows.Data.Binding("QuantityColor")));((DataGridTextColumn)JournalTable.Columns[4]).ElementStyle=quantityStyle;
        SyncTable=Table(Array.Empty<object>(),("Date","Date",135),("Couverture","Coverage",115),("État","Status",100),("Pages","Pages",75),("Écarts","Differences",75));SyncTable.Height=130;ConfigureTable(SyncTable);
        SyncDetails=Table(Array.Empty<object>(),("Poisson","Fish",0),("Variante","Variant",90),("Avant","Before",75),("Jeu observé","Observed",110),("Écart appliqué","Delta",125));SyncDetails.Height=130;ConfigureTable(SyncDetails);
        SyncTable.SelectionChanged+=(_,_)=>{if(SyncTable.SelectedItem is {} selected&&selected.GetType().GetProperty("Source")?.GetValue(selected) is Store.SyncHistoryRow sync)SyncDetails.ItemsSource=model.Store.SynchronizationDifferences(sync.Id).Select(x=>new{Fish=model.Name(x.FishId),Variant=x.Variant.ToString(),x.Before,x.Observed,Delta=x.Delta.ToString("+0;-0;0")}).ToArray();};
        var root=Column(Text("Journal de l’inventaire",23,bold:true),Text("Les corrections de stock ne sont pas des ventes. Les événements d’origine restent conservés.",12,"#A8B9CA"));
        if(!model.Store.HasJournal)root.Children.Add(Card(Text("Profil v1 conservé",18,bold:true),Text("Les mouvements et synchronisations sont enregistrés depuis la 1.0.71. Les ventes anciennes restent consultables. Aucun mouvement antérieur non documenté n’est reconstitué. Après une vente en jeu, synchronisez le stock. Aucune migration automatique.")));
        var compensateButton=Button("Annuler par compensation",Compensate);compensateButton.IsEnabled=model.Store.HasJournal;
        root.Children.Add(Card(Row(Period,VariantFilter,KindFilter),Text("Rechercher un poisson",11,"#A8B9CA"),FishFilter,JournalTable,Row(Button("Ouvrir la fiche Marché",OpenMarket),compensateButton)));
        var undoSyncButton=Button("Annuler la synchronisation sélectionnée",UndoSync);undoSyncButton.IsEnabled=model.Store.HasJournal;
        root.Children.Add(Card(Text("Historique des synchronisations",18,bold:true),SyncTable,SyncDetails,Text("Sélectionnez une synchronisation pour consulter ses écarts. Les mouvements postérieurs restent conservés.",11,"#A8B9CA"),undoSyncButton));
        root.Children.Add(Button("Retour à l’inventaire",()=>owner.OpenPage("Inventaire",new InventoryView(owner,model),false,1000,900)));
        Content=new ScrollViewer{Content=root,VerticalScrollBarVisibility=ScrollBarVisibility.Auto};
        Period.SelectionChanged+=(_,_)=>Refresh();VariantFilter.SelectionChanged+=(_,_)=>Refresh();KindFilter.SelectionChanged+=(_,_)=>Refresh();FishFilter.TextChanged+=(_,_)=>Refresh();Refresh();
    }
    internal static void ConfigureTable(DataGrid table)
    {
        table.Resources[SystemColors.HighlightBrushKey]=Color("#173139");table.Resources[SystemColors.InactiveSelectionHighlightBrushKey]=Color("#173139");table.Resources[SystemColors.HighlightTextBrushKey]=Color("#EDF3FA");table.Resources[SystemColors.InactiveSelectionHighlightTextBrushKey]=Color("#EDF3FA");
        foreach(var column in table.Columns)column.MinWidth=column.Width.IsAbsolute?column.Width.Value:130;
    }
    internal static string Label(string kind)=>kind switch{"Catch"=>"Capture / ajout","Sale"=>"Vente","Removal"=>"Retrait manuel","Sync"=>"Synchronisation","Compensation"=>"Annulation","OpeningBalance"=>"Stock initial",_=>kind};
    internal void Refresh()
    {
        DateTimeOffset? since=Period.SelectedIndex switch{1=>new DateTimeOffset(DateTime.Today),2=>DateTimeOffset.Now.AddDays(-7),3=>DateTimeOffset.Now.AddDays(-30),_=>null};
        Variant? variant=VariantFilter.SelectedIndex switch{1=>Variant.Normal,2=>Variant.Shiny,_=>null};string? kind=KindFilter.SelectedIndex>0?new[]{"Catch","Sale","Removal","Sync","Compensation","OpeningBalance"}[KindFilter.SelectedIndex-1]:null;
        JournalTable.ItemsSource=(model.Store.HasJournal?model.Store.Movements(since,variant:variant,kind:kind):model.Store.LegacyStockMovements(since,variant,kind)).Where(x=>Search.Normalize(model.Name(x.FishId)).Contains(Search.Normalize(FishFilter.Text))).Select(x=>new RowItem(x,x.Utc.ToLocalTime().ToString("dd/MM/yyyy HH:mm"),model.Name(x.FishId),x.Variant.ToString(),Label(x.Kind),x.Delta.ToString("+0;-0;0"),x.Origin switch{"Visual"=>"Lecture du jeu","Manual"=>"Manuelle","Import"=>"Import v1","Legacy"=>"Historique","Sync"=>"Lecture inventaire",_=>x.Origin},x.Amount is {} amount?$"{amount:+0;-0;0} FB":x.Kind=="Sale"?"Inconnu":"—")).ToArray();
        SyncTable.ItemsSource=model.Store.Synchronizations().Select(x=>new{Source=x,Date=x.Utc.ToLocalTime().ToString("dd/MM/yyyy HH:mm"),Coverage=x.Coverage=="Complete"?"Complète":"Partielle",Status=x.Status=="Applied"?"Appliquée":x.Status=="Compensated"?"Annulée":x.Status,x.Pages,x.Differences}).ToArray();
    }
    private void OpenMarket(){if(JournalTable.SelectedItem is not RowItem row)return;var market=new MarketView(owner,model);owner.OpenPage("Marché",market,false,1000,900);market.OpenFish(row.Source.FishId,row.Source.Variant);}
    private void Compensate(){if(JournalTable.SelectedItem is RowItem row)Compensate(row.Source.EventId);}
    private void UndoSync(){if(SyncTable.SelectedItem is {} selected&&selected.GetType().GetProperty("Source")?.GetValue(selected) is Store.SyncHistoryRow row&&row.EventId!=null)Compensate(row.EventId);}
    private void Compensate(string id){if(Ui.Message(owner,"Annuler cet événement par un mouvement inverse ? Les autres captures et ventes sont conservées. Aucune action dans le jeu.","Annulation compensatoire",MessageBoxButton.YesNo)!=MessageBoxResult.Yes)return;try{model.Store.CompensateEvent(id);model.Reload();Refresh();}catch(Exception e){Ui.Message(owner,e.Message,"Annulation impossible");}}
}
