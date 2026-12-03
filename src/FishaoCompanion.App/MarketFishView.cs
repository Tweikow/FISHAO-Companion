using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Shapes;
using FishaoCompanion.Core;
using static FishaoCompanion.App.Ui;

namespace FishaoCompanion.App;

internal sealed class MarketFishView:UserControl
{
    private readonly OverlayWindow owner;
    private readonly Workspace model;
    private readonly Fish fish;
    private Variant variant;
    internal FishPortraitView Portrait {get;private set;}=null!;
    internal MarketFishView(OverlayWindow owner,Workspace model,Fish fish,Variant variant){this.owner=owner;this.model=model;this.fish=fish;this.variant=variant;Draw();Loaded+=(_,_)=>{model.PropertyChanged+=Changed;Draw();};Unloaded+=(_,_)=>model.PropertyChanged-=Changed;}
    private void Changed(object? sender,System.ComponentModel.PropertyChangedEventArgs e){if(e.PropertyName==nameof(Workspace.CurrentSession))Draw();}
    private void Draw()
    {
        var entry=MarketCatalogue.Build([fish],model.Prices,variant).Single();var history=model.History(fish.Id,variant);
        var root=Column();root.MaxWidth=1000;root.HorizontalAlignment=HorizontalAlignment.Stretch;Content=root;
        var choice=Select(["Normal","✦ Shiny"],variant==Variant.Shiny?"✦ Shiny":"Normal");
        root.Children.Add(Row(Button("← Retour au marché",owner.BackToPreviousPage),choice,Button("Voir sur Fishao.net ↗",()=>OpenLink(fish.Source))));
        choice.SelectionChanged+=(_,_)=>{variant=choice.SelectedIndex==1?Variant.Shiny:Variant.Normal;Draw();};
        Portrait=new FishPortraitView{Host=owner,FishId=fish.Id,Width=160,Height=116,Margin=new Thickness(0,0,16,14)};
        var hero=new Grid();hero.ColumnDefinitions.Add(new(){Width=new GridLength(176)});hero.ColumnDefinitions.Add(new(){Width=new GridLength(1,GridUnitType.Star)});hero.Children.Add(Portrait);
        var identity=Column(Text(fish.Name,30,bold:true),Text(entry.RarityLabel,14,"#FFD873"));identity.VerticalAlignment=VerticalAlignment.Center;Grid.SetColumn(identity,1);hero.Children.Add(identity);root.Children.Add(hero);
        var prices=new Grid();for(int i=0;i<3;i++)prices.ColumnDefinitions.Add(new(){Width=new GridLength(1,GridUnitType.Star)});
        var cards=new[]{Card(Text("DERNIER PRIX RELEVÉ",10,"#A8B9CA"),Text(entry.CurrentLabel,30,"#FFD873",true),Text(entry.Current==null?"Prix inconnu":$"Relevé du {entry.Current.Day:dd/MM/yyyy}",11,"#A8B9CA")),Card(Text("MINIMUM RELEVÉ",10,"#A8B9CA"),Text(entry.MinimumLabel,26,"#F3939C",true),Text("Sur les dates enregistrées",11,"#A8B9CA")),Card(Text("MAXIMUM RELEVÉ",10,"#A8B9CA"),Text(entry.MaximumLabel,26,"#72DEB6",true),Text("Sur les dates enregistrées",11,"#A8B9CA"))};
        for(int i=0;i<cards.Length;i++){cards[i].Margin=new Thickness(0,0,i==2?0:10,14);Grid.SetColumn(cards[i],i);prices.Children.Add(cards[i]);}root.Children.Add(prices);
        root.Children.Add(Text(history.Length==0?"Aucun historique disponible pour cette variante.":$"{history.Length} journée(s) enregistrée(s) · du {history[0].Day:dd/MM/yyyy} au {history[^1].Day:dd/MM/yyyy}"+(history.Length==1?" · ce relevé seul ne permet pas de connaître les extrêmes antérieurs.":""),12,"#A8B9CA"));
        root.Children.Add(Card(Text("Évolution du prix",19,bold:true),new PriceHistoryChart(history)));
        var facts=new Grid();facts.ColumnDefinitions.Add(new(){Width=new GridLength(1,GridUnitType.Star)});facts.ColumnDefinitions.Add(new(){Width=new GridLength(1,GridUnitType.Star)});
        var where=Card(Text("OÙ LE PÊCHER",11,"#64DED4",true),Text(fish.Areas.Length==0?"Zone non documentée":string.Join("\n",fish.Areas),14),Text("APPÂTS ACCEPTÉS",11,"#64DED4",true),Text(fish.Baits.Length==0?"Appâts non documentés":string.Join(" · ",fish.Baits),14));where.Margin=new Thickness(0,0,10,14);facts.Children.Add(where);
        var how=Card(Text("INFORMATIONS DE PÊCHE",11,"#64DED4",true),Text(fish.MinCm!=null&&fish.MaxCm!=null?$"Taille documentée : {fish.MinCm:N0} à {fish.MaxCm:N0} cm":"Taille non documentée",14),Text(fish.Xp is int xp?$"Expérience documentée : {xp} XP":"Expérience : non documentée dans le catalogue",13,"#A8B9CA"),Text("Probabilité : selon lieu et appât · taux Dough 1–3 ★ dans Farm",14),Text(fish.RarityMultiplier is >1?$"Rareté relative publiée : {fish.RarityMultiplier} fois plus rare que les poissons de même étoile.":"Aucun multiplicateur de rareté supplémentaire documenté.",12,"#A8B9CA"));Grid.SetColumn(how,1);facts.Children.Add(how);root.Children.Add(facts);
        root.Children.Add(Card(Text("HORAIRES, SAISONS ET CONDITIONS",11,"#64DED4",true),Text(fish.Conditions,13,"#A8B9CA"),Text("Le choix de la zone, du lieu précis, de l’appât, de l’heure et de la saison influence les poissons possibles. La rareté n’est pas un pourcentage de capture.",12,"#A8B9CA")));
        var catches=model.Catches.Where(c=>c.FishId==fish.Id).ToArray();var held=model.Inventory.Count(c=>c.FishId==fish.Id);
        root.Children.Add(Text($"Dans votre inventaire : {held} · captures suivies : {catches.Length}"+(catches.Select(c=>c.SizeCm).Max() is double size?$" · record suivi : {size:N1} cm":""),12,"#64DED4"));
        if(history.Length>0){var records=Table(history.OrderByDescending(p=>p.Day).Select(p=>new{Date=p.Day.ToString("dd/MM/yyyy"),Price=$"{p.Value:N0} FB",Change=p.PublishedChange is double change?$"{change:+0;-0;0} %":"—"}).ToArray(),("Date du relevé","Date",0),("Prix","Price",0),("Variation publiée","Change",0));records.Height=200;root.Children.Add(new Expander{Header=$"Voir les {history.Length} relevé(s)",Content=records,Foreground=Color("#A8B9CA"),Margin=new Thickness(0,4,0,16)});}
        root.Children.Add(Text("Source : pages publiques du wiki Fishao.net. Historique local de leurs prix observés, sans prix antérieur reconstitué. Normal et Shiny restent séparés.",11,"#A8B9CA"));
    }
}

