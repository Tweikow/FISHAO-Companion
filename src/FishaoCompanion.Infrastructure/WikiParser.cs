using AngleSharp.Dom;
using AngleSharp.Html.Parser;
using FishaoCompanion.Core;
using System.Text.RegularExpressions;

namespace FishaoCompanion.Infrastructure;

public static partial class WikiParser
{
    private static readonly HtmlParser Parser = new();
    public static string Text(IElement e) => Regex.Replace(e.TextContent,@"\s+"," ").Trim();
    private static int Stars(IElement row) => int.TryParse(Regex.Match(row.QuerySelector("[aria-label*='of 5 stars']")?.GetAttribute("aria-label")??"",@"^\d").Value,out var n)?n:0;
    private static string Id(IElement a) => Regex.Match(a.GetAttribute("href")??"",@"/wiki/fish/(\d+)").Groups[1].Value;
    public static Fish[] Fish(string html)
    {
        var doc=Parser.ParseDocument(html);var result=new List<Fish>();
        foreach(var row in doc.QuerySelectorAll("table tbody tr")){
            var cells=row.QuerySelectorAll("td");var a=row.QuerySelector("a[href^='/wiki/fish/']");if(a is null||cells.Length<6)continue;
            var size=Regex.Match(Text(cells[3]),@"([\d.]+)\s*-\s*([\d.]+)\s*cm");
            if(!size.Success||Stars(row)==0)throw new InvalidDataException("Structure du catalogue modifiée : taille ou rareté absente.");
            result.Add(new(Id(a),Text(a),Stars(row),double.Parse(size.Groups[1].Value,System.Globalization.CultureInfo.InvariantCulture),double.Parse(size.Groups[2].Value,System.Globalization.CultureInfo.InvariantCulture),
                FishingAreas(Text(cells[4])),cells[5].QuerySelectorAll("img[alt]").Select(x=>x.GetAttribute("alt")!).Distinct().ToArray(),"https://www.fishao.net"+a.GetAttribute("href"),RarityMultiplier:PublishedRarity(row)));
        }
        if(result.Count==0)throw new InvalidDataException("Aucun poisson reconnu. Import abandonné ; anciennes données conservées.");return result.ToArray();
    }
    private static int? PublishedRarity(IElement row)
    {
        var text=string.Join(" ",row.QuerySelectorAll("[title]").Select(e=>e.GetAttribute("title")));
        var match=Regex.Match(text,@"\b(\d+) times rarer than other [1-5] star fish\b",RegexOptions.IgnoreCase);
        return match.Success&&int.TryParse(match.Groups[1].Value,out int value)&&value is >1 and <=10000?value:null;
    }
    public static string[] FishingAreas(string text)
    {
        var result=new List<string>();int depth=0,start=0;
        for(int i=0;i<text.Length;i++){
            if(text[i]=='(')depth++;else if(text[i]==')')depth=Math.Max(0,depth-1);
            else if(text[i]==','&&depth==0){string part=text[start..i].Trim();if(part.Length>0)result.Add(part);start=i+1;}
        }
        string last=text[start..].Trim();if(last.Length>0)result.Add(last);return result.Distinct(StringComparer.OrdinalIgnoreCase).ToArray();
    }
    public static (Fish[] Fish,Price[] Prices) Market(string html,DateTimeOffset observed)
    {
        var doc=Parser.ParseDocument(html);var fish=new List<Fish>();var prices=new List<Price>();
        foreach(var row in doc.QuerySelectorAll("table tbody tr")) {
            var cells=row.QuerySelectorAll("td");var a=row.QuerySelector("a[href^='/wiki/fish/']");if(a is null||cells.Length<6)continue;
            string id=Id(a); if(id.Length==0||Stars(row)==0)throw new InvalidDataException("Structure du marché modifiée.");
            var f=new Fish(id,Text(a),Stars(row),null,null,[],[],"https://www.fishao.net"+a.GetAttribute("href"));fish.Add(f);
            double? change=null;var raw=Text(cells[4]);var digits=Regex.Match(raw,@"\d+(?:\.\d+)?");if(digits.Success)change=double.Parse(digits.Value,System.Globalization.CultureInfo.InvariantCulture)*(raw.Contains('▼')||raw.Contains('-')?-1:1);
            for(int i=0;i<2;i++){
                if(!long.TryParse(Regex.Replace(Text(cells[i==0?3:5]),@"[^0-9]",""),out long value))throw new InvalidDataException("Prix non entier ; import abandonné.");
                prices.Add(new(id,i==0?Variant.Normal:Variant.Shiny,DateOnly.FromDateTime(observed.UtcDateTime),value,i==0?change:null,observed,"https://www.fishao.net/wiki/market"));
            }
        }
        if(prices.Count==0)throw new InvalidDataException("Aucun prix reconnu. Anciennes observations conservées.");
        // The same public HTML contains the complete published price map in its hydration payload.
        // Parse numeric literals only; never execute scripts or query a private endpoint.
        var listed=prices.Select(p=>p.FishId).ToHashSet();
        foreach(Match item in Regex.Matches(html,"\"(?<id>\\d+)\":\\{price:(?<normal>\\d+),shiny:(?<shiny>\\d+),change:(?<change>-?\\d+)\\}")){
            string id=item.Groups["id"].Value;if(!listed.Add(id))continue;
            foreach(var variant in new[]{Variant.Normal,Variant.Shiny})prices.Add(new(id,variant,DateOnly.FromDateTime(observed.UtcDateTime),long.Parse(item.Groups[variant==Variant.Normal?"normal":"shiny"].Value),variant==Variant.Normal?double.Parse(item.Groups["change"].Value,System.Globalization.CultureInfo.InvariantCulture):null,observed,"https://www.fishao.net/wiki/market"));
        }
        return(fish.ToArray(),prices.ToArray());
    }
    public static Area[] Areas(string html)
    {
        var doc=Parser.ParseDocument(html);var result=new List<Area>();
        foreach(var a in doc.QuerySelectorAll("section a")) {
            var title=a.QuerySelector("div.font-bold");var pill=a.QuerySelector("span.pill");if(title is null||pill is null)continue;
            string name=Text(title),requirement=Text(pill);var level=Regex.Match(requirement,@"Level (\d+)");
            var id=Regex.Replace(name.ToLowerInvariant(),@"[^a-z0-9]+","-");
            result.Add(new(id,name,level.Success?int.Parse(level.Groups[1].Value):null,requirement,!level.Success&&requirement!="Open to all" || new[]{"Trout Farm","Pyramid","Lost Valley","Little Rio","Pirate Cave","Furniture Factory","Club area","Home backyard"}.Contains(name),"https://www.fishao.net/wiki/areas"));
        }
        if(result.Count==0)throw new InvalidDataException("Structure des zones non reconnue.");return result.DistinctBy(a=>a.Id).ToArray();
    }
    public static Gear[] Gear(string html)
    {
        var doc=Parser.ParseDocument(html);var result=new List<Gear>();
        foreach(var section in doc.QuerySelectorAll("section.card")) {
            string category=section.QuerySelector("h2")?.TextContent??"";
            foreach(var row in section.QuerySelectorAll("tbody tr")) {
                var cells=row.QuerySelectorAll("td");if(cells.Length<3)continue;
                var title=cells[1].QuerySelector("div.font-bold");if(title==null)continue;
                string name=Text(title);var prices=cells[^1].QuerySelectorAll("img[alt]").Select(i=>i.GetAttribute("alt"));
                var details=string.Join(" · ",cells.Skip(1).SkipLast(1).Select(Text));
                // Names such as Plug and Shad are shared by distinct official items.
                // The public wiki image path carries the stable item identifier.
                string imagePath=cells[0].QuerySelector("img")?.GetAttribute("src")??"";
                string itemId=Regex.Match(imagePath,@"/(\d+)\.png$").Groups[1].Value;
                if(itemId.Length==0)throw new InvalidDataException("Identifiant d'équipement officiel absent ; import arrêté.");
                result.Add(new(category.ToLowerInvariant()+"-"+itemId,name,category,details,Text(cells[^1])+" "+string.Join(" / ",prices),"https://www.fishao.net/wiki/gear"));
            }
        }
        if(result.Count==0)throw new InvalidDataException("Structure des équipements non reconnue.");return result.ToArray();
    }
    public static DataBundle Combine(Fish[] catalogue,(Fish[] Fish,Price[] Prices) market,Area[] areas,Gear[] gear,IEnumerable<Fish>? existing=null)
    {
        var fish=market.Fish.Concat(existing??[]).Concat(catalogue).GroupBy(f=>f.Id).Select(g=>g.Last()).ToArray();
        var known=fish.Select(f=>f.Id).ToHashSet();return new(1,fish,areas,gear,market.Prices.Where(p=>known.Contains(p.FishId)).ToArray());
    }
}
