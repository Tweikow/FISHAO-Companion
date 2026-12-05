namespace FishaoCompanion.Core;

public sealed record MarketEntry(Fish Fish,Variant Variant,Price? Current,long? Minimum,long? Maximum,int Days,DateOnly? FirstDay,DateOnly? LastDay)
{
    public PriceTrend Trend {get;init;}=new([]);
    public int OwnedQuantity {get;init;}
    public decimal? StockValue=>OwnedQuantity==0?0:Current==null?null:(decimal)Current.Value*OwnedQuantity;
    public string StockLabel=>StockValue is decimal value?$"{value:N0} FB":"—";
    public string VariantLabel=>Variant==Variant.Shiny?"✦ Shiny":"Normal";
    public double? PublishedChange=>Current?.PublishedChange is double value&&double.IsFinite(value)?value:null;
    public string TrendLabel=>Trend.Label+"\n"+Trend.PercentLabel;
    public string Name=>Fish.Name;
    public long? CurrentValue=>Current?.Value;
    public string CurrentLabel=>Current==null?"—":$"{Current.Value:N0} FB";
    public string MinimumLabel=>Minimum is long value?$"{value:N0} FB":"—";
    public string MaximumLabel=>Maximum is long value?$"{value:N0} FB":"—";
    public string ChangeLabel=>PublishedChange is double change?$"{change:+0;-0;0} %":"—";
    public string RarityLabel=>new string('★',Fish.Stars)+(Fish.RarityMultiplier is >1?$" · ×{Fish.RarityMultiplier} plus rare":"");
    public string Places=>Fish.Areas.Length==0?"Zone non documentée":string.Join(" · ",Fish.Areas);
    public string BaitNames=>Fish.Baits.Length==0?"Appât non documenté":string.Join(" · ",Fish.Baits);
    public string CatchRate=>"Selon zone/appât";
}

public static class MarketCatalogue
{
    public static MarketEntry[] Build(IEnumerable<Fish> catalogue,IEnumerable<Price> prices,Variant variant,IEnumerable<Catch>? inventory=null,int period=3,DateOnly? today=null)
    {
        var held=(inventory??[]).Where(c=>c.Held&&c.Variant==variant).GroupBy(c=>c.FishId).ToDictionary(g=>g.Key,g=>g.Count());
        var histories=prices.Where(p=>p.Variant==variant).GroupBy(p=>p.FishId).ToDictionary(g=>g.Key,g=>PriceHistory.Daily(g));
        return catalogue.Select(f=>{
            var history=histories.GetValueOrDefault(f.Id)??[];return new MarketEntry(f,variant,history.LastOrDefault(),history.Length==0?null:history.Min(p=>p.Value),history.Length==0?null:history.Max(p=>p.Value),history.Length,history.FirstOrDefault()?.Day,history.LastOrDefault()?.Day){OwnedQuantity=held.GetValueOrDefault(f.Id),Trend=PriceHistory.Describe(history,period,today??DateOnly.FromDateTime(DateTime.UtcNow))};
        }).ToArray();
    }
    public static string[] AreaFilters(IEnumerable<Fish> catalogue,IEnumerable<Area> areas)
    {
        var locations=areas.ToArray();var places=catalogue.SelectMany(f=>f.Areas).ToArray();
        string club=locations.FirstOrDefault(a=>a.Id.Equals("club-area",StringComparison.OrdinalIgnoreCase))?.Name??"Club area";
        // Retain the aggregate and expose the published club ponds as exact independent filters.
        return locations.Select(a=>a.Name).Concat(places.Select(a=>a.Split(" (")[0]))
            .Concat(places.Where(a=>a.StartsWith(club+" (",StringComparison.OrdinalIgnoreCase)))
            .Where(a=>!string.IsNullOrWhiteSpace(a)).Distinct(StringComparer.OrdinalIgnoreCase).OrderBy(a=>a,StringComparer.CurrentCultureIgnoreCase).ToArray();
    }
    public static IEnumerable<MarketEntry> Filter(IEnumerable<MarketEntry> entries,string query,string? area,string? bait)
    {
        var normalized=Search.Normalize(query);
        return entries.Where(e=>(normalized.Length==0||Search.Normalize(e.Name).Contains(normalized))&&
            (string.IsNullOrEmpty(area)||e.Fish.Areas.Any(a=>a.Equals(area,StringComparison.OrdinalIgnoreCase)||a.StartsWith(area+" (",StringComparison.OrdinalIgnoreCase)))&&
            (string.IsNullOrEmpty(bait)||e.Fish.Baits.Contains(bait,StringComparer.OrdinalIgnoreCase)));
    }
}
