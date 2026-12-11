using System.Text.Json;
using FishaoCompanion.Core;
using FishaoCompanion.Infrastructure;
using Microsoft.Data.Sqlite;

namespace FishaoCompanion.Tests;

internal static class HistoricalSaleFixture
{
    // Test-only persisted legacy data. No production sale writer or game observation.
    internal static void Seed(Store store,string[] catchIds,long revenue,string kind="Vente manuelle observée chez John",bool known=true,DateTimeOffset? utc=null)
    {
        var held=store.Read<Catch>("Catches").Where(c=>c.Held).ToDictionary(c=>c.Id);
        var catches=catchIds.Select(id=>held[id]).ToArray();
        if(catches.Length==0)throw new ArgumentException("Fixture vide.");
        bool journal=store.HasJournal;
        DateTimeOffset at=utc??DateTimeOffset.UtcNow;
        string when=at.ToUniversalTime().ToString("O"),eventId=Guid.NewGuid().ToString("N"),evidence=Guid.NewGuid().ToString("N");
        bool observed=kind=="Vente manuelle observée chez John";
        var sales=catches.Select((item,index)=>new Sale(Guid.NewGuid().ToString("N"),item.Id,revenue/catches.Length+(index<revenue%catches.Length?1:0),at,kind,RevenueKnown:known,ObservationId:observed?eventId:null)).ToArray();
        using var c=new SqliteConnection(new SqliteConnectionStringBuilder{DataSource=store.DatabasePath,Mode=SqliteOpenMode.ReadWrite,ForeignKeys=true,Pooling=false}.ToString());c.Open();
        using var tx=c.BeginTransaction();
        void Write(string sql,params (string Name,object? Value)[] args){using var q=c.CreateCommand();q.Transaction=tx;q.CommandText=sql;foreach(var arg in args)q.Parameters.AddWithValue(arg.Name,arg.Value??DBNull.Value);q.ExecuteNonQuery();}
        string Json<T>(T value)=>JsonSerializer.Serialize(value,Store.Json);
        foreach(var item in catches){Write("UPDATE Catches SET Held=0,Json=$json WHERE Id=$id",("$json",Json(item with{Held=false})),("$id",item.Id));var sale=sales.Single(x=>x.CatchId==item.Id);Write("INSERT INTO Sales VALUES($id,$catch,$json)",("$id",sale.Id),("$catch",sale.CatchId),("$json",Json(sale)));}
        if(journal){
            Write("INSERT INTO EvidenceSources VALUES($id,$kind,$utc,$ref,$json)",("$id",evidence),("$kind",observed?"Visual":"Manual"),("$utc",when),("$ref","historical-fixture/"+eventId),("$json",Json(new{Sales=sales})));
            Write("INSERT INTO BusinessEvents(Id,IdempotencyKey,Kind,EffectiveUtc,RecordedUtc,EvidenceId,SaleObservationId) VALUES($id,$key,'Sale',$utc,$utc,$evidence,$observation)",("$id",eventId),("$key","historical-fixture/"+eventId),("$utc",when),("$evidence",evidence),("$observation",observed?eventId:null));
            foreach(var group in catches.GroupBy(x=>(x.FishId,x.Variant)))Write("INSERT INTO StockMovements VALUES($id,$event,$fish,$variant,$delta,NULL)",("$id",Guid.NewGuid().ToString("N")),("$event",eventId),("$fish",group.Key.FishId),("$variant",group.Key.Variant.ToString()),("$delta",-group.Count()));
            bool actual=known&&!kind.Contains("wiki",StringComparison.OrdinalIgnoreCase);
            Write("INSERT INTO FinancialTransactions(Id,EventId,LineKey,Currency,Direction,Category,Amount,AmountQuality) VALUES($id,$event,'total','FB','In','Sale',$amount,$quality)",("$id",Guid.NewGuid().ToString("N")),("$event",eventId),("$amount",actual?revenue:(long?)null),("$quality",actual?"Known":"Unknown"));
            Write("UPDATE InventoryRevision SET Revision=Revision+1 WHERE Id=1");
        }
        tx.Commit();
    }
}
