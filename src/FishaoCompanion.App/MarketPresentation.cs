using System.Globalization;
using System.Windows.Data;
using FishaoCompanion.Core;
namespace FishaoCompanion.App;
internal sealed class MarketChangeBrush:IValueConverter
{
    internal static readonly MarketChangeBrush Instance=new();
    public object Convert(object value,Type type,object parameter,CultureInfo culture)=>Ui.Color(value is double d&&d>0?"#72DEB6":value is double n&&n<0?"#FF7F89":"#A8B9CA");
    public object ConvertBack(object value,Type type,object parameter,CultureInfo culture)=>throw new NotSupportedException();
}
internal sealed class MarketTrendTooltip:IValueConverter
{
    internal static readonly MarketTrendTooltip Instance=new();
    public object Convert(object value,Type type,object parameter,CultureInfo culture)
    {
        if(value is not PriceTrend t||t.Points.Length==0)return "Aucun relevé sur cette période.";
        return $"{t.Label} · {t.PercentLabel} sur la période\n{t.Points.Length} journées observées · {t.Points[0].Day:dd/MM/yyyy} → {t.Points[^1].Day:dd/MM/yyyy}\nMin. {t.Minimum:N0} FB · Moy. {t.Mean:N2} FB · Max. {t.Maximum:N0} FB\nLes jours absents interrompent la courbe. % marché = variation publiée distincte.";
    }
    public object ConvertBack(object value,Type type,object parameter,CultureInfo culture)=>throw new NotSupportedException();
}
