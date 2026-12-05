using FishaoCompanion.Core;
namespace FishaoCompanion.Infrastructure;
public sealed partial class Store
{
    public bool RecordEscapedResult(string id,DateTimeOffset utc,string sessionId,string title,string context)
    {
        if(string.IsNullOrWhiteSpace(id)||!EscapedResultGate.IsTitle(title)||utc==default)throw new InvalidDataException("Résultat d’échec non confirmé.");
        using var operation=EnterProfile();using var c=Open();using var tx=c.BeginTransaction();
        using(var q=c.CreateCommand()){q.Transaction=tx;q.CommandText="SELECT 1 FROM Settings WHERE Key=$key";q.Parameters.AddWithValue("$key","escaped-result/"+id);if(q.ExecuteScalar()!=null)return false;}
        var attempt=new Attempt("escaped/"+id,sessionId,"Non observée","Non observé",false,0,0,0,utc,CostKnown:false,EnergyKnown:false);
        InsertAttempt(c,tx,attempt);Put(c,tx,"escaped-result/"+id,new{Utc=utc,Title=title,Context=context,Attempt=attempt.Id,Association="Session temporelle seulement ; aucune tentative antérieure supposée"});
        if(IsJournal(c))Execute(c,tx,"INSERT INTO EvidenceSources VALUES($id,'Visual',$utc,$ref,$json)",("$id",Guid.NewGuid().ToString("N")),("$utc",utc.ToString("O")),("$ref","escaped-result/"+id),("$json",Serialize(new{Title=title,Context=context,Attempt=attempt.Id})));
        TouchFishingSession(c,tx,sessionId,utc);tx.Commit();return true;
    }
}
