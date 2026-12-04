namespace FishaoCompanion.Core;

public enum QteTrialOutcome { Win, Loss, Unknown, Interrupted }
public sealed record QteTrialResult(int Number,long StartedMs,long EndedMs,int Samples,double MinimumGreenWidth,double MaximumGreenWidth,QteTrialOutcome Outcome);
public sealed record QteTrialStatistics(int Attempts,int Wins,int Losses,int Unknown,int Interrupted,double? ConservativeWinRate,double? WilsonLower95,bool ObservedTargetMet,bool LowerBoundMeetsTarget)
{
    public static QteTrialStatistics From(IEnumerable<QteTrialResult> trials)
    {
        var all=trials.ToArray();int n=all.Length,w=all.Count(t=>t.Outcome==QteTrialOutcome.Win);
        double p=n==0?0:w/(double)n,z=1.959963984540054,z2=z*z;
        double lower=n==0?0:(p+z2/(2*n)-z*Math.Sqrt(p*(1-p)/n+z2/(4*n*n)))/(1+z2/n);
        return new(n,w,all.Count(t=>t.Outcome==QteTrialOutcome.Loss),all.Count(t=>t.Outcome==QteTrialOutcome.Unknown),all.Count(t=>t.Outcome==QteTrialOutcome.Interrupted),n==0?null:p,n==0?null:lower,n>=20&&p>=.8,n>=20&&lower>=.8);
    }
}

// Every detected QTE stays in the denominator, including uncertain or interrupted
// outcomes. Disappearance alone is never labelled a loss or a win.
public sealed class QteTrialTracker
{
    public List<QteTrialResult> Results {get;}=[];
    public bool Active {get;private set;}
    private long started,lastSeen;
    private int samples;
    private double minWidth,maxWidth;
    private bool interrupted,success,escaped;
    public QteTrialResult? Observe(FishingQteReading? reading,bool foreground,bool resultVisible,long nowMs,bool escapeVisible=false)
    {
        if(reading!=null&&foreground){
            if(!Active){Active=true;started=nowMs;samples=0;minWidth=double.MaxValue;maxWidth=0;interrupted=false;success=false;escaped=false;}
            lastSeen=nowMs;samples++;double width=reading.GreenRight-reading.GreenLeft;minWidth=Math.Min(minWidth,width);maxWidth=Math.Max(maxWidth,width);
        }
        if(!Active)return null;
        if(!foreground)interrupted=true;
        if(reading==null&&foreground&&resultVisible)success=true;
        if(reading==null&&foreground&&escapeVisible)escaped=true;
        return reading==null&&nowMs-lastSeen>=600?Finish(nowMs):null;
    }
    public QteTrialResult? Finish(long nowMs,bool stopped=false)
    {
        if(!Active)return null;
        Active=false;var result=new QteTrialResult(Results.Count+1,started,nowMs,samples,minWidth,maxWidth,interrupted||stopped?QteTrialOutcome.Interrupted:success&&escaped?QteTrialOutcome.Unknown:success?QteTrialOutcome.Win:escaped?QteTrialOutcome.Loss:QteTrialOutcome.Unknown);
        Results.Add(result);return result;
    }
}

public static class QteOutcomeEvidence
{
    public static bool IsEscape(string text)
    {
        string normalized=Search.Normalize(text);
        return normalized.Contains("fishescaped",StringComparison.Ordinal)
            &&(normalized.Contains("itescaped",StringComparison.Ordinal)||normalized.Contains("fishwasreallystrong",StringComparison.Ordinal))
            &&(normalized.Contains("anotherrod",StringComparison.Ordinal)||normalized.Contains("fishingline",StringComparison.Ordinal)||normalized.Contains("upgradeline",StringComparison.Ordinal));
    }
}
