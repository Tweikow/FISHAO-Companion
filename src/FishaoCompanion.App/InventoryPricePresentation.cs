using System.Globalization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Media;
using static FishaoCompanion.App.Ui;
namespace FishaoCompanion.App;

internal sealed class InventoryPricePresentation:IValueConverter
{
    internal static readonly InventoryPricePresentation Instance=new();
    // Continuous min → mean of range → max palette: no arbitrary low/high thresholds.
    internal static Brush LevelBrush(double? position)
    {
        if(position is not double p||!double.IsFinite(p))return Color("#A8B9CA");
        p=Math.Clamp(p,0,1);var a=(System.Windows.Media.Color)ColorConverter.ConvertFromString(p<=.5?"#FF7F89":"#FFD873");var b=(System.Windows.Media.Color)ColorConverter.ConvertFromString(p<=.5?"#FFD873":"#72DEB6");double t=p<=.5?p*2:(p-.5)*2;
        var brush=new SolidColorBrush(System.Windows.Media.Color.FromRgb((byte)(a.R+(b.R-a.R)*t),(byte)(a.G+(b.G-a.G)*t),(byte)(a.B+(b.B-a.B)*t)));brush.Freeze();return brush;
    }
    public object Convert(object value,Type type,object parameter,CultureInfo culture)
    {
        if(value is not InventoryItem row)return "Aucun historique disponible.";
        var panel=Column(Text(row.Name,15,bold:true),Text(row.VariantLabel+" · "+row.PeriodLabel,11,"#A8B9CA"),Text(row.UnitValue,24,"#FFD873",true));panel.Width=300;
        panel.Children.Add(new PriceSparkline{Trend=row.Trend,Height=62,Margin=new Thickness(0,6,0,12)});
        var stats=new Grid();for(int i=0;i<3;i++)stats.ColumnDefinitions.Add(new(){Width=new GridLength(1,GridUnitType.Star)});
        int index=0;foreach(var field in new[]{("Minimum",row.MinimumLabel,"#F3939C"),("Moyenne",row.MeanLabel,"#EDF3FA"),("Maximum",row.MaximumLabel,"#72DEB6")}){var cell=Column(Text(field.Item1,11,"#A8B9CA"),Text(field.Item2+" FB",15,field.Item3,true));Grid.SetColumn(cell,index++);stats.Children.Add(cell);}panel.Children.Add(stats);
        string color=row.Trend.Change is >0?"#72DEB6":row.Trend.Change is <0?"#FF7F89":"#A8B9CA";
        panel.Children.Add(Text("Variation de période",11,"#A8B9CA"));panel.Children.Add(Text((row.Trend.Change is long delta?$"{delta:+0;-0;0} FB":"—")+" · "+row.Trend.PercentLabel,14,color,true));panel.Children.Add(Text(row.Trend.Label,12));
        panel.Children.Add(Text($"{row.Trend.Points.Length} journées observées · relevé {row.ObservedUtc?.ToLocalTime():dd/MM/yyyy HH:mm}",11,"#A8B9CA"));
        if(row.ObservedUtc is {} utc&&DateTimeOffset.UtcNow-utc>TimeSpan.FromHours(6))panel.Children.Add(Text("Relevé ancien : actualiser le Marché",11,"#FFD873"));
        panel.Children.Add(Text("Jours manquants : courbe interrompue",11,"#A8B9CA"));
        return new ToolTip{Content=panel,MaxWidth=340,Padding=new Thickness(14)};
    }
    public object ConvertBack(object value,Type type,object parameter,CultureInfo culture)=>throw new NotSupportedException();
}
