namespace FishaoCompanion.Core;

public sealed record OverlayStatistics(int Count,long Value,int Species,int Unknown)
{
    public string ValueText=>$"{(Unknown>0?"≥ ":"")}{Value:N0} FB";
    public static OverlayStatistics Since(IEnumerable<Catch> history,DateTimeOffset start)
    {
        var rows=history.Where(c=>c.Utc>=start).ToArray();
        return new(rows.Length,rows.Sum(c=>c.ValueAtCatch??0),rows.Select(c=>c.FishId).Distinct().Count(),rows.Count(c=>c.ValueAtCatch==null));
    }
}
