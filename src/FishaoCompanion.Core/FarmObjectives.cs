namespace FishaoCompanion.Core;
public enum FarmObjective { NetPerThousand,NetPerHour,CaptureSpeed,RareFish,NormalDex,ShinyDex }
public enum DiscoveryPriority { Discoveries,Cost,Speed }
public sealed record FarmAdvice(FarmPlan Plan,FarmObjective Objective,double? Score,string Unit,string Reason,double? CastsPerHour,string CadenceSource,FarmFishEntry[] Missing,double? DiscoveryProbability,double? ExpectedDiscoveries,double? MeanCasts,double? EstimatedHours,FishingPerformance? Observed,StatisticsResult? Personal=null)
{
    public Variant TargetVariant=>Objective==FarmObjective.ShinyDex?Variant.Shiny:Variant.Normal;
    public double? NetPerHour=>CastsPerHour is {} rate&&Plan.Zone.Complete?Plan.Net*rate/Plan.Casts:null;
    public double? AtLeastOne=>DiscoveryProbability is {} p?FarmObjectives.AtLeastOne(p,Plan.Casts):null;
}
public static class FarmObjectives
{
    public static double AtLeastOne(double probability,int casts){if(!double.IsFinite(probability)||probability is <0 or >1||casts<1)throw new ArgumentOutOfRangeException();return probability==1?1:1-Math.Pow(1-probability,casts);}
    public static FarmAdvice[] Rank(IEnumerable<FarmPlan> plans,FarmObjective objective,FishDexCatalogue dex,StatisticsProjection statistics,DiscoveryPriority priority=DiscoveryPriority.Discoveries,double? hypotheticalCastsPerHour=null)
    {
        if(hypotheticalCastsPerHour is <=0||hypotheticalCastsPerHour is {} n&&!double.IsFinite(n))throw new ArgumentException("Cadence hypothétique invalide.");
        var cache=new Dictionary<(string,string),StatisticsResult>();var rows=new List<FarmAdvice>();
        foreach(var plan in plans){
            if(objective==FarmObjective.RareFish&&!plan.Zone.Fish.Any(f=>f.Fish.Stars>=4))continue;
            var key=(plan.Zone.Name,plan.Bait.Name);if(!cache.TryGetValue(key,out var data)){data=statistics.Build(new(Area:key.Item1,Bait:key.Item2));if(data.Catches.Length==0&&plan.Zone.Name==plan.Zone.Area.Name)data=statistics.Build(new(Area:plan.Zone.Area.Name,Bait:key.Item2));cache[key]=data;}
            var observed=data.Performances.FirstOrDefault();double? cadence=null;string source="Cadence inconnue";
            // Do not transfer a cadence between different or undocumented equipment.
            var sessionIds=data.Catches.Select(c=>statistics.SessionOf("Catch",c.Id,c.SessionId)).Distinct().ToArray();
            bool equipment=sessionIds.Length>0&&sessionIds.All(id=>statistics.Data.Sessions.Any(s=>s.Session.Id==id&&s.Equipment!=null&&Search.Normalize(s.Equipment).Contains(Search.Normalize(plan.Rod.Name))&&Search.Normalize(s.Equipment).Contains("ligne"+(plan.LineCm??40)+"cm",StringComparison.Ordinal)));
            if(data.SuccessRate!=null&&data.ObservedSeconds is >0&&equipment){cadence=data.Attempts.Length*3600/data.ObservedSeconds.Value;source="Cadence personnelle observée · matériel déclaré concordant";}
            if(hypotheticalCastsPerHour is {} declared){cadence=declared;source="Simulation hypothétique · non enregistrée comme performance";}
            Variant variant=objective==FarmObjective.ShinyDex?Variant.Shiny:Variant.Normal;
            var missing=plan.Zone.Fish.Where(f=>dex.Available(f.Fish.Id,variant)&&!dex.State(f.Fish.Id,variant).Unlocked).ToArray();
            if(objective is FarmObjective.NormalDex or FarmObjective.ShinyDex&&missing.Length==0)continue;
            double p=missing.Sum(f=>f.Probability)*plan.SuccessRate;double? discovery=objective==FarmObjective.NormalDex&&p is >=0 and <=1?p:null;
            double? unique=discovery==null?null:missing.Sum(f=>AtLeastOne(f.Probability*plan.SuccessRate,plan.Casts));
            double? mean=discovery is >0?1/discovery:null;
            double? score=objective switch{
                FarmObjective.NetPerThousand=>plan.Zone.Complete?plan.Net*1000/plan.Casts:null,
                FarmObjective.NetPerHour=>plan.Zone.Complete&&cadence!=null?plan.Net*cadence/plan.Casts:null,
                FarmObjective.CaptureSpeed=>cadence is {} speed?(plan.ExpectedTargets+plan.ExpectedOthers)*speed/plan.Casts:plan.ExpectedTargets+plan.ExpectedOthers,
                FarmObjective.RareFish=>plan.Casts*plan.Zone.Fish.Where(f=>f.Fish.Stars>=4).Sum(f=>f.Probability)*plan.SuccessRate,
                FarmObjective.NormalDex=>priority switch{DiscoveryPriority.Cost=>unique is >0?-plan.CostFb/unique:null,DiscoveryPriority.Speed=>cadence!=null&&discovery!=null?cadence*discovery:null,_=>unique},
                _=>null};
            string unit=objective switch{FarmObjective.NetPerThousand=>"FB / 1 000 lancers",FarmObjective.NetPerHour=>"FB / heure estimée",FarmObjective.CaptureSpeed=>cadence==null?$"captures attendues / {plan.Casts} lancers":"captures attendues / heure",FarmObjective.RareFish=>$"cibles 4–5 ★ / {plan.Casts} lancers",FarmObjective.NormalDex=>priority==DiscoveryPriority.Cost?"− FB / découverte attendue":priority==DiscoveryPriority.Speed?"probabilité ciblée × lancers/h":"nouvelles espèces attendues",_=>"Shiny : probabilités non documentées"};
            string reason=objective==FarmObjective.ShinyDex?"Variantes accessibles manquantes ; aucun taux Shiny inventé, aucun classement probabiliste précis.":score==null?"Données insuffisantes pour cet objectif ; stratégies compatibles conservées.":objective is FarmObjective.NormalDex?"Espèces manquantes seulement ; hypothèse de lancers indépendants à probabilités constantes, événements exclusifs par lancer, espérance sans garantie.":"Classement sur l’objectif choisi ; probabilités et coûts de tous les lancers conservés, FC séparés.";
            rows.Add(new(plan,objective,score,unit,reason,cadence,source,missing,discovery,unique,mean,mean!=null&&cadence is >0?mean/cadence:null,observed,data));
        }
        return rows.OrderByDescending(x=>x.Score.HasValue).ThenByDescending(x=>x.Score).ThenBy(x=>x.Plan.CostFc).ThenBy(x=>x.Plan.CostFb).ThenBy(x=>x.Plan.Name,StringComparer.Ordinal).GroupBy(x=>(x.Plan.Zone.SpotId,x.Plan.Bait.Category)).Select(g=>g.First()).ToArray();
    }
}
