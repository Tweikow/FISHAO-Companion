using System.Text.RegularExpressions;

namespace FishaoCompanion.Core;

public record SaleBox(double X,double Y,double Width,double Height)
{
    public bool Contains(double x,double y)=>x>=X&&x<=X+Width&&y>=Y&&y<=Y+Height;
}
public record SaleWord(string Text,double X,double Y,double Width,double Height);
public record JohnSaleRow(string FishId,Variant Variant,int Owned,long? UnitPrice,SaleBox Sell);
public record SaleVisualButton(SaleBox Box,long? UnitPrice);
public enum JohnScreenKind { Other, List, Quantity, Success, Uncertain }
public record JohnSaleScreen(JohnScreenKind Kind,JohnSaleRow[] Rows,int? Quantity=null,SaleBox? Ok=null,SaleBox? Input=null,string? SuccessFishId=null,Variant SuccessVariant=Variant.Unknown,string? ConfirmationText=null,string? ExtractedName=null);
public record ObservedManualSale(string Id,string FishId,Variant Variant,int Quantity,long? UnitPrice,DateTimeOffset Utc);
public record UnresolvedManualSale(ObservedManualSale Sale,string Reason,string? Confirmation=null,string? ExtractedName=null,string? EvidencePath=null,string? ConfirmationEvidencePath=null);
public record ManualSaleIssue(DateTimeOffset Utc,string Message);

