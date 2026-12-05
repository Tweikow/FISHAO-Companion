using System.Text.Json;
using FishaoCompanion.Core;
using Microsoft.Data.Sqlite;

namespace FishaoCompanion.Infrastructure;

public sealed partial class Store
{
    private const string StockEventPredicate="(Kind IN ('Catch','Sale','Removal','Sync') OR (Kind='Compensation' AND EXISTS(SELECT 1 FROM StockMovements m WHERE m.EventId=BusinessEvents.Id)))";
    private static string JournalSql { get { using var stream=typeof(Store).Assembly.GetManifestResourceStream("Phase1.sql")!;using var reader=new StreamReader(stream);return reader.ReadToEnd(); } }
    private static bool IsJournal(SqliteConnection c)=>Convert.ToInt64(Scalar(c,"SELECT MAX(Version) FROM DatabaseMigrations"))==2;
    private static readonly Lazy<Dictionary<string,string>> expectedJournalSchema=new(()=>{using var c=new SqliteConnection("Data Source=:memory:");c.Open();Execute(c,null,SchemaSql);Execute(c,null,JournalSql);return Schema(c);});
    public bool HasJournal { get { using var operation=EnterProfile();using var c=Open();return IsJournal(c); } }
    public sealed record InventoryStamp(long Revision,string Epoch);
    public sealed record MovementRow(string Id,string EventId,DateTimeOffset Utc,string FishId,Variant Variant,string Kind,int Delta,string Origin,long? Amount,string? CompensatesId);
    public InventoryStamp InventoryVersion(){using var operation=EnterProfile();using var c=Open();return Stamp(c);}
    private static InventoryStamp Stamp(SqliteConnection c){using var q=c.CreateCommand();q.CommandText="SELECT Revision,Epoch FROM InventoryRevision WHERE Id=1";using var r=q.ExecuteReader();if(!r.Read())throw new InvalidDataException("Révision absente.");return new(r.GetInt64(0),r.GetString(1));}

