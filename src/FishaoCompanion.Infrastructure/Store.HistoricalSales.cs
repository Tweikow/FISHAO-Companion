using System.Text.Json;
using FishaoCompanion.Core;
using Microsoft.Data.Sqlite;

namespace FishaoCompanion.Infrastructure;

public sealed partial class Store
{
    // Read-only projection of actual recorded v1 sales; not a synthetic stock journal.
    private MovementRow[] LegacySaleHistory(DateTimeOffset? since=null,Variant? variant=null,string? kind=null)
    {
        using var operation=EnterProfile();
        if(kind!=null&&kind!="Sale")return [];
        using var c=Open();using var q=c.CreateCommand();
        q.CommandText="SELECT s.Json,c.Json FROM Sales s JOIN Catches c ON c.Id=s.CatchId";
        using var r=q.ExecuteReader();var rows=new List<(Sale Sale,Catch Catch)>();
        while(r.Read()){
            var sale=JsonSerializer.Deserialize<Sale>(r.GetString(0),Json)!;
            var item=JsonSerializer.Deserialize<Catch>(r.GetString(1),Json)!;
            if(!sale.Kind.Contains("Vente",StringComparison.OrdinalIgnoreCase)||
                (since.HasValue&&sale.Utc<since.Value)||(variant.HasValue&&item.Variant!=variant.Value))continue;
            rows.Add((sale,item));
        }
        return rows.GroupBy(x=>(ObservationId:string.IsNullOrWhiteSpace(x.Sale.ObservationId)?x.Sale.Id:x.Sale.ObservationId!,x.Catch.FishId,x.Catch.Variant)).Select(g=>{
            var first=g.First();return new MovementRow(first.Sale.Id,g.Key.ObservationId,first.Sale.Utc,g.Key.FishId,g.Key.Variant,"Sale",-g.Count(),string.IsNullOrWhiteSpace(first.Sale.ObservationId)?"Legacy":"Visual",g.All(x=>x.Sale.RevenueKnown&&!x.Sale.Kind.Contains("wiki",StringComparison.OrdinalIgnoreCase))?g.Sum(x=>x.Sale.Revenue):(long?)null,null);
        }).OrderByDescending(x=>x.Utc).ThenBy(x=>x.Id).ToArray();
    }
}
