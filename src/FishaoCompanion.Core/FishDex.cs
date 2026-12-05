namespace FishaoCompanion.Core;

// A proof refers to an actual source; manual declarations never create catches.
public sealed record FishDexProof(string Reference,string FishId,Variant Variant,string Source,DateTimeOffset? KnownUtc,DateTimeOffset RecordedUtc,bool Imported,bool Active=true);
public sealed record FishDexState(string FishId,Variant Variant,FishDexProof[] Proofs)
{
    public bool Unlocked=>Proofs.Any(p=>p.Active);
    public bool Confirmed=>Proofs.Any(p=>p.Active&&p.Source!="Validation manuelle");
    public DateTimeOffset? FirstKnownUtc=>Proofs.Where(p=>p.Active&&p.KnownUtc!=null).Select(p=>p.KnownUtc).Min();
    public DateTimeOffset? RecentUtc=>Proofs.Any(p=>p.Active&&p.Imported)?null:Proofs.Where(p=>p.Active&&!p.Imported).Select(p=>(DateTimeOffset?)p.RecordedUtc).Min();
    public string Description=>!Unlocked?"Non débloqué":string.Join(" · ",Proofs.Where(p=>p.Active).Select(p=>p.Source).Distinct())+(Proofs.FirstOrDefault(p=>p.Active&&p.Source=="Validation manuelle") is {} manual?$" · déclaration du {manual.RecordedUtc.ToLocalTime():dd/MM/yyyy HH:mm}":"")+(FirstKnownUtc is {} d?$" · première date connue : {d.ToLocalTime():dd/MM/yyyy HH:mm}":" · première capture : date inconnue")+(Proofs.All(p=>p.Imported)?" · données historiques importées":"");
}
public sealed record FishDexProgress(int Normal,int NormalTotal,int Shiny,int ShinyTotal)
{
    public int Total=>NormalTotal+ShinyTotal;
    public int Unlocked=>Normal+Shiny;
    public int Remaining=>Total-Unlocked;
    public double Percent=>Total==0?0:100d*Unlocked/Total;
    public bool Complete=>Total>0&&Remaining==0;
}
public enum FishDexCollectionFilter { All, Unlocked, Missing }
public enum FishDexVariantFilter { All, Normal, Shiny }
public sealed record FishDexZone(string Name,Area? Area,Fish[] Fish);
public sealed class FishDexCatalogue
{
    private readonly Dictionary<(string,Variant),FishDexState> states;
    private readonly HashSet<(string,Variant)> available;
    public Fish[] Fish {get;}
    public FishDexZone[] Zones {get;}
    private static IEnumerable<string> Locations(string raw)
    {
        var match=System.Text.RegularExpressions.Regex.Match(raw,@"^(.*?) \(zone ([A-H](?:, [A-H])*)\)$");
        return match.Success?match.Groups[2].Value.Split(", ").Select(letter=>match.Groups[1].Value+" (zone "+letter+")"):new[]{raw};
    }
    public FishDexCatalogue(IEnumerable<Fish> fish,IEnumerable<Area> areas,IEnumerable<Price> prices,IEnumerable<FishDexProof> proofs)
    {
        Fish=fish.DistinctBy(f=>f.Id).ToArray();var ids=Fish.Select(f=>f.Id).ToHashSet();
        var evidence=proofs.Where(p=>ids.Contains(p.FishId)&&p.Variant is Variant.Normal or Variant.Shiny).ToArray();
        states=evidence.GroupBy(p=>(p.FishId,p.Variant)).ToDictionary(g=>g.Key,g=>new FishDexState(g.Key.FishId,g.Key.Variant,g.ToArray()));
        // A public price documents availability only, never ownership. Unknown Shiny availability is excluded.
        available=Fish.Select(f=>(f.Id,Variant.Normal)).Concat(prices.Where(p=>ids.Contains(p.FishId)&&p.Variant is Variant.Normal or Variant.Shiny).Select(p=>(p.FishId,p.Variant))).Concat(evidence.Where(p=>p.Active).Select(p=>(p.FishId,p.Variant))).ToHashSet();
        var locations=areas.ToArray();
        Zones=Fish.SelectMany(f=>(f.Areas.Length==0?new[]{"Zone non documentée"}:f.Areas).SelectMany(Locations).Distinct().Select(a=>(Name:a,Fish:f)))
            .GroupBy(x=>x.Name).OrderBy(g=>g.Key).Select(g=>new FishDexZone(g.Key,locations.Where(a=>g.Key.Equals(a.Name,StringComparison.OrdinalIgnoreCase)||g.Key.StartsWith(a.Name+" (",StringComparison.OrdinalIgnoreCase)||g.Key.StartsWith(a.Name+" —",StringComparison.OrdinalIgnoreCase)).OrderByDescending(a=>a.Name.Length).FirstOrDefault(),g.Select(x=>x.Fish).DistinctBy(f=>f.Id).ToArray())).ToArray();
    }
    public bool Available(string id,Variant variant)=>available.Contains((id,variant));
    public FishDexState State(string id,Variant variant)=>states.GetValueOrDefault((id,variant))??new(id,variant,[]);
    public FishDexProgress Progress(IEnumerable<Fish>? fish=null,FishDexVariantFilter variants=FishDexVariantFilter.All)
    {
        var ids=(fish??Fish).Select(f=>f.Id).ToHashSet();var keys=available.Where(k=>ids.Contains(k.Item1)&&Includes(variants,k.Item2)).ToArray();
        return new(keys.Count(k=>k.Item2==Variant.Normal&&State(k.Item1,k.Item2).Unlocked),keys.Count(k=>k.Item2==Variant.Normal),keys.Count(k=>k.Item2==Variant.Shiny&&State(k.Item1,k.Item2).Unlocked),keys.Count(k=>k.Item2==Variant.Shiny));
    }
    public static bool Includes(FishDexVariantFilter filter,Variant variant)=>filter switch{FishDexVariantFilter.Normal=>variant==Variant.Normal,FishDexVariantFilter.Shiny=>variant==Variant.Shiny,_=>variant is Variant.Normal or Variant.Shiny};
    public IEnumerable<Variant> MatchingVariants(string id,FishDexCollectionFilter collection,FishDexVariantFilter variants)
    {
        foreach(var variant in new[]{Variant.Normal,Variant.Shiny}){
            if(!Includes(variants,variant)||!Available(id,variant))continue;
            bool unlocked=State(id,variant).Unlocked;
            if(collection==FishDexCollectionFilter.All||collection==FishDexCollectionFilter.Unlocked&&unlocked||collection==FishDexCollectionFilter.Missing&&!unlocked)yield return variant;
        }
    }
    public bool Matches(Fish fish,FishDexCollectionFilter collection,FishDexVariantFilter variants,int stars=0,string query="")=>
        (stars==0||fish.Stars==stars)&&Search.Normalize(fish.Name).Contains(Search.Normalize(query))&&MatchingVariants(fish.Id,collection,variants).Any();
    public bool Matches(Fish f,int filter,int stars,string query)
    {
        if(stars>0&&f.Stars!=stars||!Search.Normalize(f.Name).Contains(Search.Normalize(query)))return false;
        bool n=State(f.Id,Variant.Normal).Unlocked,s=State(f.Id,Variant.Shiny).Unlocked,has=Available(f.Id,Variant.Shiny);
        return filter switch{1=>n||s,2=>!n||has&&!s,3=>!n,4=>has&&!s,5=>n&&(!has||s),_=>true};
    }
}
