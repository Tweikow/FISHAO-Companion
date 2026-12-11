using FishaoCompanion.Core;
using Microsoft.Data.Sqlite;

namespace FishaoCompanion.Infrastructure;

public sealed partial class Store
{
    public sealed record SyncDifference(string FishId,Variant Variant,int Before,int Observed,int Delta);
    public SyncDifference[] SynchronizationDifferences(string operationId)
    {
        using var operation=EnterProfile();using var c=Open();if(!IsJournal(c))return ReadLegacyStockEntries(c).FirstOrDefault(x=>x.Sync?.Id==operationId)?.Differences??[];
        using var q=c.CreateCommand();q.CommandText="SELECT e.PayloadJson,s.EventId FROM SyncOperations s JOIN BusinessEvents b ON b.Id=s.EventId JOIN EvidenceSources e ON e.Id=b.EvidenceId WHERE s.Id=$id";q.Parameters.AddWithValue("$id",operationId);
        string payload,eventId;using(var r=q.ExecuteReader()){if(!r.Read())return [];payload=r.GetString(0);eventId=r.GetString(1);}
        using var json=System.Text.Json.JsonDocument.Parse(payload);var before=json.RootElement.GetProperty("Before").EnumerateArray().ToDictionary(x=>(x.GetProperty("FishId").GetString()!,Enum.Parse<Variant>(x.GetProperty("Variant").GetString()!)),x=>x.GetProperty("Quantity").GetInt32());
        var observed=new Dictionary<(string,Variant),int>();using(var read=c.CreateCommand()){read.CommandText="SELECT FishId,Variant,Quantity FROM SyncObservations WHERE OperationId=$id";read.Parameters.AddWithValue("$id",operationId);using var r=read.ExecuteReader();while(r.Read())observed[(r.GetString(0),Enum.Parse<Variant>(r.GetString(1)))]=r.GetInt32(2);}
        return Movements().Where(x=>x.EventId==eventId).Select(x=>new SyncDifference(x.FishId,x.Variant,before.GetValueOrDefault((x.FishId,x.Variant)),observed.GetValueOrDefault((x.FishId,x.Variant)),x.Delta)).ToArray();
    }
    public sealed record SyncHistoryRow(string Id,DateTimeOffset Utc,string Coverage,string Status,string? EventId,int Pages,int Differences);
    public SyncHistoryRow[] Synchronizations()
    {
        using var operation=EnterProfile();using var c=Open();if(!IsJournal(c))return ReadLegacyStockEntries(c).Where(x=>x.Sync!=null).Select(x=>x.Sync!).OrderByDescending(x=>x.Utc).ToArray();using var q=c.CreateCommand();q.CommandText="SELECT s.Id,s.ObservedUtc,s.Coverage,s.Status,s.EventId,(SELECT COUNT(*) FROM SyncPages WHERE OperationId=s.Id),(SELECT COUNT(*) FROM StockMovements WHERE EventId=s.EventId) FROM SyncOperations s ORDER BY s.ObservedUtc DESC";using var r=q.ExecuteReader();var rows=new List<SyncHistoryRow>();while(r.Read())rows.Add(new(r.GetString(0),DateTimeOffset.Parse(r.GetString(1)),r.GetString(2),r.GetString(3),r.IsDBNull(4)?null:r.GetString(4),r.GetInt32(5),r.GetInt32(6)));return rows.ToArray();
    }
    public string ReconcileInventory(InventorySnapshot snapshot,bool partial,InventoryStamp basis)
    {
        using var operation=EnterProfile();if(!HasJournal)throw new InvalidOperationException("Rapprochement transactionnel disponible sur copie v2 uniquement.");
        var catalogue=Read<Fish>("Fish");InventoryStack[] rows;
        if(!partial)rows=snapshot.Validate(catalogue);
        else {
            if(string.IsNullOrWhiteSpace(snapshot.Id)||snapshot.ObservedUtc==default||snapshot.ObservedUtc>DateTimeOffset.UtcNow.AddMinutes(1)||snapshot.Pages is not {Length:>0 and <=100})throw new InvalidDataException("Observation partielle invalide.");
            int expected=snapshot.Pages[0].TotalPages;
            if(expected is <1 or >100||snapshot.Pages.Any(p=>p.TotalPages!=expected||p.Number<1||p.Number>expected||p.Stacks is null||p.Stacks.Length>10)||snapshot.Pages.Select(p=>p.Number).Distinct().Count()!=snapshot.Pages.Length)throw new InvalidDataException("Pages ambiguës.");
            rows=snapshot.Pages.SelectMany(p=>p.Stacks).ToArray();
        }
        if(rows.Any(x=>x.Variant is not (Variant.Normal or Variant.Shiny)||x.Quantity is <0 or >100000||!catalogue.Any(f=>f.Id==x.FishId))||rows.Sum(x=>(long)x.Quantity)>100000||rows.Select(x=>(x.FishId,x.Variant)).Distinct().Count()!=rows.Length)throw new InvalidDataException("Espèce, quantité ou variante ambiguë.");
        var previous=Synchronizations().FirstOrDefault(x=>x.Id==snapshot.Id);if(previous!=null)return previous.EventId??throw new InvalidOperationException("Observation déjà enregistrée sans application.");
        if(Synchronizations().Any(x=>x.Status is "Applied" or "Compensated"&&x.Utc>snapshot.ObservedUtc))throw new InvalidOperationException("Une observation plus récente est déjà enregistrée.");
        string backup=Backup(reason:"Avant synchronisation");
        using var c=Open();using var tx=BeginStockTransaction(c);var current=Stamp(c);
        if(current.Epoch!=basis.Epoch||basis.Revision>current.Revision)throw new InvalidOperationException("Époque de l’inventaire modifiée : nouvelle observation nécessaire.");
        var later=new Dictionary<(string FishId,Variant Variant),int>();
        if(current.Revision>basis.Revision){
            using var q=c.CreateCommand();q.Transaction=tx;q.CommandText="SELECT e.RecordedUtc,m.FishId,m.Variant,m.Delta FROM (SELECT * FROM BusinessEvents WHERE "+StockEventPredicate+" ORDER BY rowid DESC LIMIT $count) e LEFT JOIN StockMovements m ON m.EventId=e.Id";q.Parameters.AddWithValue("$count",current.Revision-basis.Revision);using var r=q.ExecuteReader();
            while(r.Read()){
                if(DateTimeOffset.Parse(r.GetString(0))<=snapshot.ObservedUtc)throw new InvalidOperationException("Stock modifié pendant la lecture : nouvelle observation nécessaire.");
                if(!r.IsDBNull(1)){var key=(r.GetString(1),Enum.Parse<Variant>(r.GetString(2)));later[key]=later.GetValueOrDefault(key)+r.GetInt32(3);}
            }
        }
        using var backupQuery=c.CreateCommand();backupQuery.Transaction=tx;backupQuery.CommandText="SELECT Id FROM BackupArtifacts WHERE RelativeFile=$file";backupQuery.Parameters.AddWithValue("$file",Path.GetRelativePath(Root,backup));string backupId=(string)backupQuery.ExecuteScalar()!;
        Execute(c,tx,"INSERT INTO SyncOperations(Id,ObservedUtc,Coverage,ExpectedPages,Status,BasisRevision,BasisEpoch) VALUES($id,$utc,$coverage,$pages,'Draft',$revision,$epoch)",("$id",snapshot.Id),("$utc",snapshot.ObservedUtc.ToUniversalTime().ToString("O")),("$coverage",partial?"Partial":"Complete"),("$pages",snapshot.Pages[0].TotalPages),("$revision",current.Revision),("$epoch",current.Epoch));
        string eventId=CreateEvent(c,tx,"Sync","sync/"+snapshot.Id,"Sync",snapshot.ObservedUtc,snapshot.Id,new{OriginalBasis=basis,CurrentBasis=current,Partial=partial,Before=HeldStock(c,tx).Select(x=>new{x.Key.FishId,x.Key.Variant,Quantity=x.Value}).ToArray()});
        string evidence=(string)Scalar(c,"SELECT EvidenceId FROM BusinessEvents WHERE Id='"+eventId+"'")!;
        foreach(var page in snapshot.Pages){
            Execute(c,tx,"INSERT INTO SyncPages VALUES($op,$page,$utc,1,$evidence)",("$op",snapshot.Id),("$page",page.Number),("$utc",snapshot.ObservedUtc.ToUniversalTime().ToString("O")),("$evidence",evidence));
            foreach(var row in page.Stacks)Execute(c,tx,"INSERT INTO SyncObservations VALUES($op,$page,$fish,$variant,$quantity)",("$op",snapshot.Id),("$page",page.Number),("$fish",row.FishId),("$variant",row.Variant.ToString()),("$quantity",row.Quantity));
        }
        Execute(c,tx,"UPDATE SyncOperations SET Status='Validated' WHERE Id=$id",("$id",snapshot.Id));
        var held=HeldStock(c,tx);var observed=rows.ToDictionary(x=>(x.FishId,x.Variant),x=>x.Quantity);var keys=partial?observed.Keys.AsEnumerable():observed.Keys.Union(held.Keys);
        string session="inventory-"+snapshot.Id;Execute(c,tx,"INSERT INTO Sessions VALUES($id,$json)",("$id",session),("$json",Serialize(new Session(session,snapshot.ObservedUtc,snapshot.ObservedUtc))));
        foreach(var key in keys){int target=checked(observed.GetValueOrDefault(key)+later.GetValueOrDefault(key));if(target<0)throw new InvalidOperationException("Observation incohérente avec les sorties postérieures.");int delta=target-held.GetValueOrDefault(key);if(delta!=0){AdjustHeld(c,tx,key.FishId,key.Variant,delta,session,snapshot.ObservedUtc);InsertMovement(c,tx,eventId,key.FishId,key.Variant,delta);}}
        Execute(c,tx,"UPDATE SyncOperations SET Status='Applied',EventId=$event,BackupId=$backup WHERE Id=$id",("$event",eventId),("$backup",backupId),("$id",snapshot.Id));
        Execute(c,tx,"UPDATE InventoryRevision SET Revision=Revision+1 WHERE Id=1");
        foreach(var (key,value) in new[]{("inventory-snapshot-id",Serialize(snapshot.Id)),("inventory-snapshot",Serialize(snapshot))})Execute(c,tx,"INSERT INTO Settings VALUES($key,$json) ON CONFLICT(Key) DO UPDATE SET Json=excluded.Json",("$key",key),("$json",value));
        Fault("sync-before-commit");tx.Commit();return eventId;
    }
}
