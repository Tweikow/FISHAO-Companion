using System.Net;
using System.Net.Http.Headers;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using FishaoCompanion.Core;

namespace FishaoCompanion.Infrastructure;

public sealed class WikiSync : IDisposable
{
    private readonly HttpClient client;
    private readonly Store store;
    private readonly SemaphoreSlim gate = new(1,1);
    public WikiSync(Store store,HttpMessageHandler? handler=null)
    {
        this.store=store; client=handler==null?new HttpClient(new HttpClientHandler{AllowAutoRedirect=false}):new HttpClient(handler);
        client.Timeout=TimeSpan.FromSeconds(25);client.DefaultRequestHeaders.UserAgent.ParseAdd("FishaoCompanion/1.0 (personal offline wiki assistant)");
    }
    public async Task<string> Fetch(string path,CancellationToken cancellation=default,bool force=false)
    {
        if(!new[]{"/robots.txt","/wiki/fish","/wiki/market","/wiki/areas","/wiki/gear"}.Contains(path))throw new InvalidOperationException("Source non autorisée.");
        var dir=Path.Combine(store.Root,"http-cache");Directory.CreateDirectory(dir);
        string key=Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(path))),file=Path.Combine(dir,key+".json");
        HttpCache? cache=File.Exists(file)?JsonSerializer.Deserialize<HttpCache>(await File.ReadAllTextAsync(file,cancellation),Store.Json):null;
        if(!force&&cache!=null && DateTimeOffset.UtcNow-cache.CheckedUtc<TimeSpan.FromHours(6)&&
            (path!="/wiki/market"||MarketSchedule.Cycle(cache.FetchedUtc)==MarketSchedule.Cycle(DateTimeOffset.UtcNow)))return cache.Html;
        for(int attempt=0;attempt<3;attempt++) {
            using var req=new HttpRequestMessage(HttpMethod.Get,"https://www.fishao.net"+path);
            bool sameMarketDay=path!="/wiki/market"||(cache!=null&&MarketSchedule.Cycle(cache.FetchedUtc)==MarketSchedule.Cycle(DateTimeOffset.UtcNow));
            if(cache?.ETag!=null&&sameMarketDay)req.Headers.TryAddWithoutValidation("If-None-Match",cache.ETag);
            if(cache?.LastModified!=null&&sameMarketDay)req.Headers.IfModifiedSince=cache.LastModified;
            using var response=await client.SendAsync(req,HttpCompletionOption.ResponseHeadersRead,cancellation);
            if(response.StatusCode==HttpStatusCode.NotModified && cache!=null){ await WriteCache(cache with{CheckedUtc=DateTimeOffset.UtcNow});return cache.Html; }
            if((int)response.StatusCode==429 || (int)response.StatusCode>=500) {
                if(attempt==2)response.EnsureSuccessStatusCode();
                var retry=response.Headers.RetryAfter?.Delta??(response.Headers.RetryAfter?.Date-DateTimeOffset.UtcNow)??TimeSpan.FromSeconds(Math.Pow(2,attempt+1));
                if(retry>TimeSpan.FromSeconds(30))throw new HttpRequestException($"La source demande de réessayer après {retry.TotalSeconds:F0} secondes. Synchronisation arrêtée.");
                await Task.Delay(retry<TimeSpan.Zero?TimeSpan.FromSeconds(2):retry,cancellation);continue;
            }
            response.EnsureSuccessStatusCode();
            if(response.Content.Headers.ContentLength>4_000_000)throw new InvalidDataException("Page anormalement volumineuse.");
            using var stream=await response.Content.ReadAsStreamAsync(cancellation);using var memory=new MemoryStream();var buffer=new byte[8192];int count;
            while((count=await stream.ReadAsync(buffer,cancellation))>0){if(memory.Length+count>4_000_000)throw new InvalidDataException("Page anormalement volumineuse.");await memory.WriteAsync(buffer.AsMemory(0,count),cancellation);}
            string html=Encoding.UTF8.GetString(memory.ToArray());
            await WriteCache(new(html,response.Headers.ETag?.ToString(),response.Content.Headers.LastModified,DateTimeOffset.UtcNow,DateTimeOffset.UtcNow));return html;
        }
        throw new HttpRequestException("Source indisponible.");
        async Task WriteCache(HttpCache item){var temp=file+".tmp";await File.WriteAllTextAsync(temp,JsonSerializer.Serialize(item,Store.Json),cancellation);File.Move(temp,file,true);}
    }
    public async Task<string> SyncMarket(CancellationToken cancellation=default,bool force=false)
    {
        if(!await gate.WaitAsync(0,cancellation))return "Une synchronisation est déjà en cours.";
        try{
            var last=store.Get<DateTimeOffset?>("market-sync-success",null);
            if(!force&&!MarketSchedule.Due(last,DateTimeOffset.UtcNow))return "Cache conservé : prix déjà vérifiés récemment.";
            var robots=await Fetch("/robots.txt",cancellation);
            if(robots.Split('\n').Any(l=>l.Trim().StartsWith("Disallow:",StringComparison.OrdinalIgnoreCase)&&l.Trim()[9..].Split('#')[0].Trim().Length>0))throw new InvalidOperationException("La source limite la collecte automatique. Vos prix sont conservés.");
            await Task.Delay(1500,cancellation);
            string html=await Fetch("/wiki/market",cancellation,force);
            var cacheFile=Path.Combine(store.Root,"http-cache",Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes("/wiki/market")))+".json");
            var cache=JsonSerializer.Deserialize<HttpCache>(await File.ReadAllTextAsync(cacheFile,cancellation),Store.Json)!;
            var bundle=MarketPublicPage.Parse(html,MarketPublicPage.Url,cache.FetchedUtc,store.Read<Fish>("Fish"));
            cancellation.ThrowIfCancellationRequested();store.Import(bundle);store.Set("market-sync-success",DateTimeOffset.UtcNow);
            return $"Prix actualisés : {bundle.Prices.Length} relevés publics.";
        }finally{gate.Release();}
    }
    public async Task<string> Sync(IProgress<string>? progress=null,CancellationToken cancellation=default)
    {
        if(!await gate.WaitAsync(0,cancellation))return "Une synchronisation est déjà en cours.";
        try {
            var last=store.Get<DateTimeOffset?>("sync-success",null);
            if(last!=null && DateTimeOffset.UtcNow-last<TimeSpan.FromHours(6))return "Cache conservé : synchronisation déjà effectuée il y a moins de 6 heures.";
            progress?.Report("Vérification des règles de collecte publiques…");
            var robots=await Fetch("/robots.txt",cancellation);
            // Conservative fail-closed policy: any non-empty Disallow asks for manual review.
            if(robots.Split('\n').Any(l=>l.Trim().StartsWith("Disallow:",StringComparison.OrdinalIgnoreCase)&&l.Trim()[9..].Split('#')[0].Trim().Length>0))throw new InvalidOperationException("robots.txt comporte une restriction : collecte arrêtée, import manuel disponible.");
            await Task.Delay(1500,cancellation);progress?.Report("Lecture du catalogue public…");var fish=WikiParser.Fish(await Fetch("/wiki/fish",cancellation));
            await Task.Delay(1500,cancellation);progress?.Report("Lecture du marché public…");
            var marketHtml=await Fetch("/wiki/market",cancellation);
            // Observation timestamp belongs to the fetched content, not a stale cache's reuse time.
            var cacheFile=Path.Combine(store.Root,"http-cache",Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes("/wiki/market")))+".json");
            var marketCache=JsonSerializer.Deserialize<HttpCache>(await File.ReadAllTextAsync(cacheFile,cancellation),Store.Json)!;
            var market=WikiParser.Market(marketHtml,marketCache.FetchedUtc);
            await Task.Delay(1500,cancellation);progress?.Report("Lecture des zones…");var areas=WikiParser.Areas(await Fetch("/wiki/areas",cancellation));
            await Task.Delay(1500,cancellation);progress?.Report("Lecture des équipements et appâts…");var gear=WikiParser.Gear(await Fetch("/wiki/gear",cancellation));
            cancellation.ThrowIfCancellationRequested();var bundle=WikiParser.Combine(fish,market,areas,gear,store.Read<Fish>("Fish"));
            store.Import(bundle);store.Set("sync-success",DateTimeOffset.UtcNow);store.Log("success",$"{fish.Length} fiches, {market.Prices.Length} prix.");
            return $"Synchronisation réussie : {fish.Length} fiches détaillées et {market.Prices.Length} prix. Pages initiales limitées à 100 lignes ; utiliser l'import HTML après « Show all » pour compléter.";
        }catch(OperationCanceledException){store.Log("cancelled","Synchronisation annulée.");throw;}
        catch(Exception ex){store.Log("error",ex.Message);throw;}
        finally{gate.Release();}
    }
    public void Dispose(){client.Dispose();/* In-flight operations still release the managed gate. */}
    public record HttpCache(string Html,string? ETag,DateTimeOffset? LastModified,DateTimeOffset FetchedUtc,DateTimeOffset CheckedUtc);
}
