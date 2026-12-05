using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using FishaoCompanion.Core;
using FishaoCompanion.Infrastructure;
using static FishaoCompanion.App.Ui;

namespace FishaoCompanion.App;
internal sealed partial class StatisticsView
{
    private static string DateText(DateTimeOffset utc)=>utc.ToLocalTime().ToString("yyyy-MM-dd HH:mm:ss");
    private static DateTimeOffset ParseDate(string text){if(!DateTime.TryParseExact(text,["yyyy-MM-dd HH:mm:ss","yyyy-MM-dd HH:mm"],CultureInfo.InvariantCulture,DateTimeStyles.None,out var date))throw new ArgumentException("Date attendue : yyyy-MM-dd HH:mm[:ss].");return new DateTimeOffset(DateTime.SpecifyKind(date,DateTimeKind.Local));}
    private void SessionEditor(FishingSessionInfo info)
    {
        var name=Input(info.Name);var start=Input(DateText(info.Session.Start));var end=Input(info.Session.End is {} until?DateText(until):"");var equipment=Input(info.Equipment??"");
        var panel=Column(Text("Les captures et événements d’origine sont conservés. Une correction de bornes ne peut pas exclure leurs dates.",12,"#A8B9CA"),Text("Nom"),name,Text("Début local · yyyy-MM-dd HH:mm:ss"),start,Text("Fin locale · vide = en cours"),end,Text("Matériel connu · vide = inconnu"),equipment);
        var intervals=info.Intervals.ToList();var table=Table(intervals.Select(x=>new{Source=x,Start=DateText(x.Start),End=DateText(x.End),Kind=IntervalLabel(x.Kind)}).ToArray(),("Début","Start",165),("Fin","End",165),("Type","Kind",0));table.Height=170;InventoryLedgerView.ConfigureTable(table);panel.Children.Add(Text("Intervalles documentés",17,bold:true));panel.Children.Add(table);
        var intervalStart=Input(DateText(info.Session.Start));var intervalEnd=Input(DateText(info.Session.End??DateTimeOffset.Now));var kind=Select(["Actif déclaré","Actif estimé","Interruption","Non observable"]);var zone=Input();var bait=Input();
        panel.Children.Add(Row(Text("Du",11),intervalStart,Text("au",11),intervalEnd,kind));panel.Children.Add(Row(Text("Zone / appât, si connus",11),zone,bait));
        var dialog=Dialog(owner,"Corriger une session",panel,760);
        void Rebind()=>table.ItemsSource=intervals.Select(x=>new{Source=x,Start=DateText(x.Start),End=DateText(x.End),Kind=IntervalLabel(x.Kind)}).ToArray();
        panel.Children.Add(Row(Button("Ajouter l’intervalle",()=>Run(()=>{var from=ParseDate(intervalStart.Text);var until=ParseDate(intervalEnd.Text);if(until<=from)throw new ArgumentException("La fin doit suivre le début.");intervals.Add(new(from,until,new[]{"Declared","Estimated","Break","Unobservable"}[kind.SelectedIndex],string.IsNullOrWhiteSpace(zone.Text)?null:zone.Text.Trim(),string.IsNullOrWhiteSpace(bait.Text)?null:bait.Text.Trim(),"Déclaration utilisateur"));Rebind();})),Button("Retirer l’intervalle sélectionné",()=>{if(table.SelectedItem is {} item&&item.GetType().GetProperty("Source")?.GetValue(item) is FishingInterval selected){intervals.Remove(selected);Rebind();}})));
        panel.Children.Add(Text("Une saisie manuelle n’est pas requalifiée en durée observée. Le temps non documenté reste inconnu.",12,"#FFD873"));
        panel.Children.Add(Row(Button("Enregistrer la correction",()=>Run(()=>{var updated=info with{Name=name.Text.Trim(),Session=info.Session with{Start=start.Text==DateText(info.Session.Start)?info.Session.Start:ParseDate(start.Text),End=string.IsNullOrWhiteSpace(end.Text)?null:info.Session.End is {} previous&&end.Text==DateText(previous)?previous:ParseDate(end.Text)},Equipment=string.IsNullOrWhiteSpace(equipment.Text)?null:equipment.Text.Trim(),Intervals=intervals.OrderBy(x=>x.Start).ToArray()};model.Store.EditFishingSession(updated,info.Revision);model.Reload();dialog.Close();}),true),Button("Annuler",dialog.Close)));dialog.ShowDialog();
    }
    private static string IntervalLabel(string kind)=>kind switch{"Observed"=>"Observé avec preuve","Estimated"=>"Estimé","Declared"=>"Déclaré","Break"=>"Interruption",_=>"Non observable"};
    private void MergeSelected()
    {
        var selected=SessionsTable?.SelectedItems.Cast<SessionRow>().Select(x=>x.Source).ToArray()??[];if(selected.Length<2){Ui.Message(owner,"Choisissez au moins deux sessions avec Ctrl + clic.","Fusionner");return;}var name=Input("Sessions réunies");var panel=Column(Text(string.Join("\n",selected.Select(x=>x.Name))),Text("Nom de la session réunie"),name,Text("Les associations seront corrigées, les sessions d’origine archivées dans l’historique. Aucun poisson ni montant dupliqué.",12,"#A8B9CA"));var dialog=Dialog(owner,"Fusionner les sessions",panel,620);panel.Children.Add(Row(Button("Fusionner",()=>Run(()=>{model.Store.MergeFishingSessions(selected.Select(x=>x.Session.Id).ToArray(),name.Text.Trim());model.Reload();dialog.Close();}),true),Button("Annuler",dialog.Close)));dialog.ShowDialog();
    }
    private void SplitSelected()
    {
        if(SelectedSession() is not {} info)return;var at=Input(DateText(info.Session.Start.AddMinutes(1)));var panel=Column(Text(info.Name,18,bold:true),Text("Instant de séparation local · yyyy-MM-dd HH:mm:ss"),at,Text("Les événements avant cet instant vont dans la première session ; ceux à cet instant et après vont dans la seconde. Les transactions manuelles sont affectées selon leur date ; vérifiez leurs allocations après séparation.",12,"#A8B9CA"));var dialog=Dialog(owner,"Séparer une session",panel,650);panel.Children.Add(Row(Button("Séparer",()=>Run(()=>{model.Store.SplitFishingSession(info.Session.Id,ParseDate(at.Text));model.Reload();dialog.Close();}),true),Button("Annuler",dialog.Close)));dialog.ShowDialog();
    }
    private ComboBox SessionChoiceBox(string? selected=null)
    {
        var box=new ComboBox{DisplayMemberPath="Name",ItemsSource=new[]{new SessionChoice(null,"Non associée")}.Concat(model.Statistics.Data.Sessions.Where(x=>!x.Archived&&x.Kind!="InventoryImport").Select(x=>new SessionChoice(x.Session.Id,x.Name))).ToArray()};box.SelectedItem=box.Items.Cast<SessionChoice>().FirstOrDefault(x=>x.Id==selected)??box.Items[0];return box;
    }
    private void FinancialEditor()
    {
        string id=Guid.NewGuid().ToString("N");var date=Input(DateText(DateTimeOffset.UtcNow));var currency=Select(["FB","FC"]);var direction=Select(["Dépense","Revenu"]);string[] categories=["Bait","Rod","Energy","Access","Sale","Reward","Other"];var category=Select(categories.Select(CategoryLabel));var amount=Input();var session=SessionChoiceBox();var description=Input();
        var panel=Column(Text("Transaction saisie manuellement · aucune dépense déduite des conseils Farm.",12,"#64DED4"),Text("Date locale · yyyy-MM-dd HH:mm:ss"),date,Row(currency,direction,category),Text("Montant entier · laisser vide si inconnu"),amount,Text("Session facultative"),session,Text("Description / justificatif"),description);var dialog=Dialog(owner,"Ajouter une transaction",panel,620);
        panel.Children.Add(Row(Button("Enregistrer",()=>Run(()=>{long? value=string.IsNullOrWhiteSpace(amount.Text)?null:Integer(amount.Text,"Montant");var input=new Store.ManualFinancialInput(id,ParseDate(date.Text),currency.SelectedItem!.ToString()!,direction.SelectedIndex==0?"Out":"In",categories[category.SelectedIndex],value,(session.SelectedItem as SessionChoice)?.Id,description.Text.Trim());model.Store.RecordManualFinancial(input);model.Reload();dialog.Close();}),true),Button("Annuler",dialog.Close)));dialog.ShowDialog();
    }
    private void ReverseSelected()
    {
        if(TransactionsTable?.SelectedItem is not TransactionRow row)return;if(Ui.Message(owner,"Ajouter une contre-écriture de ce montant ? Le stock et la transaction d’origine seront conservés. Pour corriger le montant, ajoutez ensuite une nouvelle transaction explicite.","Correction financière",MessageBoxButton.YesNo)!=MessageBoxResult.Yes)return;Run(()=>{model.Store.ReverseFinancial(row.Source.Id);model.Reload();});
    }
    private void AllocateSelected()
    {
        if(TransactionsTable?.SelectedItem is not TransactionRow row)return;var session=SessionChoiceBox();var amount=Input(row.Source.Amount?.ToString()??"");var panel=Column(Text("Affecter une partie du montant connu à une session. Les autres allocations restent conservées ; le total ne peut pas dépasser le montant de la transaction.",12,"#A8B9CA"),session,amount);var dialog=Dialog(owner,"Allocation d’une transaction",panel,620);
        panel.Children.Add(Row(Button("Enregistrer l’allocation",()=>Run(()=>{if((session.SelectedItem as SessionChoice)?.Id is not {} id)throw new ArgumentException("Choisissez une session.");var existing=row.Source.Allocations??[];model.Store.AllocateFinancial(row.Source.Id,existing.Where(x=>x.SessionId!=id).Append(new(id,Integer(amount.Text,"Allocation"))).ToArray());model.Reload();dialog.Close();}),true),Button("Annuler",dialog.Close)));dialog.ShowDialog();
    }
    private void TransactionDetails()
    {
        if(TransactionsTable?.SelectedItem is not TransactionRow row)return;var entry=row.Source;var panel=Column(Text($"{row.Direction} · {row.Amount} {row.Currency}",22,"#FFD873",true),Text($"{row.Date} · {row.Category}\nProvenance : {row.Origin}\n{row.Description}"),Text($"Transaction : {entry.Id}\nÉvénement : {entry.EventId}\nContre-écriture de : {entry.ReversesId??"—"}\nSession d’origine : {entry.SessionId??"Non associée"}",12,"#A8B9CA"));foreach(var allocation in entry.Allocations??[])panel.Children.Add(Text($"{model.Statistics.Data.Sessions.FirstOrDefault(x=>x.Session.Id==allocation.SessionId)?.Name??allocation.SessionId} : {allocation.Amount:N0} {entry.Currency}"));var dialog=Dialog(owner,"Détail financier",panel,680);panel.Children.Add(Button("Fermer",dialog.Close));dialog.ShowDialog();
    }
}
