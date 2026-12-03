using System.Net;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using FishaoCompanion.Core;
using FishaoCompanion.Infrastructure;
using Xunit;

namespace FishaoCompanion.Tests;
public sealed class MarketSyncTests:IDisposable
{
    private readonly string root=Path.Combine(Path.GetTempPath(),"Fishao-market-"+Guid.NewGuid());
    private static readonly Fish Fish=new("42","Dab",1,5,50,[],[],"https://www.fishao.net/wiki/fish/42");
    private const string Html="<table><tbody><tr><td></td><td><a href='/wiki/fish/42'>Dab</a></td><td><span aria-label='1 of 5 stars'></span></td><td>12</td><td>▲ 20%</td><td>36</td></tr></tbody></table>";
    [Fact] public void BrowserPageImportsRealPricesWithoutReplacingDetails(){var b=MarketPublicPage.Parse(Html,MarketPublicPage.Url,DateTimeOffset.UtcNow,[Fish]);Assert.Same(Fish,b.Fish.Single());Assert.Equal(2,b.Prices.Length);Assert.Equal(12,b.Prices[0].Value);}
    [Theory][InlineData("2026-06-01T22:59:59Z","2026-06-01")][InlineData("2026-06-01T23:00:00Z","2026-06-02")][InlineData("2026-12-01T23:59:59Z","2026-12-01")][InlineData("2026-12-02T00:00:00Z","2026-12-02")]
    public void LivePricesUseParisEconomicCycle(string instant,string day){var observed=DateTimeOffset.Parse(instant);var b=MarketPublicPage.Parse(Html,MarketPublicPage.Url,observed,[Fish]);Assert.All(b.Prices,p=>{Assert.Equal(DateOnly.Parse(day),p.Day);Assert.Equal(observed,p.ObservedUtc);Assert.Contains("Europe/Paris",p.DateBasis);});}
    [Fact]public async Task ForceRefreshBypassesRecentSuccessAndHtmlCache()
    {
        var store=new Store(root);store.Import(new(1,[Fish],[],[],[]));
        var handler=new Handler(req=>new(HttpStatusCode.OK){Content=new StringContent(req.RequestUri!.AbsolutePath=="/robots.txt"?"User-agent: *\nDisallow:":Html)});
        using var sync=new WikiSync(store,handler);await sync.SyncMarket();int count=handler.Paths.Count;
        await sync.SyncMarket();Assert.Equal(count,handler.Paths.Count);
        await sync.SyncMarket(force:true);Assert.Equal(count+1,handler.Paths.Count);Assert.Equal("/wiki/market",handler.Paths.Last());
    }
    [Theory][InlineData("https://evil.example/wiki/market")][InlineData("http://www.fishao.net/wiki/market")][InlineData("https://www.fishao.net/wiki/fish")]
    public void OtherPagesCannotSupplyPrices(string url)=>Assert.Throws<InvalidDataException>(()=>MarketPublicPage.Parse(Html,url,DateTimeOffset.UtcNow,[Fish]));
    [Fact] public void PartialPageAndChallengeCannotOverwritePrices(){Assert.Throws<InvalidDataException>(()=>MarketPublicPage.Parse("<html>Verify you are human</html>",MarketPublicPage.Url,DateTimeOffset.UtcNow,[Fish]));Assert.Throws<InvalidDataException>(()=>MarketPublicPage.Parse(Html,MarketPublicPage.Url,DateTimeOffset.UtcNow,[Fish,Fish with{Id="43"}]));}
    [Fact] public async Task MarketSyncDoesNotDependOnOtherWikiPages(){var store=new Store(root);store.Import(new(1,[Fish],[],[],[]));var handler=new Handler(req=>new(HttpStatusCode.OK){Content=new StringContent(req.RequestUri!.AbsolutePath=="/robots.txt"?"User-agent: *\nDisallow:":Html)});using var sync=new WikiSync(store,handler);await sync.SyncMarket();Assert.Equal(new[]{"/robots.txt","/wiki/market"},handler.Paths);Assert.Equal(2,store.Read<Price>("Prices").Length);}
    [Fact] public async Task ForbiddenResponsePreservesOldPrices(){var store=new Store(root);var old=new Price("42",Variant.Normal,DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-1)),8,null,DateTimeOffset.UtcNow.AddDays(-1),MarketPublicPage.Url);store.Import(new(1,[Fish],[],[],[old]));var handler=new Handler(req=>req.RequestUri!.AbsolutePath=="/robots.txt"?new(HttpStatusCode.OK){Content=new StringContent("User-agent: *\nDisallow:")}:new(HttpStatusCode.Forbidden));using var sync=new WikiSync(store,handler);var error=await Assert.ThrowsAsync<HttpRequestException>(()=>sync.SyncMarket());Assert.Equal(HttpStatusCode.Forbidden,error.StatusCode);Assert.Equal(old,store.Read<Price>("Prices").Single());}
    [Fact] public async Task YesterdayCacheIsFetchedAgainWithoutConditionalHeaders(){var store=new Store(root);var dir=Path.Combine(root,"http-cache");Directory.CreateDirectory(dir);var key=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes("/wiki/market")));var old=new WikiSync.HttpCache("yesterday","\"etag\"",DateTimeOffset.UtcNow.AddDays(-1),DateTimeOffset.UtcNow.AddDays(-1),DateTimeOffset.UtcNow);File.WriteAllText(Path.Combine(dir,key+".json"),JsonSerializer.Serialize(old,Store.Json));var handler=new Handler(req=>{Assert.Empty(req.Headers.IfNoneMatch);Assert.Null(req.Headers.IfModifiedSince);return new(HttpStatusCode.OK){Content=new StringContent(Html)};});using var sync=new WikiSync(store,handler);Assert.Equal(Html,await sync.Fetch("/wiki/market"));Assert.Single(handler.Paths);}
    private sealed class Handler(Func<HttpRequestMessage,HttpResponseMessage> respond):HttpMessageHandler{public List<string> Paths=[];protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage req,CancellationToken ct){Paths.Add(req.RequestUri!.AbsolutePath);return Task.FromResult(respond(req));}}
    public void Dispose(){if(Directory.Exists(root))Directory.Delete(root,true);}
}
