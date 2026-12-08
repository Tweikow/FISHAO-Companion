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
    private int selectedPeriod;
    internal string FishId=>fish.Id;
    internal Variant SelectedVariant=>variant;
    internal MarketFinance Finance {get;private set;}=null!;
    internal FishPortraitView Portrait {get;private set;}=null!;
    internal PriceHistoryChart Chart {get;private set;}=null!;
    private StackPanel statistics=null!,personal=null!,position=null!;
    private Price[] history=[];
    internal MarketFishView(OverlayWindow owner,Workspace model,Fish fish,Variant variant,int period=3)
    {
        this.owner=owner;this.model=model;this.fish=fish;this.variant=variant;selectedPeriod=Math.Clamp(period,0,3);Draw();
        Loaded+=(_,_)=>{model.PropertyChanged-=Changed;model.PropertyChanged+=Changed;Draw();};Unloaded+=(_,_)=>model.PropertyChanged-=Changed;
    }
    private void Changed(object? sender,System.ComponentModel.PropertyChangedEventArgs e){if(e.PropertyName==nameof(Workspace.CurrentSession))Draw();}
    private static Border CompactCard(params UIElement[] elements){var card=Card(elements);card.Padding=new Thickness(12);card.CornerRadius=new CornerRadius(8);card.Margin=new Thickness(0,0,0,10);return card;}
    private void Draw()
    {
        history=PriceHistory.Daily(model.History(fish.Id,variant));
        Finance=BuildFinance();
        var root=Column();root.MaxWidth=1000;root.HorizontalAlignment=HorizontalAlignment.Stretch;Content=root;
        var choice=Select(["Normal","✦ Shiny"],variant==Variant.Shiny?"✦ Shiny":"Normal");choice.ToolTip="Variante du poisson";choice.Margin=new Thickness(0,0,8,8);
        var inventory=Button("Voir dans mon inventaire",OpenInventory);inventory.IsEnabled=Finance.Quantity>0;inventory.ToolTip=Finance.Quantity==0?"Vous ne possédez pas cette variante.":"Ouvrir et sélectionner exactement ce poisson et cette variante.";
        root.Children.Add(Row(Button("← Marché",owner.BackToPreviousPage),choice,inventory,Button("Fishao.net ↗",()=>OpenLink(fish.Source))));
        choice.SelectionChanged+=(_,_)=>{variant=choice.SelectedIndex==1?Variant.Shiny:Variant.Normal;Draw();};
        Portrait=new FishPortraitView{Host=owner,FishId=fish.Id,Width=80,Height=58,Margin=new Thickness(0,0,12,0)};
        var hero=new Grid{Margin=new Thickness(0,0,0,8)};hero.ColumnDefinitions.Add(new(){Width=new GridLength(92)});hero.ColumnDefinitions.Add(new(){Width=new GridLength(1,GridUnitType.Star)});hero.ColumnDefinitions.Add(new(){Width=GridLength.Auto});hero.Children.Add(Portrait);
        var name=Text(fish.Name,21,bold:true);name.TextWrapping=TextWrapping.NoWrap;name.TextTrimming=TextTrimming.CharacterEllipsis;name.ToolTip=fish.Name;
        var area=Text(fish.Areas.Length==0?"Zone non documentée":string.Join(" · ",fish.Areas),11,"#A8B9CA");area.TextWrapping=TextWrapping.NoWrap;area.TextTrimming=TextTrimming.CharacterEllipsis;area.ToolTip=area.Text;
        var identity=Column(name,Text(new string('★',fish.Stars)+(fish.RarityMultiplier is >1?$" · ×{fish.RarityMultiplier} plus rare":""),11,"#64DED4"));Grid.SetColumn(identity,1);hero.Children.Add(identity);
        var price=Column(Text("PRIX ACTUEL",10,"#A8B9CA"),Text(Finance.Current is Price current?$"{current.Value:N0} FB":"Prix inconnu",28,"#FFD873",true));price.Margin=new Thickness(12,0,0,0);price.VerticalAlignment=VerticalAlignment.Center;Grid.SetColumn(price,2);hero.Children.Add(price);root.Children.Add(hero);
        string published=Finance.Current?.PublishedChange is double change&&double.IsFinite(change)?$"{change:+0.##;-0.##;0} %":"—";
        var changeLine=Text(published,14,Finance.Current?.PublishedChange is <0?"#FF7F89":Finance.Current?.PublishedChange is >0?"#72DEB6":"#A8B9CA",true);
        changeLine.HorizontalAlignment=HorizontalAlignment.Right;
        changeLine.ToolTip="Variation officielle publiée par le Marché, distincte de la variation sur la période.\n"+(Finance.Current is Price last?$"Dernier relevé : {last.ObservedUtc.ToLocalTime():dd/MM/yyyy HH:mm} · prix du {last.Day:dd/MM/yyyy}":"Aucun prix disponible.");
        price.Children.Add(changeLine);
        var essentials=new Grid();for(int i=0;i<3;i++)essentials.ColumnDefinitions.Add(new(){Width=new GridLength(1,GridUnitType.Star)});
        var fields=new[]{("Lieu de pêche",fish.Areas.Length>0?string.Join(" · ",fish.Areas):"Non documenté"),("Appâts compatibles",fish.Baits.Length>0?string.Join(" · ",fish.Baits):"Non documentés"),("Taille documentée",fish.MinCm!=null&&fish.MaxCm!=null?$"{fish.MinCm:N0}–{fish.MaxCm:N0} cm":"Non documentée")};
        for(int i=0;i<3;i++){var field=Column(Text(fields[i].Item1,11,"#A8B9CA"),Text(fields[i].Item2,12,bold:true));field.Margin=new Thickness(0,0,i<2?14:0,0);Grid.SetColumn(field,i);essentials.Children.Add(field);}root.Children.Add(CompactCard(essentials));
        root.Children.Add(FishDexSection());
        statistics=Column();position=Column();personal=Column();
        Chart=new PriceHistoryChart(history,selectedPeriod);Chart.PeriodChanged+=n=>{selectedPeriod=n;UpdatePeriod();};
        root.Children.Add(CompactCard(Text("Évolution du prix",15,bold:true),Chart,statistics,position));
        root.Children.Add(CompactCard(Text("MON STOCK · "+(variant==Variant.Shiny?"SHINY":"NORMAL"),11,"#64DED4",true),personal));
        UpdatePeriod();
        var secondary=Column();
        if(fish.Xp is int xp)secondary.Children.Add(Text($"Expérience documentée : {xp} XP",12));
        secondary.Children.Add(Text(fish.Conditions,12,"#A8B9CA"));
        var tracked=model.Catches.Where(c=>c.FishId==fish.Id&&c.Variant==variant).ToArray();
        if(tracked.Select(c=>c.SizeCm).Max() is double size)secondary.Children.Add(Text($"Record suivi pour cette variante : {size:N1} cm",12));
        secondary.Children.Add(Text("Rareté relative, sans probabilité de capture calculée. Taux Dough documentés dans Farm.",11,"#A8B9CA"));
        root.Children.Add(new Expander{Header="Conditions et détails",Content=secondary,Foreground=Color("#A8B9CA"),Margin=new Thickness(0,0,0,10)});
        if(history.Length>0){var records=new Expander{Header=$"Tous les relevés ({history.Length} journées)",Foreground=Color("#A8B9CA"),Margin=new Thickness(0,0,0,8)};records.Expanded+=(_,_)=>{
            if(records.Content!=null)return;
            var table=Table(history.OrderByDescending(p=>p.Day).Select(p=>new{Date=p.Day.ToString("dd/MM/yyyy"),Price=$"{p.Value:N0} FB",Change=p.PublishedChange is double c?$"{c:+0;-0;0} %":"—"}).ToArray(),("Date","Date",0),("Prix","Price",0),("Variation publiée","Change",0));table.Height=180;records.Content=table;
        };root.Children.Add(records);}
        var source=Text("Source : wiki public Fishao.net · relevés locaux observés",10,"#A8B9CA");source.ToolTip="Aucun prix antérieur reconstitué. Normal et Shiny séparés. Les estimations de stock ne sont pas un bénéfice réalisé.";root.Children.Add(source);
    }
    private UIElement FishDexSection()
    {
        var panel=Column(Text("▤ FishDex",14,"#64DED4",true));
        var choices=Row();foreach(var value in new[]{Variant.Normal,Variant.Shiny}){
            var state=model.FishDex.State(fish.Id,value);var check=new CheckBox{Content=value==Variant.Shiny?"✦ Shiny":"Normal",IsChecked=state.Unlocked,IsEnabled=model.FishDex.Available(fish.Id,value)&&!state.Confirmed,Margin=new Thickness(0,0,22,6),Foreground=Color(value==Variant.Shiny?"#FFD873":"#64DED4"),ToolTip=state.Description+(state.Confirmed?" · preuve confirmée conservée":" · validation manuelle sans modification du stock")};
            FishDexView.ManualCorrection(check,state,()=>model.SetFishDexManual(fish.Id,value,false));
            check.Click+=(_,_)=>{try{model.SetFishDexManual(fish.Id,value,check.IsChecked==true);}catch(Exception ex){Ui.Message(owner,ex.Message,"FishDex");Draw();}};choices.Children.Add(check);
        }
        choices.Children.Add(Button("Voir dans le FishDex",()=>{var view=new FishDexView(owner,model);owner.OpenPage("FishDex",view,false,1000,900);view.FocusFish(fish.Id,variant);}));panel.Children.Add(choices);return CompactCard(panel);
    }
    private MarketFinance BuildFinance()=>MarketFinance.Build(history,selectedPeriod,DateOnly.FromDateTime(DateTime.UtcNow),model.Inventory.Count(c=>c.FishId==fish.Id&&c.Variant==variant),model.Catches.Count(c=>c.FishId==fish.Id&&c.Variant==variant));
    private void UpdatePeriod()
    {
        Finance=BuildFinance();var trend=Finance.Trend;statistics.Children.Clear();position.Children.Clear();personal.Children.Clear();
        if(trend.Points.Length>0){statistics.Children.Add(Row(Text($"Min. {trend.Minimum:N0} FB",12,"#F3939C"),Text($"   Moy. {trend.Mean:N2} FB",12),Text($"   Max. {trend.Maximum:N0} FB",12,"#72DEB6")));}
        if(Finance.Position is double pos){
            position.Children.Add(new ProgressBar{Minimum=0,Maximum=100,Value=Math.Clamp(pos*100,0,100),Height=5,Foreground=Color("#64DED4"),Background=Color("#243546"),Margin=new Thickness(0,0,0,5),ToolTip="Prix actuel situé entre le minimum et le maximum observés sur la période."});
            position.Children.Add(Text($"Position du prix actuel : {pos*100:N0} % de l’intervalle min–max · {trend.Label} ({trend.PercentLabel} sur la période)",11,"#A8B9CA"));
        }else position.Children.Add(Text(trend.Points.Length<2?"Position : historique insuffisant sur cette période.":"Position : prix constant sur les relevés de cette période.",11,"#A8B9CA"));
        personal.Children.Add(Text(Finance.Quantity==0?"Non possédé · valeur du stock : 0 FB":$"{Finance.Quantity:N0} possédé(s) · valeur estimée : {(Finance.StockValue is decimal v?$"{v:N0} FB":"inconnue")}",15,bold:true));
        personal.Children.Add(Text(Finance.Quantity==0?"Évolution du stock : non applicable, aucun poisson possédé.":Finance.StockPeriodChange is decimal delta?$"Évolution théorique : {delta:+#,0;-#,0;0} FB ({trend.PercentLabel}) à quantité actuelle constante · pas un bénéfice réalisé.":"Évolution de valeur : historique insuffisant sur cette période.",11,"#A8B9CA"));
        personal.Children.Add(Text($"Captures suivies de cette variante : {Finance.RecordedCatches:N0} · historique local partiel, distinct du stock actuel.",11,"#A8B9CA"));
    }
    internal void SetPeriod(int n)=>Chart.SetPeriod(n);
    internal void SetVariant(Variant value){variant=value;Draw();}
    internal void OpenInventory()
    {
        if(Finance.Quantity==0)return;
        var view=new InventoryView(owner,model);owner.OpenPage("Mon inventaire",view,false,1000,900);view.FocusFish(fish.Id,variant);
    }
}

