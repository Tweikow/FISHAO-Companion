namespace FishaoCompanion.Core;

public sealed record MarketEntry(Fish Fish,Variant Variant,Price? Current,long? Minimum,long? Maximum,int Days,DateOnly? FirstDay,DateOnly? LastDay)
{
    public string Name=>Fish.Name;
    public long? CurrentValue=>Current?.Value;
    public string CurrentLabel=>Current==null?"—":$"{Current.Value:N0} FB";
    public string MinimumLabel=>Minimum is long value?$"{value:N0} FB":"—";
    public string MaximumLabel=>Maximum is long value?$"{value:N0} FB":"—";
    public string ChangeLabel=>Current?.PublishedChange is double change?$"{change:+0;-0;0} %":"—";
    public string RarityLabel=>new string('★',Fish.Stars)+(Fish.RarityMultiplier is >1?$" · ×{Fish.RarityMultiplier} plus rare":"");
    public string Places=>Fish.Areas.Length==0?"Zone non documentée":string.Join(" · ",Fish.Areas);
    public string BaitNames=>Fish.Baits.Length==0?"Appât non documenté":string.Join(" · ",Fish.Baits);
    public string CatchRate=>"Selon zone/appât";
}

public static class MarketCatalogue
{
    public static MarketEntry[] Build(IEnumerable<Fish> catalogue,IEnumerable<Price> prices,Variant variant)
    {
        var histories=prices.Where(p=>p.Variant==variant).GroupBy(p=>p.FishId).ToDictionary(g=>g.Key,g=>g.GroupBy(p=>p.Day).Select(day=>day.OrderByDescending(p=>p.ObservedUtc).First()).OrderBy(p=>p.Day).ToArray());
        return catalogue.Select(f=>{
            var history=histories.GetValueOrDefault(f.Id)??[];return new MarketEntry(f,variant,history.LastOrDefault(),history.Length==0?null:history.Min(p=>p.Value),history.Length==0?null:history.Max(p=>p.Value),history.Length,history.FirstOrDefault()?.Day,history.LastOrDefault()?.Day);
        }).ToArray();
    }
    public static IEnumerable<MarketEntry> Filter(IEnumerable<MarketEntry> entries,string query,string? area,string? bait)
    {
        var normalized=Search.Normalize(query);
        return entries.Where(e=>(normalized.Length==0||Search.Normalize(e.Name).Contains(normalized))&&
            (string.IsNullOrEmpty(area)||e.Fish.Areas.Any(a=>a.Equals(area,StringComparison.OrdinalIgnoreCase)||a.StartsWith(area+" (",StringComparison.OrdinalIgnoreCase)))&&
            (string.IsNullOrEmpty(bait)||e.Fish.Baits.Contains(bait,StringComparer.OrdinalIgnoreCase)));
    }
}
