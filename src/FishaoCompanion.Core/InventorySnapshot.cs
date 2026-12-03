namespace FishaoCompanion.Core;

public sealed record InventoryStack(string FishId, Variant Variant, int Quantity);
public sealed record InventoryPage(int Number, int TotalPages, InventoryStack[] Stacks);
public sealed record InventorySnapshot(string Id, DateTimeOffset ObservedUtc, InventoryPage[] Pages)
{
    public const string Origin = "InventorySnapshot";
    public InventoryStack[] Validate(IEnumerable<Fish> catalogue)
    {
        if (string.IsNullOrWhiteSpace(Id) || Pages is null || Pages.Length is < 1 or > 100 || ObservedUtc > DateTimeOffset.UtcNow.AddMinutes(1))
            throw new InvalidDataException("Lecture d’inventaire invalide.");
        int total = Pages[0].TotalPages;
        if (total is < 1 or > 100 || total != Pages.Length || !Pages.Select(p => p.Number).Order().SequenceEqual(Enumerable.Range(1,total)) || Pages.Any(p => p.TotalPages != total || p.Stacks is null || p.Stacks.Length > 10 || (p.Number < total && p.Stacks.Length != 10)))
            throw new InvalidDataException("Toutes les pages de l’inventaire doivent être lues intégralement.");
        var rows = Pages.OrderBy(p => p.Number).SelectMany(p => p.Stacks).ToArray();
        var ids = catalogue.Select(f => f.Id).ToHashSet();
        if (rows.Any(s => !ids.Contains(s.FishId) || !Enum.IsDefined(s.Variant) || s.Quantity is < 1 or > 100000) || rows.Sum(s => (long)s.Quantity) > 100000 || rows.Select(s => (s.FishId,s.Variant)).Distinct().Count() != rows.Length)
            throw new InvalidDataException("Espèce, quantité ou variante ambiguë ; l’inventaire actuel est conservé.");
        return rows;
    }
}
