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
public record JohnSaleScreen(JohnScreenKind Kind,JohnSaleRow[] Rows,int? Quantity=null,SaleBox? Ok=null,SaleBox? Input=null,string? SuccessFishId=null,Variant SuccessVariant=Variant.Unknown);
public record ObservedManualSale(string Id,string FishId,Variant Variant,int Quantity,long? UnitPrice,DateTimeOffset Utc);

// Exact catalogue names only. No fuzzy name or numeric substitutions in a stock-changing path.
public static class JohnSaleVisual
{
    private static string Key(string value)=>Regex.Replace(value.ToLowerInvariant(),"[^a-z0-9]","");
    public static bool IsHeader(string value)=>Key(value).StartsWith("johnsbidsfortoday",StringComparison.Ordinal);
    public static int? ContextNumber(string value)
    {
        var match=Regex.Match(value,@"^\s*Count\s+([0-9]+)\s+fish\s*$",RegexOptions.IgnoreCase);
        return match.Success&&int.TryParse(match.Groups[1].Value,out int n)?n:null;
    }
    private static (string?,Variant) Identity(string name,Fish[] fish)
    {
        bool shiny=name.StartsWith("Shiny ",StringComparison.OrdinalIgnoreCase);
        if(shiny)name=name[6..];
        var matches=fish.Where(f=>Key(f.Name)==Key(name)).ToArray();
        return matches.Length==1?(matches[0].Id,shiny?Variant.Shiny:Variant.Normal):(null,Variant.Unknown);
    }
    public static JohnSaleScreen Parse(IReadOnlyList<SaleWord[]> lines,Fish[] fish,IReadOnlyList<SaleVisualButton>? buttons=null)
    {
        string Text(SaleWord[] line)=>string.Join(" ",line.Select(w=>w.Text));
        SaleBox Box(SaleWord[] line)=>new(line.Min(w=>w.X),line.Min(w=>w.Y),line.Max(w=>w.X+w.Width)-line.Min(w=>w.X),line.Max(w=>w.Y+w.Height)-line.Min(w=>w.Y));
        var usable=lines.Where(l=>l.Length>0).ToArray();
        if(!usable.Any(l=>IsHeader(Text(l))))return new(JohnScreenKind.Other,[]);
        string all=string.Join(" ",usable.OrderBy(l=>Box(l).Y).Select(Text));
        if(Key(all).Contains("successfullysold")){
            var m=Regex.Match(all,@"You['’]?ve\s+successfully\s+sold\s+your\s+(.+?)\(s\)\s*!",RegexOptions.IgnoreCase);
            var id=m.Success?Identity(m.Groups[1].Value.Trim(),fish):(null,Variant.Unknown);
            return new(id.Item1==null?JohnScreenKind.Uncertain:JohnScreenKind.Success,[],SuccessFishId:id.Item1,SuccessVariant:id.Item2);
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
        foreach(var line in usable){
            var match=Regex.Match(Text(line),@"^(.+?)\s*\(([0-9]+)\)$");
            if(!match.Success||!int.TryParse(match.Groups[2].Value,out int owned)||owned<=0)continue;
            var id=Identity(match.Groups[1].Value.Trim(),fish);if(id.Item1==null)continue;
            var b=Box(line);double rowScale=Math.Clamp(b.Height/25d,.35,4);
            if(buttons!=null){
                var hits=buttons.Where(button=>button.Box.Y>b.Y+b.Height&&button.Box.Y<b.Y+145*rowScale&&button.Box.X>b.X+b.Width/2).ToArray();
                if(hits.Length==1)rows.Add(new(id.Item1,id.Item2,owned,hits[0].UnitPrice,hits[0].Box));
                continue;
            }
            var sells=usable.Where(l=>Regex.IsMatch(Text(l),@"^Sell\s*:\s*([0-9]+)?$",RegexOptions.IgnoreCase)&&Box(l).Y>b.Y&&Box(l).Y<b.Y+135*rowScale).ToArray();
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
    public bool Pending=>selected!=null;
    public string? Issue {get;private set;}
    public void Cancel(string? issue=null){selected=null;confirmed=null;evidence=0;Issue=issue;}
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
        if(confirmed==null){if(screen.Kind!=JohnScreenKind.Quantity)Cancel();return null;}
        bool success=screen.Kind==JohnScreenKind.Success&&screen.SuccessFishId==selected.FishId&&screen.SuccessVariant==selected.Variant;
        bool decrease=screen.Kind==JohnScreenKind.List&&screen.Rows.Any(r=>r.FishId==selected.FishId&&r.Variant==selected.Variant&&r.Owned==selected.Owned-confirmed.Quantity);
        if(!success&&!decrease){evidence=0;if(screen.Kind!=JohnScreenKind.Quantity)Cancel("Réussite incertaine · stock conservé");return null;}
        if(++evidence<2)return null;
        var result=confirmed;Cancel();return result;
    }
}
