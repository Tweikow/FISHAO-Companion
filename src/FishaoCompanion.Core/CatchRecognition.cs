using System.Globalization;
using System.Text.RegularExpressions;

namespace FishaoCompanion.Core;

public record RecognizedCatch(string FishId,string Name,Variant Variant,double? SizeCm,int? Xp,string? ObservationId=null,DateTimeOffset? ObservedUtc=null)
{
    public string Signature => $"{FishId}/{Variant}/{SizeCm?.ToString("0.##",CultureInfo.InvariantCulture)??"?"}";
}
public record CaptureReading(bool PanelPresent,RecognizedCatch? Catch,string? Issue=null,bool ExactName=false);

public static class CatchRecognition
{
    public static CaptureReading Parse(string text,IEnumerable<Fish> catalogue,bool allowUnknownSize=false,bool ignoreXp=false)
    {
        var titles=Regex.Matches(text,"(?im)^\\s*(?<name>[^\\r\\n]+?)\\s+['’\"]?(?:[CG]AUGHT|CAPTUR[ÉE])\\s*[!Il1.]*\\s*$");
        if(titles.Count==0)return new(false,null);
        var fish=catalogue.ToArray();var resolved=new List<(Fish Fish,bool Exact,bool Shiny,string Raw)>();
        foreach(Match title in titles){
            string raw=title.Groups["name"].Value.Trim();bool markedShiny=Regex.IsMatch(raw,@"\bshiny\b",RegexOptions.IgnoreCase);
            string name=Regex.Replace(raw,@"\bshiny\b","",RegexOptions.IgnoreCase).Trim(' ','!','✦','★','\'','’');var normalized=Search.Normalize(name);
            var exact=fish.Where(f=>Search.Normalize(f.Name)==normalized).ToArray();Fish? found=exact.Length==1?exact[0]:null;
            // Outline-font m is frequently segmented as rn (Bream -> Brearn). Only resolve to a known unique species.
            if(found==null&&exact.Length==0&&normalized.Contains("rn")){var corrected=fish.Where(f=>Search.Normalize(f.Name)==normalized.Replace("rn","m")).ToArray();if(corrected.Length==1)found=corrected[0];}
            // The outline and exclamation mark can add a final vertical stroke: DAB -> DABI.
            // Restrict this correction to a unique real name, rather than inventing a species.
            if(found==null&&normalized.Length>=4&&"il1".Contains(normalized[^1])){
                var corrected=fish.Where(f=>Search.Normalize(f.Name)==normalized[..^1]).ToArray();
                if(corrected.Length==1)found=corrected[0];
            }
            found??=exact.Length==0?Search.UnambiguousMatch(fish,name):null;
            if(found!=null)resolved.Add((found,exact.Length==1,markedShiny,normalized));
        }
        if(resolved.Count==0||resolved.Select(r=>r.Fish.Id).Distinct().Count()!=1||resolved.Select(r=>r.Shiny).Distinct().Count()!=1)return new(true,null,"Poisson non reconnu ou lectures du nom contradictoires.");
        var match=resolved[0].Fish;bool shiny=resolved[0].Shiny;
        bool verified=resolved.Any(r=>r.Exact)||resolved.Select(r=>r.Raw).Distinct().Count()>=2;
        var sizes=Regex.Matches(text,@"(?<![\d.,])(?<size>\d{1,4}(?:[.,]\d{1,2})?)\s*c\s*m\b",RegexOptions.IgnoreCase)
            .Select(m=>double.Parse(m.Groups["size"].Value.Replace(',','.'),CultureInfo.InvariantCulture)).Distinct().ToArray();
        double? size=sizes.Length==1?sizes[0]:null;
        if(!size.HasValue&&!allowUnknownSize)return new(true,null,"Taille illisible ou ambiguë : capture non enregistrée.");
        if(size is double measured&&(measured<=0||measured<match.MinCm||measured>match.MaxCm)){
            if(!allowUnknownSize)return new(true,null,"Taille hors de la plage connue : capture non enregistrée.");
            size=null;
        }
        var xp=Regex.Match(text,@"\b(?<xp>\d+)\s*(?:exp|xp)\b",RegexOptions.IgnoreCase);
        int? experience=!ignoreXp&&xp.Success&&int.TryParse(xp.Groups["xp"].Value,out int value)?value:null;
        return new(true,new(match.Id,match.Name,shiny?Variant.Shiny:Variant.Normal,size,experience),ExactName:verified);
    }
}

// Presence, recognition and absence are distinct: transient OCR errors never re-arm a recorded panel.
public sealed class CaptureEventGate(string? persistedSignature=null,bool nameOnly=false)
{
    private string? recorded=nameOnly?Identity(persistedSignature):persistedSignature;
    private bool resuming=persistedSignature!=null;
    private string? candidate;
    private int stable,absent;
    private long? sequence;
    public bool Observe(CaptureReading reading,bool acceptExactSingleFrame=false,long? panelSequence=null)
    {
        // A producer sequence survives a full OCR queue: the absence marker itself may be lost.
        if(panelSequence.HasValue){
            if(sequence.HasValue&&panelSequence.Value>sequence.Value){recorded=null;resuming=false;candidate=null;stable=0;absent=0;}
            sequence=panelSequence;
        }
        if(!reading.PanelPresent){candidate=null;stable=0;if(++absent>=3){recorded=null;resuming=false;}return false;}
        absent=0;
        if(reading.Catch==null){candidate=null;stable=0;return false;}
        string signature=nameOnly?Identity(reading.Catch.Signature)!:reading.Catch.Signature;
        if(recorded!=null){if(resuming&&!SameRecordedIdentity(recorded,signature)){recorded=null;resuming=false;}else return false;}
        if(candidate!=signature){candidate=signature;stable=1;}else stable++;
        if(stable<(acceptExactSingleFrame&&reading.ExactName?1:2))return false;
        recorded=signature;resuming=false;return true;
    }
    private static string? Identity(string? signature){if(signature==null)return null;var parts=signature.Split('/');return parts.Length>=2?parts[0]+"/"+parts[1]:signature;}
    private static bool SameRecordedIdentity(string a,string b)=>a==b||((a.EndsWith("/?")||b.EndsWith("/?"))&&a[..a.LastIndexOf('/')]==b[..b.LastIndexOf('/')]);
    public bool IsRecorded(RecognizedCatch item)=>recorded!=null&&SameRecordedIdentity(recorded,nameOnly?Identity(item.Signature)!:item.Signature);
    public void RetryAfterSaveFailure(){recorded=null;candidate=null;stable=0;}
}
