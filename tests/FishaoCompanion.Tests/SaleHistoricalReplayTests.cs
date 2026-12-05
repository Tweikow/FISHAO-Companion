using System.Text.Json;
using FishaoCompanion.Core;
using FishaoCompanion.Infrastructure;
using Xunit;
using Xunit.Abstractions;

namespace FishaoCompanion.Tests;

public class SaleHistoricalReplayTests(ITestOutputHelper output)
{
    [Fact]public void ReplayPrivateHistoricalOcrWhenExplicitlyProvided()
    {
        string? path=Environment.GetEnvironmentVariable("FISHAO_SALE_REPLAY");if(path==null)return;
        var corpus=JsonSerializer.Deserialize<Corpus>(File.ReadAllText(path),Store.Json)!;
        Assert.NotEmpty(corpus.Cases);
        var results=new List<object>();int recovered=0;
        foreach(var c in corpus.Cases){
            var before=JohnSaleReference150.Parse(c.Lines,corpus.Fish,c.Buttons);
            var after=JohnSaleVisual.Parse(c.Lines,corpus.Fish,c.Buttons);
            bool oldOk=Matches(before,c.Expected),newOk=Matches(after,c.Expected);
            if(!oldOk&&newOk)recovered++;
            results.Add(new{c.Name,Old=before,New=after,OldCorrect=oldOk,NewCorrect=newOk});
            if(oldOk)Assert.True(newOk,c.Name+" regressed");
        }
        Assert.True(recovered>0,"No demonstrated recognition improvement on supplied OCR corpus");
        string report=JsonSerializer.Serialize(new{StructuredOcrReplay=true,RealTransactions=false,Recovered=recovered,Cases=results},Store.Json);
        output.WriteLine(report);File.WriteAllText(Path.ChangeExtension(path,"results.json"),report);
    }
    private static bool Matches(JohnSaleScreen a,JohnSaleScreen e)=>a.Kind==e.Kind&&(e.Kind switch{
        JohnScreenKind.Success=>a.SuccessFishId==e.SuccessFishId&&a.SuccessVariant==e.SuccessVariant,
        JohnScreenKind.Quantity=>a.Quantity==e.Quantity,
        JohnScreenKind.List=>e.Rows.All(r=>a.Rows.Any(n=>n.FishId==r.FishId&&n.Variant==r.Variant&&n.Owned==r.Owned)),
        _=>true});
    public record Case(string Name,SaleWord[][] Lines,SaleVisualButton[] Buttons,JohnSaleScreen Expected);
    public record Corpus(Fish[] Fish,Case[] Cases);
}
