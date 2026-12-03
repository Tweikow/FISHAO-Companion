using System.Net.Http;

namespace FishaoCompanion.Infrastructure;

// Only image identifiers observed in the public wiki manifest are accepted.
// Images remain in the private profile cache, outside the shipped application.
public sealed class FishPortraitCache : IDisposable
{
    private readonly string directory;
    private readonly HashSet<string> allowed;
    private readonly HttpClient client;
    private readonly SemaphoreSlim gate=new(1,1);
    private readonly Dictionary<string,DateTimeOffset> failed=[];
    private DateTimeOffset lastRequest;
    public FishPortraitCache(string root,IEnumerable<string> allowedIds,HttpMessageHandler? handler=null)
    {
        directory=Path.Combine(root,"fish-portraits");allowed=allowedIds.Where(id=>id.Length is >0 and <12&&id.All(char.IsAsciiDigit)).ToHashSet();
        client=handler==null?new(new HttpClientHandler{AllowAutoRedirect=false}):new(handler);
        client.Timeout=TimeSpan.FromSeconds(10);
        client.DefaultRequestHeaders.UserAgent.ParseAdd("FishaoCompanion/1.0 (public wiki image cache)");
    }
    public async Task<byte[]?> Get(string id,bool allowNetwork=true,CancellationToken cancellation=default)
    {
        if(!allowed.Contains(id))return null;
        await gate.WaitAsync(cancellation);
        try{
            string path=Path.Combine(directory,id+".png");
            if(File.Exists(path)){
                var info=new FileInfo(path);
                if(info.Length<=2_000_000){var cached=await File.ReadAllBytesAsync(path,cancellation);if(IsPng(cached))return cached;}
            }
            if(!allowNetwork||failed.TryGetValue(id,out var until)&&until>DateTimeOffset.UtcNow)return null;
            var delay=lastRequest+TimeSpan.FromMilliseconds(1500)-DateTimeOffset.UtcNow;
            if(delay>TimeSpan.Zero)await Task.Delay(delay,cancellation);
            lastRequest=DateTimeOffset.UtcNow;
            try{
                using var response=await client.GetAsync("https://www.fishao.net/images/fish/"+id+".png",HttpCompletionOption.ResponseHeadersRead,cancellation);
                if(!response.IsSuccessStatusCode||response.Content.Headers.ContentType?.MediaType!="image/png"||response.Content.Headers.ContentLength>2_000_000){failed[id]=DateTimeOffset.UtcNow.AddMinutes(10);return null;}
                using var stream=await response.Content.ReadAsStreamAsync(cancellation);using var bytes=new MemoryStream();var buffer=new byte[8192];int count;
                while((count=await stream.ReadAsync(buffer,cancellation))>0){if(bytes.Length+count>2_000_000){failed[id]=DateTimeOffset.UtcNow.AddMinutes(10);return null;}await bytes.WriteAsync(buffer.AsMemory(0,count),cancellation);}
                var data=bytes.ToArray();if(!IsPng(data)){failed[id]=DateTimeOffset.UtcNow.AddMinutes(10);return null;}
                Directory.CreateDirectory(directory);await File.WriteAllBytesAsync(path+".tmp",data,cancellation);File.Move(path+".tmp",path,true);return data;
            }catch(HttpRequestException){failed[id]=DateTimeOffset.UtcNow.AddMinutes(10);return null;}
            catch(OperationCanceledException)when(!cancellation.IsCancellationRequested){failed[id]=DateTimeOffset.UtcNow.AddMinutes(10);return null;}
        }finally{gate.Release();}
    }
    private static bool IsPng(byte[] bytes)=>bytes.Length>=33&&bytes.AsSpan(0,8).SequenceEqual(new byte[]{137,80,78,71,13,10,26,10})&&
        System.Buffers.Binary.BinaryPrimitives.ReadUInt32BigEndian(bytes.AsSpan(16,4)) is >0 and <=4096&&
        System.Buffers.Binary.BinaryPrimitives.ReadUInt32BigEndian(bytes.AsSpan(20,4)) is >0 and <=4096;
    public void Dispose()=>client.Dispose();
}