internal sealed class PriceHistoryChart:Grid
{
    internal int PointCount=>plot.Children.OfType<Ellipse>().Count();
    internal int ConnectionCount=>plot.Children.OfType<Line>().Count(l=>l.StrokeThickness==2.5);
    private readonly Price[] history;
    private readonly Canvas plot=new(){Height=250,Background=Color("#14202C"),ClipToBounds=true};
    private readonly TextBlock caption=Text("",12,"#A8B9CA");
    private readonly ComboBox period=Select(["7 jours","30 jours","90 jours","Tout l’historique"],"Tout l’historique");
    internal PriceHistoryChart(Price[] history)
    {
        this.history=history;RowDefinitions.Add(new(){Height=GridLength.Auto});RowDefinitions.Add(new(){Height=GridLength.Auto});RowDefinitions.Add(new(){Height=GridLength.Auto});
        Children.Add(period);Grid.SetRow(plot,1);Children.Add(plot);Grid.SetRow(caption,2);caption.Margin=new Thickness(0,10,0,0);Children.Add(caption);
        plot.SizeChanged+=(_,_)=>Draw();period.SelectionChanged+=(_,_)=>Draw();Draw();
    }
    private void Draw()
    {
        plot.Children.Clear();DateOnly today=DateOnly.FromDateTime(DateTime.UtcNow);int days=period.SelectedIndex switch{0=>7,1=>30,2=>90,_=>int.MaxValue};
        var rows=history.Where(p=>days==int.MaxValue||p.Day>=today.AddDays(1-days)).OrderBy(p=>p.Day).ToArray();
        if(rows.Length==0){caption.Text="Aucun relevé pour cette période.";return;}
        caption.Text=rows.Length==1?"Une seule journée disponible : un point réel, sans courbe inventée. Les prochains relevés enrichiront le graphique.":$"{rows.Length} journées relevées · survolez un point pour voir son prix. Les jours absents interrompent la courbe.";
        double left=82,right=Math.Max(left+30,plot.ActualWidth-24),top=22,bottom=207,min=rows.Min(p=>(double)p.Value),max=rows.Max(p=>(double)p.Value);
        double range=max-min;if(range==0){min=Math.Max(0,min-Math.Max(2,max*.1));max+=Math.Max(2,max*.1);range=max-min;}
        void Label(string text,double x,double y,string color="#A8B9CA"){var label=Text(text,10,color);Canvas.SetLeft(label,x);Canvas.SetTop(label,y);plot.Children.Add(label);}
        Label("FB",12,3);
        for(int i=0;i<=4;i++){double y=top+(bottom-top)*i/4;plot.Children.Add(new Line{X1=left,Y1=y,X2=right,Y2=y,Stroke=Color("#2A3A49"),StrokeThickness=1});Label((max-range*i/4).ToString(range/4<1?"N1":"N0"),8,y-7);}
        int first=rows[0].Day.DayNumber,last=rows[^1].Day.DayNumber;Point? previous=null;DateOnly? previousDay=null;
        foreach(var row in rows){double x=first==last?(left+right)/2:left+(right-left)*(row.Day.DayNumber-first)/(last-first),y=bottom-(row.Value-min)/range*(bottom-top);
            var point=new Point(x,y);
            if(previous is Point old&&row.Day.DayNumber-previousDay!.Value.DayNumber==1)plot.Children.Add(new Line{X1=old.X,Y1=old.Y,X2=x,Y2=y,Stroke=Color("#64DED4"),StrokeThickness=2.5});
            var dot=new Ellipse{Width=10,Height=10,Fill=Color("#64DED4"),Stroke=Color("#14202C"),StrokeThickness=2,ToolTip=$"{row.Day:dd/MM/yyyy} · {row.Value:N0} FB\nRelevé le {row.ObservedUtc.ToLocalTime():dd/MM/yyyy HH:mm}"};Canvas.SetLeft(dot,x-5);Canvas.SetTop(dot,y-5);plot.Children.Add(dot);previous=point;previousDay=row.Day;
        }
        Label(rows[0].Day.ToString("dd/MM/yyyy"),left-12,222);
        if(first!=last)Label(rows[^1].Day.ToString("dd/MM/yyyy"),Math.Max(left+70,right-65),222);
    }
}
