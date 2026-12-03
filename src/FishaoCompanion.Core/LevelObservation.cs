namespace FishaoCompanion.Core;

public sealed record LevelObservation(int Level,int Percent,DateTimeOffset Utc);
public sealed class LevelObservationGate
{
    private int? candidate;
    private DateTimeOffset first,last;
    private int count;
    public LevelObservation? Observe(LevelObservation? value)
    {
        if(value is null||value.Level is <1 or >10000||value.Percent is <0 or >100){candidate=null;count=0;return null;}
        if(candidate!=value.Level||value.Utc-last>TimeSpan.FromSeconds(8)||value.Utc<=last){candidate=value.Level;first=value.Utc;count=1;}
        else count++;
        last=value.Utc;
        return count>=3&&last-first>=TimeSpan.FromSeconds(2)?value:null;
    }
}
