namespace FishaoCompanion.Core;

/// <summary>Views over observed market prices only; never fills missing days.</summary>
public static class PriceHistory
{
    public static IReadOnlyList<string> PeriodLabels { get; }=Array.AsReadOnly(new[]{"7 jours","30 jours","90 jours","Tout l’historique"});
    public static int PeriodDays(int index)=>index switch{0=>7,1=>30,2=>90,_=>int.MaxValue};
    public static Price[] Daily(IEnumerable<Price> prices)=>prices.GroupBy(p=>p.Day).Select(g=>g.OrderByDescending(p=>p.ObservedUtc).First()).OrderBy(p=>p.Day).ToArray();
    public static Price[] Window(IEnumerable<Price> history,int period,DateOnly today)
    {
        int days=PeriodDays(period);
        return Daily(history.Where(p=>days==int.MaxValue||p.Day>=today.AddDays(1-days)));
    }
    public static PriceTrend Describe(IEnumerable<Price> history,int period,DateOnly today)=>new(Window(history,period,today));
}

public sealed record PriceTrend(Price[] Points)
{
    public long? Minimum=>Points.Length==0?null:Points.Min(p=>p.Value);
    public long? Maximum=>Points.Length==0?null:Points.Max(p=>p.Value);
    public double? Mean=>Points.Length==0?null:Points.Average(p=>p.Value);
    public long? Change=>Points.Length<2?null:Points[^1].Value-Points[0].Value;
    public double? Percent=>Points.Length<2||Points[0].Value==0?null:100d*(Points[^1].Value-Points[0].Value)/Points[0].Value;
    public bool Fluctuating=>Points.Zip(Points.Skip(1),(a,b)=>Math.Sign(b.Value-a.Value)).Where(s=>s!=0).Distinct().Count()>1;
    public string Label=>Points.Length==0?"Aucun relevé":Points.Length==1?"Un seul relevé":Fluctuating?"Fluctuant":Change>0?"↑ Hausse":Change<0?"↓ Baisse":"= Stable";
    public string PercentLabel=>Percent is double p?$"{p:+0.##;-0.##;0} %":"—";
}
