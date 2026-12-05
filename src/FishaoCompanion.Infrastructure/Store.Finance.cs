using System.Text.Json;
using FishaoCompanion.Core;
using Microsoft.Data.Sqlite;

namespace FishaoCompanion.Infrastructure;
public sealed partial class Store
{
    public sealed record ManualFinancialInput(string Id,DateTimeOffset Utc,string Currency,string Direction,string Category,long? Amount,string? SessionId=null,string Description="");
    public string RecordManualFinancial(ManualFinancialInput input)
    {
        if(string.IsNullOrWhiteSpace(input.Id)||input.Utc==default||input.Utc>DateTimeOffset.UtcNow.AddMinutes(1)||input.Currency is not ("FB" or "FC")||input.Direction is not ("In" or "Out")||input.Category is not ("Sale" or "Reward" or "Bait" or "Rod" or "Energy" or "Access" or "Other")||input.Amount<0||input.Description.Length>2000)throw new InvalidDataException("Transaction invalide.");
        using var operation=EnterProfile();using var c=Open();RequireJournal(c);using var tx=c.BeginTransaction();
        using(var q=c.CreateCommand()){q.Transaction=tx;q.CommandText="SELECT b.Id,e.PayloadJson FROM BusinessEvents b JOIN EvidenceSources e ON e.Id=b.EvidenceId WHERE b.IdempotencyKey=$key";q.Parameters.AddWithValue("$key","manual-finance/"+input.Id);using var r=q.ExecuteReader();if(r.Read()){if(JsonSerializer.Deserialize<ManualFinancialInput>(r.GetString(1),Json)!=input)throw new InvalidDataException("Identifiant déjà utilisé pour une autre transaction.");return r.GetString(0);}}
        if(input.SessionId!=null&&!FishingSessions().Any(x=>x.Session.Id==input.SessionId&&!x.Archived&&x.Kind!="InventoryImport"))throw new InvalidDataException("Session non disponible.");
        string id=CreateEvent(c,tx,input.Direction=="In"?"Income":"Expense","manual-finance/"+input.Id,"Manual",input.Utc,"Transaction saisie",input,sessionId:input.SessionId);
        string line=Guid.NewGuid().ToString("N");Execute(c,tx,"INSERT INTO FinancialTransactions(Id,EventId,LineKey,Currency,Direction,Category,Amount,AmountQuality) VALUES($id,$event,'total',$currency,$direction,$category,$amount,$quality)",("$id",line),("$event",id),("$currency",input.Currency),("$direction",input.Direction),("$category",input.Category),("$amount",input.Amount),("$quality",input.Amount==null?"Unknown":"Known"));
        if(input.SessionId!=null&&input.Amount is {} amount)Execute(c,tx,"INSERT INTO FinancialAllocations VALUES($id,$session,$amount)",("$id",line),("$session",input.SessionId),("$amount",amount));Fault("finance-before-commit");tx.Commit();return id;
    }
    public bool ReverseFinancial(string transactionId)
    {
        using var operation=EnterProfile();using var c=Open();RequireJournal(c);var original=FinancialLedger().SingleOrDefault(x=>x.Id==transactionId)??throw new InvalidDataException("Transaction inconnue.");if(original.Legacy)throw new InvalidOperationException("Une vente historique reste inchangée. Déclarez une correction manuelle explicite.");
        using var tx=c.BeginTransaction();using(var q=c.CreateCommand()){q.Transaction=tx;q.CommandText="SELECT 1 FROM FinancialTransactions WHERE ReversesId=$id";q.Parameters.AddWithValue("$id",transactionId);if(q.ExecuteScalar()!=null)return false;}
        string id=CreateEvent(c,tx,"Compensation","financial-reversal/"+transactionId,"Manual",DateTimeOffset.UtcNow,"Contre-écriture financière",new{Description="Contre-écriture de "+transactionId,Original=transactionId},sessionId:original.SessionId);string line=Guid.NewGuid().ToString("N");
        Execute(c,tx,"INSERT INTO FinancialTransactions(Id,EventId,LineKey,Currency,Direction,Category,Amount,AmountQuality,ReversesId) SELECT $id,$event,'total',Currency,CASE Direction WHEN 'In' THEN 'Out' ELSE 'In' END,'Compensation',Amount,AmountQuality,Id FROM FinancialTransactions WHERE Id=$old",("$id",line),("$event",id),("$old",transactionId));
        Execute(c,tx,"INSERT INTO FinancialAllocations SELECT $id,SessionId,Amount FROM FinancialAllocations WHERE TransactionId=$old",("$id",line),("$old",transactionId));Fault("finance-before-commit");tx.Commit();return true;
    }
    public void AllocateFinancial(string transactionId,FinanceAllocation[] allocations)
    {
        using var operation=EnterProfile();using var c=Open();RequireJournal(c);var entry=FinancialLedger().Single(x=>x.Id==transactionId);if(entry.Legacy||entry.Amount==null||allocations.Any(x=>x.Amount<0)||allocations.Select(x=>x.SessionId).Distinct().Count()!=allocations.Length||allocations.Sum(x=>(decimal)x.Amount)>entry.Amount)throw new InvalidDataException("Allocation invalide ou montant inconnu.");var sessions=FishingSessions();if(allocations.Any(x=>!sessions.Any(s=>s.Session.Id==x.SessionId&&!s.Archived&&s.Kind!="InventoryImport")))throw new InvalidDataException("Session non disponible.");
        using var tx=c.BeginTransaction();SaveSessionAudit(c,tx,"allocation",new{Transaction=transactionId,Before=entry.Allocations,After=allocations});Execute(c,tx,"DELETE FROM FinancialAllocations WHERE TransactionId=$id",("$id",transactionId));foreach(var row in allocations)Execute(c,tx,"INSERT INTO FinancialAllocations VALUES($id,$session,$amount)",("$id",transactionId),("$session",row.SessionId),("$amount",row.Amount));tx.Commit();
    }
    public FinanceEntry[] FinancialLedger()
    {
        using var operation=EnterProfile();using var c=Open();var rows=new List<FinanceEntry>();var covered=new HashSet<string>();
        if(IsJournal(c)){
            var allocations=new Dictionary<string,List<FinanceAllocation>>();using(var q=c.CreateCommand()){q.CommandText="SELECT TransactionId,SessionId,Amount FROM FinancialAllocations";using var r=q.ExecuteReader();while(r.Read()){if(!allocations.TryGetValue(r.GetString(0),out var list))allocations[r.GetString(0)]=list=[];list.Add(new(r.GetString(1),r.GetInt64(2)));}}
            using var query=c.CreateCommand();query.CommandText="SELECT f.Id,f.EventId,b.EffectiveUtc,f.Currency,f.Direction,f.Category,f.Amount,e.Kind,e.PayloadJson,b.SessionId,f.ReversesId FROM FinancialTransactions f JOIN BusinessEvents b ON b.Id=f.EventId JOIN EvidenceSources e ON e.Id=b.EvidenceId ORDER BY b.RecordedUtc,f.Id";using var reader=query.ExecuteReader();
            while(reader.Read()){
                using var payload=JsonDocument.Parse(reader.GetString(8));var data=payload.RootElement;string description=data.TryGetProperty("Description",out var desc)?desc.GetString()??"":"Vente enregistrée";
                string[] catchIds=[];if(data.TryGetProperty("Sales",out var sales)){foreach(var sale in sales.EnumerateArray())covered.Add(sale.GetProperty("Id").GetString()!);catchIds=sales.EnumerateArray().Select(x=>x.GetProperty("CatchId").GetString()!).ToArray();}
                rows.Add(new(reader.GetString(0),reader.GetString(1),DateTimeOffset.Parse(reader.GetString(2)),reader.GetString(3),reader.GetString(4),reader.GetString(5),reader.IsDBNull(6)?null:reader.GetInt64(6),reader.GetString(7),description,reader.IsDBNull(9)?null:reader.GetString(9),reader.IsDBNull(10)?null:reader.GetString(10),CatchIds:catchIds,Allocations:allocations.GetValueOrDefault(reader.GetString(0))?.ToArray()));
            }
        }
        // Never add a legacy unit sale when its batch is already represented by the journal.
        foreach(var sale in Read<Sale>("Sales").Where(x=>!covered.Contains(x.Id)&&x.Kind.Contains("Vente",StringComparison.OrdinalIgnoreCase)))rows.Add(new("legacy-sale/"+sale.Id,"legacy-sale/"+sale.Id,sale.Utc,"FB","In","Sale",sale.RevenueKnown&&!sale.Kind.Contains("wiki",StringComparison.OrdinalIgnoreCase)?sale.Revenue:null,"Legacy",sale.Kind,Legacy:true,CatchIds:[sale.CatchId]));
        var indexed=rows.ToDictionary(x=>x.Id);for(int i=0;i<rows.Count;i++)if(rows[i].ReversesId is {} parent){var original=indexed.GetValueOrDefault(parent);var visited=new HashSet<string>();while(original?.ReversesId is {} root&&visited.Add(original.Id))original=indexed.GetValueOrDefault(root);if(original!=null)rows[i]=rows[i] with{CatchIds=original.CatchIds};}
        return rows.ToArray();
    }
}
