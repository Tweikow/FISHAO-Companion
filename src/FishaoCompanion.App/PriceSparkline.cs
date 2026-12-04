using System.Windows;
using System.Windows.Media;
using FishaoCompanion.Core;

namespace FishaoCompanion.App;

// One drawing surface per realized cell. No canvas children, timer or subscription.
internal sealed class PriceSparkline:FrameworkElement
{
    public static readonly DependencyProperty TrendProperty=DependencyProperty.Register(nameof(Trend),typeof(PriceTrend),typeof(PriceSparkline),new FrameworkPropertyMetadata(null,FrameworkPropertyMetadataOptions.AffectsRender));
    public PriceTrend? Trend{get=>(PriceTrend?)GetValue(TrendProperty);set=>SetValue(TrendProperty,value);}
    private static readonly Brush Up=Frozen("#72DEB6"),Down=Frozen("#FF7F89"),Neutral=Frozen("#A8B9CA");
    private static Brush Frozen(string color){var brush=Ui.Color(color);brush.Freeze();return brush;}
    protected override void OnRender(DrawingContext dc)
    {
        base.OnRender(dc);var rows=Trend?.Points;if(rows==null||rows.Length==0)return;
        double width=Math.Max(0,ActualWidth-6),height=Math.Max(0,ActualHeight-6);
        double min=rows.Min(p=>p.Value),range=rows.Max(p=>(double)p.Value)-min;
        int first=rows[0].Day.DayNumber,span=rows[^1].Day.DayNumber-first;
        Point? previous=null;Price? previousPrice=null;
        foreach(var row in rows){
            var point=new Point(3+(span==0?width/2:width*(row.Day.DayNumber-first)/span),3+(range==0?height/2:height*(1-(row.Value-min)/range)));
            if(previous is Point old&&row.Day.DayNumber-previousPrice!.Day.DayNumber==1){
                var brush=row.Value>previousPrice.Value?Up:row.Value<previousPrice.Value?Down:Neutral;
                dc.DrawLine(new Pen(brush,1.5),old,point);
            }
            dc.DrawEllipse(previousPrice==null?Neutral:row.Value>previousPrice.Value?Up:row.Value<previousPrice.Value?Down:Neutral,null,point,1.2,1.2);previous=point;previousPrice=row;
        }
    }
}