    // Explicit copy migration only. The source remains v1 and no startup path invokes this method.
    public Store MigrateIsolatedCopy(string destinationRoot)
    {
        using var operation=EnterProfile();destinationRoot=Path.GetFullPath(destinationRoot);
        string personal=Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),"FishaoCompanion");
        if(destinationRoot.Equals(Root,StringComparison.OrdinalIgnoreCase)||(destinationRoot.Equals(personal,StringComparison.OrdinalIgnoreCase)||destinationRoot.StartsWith(personal+Path.DirectorySeparatorChar,StringComparison.OrdinalIgnoreCase))||Directory.Exists(destinationRoot))throw new InvalidOperationException("La migration exige un nouveau dossier isolé distinct du profil personnel.");
        using(var check=Open())if(IsJournal(check))throw new InvalidOperationException("La source doit rester au schéma v1.");
        Directory.CreateDirectory(destinationRoot);string copy=Backup(Path.Combine(destinationRoot,"companion.db"));
        var target=new Store(destinationRoot);
        target.Backup(Path.Combine(destinationRoot,"pre-migration-v1.db"));
        var stock=target.Read<Catch>("Catches").Where(x=>x.Held).ToArray();
        using(var c=target.Open())using(var tx=c.BeginTransaction()){
            Execute(c,tx,JournalSql);Fault("migration-after-ddl");
            // No synthetic catches or sales: only a ledger balance of the existing held rows.
            if(stock.Any(x=>x.Variant is not (Variant.Normal or Variant.Shiny)))throw new InvalidDataException("Variante inconnue dans le stock : migration annulée, copie v1 conservée.");
            string id=CreateEvent(c,tx,"OpeningBalance","opening-balance","Import",DateTimeOffset.UtcNow,"Stock initial hérité du schéma v1",new{Scope="Held only"});
            foreach(var group in stock.GroupBy(x=>(x.FishId,x.Variant)))InsertMovement(c,tx,id,group.Key.FishId,group.Key.Variant,group.Count());
            Execute(c,tx,"INSERT INTO DatabaseMigrations VALUES(2,$utc)",("$utc",DateTimeOffset.UtcNow.ToString("O")));
            Fault("migration-before-commit");tx.Commit();
        }
        // The pre-migration manifest describes the preserved v1 copy, not the migrated image.
        File.Move(copy+".verification.json",copy+".v1.verification.json");
        _=VerifyDatabase(copy);return new Store(destinationRoot);
    }
    private static string CreateEvent(SqliteConnection c,SqliteTransaction tx,string kind,string key,string origin,DateTimeOffset utc,string reference,object payload,string? observationId=null,string? sessionId=null)
    {
        string id=Guid.NewGuid().ToString("N"),evidence=Guid.NewGuid().ToString("N");
        Execute(c,tx,"INSERT INTO EvidenceSources VALUES($id,$kind,$utc,$ref,$json)",("$id",evidence),("$kind",origin),("$utc",DateTimeOffset.UtcNow.ToString("O")),("$ref",reference+"/"+id),("$json",Serialize(payload)));
        Execute(c,tx,"INSERT INTO BusinessEvents(Id,IdempotencyKey,Kind,EffectiveUtc,RecordedUtc,EvidenceId,SaleObservationId,SessionId) VALUES($id,$key,$kind,$utc,$recorded,$evidence,$observation,$session)",("$id",id),("$key",key),("$kind",kind),("$utc",utc.ToUniversalTime().ToString("O")),("$recorded",DateTimeOffset.UtcNow.ToString("O")),("$evidence",evidence),("$observation",observationId),("$session",sessionId));return id;
    }
    private static void InsertMovement(SqliteConnection c,SqliteTransaction tx,string eventId,string fishId,Variant variant,int delta,string? compensates=null)=>Execute(c,tx,"INSERT INTO StockMovements VALUES($id,$event,$fish,$variant,$delta,$comp)",("$id",Guid.NewGuid().ToString("N")),("$event",eventId),("$fish",fishId),("$variant",variant.ToString()),("$delta",delta),("$comp",compensates));
    private static Dictionary<(string FishId,Variant Variant),int> HeldStock(SqliteConnection c,SqliteTransaction tx)
    {
        using var q=c.CreateCommand();q.Transaction=tx;q.CommandText="SELECT FishId,json_extract(Json,'$.Variant'),COUNT(*) FROM Catches WHERE Held=1 GROUP BY FishId,json_extract(Json,'$.Variant')";using var r=q.ExecuteReader();var result=new Dictionary<(string,Variant),int>();while(r.Read())result.Add((r.GetString(0),Enum.Parse<Variant>(r.GetString(1))),r.GetInt32(2));return result;
    }
    private static Dictionary<(string FishId,Variant Variant),int> LedgerStock(SqliteConnection c,SqliteTransaction tx)
    {
        using var q=c.CreateCommand();q.Transaction=tx;q.CommandText="SELECT FishId,Variant,SUM(Delta) FROM StockMovements GROUP BY FishId,Variant";using var r=q.ExecuteReader();var result=new Dictionary<(string,Variant),int>();while(r.Read())result.Add((r.GetString(0),Enum.Parse<Variant>(r.GetString(1))),r.GetInt32(2));return result;
    }
    private static void ValidateJournal(SqliteConnection c)
    {
        using var tx=c.BeginTransaction(deferred:true);ValidateJournal(c,tx);
    }
    private static void ValidateJournal(SqliteConnection c,SqliteTransaction tx)
    {
        var stock=HeldStock(c,tx);var ledger=LedgerStock(c,tx);
        if(stock.Keys.Union(ledger.Keys).Any(k=>stock.GetValueOrDefault(k)!=ledger.GetValueOrDefault(k)))throw new InvalidDataException("Stock différent du journal : correction explicite nécessaire.");
        if(Stamp(c).Revision!=Convert.ToInt64(Scalar(c,"SELECT COUNT(*) FROM BusinessEvents WHERE "+StockEventPredicate+"")))throw new InvalidDataException("Révision du journal incohérente.");
    }
    private static SqliteTransaction BeginStockTransaction(SqliteConnection c)
    {
        var tx=c.BeginTransaction();try{if(IsJournal(c))ValidateJournal(c,tx);return tx;}catch{tx.Dispose();throw;}
    }
    private static Sale[] ReadSales(SqliteConnection c,SqliteTransaction tx,IEnumerable<string> catchIds)
    {
        var ids=catchIds.ToHashSet();using var q=c.CreateCommand();q.Transaction=tx;q.CommandText="SELECT Json FROM Sales";using var r=q.ExecuteReader();var result=new List<Sale>();while(r.Read()){var sale=JsonSerializer.Deserialize<Sale>(r.GetString(0),Json)!;if(ids.Contains(sale.CatchId))result.Add(sale);}return result.ToArray();
    }
    private static string? JournalChanges(SqliteConnection c,SqliteTransaction tx,string kind,string key,string origin,DateTimeOffset utc,Sale[]? sales=null)
    {
        if(!IsJournal(c))return null;
        var stock=HeldStock(c,tx);var ledger=LedgerStock(c,tx);
        var deltas=stock.Keys.Union(ledger.Keys).Select(k=>(Key:k,Delta:stock.GetValueOrDefault(k)-ledger.GetValueOrDefault(k))).Where(x=>x.Delta!=0).ToArray();
        if(deltas.Length==0)return null;
        if(deltas.Any(x=>x.Key.Variant is not (Variant.Normal or Variant.Shiny)))throw new InvalidDataException("Variante ambiguë : stock et journal conservés.");
        string id=CreateEvent(c,tx,kind,key,origin,utc,origin,new{Sales=sales??[]},key.StartsWith("observed-sale/",StringComparison.Ordinal)?key[14..]:null);
        foreach(var row in deltas)InsertMovement(c,tx,id,row.Key.FishId,row.Key.Variant,row.Delta);
        if(kind=="Sale"&&sales is {Length:>0}){
            bool known=sales.All(x=>x.RevenueKnown&&!x.Kind.Contains("wiki",StringComparison.OrdinalIgnoreCase));
            Execute(c,tx,"INSERT INTO FinancialTransactions(Id,EventId,LineKey,Currency,Direction,Category,Amount,AmountQuality) VALUES($id,$event,'total','FB','In','Sale',$amount,$quality)",("$id",Guid.NewGuid().ToString("N")),("$event",id),("$amount",known?sales.Sum(x=>x.Revenue):(long?)null),("$quality",known?"Known":"Unknown"));
        }
        Execute(c,tx,"UPDATE InventoryRevision SET Revision=Revision+1 WHERE Id=1");
        Execute(c,tx,"INSERT INTO Settings VALUES($key,$json) ON CONFLICT(Key) DO UPDATE SET Json=excluded.Json",("$key","journal-last-"+kind),("$json",Serialize(id)));
        return id;
    }
    public MovementRow[] Movements(DateTimeOffset? since=null,string? fishId=null,Variant? variant=null,string? kind=null)
    {
        using var operation=EnterProfile();using var c=Open();if(!IsJournal(c))return [];
        using var q=c.CreateCommand();q.CommandText="""
        SELECT m.Id,e.Id,e.EffectiveUtc,m.FishId,m.Variant,e.Kind,m.Delta,s.Kind,
        CASE WHEN (SELECT COUNT(*) FROM StockMovements WHERE EventId=e.Id)=1 THEN (SELECT CASE WHEN AmountQuality='Known' THEN CASE Direction WHEN 'Out' THEN -Amount ELSE Amount END END FROM FinancialTransactions WHERE EventId=e.Id AND LineKey='total') END,m.CompensatesId
        FROM StockMovements m JOIN BusinessEvents e ON e.Id=m.EventId JOIN EvidenceSources s ON s.Id=e.EvidenceId
        WHERE ($since IS NULL OR julianday(e.EffectiveUtc)>=julianday($since)) AND ($fish IS NULL OR m.FishId=$fish) AND ($variant IS NULL OR m.Variant=$variant) AND ($kind IS NULL OR e.Kind=$kind)
        ORDER BY e.RecordedUtc DESC,e.Id,m.Id
        """;q.Parameters.AddWithValue("$since",since?.ToUniversalTime().ToString("O")??(object)DBNull.Value);q.Parameters.AddWithValue("$fish",fishId??(object)DBNull.Value);q.Parameters.AddWithValue("$variant",variant?.ToString()??(object)DBNull.Value);q.Parameters.AddWithValue("$kind",kind??(object)DBNull.Value);
        using var r=q.ExecuteReader();var result=new List<MovementRow>();while(r.Read())result.Add(new(r.GetString(0),r.GetString(1),DateTimeOffset.Parse(r.GetString(2)),r.GetString(3),Enum.Parse<Variant>(r.GetString(4)),r.GetString(5),r.GetInt32(6),r.GetString(7),r.IsDBNull(8)?null:r.GetInt64(8),r.IsDBNull(9)?null:r.GetString(9)));return result.ToArray();
    }
    public Sale[] EffectiveSales()
    {
        using var operation=EnterProfile();var sales=Read<Sale>("Sales");using var c=Open();if(!IsJournal(c))return sales;
        using var q=c.CreateCommand();q.CommandText="""
        WITH RECURSIVE chain(Root,Id,Depth) AS (
          SELECT EventId,Id,0 FROM FinancialTransactions WHERE Category='Sale' AND ReversesId IS NULL
          UNION ALL SELECT chain.Root,f.Id,chain.Depth+1 FROM FinancialTransactions f JOIN chain ON f.ReversesId=chain.Id
        )
        SELECT e.PayloadJson FROM EvidenceSources e JOIN BusinessEvents b ON b.EvidenceId=e.Id
        WHERE b.Id IN (SELECT Root FROM chain GROUP BY Root HAVING SUM(CASE WHEN Depth%2=0 THEN 1 ELSE -1 END)=0)
        """;using var r=q.ExecuteReader();var excluded=new HashSet<string>();while(r.Read()){using var doc=JsonDocument.Parse(r.GetString(0));foreach(var sale in doc.RootElement.GetProperty("Sales").EnumerateArray())excluded.Add(sale.GetProperty("Id").GetString()!);}return sales.Where(x=>!excluded.Contains(x.Id)).ToArray();
    }
    private static void AdjustHeld(SqliteConnection c,SqliteTransaction tx,string fishId,Variant variant,int delta,string sessionId,DateTimeOffset utc)
    {
        if(delta<0){using var q=c.CreateCommand();q.Transaction=tx;q.CommandText="SELECT Json FROM Catches WHERE Held=1 AND FishId=$fish AND json_extract(Json,'$.Variant')=$variant ORDER BY json_extract(Json,'$.Utc'),Id LIMIT $count";q.Parameters.AddWithValue("$fish",fishId);q.Parameters.AddWithValue("$variant",variant.ToString());q.Parameters.AddWithValue("$count",-delta);var rows=new List<Catch>();using(var r=q.ExecuteReader())while(r.Read())rows.Add(JsonSerializer.Deserialize<Catch>(r.GetString(0),Json)!);if(rows.Count!=-delta)throw new InvalidOperationException("Stock insuffisant pour compenser : aucun changement.");foreach(var item in rows)Execute(c,tx,"UPDATE Catches SET Held=0,Json=$json WHERE Id=$id",("$json",Serialize(item with{Held=false})),("$id",item.Id));}
        else for(int i=0;i<delta;i++){var item=new Catch(Guid.NewGuid().ToString("N"),sessionId,fishId,variant,null,"Non observée","Non observé",utc,null,0,null,Origin:InventorySnapshot.Origin);Execute(c,tx,"INSERT INTO Catches VALUES($id,$session,$fish,1,$json)",("$id",item.Id),("$session",sessionId),("$fish",fishId),("$json",Serialize(item)));}
    }
    public int CompensateEvent(string eventId)
    {
        using var operation=EnterProfile();var rows=Movements().Where(x=>x.EventId==eventId).ToArray();if(rows.Length==0)throw new InvalidOperationException("Événement absent.");if(rows.Any(x=>x.Kind=="OpeningBalance"))throw new InvalidOperationException("Le solde initial se corrige par synchronisation, sans annuler la migration.");
        using(var check=Open()){using var q=check.CreateCommand();q.CommandText="SELECT COUNT(*) FROM StockMovements WHERE CompensatesId IN (SELECT Id FROM StockMovements WHERE EventId=$event)";q.Parameters.AddWithValue("$event",eventId);if(Convert.ToInt32(q.ExecuteScalar())>0)return 0;}
        Backup();using var c=Open();using var tx=BeginStockTransaction(c);string id=CreateEvent(c,tx,"Compensation","compensate/"+eventId,"Manual",DateTimeOffset.UtcNow,eventId,new{Compensates=eventId});
        string session="compensation-"+id;Execute(c,tx,"INSERT INTO Sessions VALUES($id,$json)",("$id",session),("$json",Serialize(new Session(session,DateTimeOffset.UtcNow,DateTimeOffset.UtcNow))));
        foreach(var row in rows){AdjustHeld(c,tx,row.FishId,row.Variant,-row.Delta,session,DateTimeOffset.UtcNow);InsertMovement(c,tx,id,row.FishId,row.Variant,-row.Delta,row.Id);}
        Execute(c,tx,"INSERT INTO FinancialTransactions(Id,EventId,LineKey,Currency,Direction,Category,Amount,AmountQuality,ReversesId) SELECT lower(hex(randomblob(16))),$event,LineKey,Currency,CASE Direction WHEN 'In' THEN 'Out' ELSE 'In' END,'Compensation',Amount,AmountQuality,Id FROM FinancialTransactions original WHERE EventId=$old AND NOT EXISTS(SELECT 1 FROM FinancialTransactions inverse WHERE inverse.ReversesId=original.Id)",("$event",id),("$old",eventId));
        Execute(c,tx,"UPDATE SyncOperations SET Status='Compensated' WHERE EventId=$id AND Status='Applied'",("$id",eventId));Execute(c,tx,"UPDATE InventoryRevision SET Revision=Revision+1 WHERE Id=1");tx.Commit();return rows.Sum(x=>Math.Abs(x.Delta));
    }
}
