using System.Text.Json;
using FishaoCompanion.Core;
using Microsoft.Data.Sqlite;

namespace FishaoCompanion.Infrastructure;

public sealed partial class Store
{
    private static void WriteSale(SqliteConnection c,SqliteTransaction tx,Catch item,Sale sale)
    {
        Execute(c,tx,"UPDATE Catches SET Held=0,Json=$j WHERE Id=$id",("$j",Serialize(item with{Held=false})),("$id",item.Id));
        Execute(c,tx,"INSERT INTO Sales VALUES($id,$c,$j)",("$id",sale.Id),("$c",sale.CatchId),("$j",Serialize(sale)));
    }
    public bool RecordObservedSale(ObservedManualSale observation)
    {
        if(string.IsNullOrWhiteSpace(observation.Id)||string.IsNullOrWhiteSpace(observation.FishId)||observation.Variant is not (Variant.Normal or Variant.Shiny)||observation.Quantity is <1 or >100000||observation.UnitPrice<0)throw new InvalidDataException("Vente observée invalide.");
        if(observation.UnitPrice is long price)_=checked(price*observation.Quantity);
        Backup(); // SQLite online backup, never copy an active database file.
        using var c=Open();using var tx=c.BeginTransaction();
        string key="john-sale-"+observation.Id;
        using(var check=c.CreateCommand()){
            check.Transaction=tx;check.CommandText="SELECT 1 FROM Settings WHERE Key=$k";check.Parameters.AddWithValue("$k",key);
            if(check.ExecuteScalar()!=null)return false;
        }
        var matches=new List<Catch>();
        using(var read=c.CreateCommand()){
            read.Transaction=tx;read.CommandText="SELECT Json FROM Catches WHERE Held=1 AND FishId=$f";read.Parameters.AddWithValue("$f",observation.FishId);
            using var rows=read.ExecuteReader();while(rows.Read()){
                var item=JsonSerializer.Deserialize<Catch>(rows.GetString(0),Json)!;
                if(item.Variant==observation.Variant)matches.Add(item);
            }
        }
        var stock=matches.OrderBy(x=>x.Utc).ThenBy(x=>x.Id).Take(observation.Quantity).ToArray();
        if(stock.Length!=observation.Quantity)throw new InvalidOperationException("Stock local insuffisant pour la vente observée · aucun poisson retiré. Synchronisez l’inventaire.");
        foreach(var item in stock)WriteSale(c,tx,item,new(Guid.NewGuid().ToString(),item.Id,observation.UnitPrice??0,observation.Utc,"Vente manuelle observée chez John",observation.UnitPrice!=null?"Interface du jeu · prix unitaire confirmé par l’utilisateur":null,observation.UnitPrice!=null?observation.Utc:null,observation.UnitPrice!=null,observation.Id));
        Execute(c,tx,"INSERT INTO Settings VALUES($k,$j)",("$k",key),("$j",Serialize(observation)));
        Execute(c,tx,"INSERT INTO Settings VALUES('john-last-sale',$j) ON CONFLICT(Key) DO UPDATE SET Json=excluded.Json",("$j",Serialize(observation.Id)));
        Execute(c,tx,"INSERT INTO Settings SELECT 'john-last-sale-snapshot',COALESCE((SELECT Json FROM Settings WHERE Key='inventory-snapshot-id'),'\"\"') WHERE true ON CONFLICT(Key) DO UPDATE SET Json=excluded.Json");
        tx.Commit();return true;
    }
    public int UndoObservedSale()
    {
        Backup();using var c=Open();using var tx=c.BeginTransaction();string id;
        using(var read=c.CreateCommand()){
            read.Transaction=tx;read.CommandText="SELECT Json FROM Settings WHERE Key='john-last-sale'";
            if(read.ExecuteScalar() is not string json)return 0;id=JsonSerializer.Deserialize<string>(json,Json)!;
        }
        var sales=new List<Sale>();
        using(var check=c.CreateCommand()){
            check.Transaction=tx;check.CommandText="SELECT COALESCE((SELECT Json FROM Settings WHERE Key='inventory-snapshot-id'),'\"\"')=COALESCE((SELECT Json FROM Settings WHERE Key='john-last-sale-snapshot'),'\"\"')";
            if(Convert.ToInt32(check.ExecuteScalar())!=1)throw new InvalidOperationException("Inventaire resynchronisé depuis cette vente · correction abandonnée pour préserver le stock actuel.");
        }
        using(var read=c.CreateCommand()){
            read.Transaction=tx;read.CommandText="SELECT Json FROM Sales";using var rows=read.ExecuteReader();
            while(rows.Read()){var sale=JsonSerializer.Deserialize<Sale>(rows.GetString(0),Json)!;if(sale.ObservationId==id)sales.Add(sale);}
        }
        if(sales.Count==0)return 0;
        foreach(var sale in sales){
            using var read=c.CreateCommand();read.Transaction=tx;read.CommandText="SELECT Json FROM Catches WHERE Id=$id AND Held=0";read.Parameters.AddWithValue("$id",sale.CatchId);
            if(read.ExecuteScalar() is not string json)throw new InvalidOperationException("Registre modifié · annulation impossible. Utilisez la synchronisation d’inventaire.");
            var item=JsonSerializer.Deserialize<Catch>(json,Json)!;
            Execute(c,tx,"UPDATE Catches SET Held=1,Json=$j WHERE Id=$id",("$j",Serialize(item with{Held=true})),("$id",item.Id));
            Execute(c,tx,"DELETE FROM Sales WHERE Id=$id",("$id",sale.Id));
        }
        // Keep the durable observation marker even after undo: replay must never remove stock again.
        Execute(c,tx,"DELETE FROM Settings WHERE Key='john-last-sale'");
        Execute(c,tx,"INSERT INTO Settings VALUES($k,$j)",("$k","john-sale-undone-"+id),("$j",Serialize(DateTimeOffset.UtcNow)));
        tx.Commit();return sales.Count;
    }
}
