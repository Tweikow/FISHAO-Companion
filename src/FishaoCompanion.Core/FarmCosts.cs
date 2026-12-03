namespace FishaoCompanion.Core;

// Purchase estimates, not an exchange rate or a promise of catches per minute.
public sealed record FarmBudget(double SuccessRate=1,bool BuyEnergy=false,int AvailableEnergy=0,
    long MaxFishcoins=long.MaxValue,DateTimeOffset? PalmPassUntil=null,int Visits=1,bool FreePyramidVisit=false);

public static class FarmCosts
{
    public const string Source="https://www.fishao.net/wiki/guides/trips-and-characters";
    public static long Energy(int needed)
    {
        if(needed is <0 or >10000)throw new ArgumentOutOfRangeException(nameof(needed));
        // Minimum whole-pack purchase, including harmless surplus energy.
        int[] sizes=[5,15,30,60,100],prices=[35,100,185,340,525];
        var costs=new long[needed+101];Array.Fill(costs,long.MaxValue/2);costs[0]=0;
        for(int i=1;i<costs.Length;i++)for(int j=0;j<sizes.Length;j++)if(i>=sizes[j])costs[i]=Math.Min(costs[i],costs[i-sizes[j]]+prices[j]);
        return costs.Skip(needed).Min();
    }
    public static (long Coins,string Description) Access(string area,string spot,DateTimeOffset utc,FarmBudget budget)
    {
        if(area=="palm-island")return budget.PalmPassUntil>utc?(0,"Palm Island : pass actif"):(50,"Palm Island : nouveau pass de 30 jours");
        if(spot.EndsWith("EFPT_COOL_MOUNTAIN_RAFT",StringComparison.Ordinal))return (budget.Visits,"Radeau : 10 min par visite");
        if(spot.EndsWith("EFPT_SEAGULL_HARBOR_BOAT",StringComparison.Ordinal))return (5L*budget.Visits,"Bateau : 15 min par visite");
        if(area=="trout-farm")return (3L*budget.Visits,"Trout Farm : 60 min par visite");
        if(area=="pyramid")return (5L*Math.Max(0,budget.Visits-(budget.FreePyramidVisit?1:0)),"Pyramide : 5 min par visite");
        return (0,"");
    }
}
