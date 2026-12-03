namespace FishaoCompanion.Core;

public sealed record InventoryVisualConfirmation(string FishId,Variant Variant,string Thumbnail,string Title,DateTimeOffset ConfirmedUtc);
public static class InventoryVisualMemory
{
    public static Fish? Resolve(IEnumerable<InventoryVisualConfirmation> confirmations,string thumbnail,string title,Variant variant,IEnumerable<Fish> catalogue)
        =>ResolvePositions(confirmations,[(thumbnail,title)],variant,catalogue);
    public static Fish? ResolvePositions(IEnumerable<InventoryVisualConfirmation> confirmations,IEnumerable<(string Thumbnail,string Title)> positions,Variant variant,IEnumerable<Fish> catalogue)
    {
        var keys=positions.Where(p=>p.Thumbnail.Length==64&&p.Title.Length==64).ToHashSet();
        var ids=confirmations.Where(c=>keys.Contains((c.Thumbnail,c.Title))&&c.Variant==variant).Select(c=>c.FishId).Distinct().ToArray();
        return ids.Length==1?catalogue.SingleOrDefault(f=>f.Id==ids[0]):null;
    }
}