// Exact catalogue names only. No fuzzy name or numeric substitutions in a stock-changing path.
public static class JohnSaleVisual
{
    private static string Key(string value)=>Regex.Replace(value.ToLowerInvariant(),"[^a-z0-9]","");
    public static bool IsHeader(string value)=>Key(value).StartsWith("johnsbidsfortoday",StringComparison.Ordinal);
    public static int? ContextNumber(string value)
    {
        var match=Regex.Match(value,@"^\s*Count\s+(.+?)\s+fish\s*$",RegexOptions.IgnoreCase|RegexOptions.Singleline);
        return match.Success?ExactNumber(match.Groups[1].Value):null;
    }
    public static int? ExactNumber(string value)
    {
        if(!Regex.IsMatch(value,@"^(?:[0-9]+|[1-9][0-9]{0,2}([, \u00a0\u202f])[0-9]{3}(?:\1[0-9]{3})*)$"))return null;
        return int.TryParse(Regex.Replace(value,@"[, \u00a0\u202f]",""),out int n)?n:null;
    }
    private static (string?,Variant) Identity(string name,Fish[] fish)
    {
        bool shiny=name.StartsWith("Shiny ",StringComparison.OrdinalIgnoreCase);
        if(shiny)name=name[6..];
        var matches=fish.Where(f=>Key(f.Name)==Key(name)).ToArray();
        return matches.Length==1?(matches[0].Id,shiny?Variant.Shiny:Variant.Normal):(null,Variant.Unknown);
    }
    // Keep popup text spatially local: background catalogue rows must never become
    // part of a multi-line name. Punctuation/plurals are grammar, not fuzzy identity.
    public static (string? FishId,Variant Variant,string? Text,string? Name) Confirmation(IReadOnlyList<SaleWord[]> lines,Fish[] fish)
    {
        var readings=new List<(string? Id,Variant Variant,string Text,string Name)>();
        foreach(var line in lines.Where(l=>l.Length>0)){
            string text=string.Join(" ",line.Select(w=>w.Text));
            if(!Regex.IsMatch(text,@"you['’]?ve\s+successfully\s+sold\s+your\b",RegexOptions.IgnoreCase))continue;
            double left=line.Min(w=>w.X),top=line.Min(w=>w.Y),height=line.Max(w=>w.Height);
            var following=lines.Where(l=>l.Length>0&&l.Min(w=>w.Y)>top+height*.5&&l.Min(w=>w.Y)<=top+height*4&&Math.Abs(l.Min(w=>w.X)-left)<=height*2).OrderBy(l=>l.Min(w=>w.Y));
            // End at the first closing punctuation; never read through Ok or a list row.
            foreach(var next in following){if(text.Contains('!'))break;text+=" "+string.Join(" ",next.Select(w=>w.Text));}
            var match=Regex.Match(text,@"you['’]?ve\s+successfully\s+sold\s+your\s+(.+?)\s*!",RegexOptions.IgnoreCase);
            if(!match.Success)continue;
            string name=Regex.Replace(match.Groups[1].Value.Trim(),@"\s*\(\s*s\s*\)\s*$","",RegexOptions.IgnoreCase);
            var id=Identity(name,fish);
            // A plain plural is accepted only when the exact catalogue reading fails.
            // Names genuinely ending in s always get first refusal.
            if(id.Item1==null&&name.EndsWith('s'))id=Identity(name[..^1],fish);
            readings.Add((id.Item1,id.Item2,text,name));
        }
        if(readings.Count!=1)return (null,Variant.Unknown,null,null);
        var r=readings[0];return(r.Id,r.Variant,r.Text,r.Name);
    }
    public static JohnSaleScreen Parse(IReadOnlyList<SaleWord[]> lines,Fish[] fish,IReadOnlyList<SaleVisualButton>? buttons=null)
    {
        string Text(SaleWord[] line)=>string.Join(" ",line.Select(w=>w.Text));
        SaleBox Box(SaleWord[] line)=>new(line.Min(w=>w.X),line.Min(w=>w.Y),line.Max(w=>w.X+w.Width)-line.Min(w=>w.X),line.Max(w=>w.Y+w.Height)-line.Min(w=>w.Y));
        var usable=lines.Where(l=>l.Length>0).ToArray();
        if(!usable.Any(l=>IsHeader(Text(l))))return new(JohnScreenKind.Other,[]);
        if(usable.Any(l=>Key(Text(l)).Contains("successfullysold"))){
            var id=Confirmation(usable,fish);
            return new(id.FishId==null?JohnScreenKind.Uncertain:JohnScreenKind.Success,[],SuccessFishId:id.FishId,SuccessVariant:id.Variant,ConfirmationText:id.Text,ExtractedName:id.Name);
        }
        var titles=usable.Where(l=>Key(Text(l))=="numbertosell").ToArray();
        if(titles.Length>1)return new(JohnScreenKind.Uncertain,[]);
        var title=titles.SingleOrDefault();
        if(title!=null){
            var b=Box(title);double s=b.Width/154d;
            if(s is <.35 or >4)return new(JohnScreenKind.Uncertain,[]);
            var input=new SaleBox(b.X-60*s,b.Y+29*s,248*s,62*s);
            var digits=usable.SelectMany(l=>l).Where(w=>input.Contains(w.X+w.Width/2,w.Y+w.Height/2)).ToArray();
            int? quantity=digits.Length==1&&Regex.IsMatch(digits[0].Text,@"^[0-9]+$")&&int.TryParse(digits[0].Text,out int n)&&n>0?n:null;
            var oks=usable.Where(l=>Key(Text(l))=="ok"&&Box(l).Y>b.Y+80*s&&Box(l).Y<b.Y+155*s&&Math.Abs(Box(l).X+Box(l).Width/2-(b.X+b.Width/2))<65*s).ToArray();
            SaleBox? ok=oks.Length==1?new(b.X+b.Width/2-60*s,Box(oks[0]).Y-10*s,120*s,45*s):null;
            return new(JohnScreenKind.Quantity,[],quantity,ok,input);
        }
        var rows=new List<JohnSaleRow>();
        // Windows OCR may split a long centred label into successive lines. Join
        // only contiguous, centred labels ending in the observed count, and only
        // if the complete result is an exact catalogue name. No nearest match.
        var labels=usable.ToList();
        foreach(var end in usable.Where(l=>Regex.IsMatch(Text(l),@"\([0-9, \u00a0\u202f]+\)$"))){
            var combined=end;var bottom=Box(end);
            for(int i=0;i<2;i++){
                var previous=usable.Where(l=>Box(l).Y+Box(l).Height<=Box(combined).Y+2&&Box(combined).Y-(Box(l).Y+Box(l).Height)<=bottom.Height*1.1&&Math.Abs(Box(l).X+Box(l).Width/2-(bottom.X+bottom.Width/2))<bottom.Height*3).OrderByDescending(l=>Box(l).Y).FirstOrDefault();
                if(previous==null||Text(previous).Contains('(')||IsHeader(Text(previous)))break;
                combined=previous.Concat(combined).ToArray();
                var match=Regex.Match(Text(combined),@"^(.+?)\s*\(([0-9, \u00a0\u202f]+)\)$");
                if(match.Success&&Identity(match.Groups[1].Value.Trim(),fish).Item1!=null){labels.Remove(end);labels.Add(combined);break;}
            }
        }
        foreach(var line in labels){
            var match=Regex.Match(Text(line),@"^(.+?)\s*\(([0-9, \u00a0\u202f]+)\)$");
            if(!match.Success||ExactNumber(match.Groups[2].Value) is not int owned||owned<=0)continue;
            var id=Identity(match.Groups[1].Value.Trim(),fish);if(id.Item1==null)continue;
            var b=Box(line);double rowScale=Math.Clamp(line.Max(w=>w.Height)/25d,.35,4);
            // Bound each row by the next visible name, even when that name is unknown.
            double next=usable.Where(l=>Regex.IsMatch(Text(l),@"^.+\([^()]+\)$")&&Box(l).Y>b.Y+b.Height&&Math.Abs(Box(l).X+Box(l).Width/2-(b.X+b.Width/2))<180*rowScale).Select(l=>Box(l).Y).DefaultIfEmpty(double.PositiveInfinity).Min();
            if(buttons!=null){
                var hits=buttons.Where(button=>button.Box.Y>b.Y+b.Height&&button.Box.Y+button.Box.Height<=next&&button.Box.Y<b.Y+145*rowScale&&button.Box.X>b.X+b.Width/2).ToArray();
                if(hits.Length==1)rows.Add(new(id.Item1,id.Item2,owned,hits[0].UnitPrice,hits[0].Box));
                continue;
            }
            var sells=usable.Where(l=>Regex.IsMatch(Text(l),@"^Sell\s*:\s*([0-9]+)?$",RegexOptions.IgnoreCase)&&Box(l).Y>b.Y&&Box(l).Y+Box(l).Height<=next&&Box(l).Y<b.Y+135*rowScale).ToArray();
            if(sells.Length!=1)continue;
            var sell=Box(sells[0]);double scale=Math.Clamp(sell.Height/22d,.4,3);
            long? price=long.TryParse(sells[0].Last().Text,out long value)&&value>=0?value:null;
            var label=sells[0][0];
            rows.Add(new(id.Item1,id.Item2,owned,price,new(label.X+label.Width+5*scale,sell.Y-12*scale,100*scale,46*scale)));
        }
        return new(rows.Count>0?JohnScreenKind.List:JohnScreenKind.Uncertain,rows.ToArray());
    }
}

