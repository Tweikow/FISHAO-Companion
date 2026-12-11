namespace FishaoCompanion.Core;

// Only manually confirmed identities from successfully applied scans belong here.
public static class InventorySafeMemory
{
    public const string StoreKey="inventory-confirmed-visuals-v2";
    public static InventoryStack? Recall(IEnumerable<InventoryVisualConfirmation> confirmations,
        IEnumerable<(string Thumbnail,string Title)> positions,IEnumerable<string> headers,
        IEnumerable<string> descriptions,Fish[] catalogue,Variant variant,int? quantity)
    {
        if(quantity is not int count||count is <1 or >100000||variant is not (Variant.Normal or Variant.Shiny))return null;
        var remembered=InventoryVisualMemory.ResolvePositions(confirmations,positions,variant,catalogue);
        if(remembered==null)return null;
        var evidence=InventoryRecognition.Analyze(headers,descriptions,catalogue,remembered.Id);
        if(evidence.Conflict||(evidence.Fish!=null&&evidence.Fish.Id!=remembered.Id))return null;
        return new(remembered.Id,variant,count);
    }
    public static InventoryVisualConfirmation[] Merge(IEnumerable<InventoryVisualConfirmation> previous,IEnumerable<InventoryVisualConfirmation> confirmed)
    {
        // A fresh explicit confirmation replaces the old association for this exact key.
        return previous.Concat(confirmed).GroupBy(c=>(c.Variant,c.Thumbnail,c.Title))
            .Select(g=>g.Last()).ToArray();
    }
}
