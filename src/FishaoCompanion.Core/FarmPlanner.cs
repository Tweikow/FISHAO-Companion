namespace FishaoCompanion.Core;

public sealed record FarmBait(string Name,string Category,int Uses,int Level,int Fishbucks,int Fishcoins,bool CostKnown,string Source);
public sealed record FarmCatchChance(string FishId,string AreaId,string SpotId,string SpotName,string Category,double Probability,string Source);
public sealed record FarmPlanData(DateTimeOffset ObservedUtc,FarmFishRule[] Fish,FarmCatchChance[] Chances,FarmRod[] Rods,FarmBait[] Baits,string[]? SpecialUnlockFish=null);
public sealed record FarmBaitAlternative(string Name,long CostFb,long CostFc,double Net)
{
    public long TotalCostFc {get;init;}
    public long TotalCostFb {get;init;}
}
public sealed record FarmPlan(FarmZoneScore Zone,FarmBait Bait,FarmRod Rod,int Casts,double Gross,long CostFb,long CostFc,int? LineCm)
{
    public FarmBaitAlternative? CoinBaitAlternative {get;init;}
    public long BaitCostFb {get;init;}
    public long RodCostFb {get;init;}
    public long BaitCostFc {get;init;}
    public long RodCostFc {get;init;}
    public long EnergyCostFb {get;init;}
    public long AccessCostFc {get;init;}
    public string AccessDescription {get;init;}="";
    public double SuccessRate {get;init;}=1;
    public int OmittedSpecies {get;init;}
    public FarmFishEntry[] OtherFish {get;init;}=[];
    public double TargetProbability=>Zone.Fish.Sum(f=>f.Probability);
    public double ExpectedTargets=>Casts*TargetProbability*SuccessRate;
    public double ExpectedOthers=>Casts*OtherFish.Sum(f=>f.Probability)*SuccessRate;
    public double? OtherGross=>OtherFish.Any(f=>f.Price==null)?null:Casts*OtherFish.Sum(f=>f.Contribution??0)*SuccessRate;
    public double? PotentialNet=>OtherGross is double other?Net+other:null;
    public double? CostPerTarget=>ExpectedTargets>0?CostFb/ExpectedTargets:null;
    public double BreakEvenRate=>Gross>0?CostFb/(Gross/SuccessRate):double.PositiveInfinity;
    public string Name=>Zone.Name;
    public string BaitLabel=>Bait.Name;
    public double Net=>Gross-CostFb;
    public string NetLabel=>$"{Net:N0} FB";
    public string CurrencyLabel=>CostFc==0?"Sans FC":$"−{CostFc:N0} FC";
    public string EquipmentLabel=>$"{Rod.Name} · puissance {Rod.Power:N0} · niveau {Rod.Level}";
    public int RequiredLineCm=>(int)Math.Ceiling(Math.Max(0,2*Zone.Fish.Max(f=>f.Fish.MaxCm??0)-Rod.Power));
}
public static class FarmPlanner
{
    public static long PacksCost(int casts,int uses,long price)
    {
        if(casts<=0||uses==0||price<0)throw new ArgumentException("Coût ou durée invalide.");
        return checked((uses<0?1:((casts-1L)/uses+1))*price);
    }
    public static FarmPlan[] Rank(IEnumerable<Fish> catalogue,IEnumerable<Price> prices,IEnumerable<Area> areas,FarmPlanData data,Profile player,DateTimeOffset utc,string? baitName=null,bool allowFishcoins=false,int casts=100,int? lineCm=null,bool nowOnly=true,FarmBudget? budget=null,IEnumerable<int>? rarities=null,bool retainCandidates=false,bool allowMissingPrices=false,FarmBoostScenario? boosts=null)
    {
        if(casts is <1 or >10000)throw new ArgumentException("Nombre de lancers invalide.");
        budget??=new();boosts??=new();boosts.Validate();
        var selected=(rarities??new[]{1,2,3}).ToHashSet();
        if(selected.Any(s=>s is <1 or >5))throw new ArgumentException("Rareté invalide.");
        if(selected.Count==0)return [];
        if(!double.IsFinite(budget.SuccessRate)||budget.SuccessRate<=0||budget.SuccessRate>1||budget.AvailableEnergy<0||budget.MaxFishcoins<0||budget.Visits is <1 or >10000||lineCm is <=0)throw new ArgumentException("Options de farm invalides.");
        int actualLine=lineCm??40;
        long energy=budget.BuyEnergy?FarmCosts.Energy(Math.Max(0,casts-Math.Min(casts,budget.AvailableEnergy))):0;
        var fish=catalogue.Where(f=>f.Stars is >=1 and <=5&&data.SpecialUnlockFish?.Contains(f.Id)!=true).ToDictionary(f=>f.Id);var locations=areas.Where(a=>PlayerProgress.CanFarm(a,player)&&!a.Id.EndsWith("-tournament",StringComparison.Ordinal)).ToDictionary(a=>a.Id);
        var rules=data.Fish.ToDictionary(r=>r.FishId);
        var latest=prices.Where(p=>p.Value>=0&&p.Variant==Variant.Normal&&p.ObservedUtc<=utc&&p.Day<=DateOnly.FromDateTime(utc.UtcDateTime)).GroupBy(p=>p.FishId).ToDictionary(g=>g.Key,g=>g.OrderByDescending(p=>p.Day).ThenByDescending(p=>p.ObservedUtc).First());
        if(data.Chances.Any(c=>!double.IsFinite(c.Probability)||c.Probability<=0||c.Probability>1)||data.Chances.GroupBy(c=>(c.FishId,c.SpotId,c.Category)).Any(g=>g.Count()!=1))throw new InvalidDataException("Probabilités de farm invalides.");
        var plans=new List<FarmPlan>();
        foreach(var pool in data.Chances.Where(c=>fish.ContainsKey(c.FishId)&&locations.ContainsKey(c.AreaId)&&rules.TryGetValue(c.FishId,out var rule)&&FarmRanking.Available(rule,utc,nowOnly)).GroupBy(c=>(c.SpotId,c.Category))){
            var entries=pool.Select(c=>new FarmFishEntry(fish[c.FishId],latest.GetValueOrDefault(c.FishId),c.Probability,string.Join(" · ",rules[c.FishId].HoursUtc.Concat(rules[c.FishId].SeasonsUtc)))).OrderByDescending(f=>f.Contribution).ThenBy(f=>f.Name).ToArray();
            if(pool.Sum(c=>c.Probability)>1.025)continue;
            entries=boosts.Apply(entries,casts);
            var first=pool.First();var zone=new FarmZoneScore(locations[first.AreaId],first.SpotId,first.SpotName,entries,true);
            var access=FarmCosts.Access(first.AreaId,first.SpotId,utc,budget);
            if(access.Coins>0&&!allowFishcoins)continue;
            var rods=data.Rods.Where(r=>r.Level<=player.Level&&double.IsFinite(r.Power)&&r.Power>=0&&r.Uses!=0&&(r.InShop||r.Name=="Bamboo rod")).ToArray();
            var baits=data.Baits.Where(b=>b.Category==first.Category&&b.Level<=player.Level&&b.CostKnown&&b.Uses!=0&&(baitName==null||b.Name==baitName));
            foreach(var bait in baits)foreach(var rod in rods){
                // Count only targets comfortably covered by this equipment; never renormalize.
                var compatible=entries.Where(f=>f.Fish.MaxCm<=(rod.Power+actualLine)/2).ToArray();
                var targets=compatible.Where(f=>selected.Contains(f.Fish.Stars)).ToArray();
                if(targets.Length==0||!allowMissingPrices&&targets.Any(f=>f.Price==null))continue;
                var others=compatible.Where(f=>!selected.Contains(f.Fish.Stars)).ToArray();
                var targetZone=zone with{Fish=targets,Complete=targets.All(f=>f.Price!=null)};
                // Prefer the documented FB price; FC-only purchases still need explicit permission.
                var baitPayments=Payments(bait.Name,bait.Fishbucks,bait.Fishcoins,allowFishcoins);
                var rodPayments=Payments(rod.Name,rod.Fishbucks,rod.Fishcoins,allowFishcoins);
                foreach(var bp in baitPayments)foreach(var rp in rodPayments){
                    long baitFb=PacksCost(casts,bait.Uses,bp.Fb),rodFb=PacksCost(casts,rod.Uses,rp.Fb);
                    long fb=checked(baitFb+rodFb+energy),fc=checked(PacksCost(casts,bait.Uses,bp.Fc)+PacksCost(casts,rod.Uses,rp.Fc)+access.Coins);
                    if(fc>budget.MaxFishcoins)continue;
                    plans.Add(new(targetZone,bait,rod,casts,casts*targets.Sum(f=>f.Contribution??0)*budget.SuccessRate,fb,fc,actualLine){BaitCostFb=baitFb,RodCostFb=rodFb,BaitCostFc=PacksCost(casts,bait.Uses,bp.Fc),RodCostFc=PacksCost(casts,rod.Uses,rp.Fc),EnergyCostFb=energy,AccessCostFc=access.Coins,AccessDescription=access.Description,SuccessRate=budget.SuccessRate,OmittedSpecies=entries.Length-compatible.Length,OtherFish=others});
                }
            }
        }
        if(retainCandidates)return plans.ToArray();
        return plans.GroupBy(p=>(p.Zone.SpotId,p.Bait.Category)).Select(g=>{
            // The dataset documents odds per category, not per bait. Same spot/category/rod
            // means equal effectiveness; a FC-only bait cannot displace an eligible FB/free bait.
            var candidates=g.GroupBy(p=>p.Rod).SelectMany(r=>r.Any(p=>p.BaitCostFc==0)?r.Where(p=>p.BaitCostFc==0):r);
            var best=candidates.OrderByDescending(p=>p.Net).ThenBy(p=>p.CostFc).ThenBy(p=>p.CostFb).ThenBy(p=>p.Bait.Name,StringComparer.Ordinal).ThenBy(p=>p.Rod.Name,StringComparer.Ordinal).First();
            var optional=g.Where(p=>p.Rod==best.Rod&&p.BaitCostFc>0).OrderByDescending(p=>p.Net).ThenBy(p=>p.CostFc).FirstOrDefault();
            return best.BaitCostFc==0&&optional!=null?best with{CoinBaitAlternative=new(optional.Bait.Name,optional.BaitCostFb,optional.BaitCostFc,optional.Net){TotalCostFc=optional.CostFc,TotalCostFb=optional.CostFb}}:best;
        }).OrderByDescending(p=>p.Net).ThenBy(p=>p.CostFc).ThenBy(p=>p.Name).ToArray();
    }
    private static (long Fb,long Fc)[] Payments(string name,int fb,int fc,bool allowFc)
    {
        var options=new List<(long,long)>();if(fb==0&&fc==0&&name is ("Hook" or "Dough" or "Bamboo rod"))options.Add((0,0));
        if(fb>0)options.Add((fb,0));else if(fc>0&&allowFc)options.Add((0,fc));return options.ToArray();
    }
}
