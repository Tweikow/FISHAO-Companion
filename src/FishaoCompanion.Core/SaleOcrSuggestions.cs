using System.Text.RegularExpressions;

namespace FishaoCompanion.Core;

public sealed record SaleOcrSuggestion(string FishId,string Name,int Distance,Variant Variant);
public static class SaleOcrSuggestions
{
    // Review aid only. Neither the parser nor the tracker uses this ranking as identity evidence.
    public static SaleOcrSuggestion[] Rank(string? extractedName,IEnumerable<Fish> catalogue,int take=5)
    {
        if(string.IsNullOrWhiteSpace(extractedName))return [];
        string name=Regex.Replace(extractedName.Trim(),@"\s*\(\s*s\s*\)\s*$","",RegexOptions.IgnoreCase);
        bool shiny=name.StartsWith("Shiny ",StringComparison.OrdinalIgnoreCase);if(shiny)name=name[6..];
        string key=Search.Normalize(name);if(key.Length<4)return [];
        int limit=Math.Min(4,Math.Max(1,key.Length/5));
        return catalogue.Select(f=>new SaleOcrSuggestion(f.Id,f.Name,Math.Min(Search.Distance(key,Search.Normalize(f.Name)),name.EndsWith('s')?Search.Distance(Search.Normalize(name[..^1]),Search.Normalize(f.Name)):int.MaxValue),shiny?Variant.Shiny:Variant.Normal)).Where(x=>x.Distance<=limit).OrderBy(x=>x.Distance).ThenBy(x=>x.Name,StringComparer.Ordinal).Take(Math.Clamp(take,1,10)).ToArray();
    }
}
