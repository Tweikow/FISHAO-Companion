using System.Globalization;
using System.Text;
using System.Text.Json;
using FishaoCompanion.Core;

namespace FishaoCompanion.Infrastructure;

public static class Exchange
{
    public static DataBundle ReadJson(string path)
    {
        if(new FileInfo(path).Length>100_000_000)throw new InvalidDataException("Fichier trop volumineux.");
        return JsonSerializer.Deserialize<DataBundle>(File.ReadAllText(path),Store.Json)??throw new InvalidDataException("Fichier JSON vide.");
    }
    public static void ExportJson(Store store,string path)=>File.WriteAllText(path,JsonSerializer.Serialize(store.Export(),Store.Json));
    public static void ExportCsv(IEnumerable<Price> prices,string path)
    {
        var lines=new List<string>{"FishId,Variant,Day,Value,PublishedChange,ObservedUtc,Source,DateBasis"};
        lines.AddRange(prices.OrderBy(p=>p.Day).ThenBy(p=>p.FishId).Select(p=>string.Join(',',new[]{p.FishId,p.Variant.ToString(),p.Day.ToString("yyyy-MM-dd"),p.Value.ToString(CultureInfo.InvariantCulture),p.PublishedChange?.ToString(CultureInfo.InvariantCulture)??"",p.ObservedUtc.ToString("O"),p.Source,p.DateBasis}.Select(Quote))));
        File.WriteAllLines(path,lines,new UTF8Encoding(true));
    }
    private static string Quote(string text)=>"\""+text.Replace("\"","\"\"")+"\"";
    public static Price[] ReadCsv(string path)
    {
        var lines=File.ReadAllLines(path); if(lines.Length<2||lines[0].TrimStart('\ufeff')!="FishId,Variant,Day,Value,PublishedChange,ObservedUtc,Source,DateBasis")throw new InvalidDataException("En-tête CSV attendu : FishId,Variant,Day,Value,PublishedChange,ObservedUtc,Source,DateBasis");
        return lines.Skip(1).Where(l=>!string.IsNullOrWhiteSpace(l)).Select(line=>{
            var c=ParseLine(line);if(c.Length!=8)throw new InvalidDataException("Ligne CSV invalide.");
            return new Price(c[0],Enum.Parse<Variant>(c[1]),DateOnly.ParseExact(c[2],"yyyy-MM-dd",CultureInfo.InvariantCulture),long.Parse(c[3],CultureInfo.InvariantCulture),c[4]==""?null:double.Parse(c[4],CultureInfo.InvariantCulture),DateTimeOffset.Parse(c[5],CultureInfo.InvariantCulture),c[6],c[7]);
        }).ToArray();
    }
    public static string[] ParseLine(string line)
    {
        var result=new List<string>();var value=new StringBuilder();bool quoted=false;
        for(int i=0;i<line.Length;i++){char c=line[i];if(c=='"'){if(quoted&&i+1<line.Length&&line[i+1]=='"'){value.Append('"');i++;}else quoted=!quoted;}else if(c==','&&!quoted){result.Add(value.ToString());value.Clear();}else value.Append(c);}
        if(quoted)throw new InvalidDataException("Guillemets CSV non fermés.");result.Add(value.ToString());return result.ToArray();
    }
}