internal sealed class PriceHistoryChart:Grid
{
    internal int PointCount=>plot.Children.OfType<Ellipse>().Count();
    internal int ConnectionCount=>plot.Children.OfType<Line>().Count(l=>l.StrokeThickness==2.5);
    internal event Action<int>? PeriodChanged;
    internal void SetPeriod(int n)=>period.SelectedIndex=Math.Clamp(n,0,3);
    private readonly Price[] history;
    private readonly Canvas plot=new(){Height=200,Background=Color("#14202C"),ClipToBounds=true};
    private readonly TextBlock caption=Text("",12,"#A8B9CA");
    private readonly ComboBox period=Select(PriceHistory.PeriodLabels,"Tout l’historique");
    internal PriceHistoryChart(Price[] history,int selectedPeriod=3)
    {
        this.history=history;period.SelectedIndex=Math.Clamp(selectedPeriod,0,3);RowDefinitions.Add(new(){Height=GridLength.Auto});RowDefinitions.Add(new(){Height=GridLength.Auto});RowDefinitions.Add(new(){Height=GridLength.Auto});
        Children.Add(period);Grid.SetRow(plot,1);Children.Add(plot);Grid.SetRow(caption,2);caption.Margin=new Thickness(0,10,0,0);Children.Add(caption);
        plot.SizeChanged+=(_,_)=>Draw();period.SelectionChanged+=(_,_)=>{Draw();PeriodChanged?.Invoke(period.SelectedIndex);};Draw();
    }
    private void Draw()
    {
        plot.Children.Clear();DateOnly today=DateOnly.FromDateTime(DateTime.UtcNow);
        var rows=PriceHistory.Window(history,period.SelectedIndex,today);
        plot.Height=rows.Length==0?0:rows.Length==1?120:200;
        if(rows.Length==0){caption.Text="Aucun relevé pour cette période.";return;}
        caption.Text=rows.Length==1?"Un seul relevé : évolution inconnue.":$"{rows.Length} journées observées · survol : prix exact · jours absents : courbe interrompue";
        double left=82,right=Math.Max(left+30,plot.ActualWidth-24),top=18,bottom=Math.Max(40,plot.Height-43),min=rows.Min(p=>(double)p.Value),max=rows.Max(p=>(double)p.Value);
        double range=max-min;if(range==0){min=Math.Max(0,min-Math.Max(2,max*.1));max+=Math.Max(2,max*.1);range=max-min;}
        void Label(string text,double x,double y,string color="#A8B9CA"){var label=Text(text,10,color);Canvas.SetLeft(label,x);Canvas.SetTop(label,y);plot.Children.Add(label);}
        Label("FB",12,3);
        for(int i=0;i<=4;i++){double y=top+(bottom-top)*i/4;plot.Children.Add(new Line{X1=left,Y1=y,X2=right,Y2=y,Stroke=Color("#2A3A49"),StrokeThickness=1});Label((max-range*i/4).ToString(range/4<1?"N1":"N0"),8,y-7);}
        double historicalMaximum=history.Length==0?max:history.Max(p=>(double)p.Value);
        if(historicalMaximum>=min&&historicalMaximum<=max){double referenceY=bottom-(historicalMaximum-min)/range*(bottom-top);plot.Children.Add(new Line{X1=left,Y1=referenceY,X2=right,Y2=referenceY,Stroke=Color("#FFD873"),StrokeThickness=1,StrokeDashArray=new DoubleCollection{4,3},ToolTip="Maximum des relevés disponibles"});}
        int first=rows[0].Day.DayNumber,last=rows[^1].Day.DayNumber;Point? previous=null;DateOnly? previousDay=null;long? previousValue=null;
        foreach(var row in rows){double x=first==last?(left+right)/2:left+(right-left)*(row.Day.DayNumber-first)/(last-first),y=bottom-(row.Value-min)/range*(bottom-top);
            var point=new Point(x,y);
            if(previous is Point old&&row.Day.DayNumber-previousDay!.Value.DayNumber==1)plot.Children.Add(new Line{X1=old.X,Y1=old.Y,X2=x,Y2=y,Stroke=Color(row.Value>previousValue?"#72DEB6":row.Value<previousValue?"#FF7F89":"#A8B9CA"),StrokeThickness=2.5});
            var dot=new Ellipse{Width=10,Height=10,Fill=Color(previousValue==null?"#A8B9CA":row.Value>previousValue?"#72DEB6":row.Value<previousValue?"#FF7F89":"#A8B9CA"),Stroke=Color("#14202C"),StrokeThickness=2,ToolTip=$"{row.Day:dd/MM/yyyy} · {row.Value:N0} FB\nRelevé le {row.ObservedUtc.ToLocalTime():dd/MM/yyyy HH:mm}"};Canvas.SetLeft(dot,x-5);Canvas.SetTop(dot,y-5);plot.Children.Add(dot);previous=point;previousDay=row.Day;previousValue=row.Value;
        }
        Label(rows[0].Day.ToString("dd/MM/yyyy"),left-12,plot.Height-26);
        if(first!=last)Label(rows[^1].Day.ToString("dd/MM/yyyy"),Math.Max(left+70,right-65),plot.Height-26);
    }
}
