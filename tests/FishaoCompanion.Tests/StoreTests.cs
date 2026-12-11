using FishaoCompanion.Core;
using FishaoCompanion.Infrastructure;
using Xunit;

namespace FishaoCompanion.Tests;
public class StoreTests:IDisposable
{
    private readonly string root=Path.Combine(Path.GetTempPath(),"Fishao-tests-"+Guid.NewGuid());
    private Store S()=>new(root);
    private static Fish F()=>new("1","Test Fish",3,1,20,["Lake"],["Dough"],"https://www.fishao.net/wiki/fish/1");
    private static Price P(long value=20,Variant variant=Variant.Normal)=>new("1",variant,new DateOnly(2026,11,1),value,100,DateTimeOffset.UtcNow,"https://www.fishao.net/wiki/market");
    private static DataBundle B(params Price[] prices)=>new(1,[F()],[],[],prices);
    [Fact] public void MigrationsAreIdempotent(){S();Assert.Empty(S().Read<Fish>("Fish"));}
    [Fact] public void ShippedSeedImportsIntoEmptyDatabaseAndCanBeReimported(){var s=S();var bundle=Exchange.ReadJson(Path.Combine(AppContext.BaseDirectory,"seed.json"));s.Import(bundle);s.Import(bundle);Assert.Equal(bundle.Fish.Length,s.Read<Fish>("Fish").Length);Assert.Equal(bundle.Gear.Length,s.Read<Gear>("Gear").Length);Assert.Equal(bundle.Prices.Length,s.Read<Price>("Prices").Length);}
    [Fact] public void ImportsPersistAcrossReopen(){S().Import(B(P()));Assert.Single(S().Read<Fish>("Fish"));Assert.Equal(20,S().Read<Price>("Prices").Single().Value);}
    [Fact] public void RepeatedImportDoesNotDuplicatePrices(){var s=S();var b=B(P());s.Import(b);s.Import(b);Assert.Single(s.Read<Price>("Prices"));}
    [Fact] public void VariantsRemainSeparate(){var s=S();s.Import(B(P(),P(60,Variant.Shiny)));Assert.Equal(2,s.Read<Price>("Prices").Length);}
    [Fact] public void InvalidImportRetainsAllExistingData(){var s=S();s.Import(B(P()));Assert.Throws<InvalidDataException>(()=>s.Import(B(P(-1))));Assert.Equal(20,s.Read<Price>("Prices").Single().Value);}
    [Fact] public void ForeignSourceRejected()=>Assert.Throws<InvalidDataException>(()=>S().Import(B(P() with{Source="https://www.fishao.eu/wiki/market"})));
    [Fact] public void UnknownFishPriceRejected()=>Assert.Throws<InvalidDataException>(()=>S().Import(B(P() with{FishId="missing"})));
    [Fact] public void DuplicateImportRowsRejected()=>Assert.Throws<InvalidDataException>(()=>S().Import(B(P(),P())));
    [Fact] public void OlderImportDoesNotOverwriteCorrection(){var s=S();var old=P() with{ObservedUtc=DateTimeOffset.UtcNow.AddDays(-1)};s.Import(B(P(30)));s.Import(B(old));Assert.Equal(30,s.Read<Price>("Prices").Single().Value);}
    [Fact] public void SettingsPersist(){S().Set("profile",new Profile(40,UnlockedAreas:["lake"]));Assert.Equal(40,S().Get("profile",new Profile()).Level);}
    [Fact] public void BackupRestoreRetainsSettings(){var s=S();s.Import(B(P()));s.Set("level",3);string backup=s.Backup();s.Set("level",7);s.Restore(backup);Assert.Equal(3,s.Get("level",0));}
    [Fact] public void InvalidBackupDoesNotReplaceDatabase(){var s=S();s.Set("level",4);var path=Path.Combine(root,"bad.db");File.WriteAllText(path,"not sqlite");Assert.ThrowsAny<Exception>(()=>s.Restore(path));Assert.Equal(4,s.Get("level",0));}
    [Fact] public void JsonRoundtripAndMerge(){var s=S();s.Import(B(P()));var path=Path.Combine(root,"export.json");Exchange.ExportJson(s,path);s.Import(Exchange.ReadJson(path));Assert.Single(s.Read<Price>("Prices"));}
    [Fact] public void CsvRoundtripPreservesVariantSourceAndChange(){var s=S();s.Import(B(P(60,Variant.Shiny)));var path=Path.Combine(root,"export.csv");Exchange.ExportCsv(s.Read<Price>("Prices"),path);var row=Exchange.ReadCsv(path).Single();Assert.Equal(Variant.Shiny,row.Variant);Assert.Equal(100,row.PublishedChange);Assert.Equal(P().DateBasis,row.DateBasis);}
    [Fact] public void CsvQuotesAreEscaped()=>Assert.Equal(new[]{"A, B","quoted \"text\""},Exchange.ParseLine("\"A, B\",\"quoted \"\"text\"\"\""));
    [Fact] public void MalformedCsvRejected()=>Assert.Throws<InvalidDataException>(()=>Exchange.ParseLine("\"unfinished"));
    [Fact] public void NotificationIsDeduplicated(){var s=S();var n=new Notification("rule/day","Price",DateTimeOffset.UtcNow);Assert.True(s.Notify(n));Assert.False(s.Notify(n));Assert.Single(s.Read<Notification>("Notifications"));}
    [Fact] public void InvalidAttemptRollsBackItsCatch(){var s=S();s.Import(B(P()));s.SaveSession(new("s",DateTimeOffset.UtcNow));var c=new Catch("c","s","1",Variant.Normal,5,"Lake","Dough",DateTimeOffset.UtcNow,20,1,2);Assert.Throws<InvalidDataException>(()=>s.AddCatch(c,new("a","s","Lake","Dough",true,-1,1,60,DateTimeOffset.UtcNow,c.Id)));Assert.Empty(s.Read<Catch>("Catches"));}
    [Fact] public void AutomaticCatchAndRestartSignatureAreSavedTogether(){var s=S();s.Import(B(P()));s.SaveSession(new("auto",DateTimeOffset.UtcNow));var c=new Catch("ocr","auto","1",Variant.Normal,5,"Non observée","Non observé",DateTimeOffset.UtcNow,20,0,null,Origin:"Ocr");s.AddCatch(c,new("a","auto",c.Area,c.Bait,true,0,0,0,c.Utc,c.Id,CostKnown:false,EnergyKnown:false),"1/Normal/5");Assert.Equal("1/Normal/5",S().Get("ocr-last-panel",""));Assert.Equal("Ocr",S().Read<Catch>("Catches").Single().Origin);Assert.False(S().Read<Attempt>("Attempts").Single().CostKnown);}
    private void InventoryFixture()
    {
        var s=S();s.Import(B(P()));s.SaveSession(new("inventory",DateTimeOffset.UtcNow));
        foreach(var id in new[]{"one","two","three"}){var item=new Catch(id,"inventory","1",Variant.Normal,5,"Lake","Dough",DateTimeOffset.UtcNow,20,0,null);s.AddCatch(item,new("attempt-"+id,item.SessionId,item.Area,item.Bait,true,0,1,0,item.Utc,item.Id));}
    }
    [Fact]public void ExistingSalesRemainReadableWithoutPriceProvenance(){var old="""{"Id":"old","CatchId":"one","Revenue":5,"Utc":"2026-12-01T00:00:00Z","Kind":"Vente"}""";var sale=System.Text.Json.JsonSerializer.Deserialize<Sale>(old,Store.Json)!;Assert.Equal(5,sale.Revenue);Assert.Null(sale.PriceSource);Assert.Null(sale.PriceObservedUtc);}
    [Fact] public void RemoveSelectionKeepsHistoryAndDoesNotCreateFakeSales(){InventoryFixture();var s=S();Assert.Equal(2,s.RemoveInventory(["one","two"]));Assert.Equal(3,s.Read<Catch>("Catches").Length);Assert.Single(s.Read<Catch>("Catches"),c=>c.Held);Assert.Empty(s.Read<Sale>("Sales"));Assert.Equal(3,s.Read<Attempt>("Attempts").Length);}
    [Fact] public void ClearInventoryCanBeUndoneAfterReopen(){InventoryFixture();var s=S();s.RemoveInventory(s.Read<Catch>("Catches").Select(c=>c.Id));Assert.DoesNotContain(s.Read<Catch>("Catches"),c=>c.Held);Assert.Equal(3,S().UndoInventoryRemoval());Assert.All(S().Read<Catch>("Catches"),c=>Assert.True(c.Held));Assert.Equal(0,S().UndoInventoryRemoval());}
    [Fact] public void UnknownSelectionRollsBackWholeRemoval(){InventoryFixture();var s=S();Assert.Throws<InvalidOperationException>(()=>s.RemoveInventory(["one","missing"]));Assert.All(s.Read<Catch>("Catches"),c=>Assert.True(c.Held));}
    [Fact] public void DuplicateCheckboxIdsCannotRemoveTwice(){InventoryFixture();Assert.Equal(1,S().RemoveInventory(["one","one"]));}
    [Fact] public void UndoOnlyRestoresLastBatch(){InventoryFixture();var s=S();s.RemoveInventory(["one"]);s.RemoveInventory(["two"]);s.UndoInventoryRemoval();Assert.False(s.Read<Catch>("Catches").Single(c=>c.Id=="one").Held);Assert.True(s.Read<Catch>("Catches").Single(c=>c.Id=="two").Held);}
    [Fact] public void RemovingNoSelectionDoesNothing(){InventoryFixture();Assert.Equal(0,S().RemoveInventory([]));Assert.Equal(3,S().Read<Catch>("Catches").Count(c=>c.Held));}
    public void Dispose(){if(Directory.Exists(root))Directory.Delete(root,true);}
}
