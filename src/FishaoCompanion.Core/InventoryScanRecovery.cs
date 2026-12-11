using System.Globalization;
namespace FishaoCompanion.Core;

// A manual recovery is still one unique, positive stack from the catalogue.
// This helper does not persist data or relax the full snapshot validation.
public static class InventoryScanRecovery
{
    public static bool TryQuantity(string? text,out int quantity)=>
        int.TryParse(text,NumberStyles.None,CultureInfo.InvariantCulture,out quantity)&&quantity is >=1 and <=100000;
    public static bool IsDuplicate(InventoryStack candidate,IEnumerable<InventoryStack> previous)=>
        previous.Any(row=>row.FishId==candidate.FishId&&row.Variant==candidate.Variant);
    public static bool IsValid(InventoryStack candidate,IEnumerable<InventoryStack> previous,IEnumerable<Fish> catalogue)=>
        candidate.Quantity is >=1 and <=100000&&candidate.Variant is (Variant.Normal or Variant.Shiny)&&
        catalogue.Any(f=>f.Id==candidate.FishId)&&!IsDuplicate(candidate,previous);
}
