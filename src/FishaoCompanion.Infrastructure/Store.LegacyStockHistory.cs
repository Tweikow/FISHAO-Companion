using System.Text.Json;
using FishaoCompanion.Core;
using Microsoft.Data.Sqlite;

namespace FishaoCompanion.Infrastructure;

public sealed partial class Store
{
    // v1 has no transactional journal. Record only changes made from 1.0.71 onward,
    // in the existing Settings table and in the SAME transaction as stock changes.
    // Old sales remain read-only historical evidence; no movement is inferred from absence.
    private const string LegacyStockPrefix="stock-history-v1/";
    public sealed record LegacyStockEntry(MovementRow[] Movements,SyncHistoryRow? Sync,SyncDifference[] Differences);

    private static void SaveLegacyStockEvent(SqliteConnection c,SqliteTransaction tx,string kind,string origin,DateTimeOffset utc,
        IEnumerable<(string FishId,Variant Variant,int Delta)> changes,InventorySnapshot? snapshot=null,SyncDifference[]? differences=null)
    {
        if(IsJournal(c))return;
        string id=Guid.NewGuid().ToString("N");
        var movements=changes.GroupBy(x=>(x.FishId,x.Variant)).Select(g=>new MovementRow(Guid.NewGuid().ToString("N"),id,utc,g.Key.FishId,g.Key.Variant,kind,g.Sum(x=>x.Delta),origin,null,null)).Where(x=>x.Delta!=0).ToArray();
        if(movements.Length==0&&snapshot==null)return;
        var detail=differences??[];
        SyncHistoryRow? sync=snapshot==null?null:new(snapshot.Id,utc,"Complete","Applied",null,snapshot.Pages.Length,detail.Length);
        Execute(c,tx,"INSERT INTO Settings VALUES($key,$json)",("$key",LegacyStockPrefix+id),("$json",Serialize(new LegacyStockEntry(movements,sync,detail))));
    }
    private static LegacyStockEntry[] ReadLegacyStockEntries(SqliteConnection c)
    {
        using var q=c.CreateCommand();q.CommandText="SELECT Json FROM Settings WHERE Key GLOB 'stock-history-v1/*'";
        using var reader=q.ExecuteReader();var result=new List<LegacyStockEntry>();
        while(reader.Read())result.Add(JsonSerializer.Deserialize<LegacyStockEntry>(reader.GetString(0),Json)??throw new InvalidDataException("Historique du stock illisible."));
        return result.ToArray();
    }
    public MovementRow[] LegacyStockMovements(DateTimeOffset? since=null,Variant? variant=null,string? kind=null)
    {
        using var operation=EnterProfile();
        using var c=Open();
        var changes=ReadLegacyStockEntries(c).SelectMany(x=>x.Movements).Where(x=>(since==null||x.Utc>=since.Value)&&(variant==null||x.Variant==variant.Value)&&(kind==null||x.Kind==kind));
        return changes.Concat(LegacySaleHistory(since,variant,kind)).OrderByDescending(x=>x.Utc).ThenBy(x=>x.Id).ToArray();
    }
    private static void SaveLegacySync(SqliteConnection c,SqliteTransaction tx,InventorySnapshot snapshot,Catch[] held,InventoryStack[] rows)
    {
        var before=held.GroupBy(x=>(x.FishId,x.Variant)).ToDictionary(g=>g.Key,g=>g.Count());
        var after=rows.ToDictionary(x=>(x.FishId,x.Variant),x=>x.Quantity);
        var differences=before.Keys.Union(after.Keys).Select(k=>new SyncDifference(k.FishId,k.Variant,before.GetValueOrDefault(k),after.GetValueOrDefault(k),after.GetValueOrDefault(k)-before.GetValueOrDefault(k))).Where(x=>x.Delta!=0).OrderBy(x=>x.FishId).ThenBy(x=>x.Variant).ToArray();
        SaveLegacyStockEvent(c,tx,"Sync","Sync",snapshot.ObservedUtc,differences.Select(x=>(x.FishId,x.Variant,x.Delta)),snapshot,differences);
    }
}
