using System.Net;
using FishaoCompanion.Infrastructure;
using Xunit;

namespace FishaoCompanion.Tests;

public sealed class FishPortraitTests : IDisposable
{
    private readonly string root=Path.Combine(Path.GetTempPath(),"Fishao-portraits-"+Guid.NewGuid());
    private static readonly byte[] Png=Convert.FromBase64String("iVBORw0KGgoAAAANSUhEUgAAAAEAAAABCAQAAAC1HAwCAAAAC0lEQVR42mP8/x8AAwMCAO+a0N8AAAAASUVORK5CYII=");
    private sealed class Handler(Func<HttpRequestMessage,HttpResponseMessage> respond):HttpMessageHandler
    {
        public int Calls;
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,CancellationToken token){Calls++;return Task.FromResult(respond(request));}
    }
    private static HttpResponseMessage Picture(){var response=new HttpResponseMessage(HttpStatusCode.OK){Content=new ByteArrayContent(Png)};response.Content.Headers.ContentType=new("image/png");return response;}
    [Fact]public async Task OnlyManifestIdsCanRequestThePublicImagePath()
    {
        var handler=new Handler(request=>{Assert.Equal("https://www.fishao.net/images/fish/17.png",request.RequestUri!.AbsoluteUri);return Picture();});
        using var cache=new FishPortraitCache(root,["17","../bad"],handler);
        Assert.Null(await cache.Get("../bad"));Assert.Null(await cache.Get("18"));Assert.Equal(0,handler.Calls);Assert.Equal(Png,await cache.Get("17"));Assert.Equal(1,handler.Calls);
    }
    [Fact]public async Task CacheSurvivesReopeningAndWorksOffline()
    {
        var handler=new Handler(_=>Picture());using(var cache=new FishPortraitCache(root,["17"],handler)){Assert.Equal(Png,await cache.Get("17"));Assert.Equal(Png,await cache.Get("17"));Assert.Equal(1,handler.Calls);}
        using var offline=new FishPortraitCache(root,["17"],new Handler(_=>throw new Exception("Unexpected network")));Assert.Equal(Png,await offline.Get("17",false));
    }
    [Fact]public async Task InvalidResponsesDoNotBecomeImagesAndAreNotRepeatedImmediately()
    {
        var handler=new Handler(_=>new(HttpStatusCode.OK){Content=new StringContent("<html>Unavailable</html>")});using var cache=new FishPortraitCache(root,["17"],handler);
        Assert.Null(await cache.Get("17"));Assert.Null(await cache.Get("17"));Assert.Equal(1,handler.Calls);Assert.False(File.Exists(Path.Combine(root,"fish-portraits","17.png")));
    }
    [Fact]public async Task CancellationPreventsRequestsAndCacheWrites()
    {
        var handler=new Handler(_=>Picture());using var cache=new FishPortraitCache(root,["17"],handler);using var token=new CancellationTokenSource();token.Cancel();
        await Assert.ThrowsAnyAsync<OperationCanceledException>(()=>cache.Get("17",true,token.Token));Assert.Equal(0,handler.Calls);
    }
    [Fact]public async Task InvalidCachedImageIsNotShownOffline()
    {
        Directory.CreateDirectory(Path.Combine(root,"fish-portraits"));File.WriteAllText(Path.Combine(root,"fish-portraits","17.png"),"invalid");
        using var cache=new FishPortraitCache(root,["17"],new Handler(_=>throw new Exception("Unexpected network")));Assert.Null(await cache.Get("17",false));
    }
    public void Dispose(){if(Directory.Exists(root))Directory.Delete(root,true);}
}
