using System.Globalization;

namespace FishaoCompanion.Core;

public sealed record FarmFishRule(string FishId,string[] HoursUtc,string[] SeasonsUtc,string Source);
public sealed record FarmProbability(string FishId,string AreaId,string SpotId,string SpotName,double Probability,string Source,DateTimeOffset ObservedUtc);
public sealed record FarmRod(string Name,double Power,int Uses,int Level,int Fishcoins,int Fishbucks,bool InShop,string Source);
public sealed record FarmOddsData(DateTimeOffset ObservedUtc,FarmFishRule[] Fish,FarmProbability[] Chances,FarmRod[] Rods);
public sealed record FarmFishEntry(Fish Fish,Price? Price,double Probability,string Conditions)
{
    public bool ProbabilityKnown {get;init;}=true;
    public string Name=>Fish.Name;
    public string Stars=>new('★',Fish.Stars);
    public string PriceLabel=>Price is null?"Inconnu":$"{Price.Value:N0} FB";
    public string ChanceLabel=>!ProbabilityKnown?"Non documentée":Probability.ToString(Probability<.001?"P3":Probability<.01?"P2":"P1");
    public double? Contribution=>Price is null?null:Price.Value*Probability;
    public double RevenueScale {get;init;}=1;
    public double? ExpectedContribution=>Contribution*RevenueScale;
    public string ContributionLabel=>!ProbabilityKnown?"—":ExpectedContribution is double value?$"{value:N2} FB":"—";
}
public sealed record FarmZoneScore(Area Area,string SpotId,string Name,FarmFishEntry[] Fish,bool Complete)
{
    public double? Score=>Complete?Fish.Sum(f=>f.Contribution??0):null;
    public string ScoreLabel=>Score is double value?$"{value:N2} FB":"Incomplet";
    public string LevelLabel=>Area.Level is int level?$"Niv. {level}":"Accès à vérifier";
}
public static class FarmRanking
{
    // Comfort heuristic: power >= largest target and line >= largest target imply
    // their average covers that size. This is not a game equipment restriction.
    public static FarmRod? RecommendRod(FarmZoneScore zone,IEnumerable<FarmRod> rods,int maximumLevel=10000)
    {
        if(zone.Fish.Any(f=>f.Fish.MaxCm is null))return null;
        double largest=zone.Fish.Max(f=>f.Fish.MaxCm!.Value);
        return rods.Where(r=>(r.InShop||r.Name=="Bamboo rod")&&r.Level<=maximumLevel&&r.Power>=largest)
            .OrderBy(r=>r.Fishcoins).ThenBy(r=>r.Fishbucks).ThenBy(r=>r.Power).FirstOrDefault();
    }
    public static bool Eligible(Fish fish)=>fish.Stars is >=1 and <=3&&fish.Baits.Any(b=>b.Equals("Dough",StringComparison.OrdinalIgnoreCase));
    public static bool Available(FarmFishRule rule,DateTimeOffset utc,bool nowOnly)
    {
        int date=utc.UtcDateTime.Month*100+utc.UtcDateTime.Day;
        bool InRange(int x,int a,int b)=>a<=b?x>=a&&x<=b:x>=a||x<=b;
        bool season=rule.SeasonsUtc.Length==0||rule.SeasonsUtc.Any(s=>{
            var halves=s.Split('-');if(halves.Length!=2)return false;
            bool Parse(string value,out int result){result=0;if(!DateOnly.TryParseExact("2024."+value,"yyyy.MM.dd",CultureInfo.InvariantCulture,DateTimeStyles.None,out var day))return false;result=day.Month*100+day.Day;return true;}
            return Parse(halves[0],out int start)&&Parse(halves[1],out int end)&&InRange(date,start,end);
        });
        if(!season||!nowOnly)return season;
        int minute=utc.UtcDateTime.Hour*60+utc.UtcDateTime.Minute;
        return rule.HoursUtc.Length==0||rule.HoursUtc.Any(s=>{
            var halves=s.Split('-');if(halves.Length!=2)return false;
            bool Parse(string value,bool end,out int result){result=0;if(end&&value=="24:00"){result=1440;return true;}if(!TimeOnly.TryParseExact(value,"HH:mm",CultureInfo.InvariantCulture,DateTimeStyles.None,out var time))return false;result=time.Hour*60+time.Minute;return true;}
            if(!Parse(halves[0],false,out int start)||!Parse(halves[1],true,out int end))return false;
            return start<=end?minute>=start&&minute<end:minute>=start||minute<end;
        });
    }
    public static FarmZoneScore[] Rank(IEnumerable<Fish> catalogue,IEnumerable<Price> prices,IEnumerable<Area> areas,FarmOddsData data,DateTimeOffset utc,bool nowOnly=true)
    {
        var fish=catalogue.Where(Eligible).ToDictionary(f=>f.Id);var locations=areas.ToDictionary(a=>a.Id);var rules=data.Fish.ToDictionary(r=>r.FishId);
        var latest=prices.Where(p=>p.Variant==Variant.Normal).GroupBy(p=>p.FishId).ToDictionary(g=>g.Key,g=>g.OrderByDescending(p=>p.Day).ThenByDescending(p=>p.ObservedUtc).First());
        if(data.Chances.Any(p=>!double.IsFinite(p.Probability)||p.Probability<=0||p.Probability>1)||data.Chances.GroupBy(p=>(p.SpotId,p.FishId)).Any(g=>g.Count()!=1))throw new InvalidDataException("Probabilités wiki invalides.");
        return data.Chances.Where(p=>fish.ContainsKey(p.FishId)&&locations.ContainsKey(p.AreaId)&&rules.TryGetValue(p.FishId,out var rule)&&Available(rule,utc,nowOnly))
            .GroupBy(p=>p.SpotId).Select(g=>{
                var options=g.Select(p=>{var rule=rules[p.FishId];string conditions=string.Join(" · ",rule.HoursUtc.Concat(rule.SeasonsUtc));return new FarmFishEntry(fish[p.FishId],latest.GetValueOrDefault(p.FishId),p.Probability,conditions.Length==0?"Toute l’année · toute la journée":conditions+" (UTC)");}).OrderByDescending(f=>f.Contribution).ThenBy(f=>f.Name).ToArray();
                return new FarmZoneScore(locations[g.First().AreaId],g.Key,g.First().SpotName,options,options.All(f=>f.Price!=null)&&g.Sum(p=>p.Probability)<=1.025);
            }).OrderByDescending(r=>r.Complete).ThenByDescending(r=>r.Score).ThenBy(r=>r.Name).ToArray();
    }
}
