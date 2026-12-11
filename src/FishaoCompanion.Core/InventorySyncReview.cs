namespace FishaoCompanion.Core;

public sealed record InventoryReviewRow(string FishId,Variant Variant,int Before,int After)
{
    public int Delta=>After-Before;
}
public static class InventorySyncReview
{
    public static InventoryReviewRow[] Compare(IEnumerable<Catch> held,IEnumerable<InventoryStack> observed)
    {
        var before=held.Where(c=>c.Held).GroupBy(c=>(c.FishId,c.Variant)).ToDictionary(g=>g.Key,g=>g.Count());
        var after=observed.ToDictionary(s=>(s.FishId,s.Variant),s=>s.Quantity);
        return before.Keys.Union(after.Keys).Select(k=>new InventoryReviewRow(k.FishId,k.Variant,before.GetValueOrDefault(k),after.GetValueOrDefault(k))).OrderByDescending(x=>x.Delta!=0).ThenBy(x=>x.FishId,StringComparer.Ordinal).ThenBy(x=>x.Variant).ToArray();
    }
    public static bool SameHeld(IEnumerable<Catch> before,IEnumerable<Catch> after)=>before.Where(c=>c.Held).OrderBy(c=>c.Id,StringComparer.Ordinal).SequenceEqual(after.Where(c=>c.Held).OrderBy(c=>c.Id,StringComparer.Ordinal));
}
