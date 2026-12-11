namespace FishaoCompanion.Core;

// A simulation, not live buff detection. Covered casts are declared by the player.
// Wiki: https://www.fishao.net/wiki/gear and /wiki/guides/rarity-and-luck.
// No universal radar multiplier or duration is documented. Optional values are measured inputs.
public sealed record FarmBoostScenario(bool LuckII=false,bool BlueRadar=false,bool MagicWatch=false,
    int? CoveredCasts=null,double? BaseWaitSeconds=null,double? RadarWaitSeconds=null,
    double? OtherSeconds=null,double? RadarBiteFactor=null)
{
    public bool Active=>LuckII||BlueRadar||MagicWatch;
    public int Coverage(int casts)=>Active?Math.Min(casts,CoveredCasts??casts):0;
    public void Validate()
    {
        if(CoveredCasts is <0 or >10000)throw new ArgumentException("Lancers couverts : 0 à 10 000.");
        if(new[]{BaseWaitSeconds,RadarWaitSeconds,OtherSeconds}.Any(v=>v is double x&&(!double.IsFinite(x)||x<0||x>3600)))
            throw new ArgumentException("Durées : 0 à 3600 secondes.");
        if(RadarBiteFactor is double f&&(!double.IsFinite(f)||f<1||f>10))throw new ArgumentException("Facteur radar : 1 à 10.");
    }
    public double? DurationSeconds(int casts)
    {
        var covered=Coverage(casts);var ordinary=casts-covered;
        if(OtherSeconds is not double other)return null;
        var wait=BlueRadar?RadarWaitSeconds:BaseWaitSeconds;
        if(ordinary>0&&BaseWaitSeconds is null||covered>0&&wait is null)return null;
        var seconds=casts*other+ordinary*(BaseWaitSeconds??0)+covered*(wait??0)*(MagicWatch ? .5 : 1);
        return seconds>0?seconds:null;
    }
    public FarmFishEntry[] Apply(FarmFishEntry[] entries,int casts)
    {
        Validate();var covered=Coverage(casts);
        if(covered==0||!LuckII&&(!BlueRadar||RadarBiteFactor is null or 1))return entries;
        // Transform the full eligible pool before any rarity/gear filter. Preserve relative
        // composition for radar; bound total probability. Luck doubles 4/5-star odds,
        // allocating unused mass first, then reducing other odds proportionally if needed.
        var p=entries.Select(e=>e.Probability).ToArray();
        double total=p.Sum();
        if(total>1){for(int i=0;i<p.Length;i++)p[i]/=total;total=1;}
        var baseline=(double[])p.Clone();
        if(BlueRadar&&RadarBiteFactor is double factor&&total>0){
            double scale=Math.Min(factor,1/total);for(int i=0;i<p.Length;i++)p[i]*=scale;
        }
        if(LuckII){
            double rare=0,other=0;for(int i=0;i<p.Length;i++){if(entries[i].Fish.Stars>=4)rare+=p[i];else other+=p[i];}
            double rareScale=rare>0?Math.Min(2,1/rare):1;
            double otherScale=other>0?Math.Clamp((1-rare*rareScale)/other,0,1):1;
            for(int i=0;i<p.Length;i++)p[i]*=entries[i].Fish.Stars>=4?rareScale:otherScale;
        }
        double share=(double)covered/casts;
        return entries.Select((e,i)=>e with{Probability=baseline[i]*(1-share)+p[i]*share}).ToArray();
    }
}