public static class JohnSaleButtons
{
    // Connected orange button pixels; neither screen coordinates nor a click target is generated.
    public static SaleBox[] Find(byte[] bgra,int width,int height)
    {
        if(width<=0||height<=0||bgra.Length!=(long)width*height*4)return [];
        bool Orange(int p){int i=p*4;return bgra[i+2]>=215&&bgra[i+1]>=95&&bgra[i+1]<=245&&bgra[i]<=130&&bgra[i+2]-bgra[i+1]>=10;}
        var seen=new bool[width*height];var result=new List<SaleBox>();var queue=new Queue<int>();
        for(int p=0;p<seen.Length;p++){
            if(seen[p]||!Orange(p))continue;seen[p]=true;queue.Enqueue(p);int left=width,right=0,top=height,bottom=0,count=0;
            while(queue.TryDequeue(out int q)){
                int x=q%width,y=q/width;left=Math.Min(left,x);right=Math.Max(right,x);top=Math.Min(top,y);bottom=Math.Max(bottom,y);count++;
                void Add(int v){if(!seen[v]&&Orange(v)){seen[v]=true;queue.Enqueue(v);}}
                if(x>0)Add(q-1);if(x+1<width)Add(q+1);if(y>0)Add(q-width);if(y+1<height)Add(q+width);
            }
            int w=right-left+1,h=bottom-top+1;
            if(w>=35&&h>=12&&w<=350&&h<=150&&w/(double)h is >1.4 and <5&&count>w*h*.35){double pad=Math.Max(1,w*.02);result.Add(new(left-pad,top-pad,w+pad*2,h+pad*2));}
        }
        return result.ToArray();
    }
}

