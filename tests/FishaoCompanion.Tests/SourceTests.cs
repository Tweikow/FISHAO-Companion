using System.Net;
using System.Net.Http.Headers;
using FishaoCompanion.Infrastructure;
using FishaoCompanion.Core;
using Xunit;

namespace FishaoCompanion.Tests;
public class SourceTests:IDisposable
{
    private readonly string root=Path.Combine(Path.GetTempPath(),"Fishao-http-"+Guid.NewGuid());
    [Fact] public void ChangedHtmlIsRejected(){Assert.Throws<InvalidDataException>(()=>WikiParser.Fish("<html>maintenance</html>"));Assert.Throws<InvalidDataException>(()=>WikiParser.Market("<html>maintenance</html>",DateTimeOffset.UtcNow));Assert.Throws<InvalidDataException>(()=>WikiParser.Areas("<html>maintenance</html>"));Assert.Throws<InvalidDataException>(()=>WikiParser.Gear("<html>maintenance</html>"));}
    [Fact] public void FishImportPreservesOfficialIdentifierAndBaits(){string html="<table><tbody><tr><td></td><td><a href='/wiki/fish/42'>Test</a></td><td><span aria-label='3 of 5 stars'></span></td><td>1 - 20 cm</td><td>Lake (Pond 2)</td><td><img alt='Fish'><img alt='Dough'></td></tr></tbody></table>";var f=WikiParser.Fish(html).Single();Assert.Equal("42",f.Id);Assert.Equal(3,f.Stars);Assert.Equal(new[]{"Fish","Dough"},f.Baits);Assert.False(f.ConditionsVerified);}
    [Fact] public void MarketImportDoesNotInventYesterday(){string html="<table><tbody><tr><td></td><td><a href='/wiki/fish/42'>Test</a></td><td><span aria-label='3 of 5 stars'></span></td><td>100</td><td>▲ 20%</td><td>300</td></tr></tbody></table>";var result=WikiParser.Market(html,DateTimeOffset.UtcNow);Assert.Equal(2,result.Prices.Length);Assert.Equal(20,result.Prices[0].PublishedChange);Assert.Single(result.Prices.Select(p=>p.Day).Distinct());}
    [Fact] public async Task Http404IsNotSuccess(){using var sync=new WikiSync(new Store(root),new Handler(_=>new(HttpStatusCode.NotFound)));await Assert.ThrowsAsync<HttpRequestException>(()=>sync.Fetch("/wiki/fish"));}
    [Fact] public async Task PrivatePathIsRejectedWithoutRequest(){var handler=new Handler(_=>throw new Exception("Must not request"));using var sync=new WikiSync(new Store(root),handler);await Assert.ThrowsAsync<InvalidOperationException>(()=>sync.Fetch("/api/private"));Assert.Equal(0,handler.Calls);}
    [Fact] public async Task CacheAvoidsRepeatedRequests(){var handler=new Handler(_=>new(HttpStatusCode.OK){Content=new StringContent("cached page")});using var sync=new WikiSync(new Store(root),handler);Assert.Equal("cached page",await sync.Fetch("/wiki/fish"));Assert.Equal("cached page",await sync.Fetch("/wiki/fish"));Assert.Equal(1,handler.Calls);}
    [Fact] public async Task LongRetryAfterStopsInsteadOfHammering(){var handler=new Handler(_=>{var response=new HttpResponseMessage((HttpStatusCode)429);response.Headers.RetryAfter=new RetryConditionHeaderValue(TimeSpan.FromHours(1));return response;});using var sync=new WikiSync(new Store(root),handler);await Assert.ThrowsAsync<HttpRequestException>(()=>sync.Fetch("/wiki/fish"));Assert.Equal(1,handler.Calls);}
    [Fact] public async Task CancellationIsPropagated(){using var cts=new CancellationTokenSource();cts.Cancel();using var sync=new WikiSync(new Store(root),new Handler(_=>new(HttpStatusCode.OK)));await Assert.ThrowsAnyAsync<OperationCanceledException>(()=>sync.Fetch("/wiki/fish",cts.Token));}
    [Fact] public async Task RobotsRestrictionPreventsImport(){var handler=new Handler(_=>new(HttpStatusCode.OK){Content=new StringContent("User-agent: *\nDisallow: /wiki")});using var sync=new WikiSync(new Store(root),handler);await Assert.ThrowsAsync<InvalidOperationException>(()=>sync.Sync());Assert.Equal(1,handler.Calls);}
    private sealed class Handler(Func<HttpRequestMessage,HttpResponseMessage> respond):HttpMessageHandler {public int Calls;protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage req,CancellationToken ct){ct.ThrowIfCancellationRequested();Calls++;return Task.FromResult(respond(req));}}
    public void Dispose(){if(Directory.Exists(root))Directory.Delete(root,true);}
}
