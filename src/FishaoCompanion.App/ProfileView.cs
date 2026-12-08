using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using FishaoCompanion.Core;
using static FishaoCompanion.App.Ui;
namespace FishaoCompanion.App;
internal sealed class ProfileView:UserControl
{
    private readonly OverlayWindow owner;private readonly Workspace model;private readonly StackPanel body=Column();
    internal ProfileView(OverlayWindow owner,Workspace model)
    {
        this.owner=owner;this.model=model;Content=new ScrollViewer{Content=body,VerticalScrollBarVisibility=ScrollBarVisibility.Auto};
        Loaded+=(_,_)=>{model.PropertyChanged+=Changed;Refresh();};Unloaded+=(_,_)=>model.PropertyChanged-=Changed;Refresh();
    }
    private void Changed(object? sender,PropertyChangedEventArgs e){if(e.PropertyName==nameof(Workspace.CurrentSession))Refresh();}
    private void Refresh()
    {
        body.Children.Clear();var now=DateTimeOffset.UtcNow;var level=model.Store.Get<LevelObservation?>("player-level-observation",null);
        double? percent=level?.Level==model.Profile.Level?level.Percent:PlayerProgress.Percent(model.Profile);
        body.Children.Add(Text("♙ Mon profil",22,bold:true));body.Children.Add(Text($"Niveau {model.Profile.Level}",16,"#FFD873",true));
        if(percent is {} p)body.Children.Add(new ProgressBar{Minimum=0,Maximum=100,Value=p,Height=7,Foreground=Color("#64DED4"),Margin=new Thickness(0,6,0,6)});
        body.Children.Add(Text(percent is {} x?$"{x:N0} % vers le niveau suivant":"Progression inconnue",12,"#A8B9CA"));body.Children.Add(Text(level==null?"Niveau non vérifié visuellement":$"Dernière vérification : {level.Utc.ToLocalTime():dd/MM/yyyy HH:mm}",11,"#A8B9CA"));
        var all=model.Statistics.Build(new());var today=model.Statistics.Build(new(From:new DateTimeOffset(DateTime.Today).ToUniversalTime()));var rows=InventoryItem.Build(model);var advised=rows.Where(x=>x.Recommendation.Recommended).ToArray();
        var metrics=new Grid();metrics.ColumnDefinitions.Add(new());metrics.ColumnDefinitions.Add(new());int index=0;
        void Metric(string title,string value,string color="#EDF3FA"){int row=index/2;if(row==metrics.RowDefinitions.Count)metrics.RowDefinitions.Add(new(){Height=GridLength.Auto});var card=Card(Text(title,11,"#A8B9CA"),Text(value,20,color,true));card.Padding=new Thickness(10);card.Margin=new Thickness(0,0,index%2==0?6:0,6);Grid.SetColumn(card,index%2);Grid.SetRow(card,row);metrics.Children.Add(card);index++;}
        Metric("Captures aujourd’hui",today.Catches.Length.ToString("N0"));Metric("Captures / heure observée",all.CapturesPerHour?.ToString("N1")??"Inconnu","#64DED4");
        Metric("Valeur totale du stock",$"{rows.Sum(x=>(decimal)(x.Price??0)):N0} FB"+(rows.Any(x=>x.Price==null)?" · partielle":""),"#FFD873");Metric("Ventes conseillées",$"{advised.Sum(x=>x.Recommendation.Value??0):N0} FB","#64DED4");body.Children.Add(metrics);
        var financialDetails=Column(Text($"Captures historiques tracées : {all.Catches.Length:N0}",12),Text("Temps actif observé : "+(all.ObservedSeconds is {} seconds?TimeSpan.FromSeconds(seconds).ToString(@"hh\:mm\:ss"):"Inconnu"),12),Text($"Flux net confirmé FB : {all.Fb.Net:N0}"+(all.Fb.Complete?"":" · partiel"),12),Text($"Flux net confirmé FC : {all.Fc.Net:N0}"+(all.Fc.Complete?"":" · partiel"),12),Text("Marge estimée : "+(all.EstimatedNet is {} net?$"{net:N0} FB":"Inconnue"),12,"#FFD873"));
        var progress=model.FishDex.Progress();var dex=Column(Text("▱ Ma collection FishDex",15,bold:true));
        void Dex(string title,int count,int total,FishDexVariantFilter variant,string color){dex.Children.Add(Button($"{title} · {count} / {total} · "+(total>0?$"{100d*count/total:N1} %":"Inconnu"),()=>{var view=new FishDexView(owner,model);view.SetVariantFilter(variant);owner.OpenPage("FishDex",view,false,1000,900);}));if(total>0)dex.Children.Add(new ProgressBar{Minimum=0,Maximum=total,Value=count,Height=6,Foreground=Color(color),Margin=new Thickness(0,0,0,8)});}
        Dex("Normal",progress.Normal,progress.NormalTotal,FishDexVariantFilter.Normal,"#64DED4");Dex("Shiny",progress.Shiny,progress.ShinyTotal,FishDexVariantFilter.Shiny,"#FFD873");dex.Children.Add(Text("Shiny : total des variantes documentées dans le référentiel.",10,"#A8B9CA"));body.Children.Add(Card(dex));
        body.Children.Add(Card(Text("Opportunités du jour",15,bold:true),Button($"{advised.Sum(x=>x.Quantity)} poissons recommandés · {advised.Length} variantes · {advised.Sum(x=>x.Recommendation.Value??0):N0} FB",()=>{var view=new InventoryView(owner,model);owner.OpenPage("Inventaire",view,false,1000,900);view.SetTab(3);}),Text($"Seuil commun : {model.Store.Get("inventory-sale-threshold",95)} % · calcul du {now.ToLocalTime():dd/MM HH:mm}\nPrix et historique insuffisants exclus. Valorisation estimée, aucun revenu réalisé.",11,"#A8B9CA"),Button("Calculer la meilleure stratégie Farm et les objectifs de collection →",owner.OpenFarmPanel),Text("Calcul à la demande dans Farm selon niveau, accès, prix et objectif.",11,"#A8B9CA")));
        body.Children.Add(new DiagnosticsView(owner,model,compact:true));
        body.Children.Add(new Expander{Header="Historique, temps actif et finances",Content=financialDetails});
        foreach(var card in body.Children.OfType<Border>()){card.Padding=new Thickness(10);card.Margin=new Thickness(0,0,0,8);}
    }
}

