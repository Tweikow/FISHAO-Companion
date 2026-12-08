namespace FishaoCompanion.Core;
public sealed record EscapedReading(string Context,DateTimeOffset Utc,string Title,bool Panel,bool Foreground,bool NoOtherMenu,bool IsCapture=false);
public sealed class EscapedResultGate
{
    private string? context;private bool latched;private int positive,negative;private DateTimeOffset previous;
    public void SuccessfulResult(){latched=false;positive=negative=0;confirmedId=null;sentId=null;}
    public static bool IsTitle(string value)
    {
        string key=System.Text.RegularExpressions.Regex.Replace(value.ToUpperInvariant(),"[^A-Z]","");
        // The supplied gold-mask replay reads the final exclamation as I. No fuzzy word substitution.
        return key is "THEFISHESCAPED" or "THEFISHESCAPEDI";
    }
    public string? Observe(EscapedReading reading)
    {
        if(!reading.Foreground){positive=0;confirmedId=null;return null;}
        if(context!=reading.Context){context=reading.Context;positive=0;confirmedId=null;}
        bool valid=reading.Panel&&reading.NoOtherMenu&&!reading.IsCapture&&IsTitle(reading.Title);
        if(!valid){positive=0;confirmedId=null;if(!reading.Panel&&++negative>=2)latched=false;return null;}
        negative=0;if(reading.Utc<=previous)return null;previous=reading.Utc;if(latched)return null;if(++positive<2)return null;latched=true;var id=Guid.NewGuid().ToString("N");confirmedId=id;return id;
    }
    private string? confirmedId,sentId;
    // Called only by isolated simulations. The caller supplies acquisition times,
    // an independently fresh qualified reading and the existing configured delay.
    public bool TryEscapeAfterDelay(string id,EscapedReading confirmed,EscapedReading fresh,DateTimeOffset firstSeen,DateTimeOffset now,bool enabled,bool explicitlyAuthorized,Func<string,bool> directedEmitter,TimeSpan? delay=null)
    {
        var wait=delay??TimeSpan.FromMilliseconds(300);
        if(!enabled){confirmedId=null;return false;}
        if(wait<TimeSpan.Zero||firstSeen>confirmed.Utc||now<firstSeen||now-firstSeen<wait)return false;
        return TryEscape(id,confirmed,fresh,now,explicitlyAuthorized,directedEmitter);
    }
    public bool TryEscape(string id,EscapedReading confirmed,EscapedReading fresh,DateTimeOffset now,bool explicitlyAuthorized,Func<string,bool> directedEmitter)
    {
        if(!explicitlyAuthorized||confirmedId!=id||context!=fresh.Context||!confirmed.Foreground||!confirmed.Panel||!confirmed.NoOtherMenu||confirmed.IsCapture||sentId==id||confirmed.Context!=fresh.Context||!fresh.Foreground||!fresh.Panel||!fresh.NoOtherMenu||fresh.IsCapture||!IsTitle(fresh.Title)||!IsTitle(confirmed.Title)||fresh.Utc<=confirmed.Utc||now<fresh.Utc||now-fresh.Utc>TimeSpan.FromMilliseconds(100))return false;
        sentId=id;return directedEmitter(fresh.Context);
    }
}