// A gesture sequence lives only in memory. Restart/focus/context loss cannot revive a sale.
public sealed class ManualSaleTracker
{
    private JohnSaleRow? selected;
    private ObservedManualSale? confirmed;
    private DateTimeOffset expires;
    private int evidence;
    private UnresolvedManualSale? unresolved;
    private string? confirmationText,extractedName;
    public UnresolvedManualSale? TakeUnresolved(){var value=unresolved;unresolved=null;return value;}
    public bool Pending=>selected!=null;
    public ObservedManualSale? Candidate=>confirmed;
    public UnresolvedManualSale? CandidateReview=>confirmed==null?null:new(confirmed,"Réussite en attente de confirmation",confirmationText,extractedName);
    public string? Issue {get;private set;}
    public void Cancel(string? issue=null){if(confirmed!=null)unresolved=new(confirmed,issue??"Contexte interrompu avant preuve de réussite",confirmationText,extractedName);selected=null;confirmed=null;evidence=0;confirmationText=null;extractedName=null;Issue=issue;}
    public void Click(JohnSaleScreen screen,double x,double y,DateTimeOffset utc)
    {
        if(screen.Kind==JohnScreenKind.Uncertain){Cancel("Lecture de vente incertaine · stock conservé");return;}
        if(screen.Kind==JohnScreenKind.List){
            Cancel();var rows=screen.Rows.Where(r=>r.Sell.Contains(x,y)).ToArray();
            if(rows.Length==1&&rows[0].Variant!=Variant.Unknown){selected=rows[0];expires=utc.AddMinutes(2);}else Issue="Ligne de vente non identifiée · stock conservé";return;
        }
        if(selected==null)return;
        if(utc>expires){Cancel("Vente expirée · stock conservé");return;}
        if(confirmed!=null){Cancel("Vente interrompue · stock conservé");return;}
        if(screen.Kind!=JohnScreenKind.Quantity){Cancel();return;}
        if(screen.Ok?.Contains(x,y)==true){
            if(screen.Quantity is not int quantity||quantity<=0||quantity>selected.Owned){Cancel("Quantité incertaine · stock conservé");return;}
            confirmed=new(Guid.NewGuid().ToString("N"),selected.FishId,selected.Variant,quantity,selected.UnitPrice,utc);expires=utc.AddSeconds(12);evidence=0;
        }else if(screen.Input?.Contains(x,y)!=true)Cancel();
    }
    public ObservedManualSale? Observe(JohnSaleScreen screen,DateTimeOffset utc)
    {
        if(selected==null)return null;
        if(utc>expires){Cancel("Réussite non confirmée · stock conservé");return null;}
        if(confirmed==null){if(screen.Kind==JohnScreenKind.Other)Cancel();return null;}
        if(screen.ConfirmationText!=null){confirmationText=screen.ConfirmationText;extractedName=screen.ExtractedName;}
        bool success=screen.Kind==JohnScreenKind.Success&&screen.SuccessFishId==selected.FishId&&screen.SuccessVariant==selected.Variant;
        bool decrease=screen.Kind==JohnScreenKind.List&&screen.Rows.Any(r=>r.FishId==selected.FishId&&r.Variant==selected.Variant&&r.Owned==selected.Owned-confirmed.Quantity);
        if(!success&&!decrease){evidence=0;if(screen.Kind is JohnScreenKind.Other or JohnScreenKind.Success||screen.Kind==JohnScreenKind.List&&!screen.Rows.Any(r=>r.FishId==selected.FishId&&r.Variant==selected.Variant&&r.Owned==selected.Owned))Cancel("Réussite incertaine · stock conservé");return null;}
        if(++evidence<2)return null;
        var result=confirmed;confirmed=null;Cancel();return result;
    }
}
