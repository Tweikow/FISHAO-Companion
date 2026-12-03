using FishaoCompanion.Core;

namespace FishaoCompanion.Infrastructure;

public static class MarketPublicPage
{
    public const string Url="https://www.fishao.net/wiki/market";
    public static bool IsMarketUrl(string? value)=>Uri.TryCreate(value,UriKind.Absolute,out var uri)&&uri.Scheme=="https"&&uri.Host=="www.fishao.net"&&uri.AbsolutePath=="/wiki/market"&&uri.Query.Length==0;
    public static DataBundle Parse(string html,string url,DateTimeOffset observed,IEnumerable<Fish> catalogue)
    {
        if(!IsMarketUrl(url))throw new InvalidDataException("La page affichée n’est pas le marché public Fishao.net.");
        if(string.IsNullOrEmpty(html)||html.Length>4_000_000)throw new InvalidDataException("La page du marché est vide ou trop volumineuse.");
        var known=catalogue.ToArray();var market=WikiParser.Market(html,observed);
        var ids=market.Prices.Select(p=>p.FishId).ToHashSet();
        if(known.Any(f=>!ids.Contains(f.Id)))throw new InvalidDataException("La page ne contient pas encore tous les prix. Attendez son chargement complet.");
        var allowed=known.Select(f=>f.Id).ToHashSet();var prices=market.Prices.Where(p=>allowed.Contains(p.FishId))
            .Select(p=>p with{Day=MarketSchedule.Cycle(observed),DateBasis="Cycle quotidien à 01 h Europe/Paris, horaire indiqué par l’utilisateur"}).ToArray();
        if(prices.Length==0)throw new InvalidDataException("Aucun prix du catalogue reconnu.");
        return new(1,known,[],[],prices);
    }
}
