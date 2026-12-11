using System.Text.RegularExpressions;

namespace FishaoCompanion.Core;

public sealed record InventoryIdentity(Fish? Fish,string Evidence,Fish[] Candidates,bool Conflict=false);
public static class InventoryRecognition
{
    public static Fish? ResolveName(IEnumerable<string> headers,string description,IEnumerable<Fish> catalogue)=>Analyze(headers,[description],catalogue).Fish;
    public static InventoryIdentity Analyze(IEnumerable<string> headers,IEnumerable<string> descriptions,IEnumerable<Fish> catalogue,string? expectedFishId=null)
    {
        var fish=catalogue.ToArray();var readings=headers.Select(WithoutParentheticalAnnotations).Select(Search.Normalize).Where(s=>s.Length>0).ToArray();var names=readings.Distinct().ToArray();
        var indexed=fish.Select(f=>(Fish:f,Name:Search.Normalize(f.Name),Words:Words(f.Name))).ToArray();
        // A partial word shared by several species is not a reliable identity vote.
        var sharedWords=indexed.SelectMany(e=>e.Words.Split(' ',StringSplitOptions.RemoveEmptyEntries).Distinct().Select(w=>(Word:w,Id:e.Fish.Id)))
            .GroupBy(e=>e.Word).Where(g=>g.Select(e=>e.Id).Distinct().Count()>1).Select(g=>g.Key).ToHashSet(StringComparer.Ordinal);
        var lookup=indexed.GroupBy(f=>f.Name).ToDictionary(g=>g.Key,g=>g.Select(f=>f.Fish).ToArray());
        var bodies=descriptions.Where(d=>!string.IsNullOrWhiteSpace(d)).Select(Words).Distinct().ToArray();
        var subjects=new List<Fish>();var mentioned=new List<Fish>();var subjectReadings=new Dictionary<string,int>();
        foreach(string body in bodies){
            var hits=new List<(Fish Fish,int Start,int Length,bool Subject,bool Primary)>();
            foreach(var entry in indexed){
                for(int start=body.IndexOf(entry.Words,StringComparison.Ordinal);start>=0;start=body.IndexOf(entry.Words,start+1,StringComparison.Ordinal)){
                    int end=start+entry.Words.Length-1;
                    bool leading=start==0||body[..start].Trim()=="the";
                    bool subject=leading||Regex.IsMatch(body[end..],@"^ (?:fish )?(?:is|are|has|have|can|serves|lives|reaches)\b");
                    hits.Add((entry.Fish,start+1,entry.Words.Length-2,subject,leading));
                }
            }
            // Do not mistake a short name embedded in another species for a second identity.
            var full=hits.Where(h=>!hits.Any(other=>other.Start<=h.Start&&other.Start+other.Length>=h.Start+h.Length&&other.Length>h.Length)).ToArray();
            var primary=full.Where(h=>h.Primary).ToArray();
            var identifying=primary.Length>0?primary:full.Where(h=>h.Subject).ToArray();
            mentioned.AddRange(full.Select(h=>h.Fish));subjects.AddRange(identifying.Select(h=>h.Fish));
            foreach(var identified in identifying.Select(h=>h.Fish).DistinctBy(f=>f.Id))subjectReadings[identified.Id]=subjectReadings.GetValueOrDefault(identified.Id)+1;
        }
        var subjectFish=subjects.DistinctBy(f=>f.Id).ToArray();
        var votes=new List<(Fish Fish,bool Exact)>();
        foreach(string name in names){
            if(lookup.TryGetValue(name,out var exact)){
                if(exact.Length!=1)return Result(null,"Nom partagé par plusieurs identifiants.",true);
                votes.Add((exact[0],true));continue;
            }
            if(sharedWords.Contains(name))continue;
            var corrected=Forms(name).Where(lookup.ContainsKey).SelectMany(form=>lookup[form]).DistinctBy(f=>f.Id).ToArray();
            if(corrected.Length==1){votes.Add((corrected[0],false));continue;}
            if(corrected.Length>1)continue;
            int limit=name.Length<=4?1:2;
            var ranked=indexed.Where(f=>Math.Abs(f.Name.Length-name.Length)<=limit).Select(f=>(f.Fish,D:Search.Distance(name,f.Name))).OrderBy(r=>r.D).Take(2).ToArray();
            if(ranked.Length>0&&ranked[0].D<=limit&&(ranked.Length==1||ranked[1].D>ranked[0].D+1))votes.Add((ranked[0].Fish,false));
        }
        if(subjectFish.Length>1||votes.Select(v=>v.Fish.Id).Distinct().Count()>1)return Result(null,"Titre ou description contradictoires : nouvelle lecture nécessaire.",true);
        if(subjectFish.Length==1&&votes.Any(v=>v.Fish.Id!=subjectFish[0].Id))return Result(null,"Le titre et la description désignent des poissons différents.",true);
        if(expectedFishId!=null&&(votes.Any(v=>v.Fish.Id!=expectedFishId)||subjectFish.Any(f=>f.Id!=expectedFishId)))return Result(null,"Lecture incompatible avec le nom mémorisé.",true);
        var exactVote=votes.FirstOrDefault(v=>v.Exact);
        if(exactVote.Fish!=null)return Result(exactVote.Fish,"Nom exact du catalogue.");
        bool Compatible(Fish candidate)=>names.Any(n=>n.Length>=Search.Normalize(candidate.Name).Length*2/3&&Search.Distance(n,candidate.Name)<=Math.Max(2,Search.Normalize(candidate.Name).Length/3+1));
        if(subjectFish.Length==1&&(names.Length==0||Compatible(subjectFish[0])))return Result(subjectFish[0],"Description explicite et titre compatible.");
        if(subjectFish.Length==1){
            string tail=Search.Normalize(Regex.Matches(subjectFish[0].Name,@"[\p{L}\p{N}]+")[^1].Value);
            if(tail.Length>=3&&names.Any(n=>n.Length>=Math.Max(3,tail.Length*2/3)&&Search.Distance(n,tail)<=(tail.Length<=4?1:2)))return Result(subjectFish[0],subjectReadings.GetValueOrDefault(subjectFish[0].Id)>=2?"Deux lectures de description concordantes et fin du titre reconnue.":"Nom complet dans la description explicite et fin du titre reconnue.");
        }
        if(names.Length>0){
            var corroborated=mentioned.DistinctBy(f=>f.Id).Where(Compatible).ToArray();
            if(corroborated.Length==1&&votes.All(v=>v.Fish.Id==corroborated[0].Id))return Result(corroborated[0],"Nom complet dans la description et titre compatible.");
        }
        if(names.Length>=2&&votes.Count==names.Length&&votes.Select(v=>v.Fish.Id).Distinct().Count()==1)return Result(votes[0].Fish,"Plusieurs rendus indépendants concordants.");
        // A complete, distinctive final word can identify a single catalogue species even
        // when the common prefix was dropped (European Anchovy -> ANCHOVY).
        foreach(string name in names.Where(n=>n.Length>=5&&!sharedWords.Contains(n)&&readings.Count(r=>r==n)>=2)){
            var endings=indexed.Where(f=>f.Name!=name&&Search.Normalize(Regex.Matches(f.Fish.Name,@"[\p{L}\p{N}]+")[^1].Value)==name).ToArray();
            if(endings.Length==1&&votes.All(v=>v.Fish.Id==endings[0].Fish.Id)&&subjectFish.All(f=>f.Id==endings[0].Fish.Id))return Result(endings[0].Fish,"Mot distinctif complet confirmé par plusieurs rendus.");
        }
        return Result(null,"Lecture insuffisante : reprise ciblée de la fiche.");
        InventoryIdentity Result(Fish? found,string evidence,bool conflict=false)
        {
            var candidates=found!=null?new[]{found}:fish.OrderByDescending(f=>subjects.Any(s=>s.Id==f.Id)).ThenBy(f=>names.Length==0?int.MaxValue:names.Min(n=>Search.Distance(n,f.Name))).ThenBy(f=>f.Name).Take(5).ToArray();
            return new(found,evidence,candidates,conflict);
        }
    }
    // Stock replacement requires stronger evidence than suggestions or search.
    public static InventoryStack? StrictStack(IEnumerable<string> headers,IEnumerable<string> descriptions,IEnumerable<Fish> catalogue,Variant variant,int? quantity)
    {
        if(quantity is not int count||count is <1 or >100000||variant is not (Variant.Normal or Variant.Shiny))return null;
        var fish=catalogue.ToArray();var names=headers.ToArray();var identity=Analyze(names,descriptions,fish);
        if(identity.Conflict||identity.Fish is not Fish found)return null;
        string name=Search.Normalize(found.Name);
        if(!names.Select(WithoutParentheticalAnnotations).Select(Search.Normalize).Any(n=>n==name))return null;
        return new(found.Id,variant,count);
    }
    // Quest/NPC annotations belong to the title decoration, never to the species.
    // Keep this local to inventory titles: parentheses in zones/descriptions remain meaningful.
    public static string WithoutParentheticalAnnotations(string? text)
    {
        if(string.IsNullOrEmpty(text))return "";
        if(text.IndexOfAny(['(', '（'])<0)return text;
        var clean=new System.Text.StringBuilder(text.Length);int depth=0;
        foreach(char character in text){
            if(character is '(' or '（'){if(depth==0)clean.Append(' ');depth++;}
            else if(character is ')' or '）'&&depth>0)depth--;
            else if(depth==0)clean.Append(character);
        }
        return clean.ToString();
    }
    private static string Words(string text)=>" "+string.Join(" ",Regex.Matches(text,@"[\p{L}\p{N}]+").Select(m=>Search.Normalize(m.Value)))+" ";
    private static HashSet<string> Forms(string name)
    {
        var forms=new HashSet<string>(StringComparer.Ordinal);
        foreach(var value in new[]{name,name.Replace("rn","m"),name.Replace("vv","w"),name.Replace('5','s').Replace('0','o'),name.Replace('1','i'),name.Replace('1','l')}){
            forms.Add(value);if(value.Length>=4&&"il1".Contains(value[^1]))forms.Add(value[..^1]);
        }
        return forms;
    }
}
public sealed class InventoryReadingGate
{
    private readonly int required;
    public InventoryReadingGate(int required=2){if(required<2)throw new ArgumentOutOfRangeException(nameof(required));this.required=required;}
    private InventoryStack? candidate;
    private int stable;
    public bool Observe(InventoryStack? reading)
    {
        if(reading==null){candidate=null;stable=0;return false;}
        if(candidate!=reading){candidate=reading;stable=1;}else stable++;
        return stable>=required;
    }
}
