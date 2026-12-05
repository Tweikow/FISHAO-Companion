using System.Text.Json;
using FishaoCompanion.Core;
namespace FishaoCompanion.Infrastructure;

public sealed partial class Store
{
    private const string DexPrefix="fishdex-proof-v1/";
    public FishDexProof[] ReadFishDex()
    {using var operation=EnterProfile();
        using var c=Open();using var cmd=c.CreateCommand();cmd.CommandText="SELECT Json FROM Settings WHERE Key GLOB 'fishdex-proof-v1/*'";
        using var rows=cmd.ExecuteReader();var result=new List<FishDexProof>();while(rows.Read())result.Add(JsonSerializer.Deserialize<FishDexProof>(rows.GetString(0),Json)!);return result.ToArray();
    }
    // Called after validated business results, never from image acquisition, OCR or popup closing.
    public FishDexProof[] SynchronizeFishDex(Fish[] fish,Catch[] catches,Sale[] sales,FishDexProof[]? cached=null)
    {using var operation=EnterProfile();
        var existing=(cached??ReadFishDex()).ToDictionary(p=>p.Reference);bool initial=cached==null&&!Get("fishdex-initialized-v1",false);var ids=fish.Select(f=>f.Id).ToHashSet();var byId=catches.ToDictionary(c=>c.Id);var now=DateTimeOffset.UtcNow;
        var changes=new List<FishDexProof>();
        foreach(var item in catches){
            string reference="catch/"+item.Id;
            if(!ids.Contains(item.FishId)||item.Variant is not (Variant.Normal or Variant.Shiny)){
                if(existing.TryGetValue(reference,out var uncertain)&&uncertain.Active){var revoked=uncertain with{Active=false};existing[reference]=revoked;changes.Add(revoked);}continue;
            }
            bool inventory=item.Origin==InventorySnapshot.Origin;
            string source=inventory?"Inventaire confirmé":item.Origin=="Ocr"?"Capture reconnue":"Capture saisie";
            if(existing.TryGetValue(reference,out var old)&&old.FishId==item.FishId&&old.Variant==item.Variant&&old.Active)continue;
            var proof=new FishDexProof(reference,item.FishId,item.Variant,source,inventory?null:item.Utc,old?.RecordedUtc??now,old?.Imported??initial);
            existing[reference]=proof;changes.Add(proof);
        }
        // Sales linked to a confirmed inventory observation are independent dated possession evidence.
        foreach(var sale in sales){string reference="sale/"+sale.Id;var item=byId.GetValueOrDefault(sale.CatchId);
            if(item==null||!ids.Contains(item.FishId)||item.Variant is not (Variant.Normal or Variant.Shiny)){
                if(existing.TryGetValue(reference,out var uncertain)&&uncertain.Active){var revoked=uncertain with{Active=false};existing[reference]=revoked;changes.Add(revoked);}continue;
            }
            if(existing.TryGetValue(reference,out var old)&&old.FishId==item.FishId&&old.Variant==item.Variant&&old.Active)continue;
            var proof=new FishDexProof(reference,item.FishId,item.Variant,"Vente validée",null,old?.RecordedUtc??now,old?.Imported??initial);existing[reference]=proof;changes.Add(proof);
        }
        if(changes.Count>0||initial){using var c=Open();using var tx=c.BeginTransaction();foreach(var proof in changes)WriteDex(c,tx,proof);Execute(c,tx,"INSERT INTO Settings VALUES('fishdex-initialized-v1','true') ON CONFLICT(Key) DO UPDATE SET Json=excluded.Json");tx.Commit();}
        return changes.Count==0&&cached!=null?cached:existing.Values.ToArray();
    }
    private static void WriteDex(Microsoft.Data.Sqlite.SqliteConnection c,Microsoft.Data.Sqlite.SqliteTransaction tx,FishDexProof p)=>Execute(c,tx,"INSERT INTO Settings VALUES($k,$j) ON CONFLICT(Key) DO UPDATE SET Json=excluded.Json",("$k",DexPrefix+p.Reference),("$j",Serialize(p)));
    public void SetFishDexManual(string fishId,Variant variant,bool unlocked)
    {using var operation=EnterProfile();
        if(variant is not (Variant.Normal or Variant.Shiny)||!Read<Fish>("Fish").Any(f=>f.Id==fishId))throw new InvalidDataException("Espèce ou variante invalide.");
        string reference="manual/"+fishId+"/"+variant;var old=ReadFishDex().FirstOrDefault(p=>p.Reference==reference);
        if(old?.Active==unlocked)return;
        var now=DateTimeOffset.UtcNow;var proof=new FishDexProof(reference,fishId,variant,"Validation manuelle",null,unlocked?now:old?.RecordedUtc??now,false,unlocked);
        using var c=Open();using var tx=c.BeginTransaction();WriteDex(c,tx,proof);tx.Commit();
    }
}
