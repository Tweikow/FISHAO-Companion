using System.Text.RegularExpressions;
using FishaoCompanion.Core;
namespace FishaoCompanion.Tests;
public static class JohnSaleReference150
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
            var match=Regex.Match(Text(line),@"^(.+?)\s*\(([0-9, \u00a0\u202f]+)\)$");
            if(!match.Success||ExactNumber(match.Groups[2].Value) is not int owned||owned<=0)continue;
            var id=Identity(match.Groups[1].Value.Trim(),fish);if(id.Item1==null)continue;
            var b=Box(line);double rowScale=Math.Clamp(b.Height/25d,.35,4);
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

