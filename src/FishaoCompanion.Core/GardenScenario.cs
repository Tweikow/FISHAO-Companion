namespace FishaoCompanion.Core;

// Published population odds are not calibrated for an individual backyard.
public static class GardenScenario
{
    public const string AreaId="home-backyard";
    public static bool Eligible(Fish fish)=>fish.Areas.Any(a=>a.Equals("Home backyard",StringComparison.OrdinalIgnoreCase)||a.Equals(AreaId,StringComparison.OrdinalIgnoreCase));
    public static Fish[] Members(IEnumerable<Fish> catalogue,IEnumerable<string> ids)
    {
        var selected=ids.ToHashSet(StringComparer.Ordinal);
        return catalogue.Where(f=>Eligible(f)&&selected.Contains(f.Id)).DistinctBy(f=>f.Id).OrderBy(f=>f.Name).ToArray();
    }
    public static FarmPlanData Filter(FarmPlanData data,IEnumerable<Fish> members,bool include,bool gardenOnly=false)
    {
        var ids=members.Where(Eligible).Select(f=>f.Id).ToHashSet(StringComparer.Ordinal);
        return data with {Chances=data.Chances.Where(x=>x.AreaId==AreaId?include&&ids.Contains(x.FishId):!gardenOnly).ToArray()};
    }
    public static Profile ConfirmAccess(Profile player)=>player with{UnlockedAreas=(player.UnlockedAreas??[]).Append(AreaId).Distinct(StringComparer.Ordinal).ToArray()};
}
