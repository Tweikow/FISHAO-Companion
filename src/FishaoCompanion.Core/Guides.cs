namespace FishaoCompanion.Core;
public sealed record GuideSection(string Title,string Text);
public sealed record GuideArticle(string Id,int Category,string Title,string Summary,GuideSection[] Sections,string[] Sources,string Verified,string Context,string Reliability,string Restrictions,string Action,string Dynamic);
public sealed record GuideLibrary(string[] Categories,GuideArticle[] Articles)
{
    public static bool SafeSource(string source)=>!source.Contains("..")&&(source.StartsWith("https://www.fishao.net/wiki",StringComparison.Ordinal)&&Uri.TryCreate(source,UriKind.Absolute,out var uri)&&uri.Host=="www.fishao.net"&&uri.Scheme=="https"||source.StartsWith("docs/",StringComparison.Ordinal)||source.StartsWith("assets/",StringComparison.Ordinal)||source.StartsWith("src/",StringComparison.Ordinal)||source=="USER_GUIDE.md");
    public void Validate(){if(Categories.Length!=10||Articles.Select(x=>x.Id).Distinct().Count()!=Articles.Length)throw new InvalidDataException("Identifiants ou catégories invalides.");foreach(var a in Articles)if(string.IsNullOrWhiteSpace(a.Id)||a.Category<0||a.Category>=Categories.Length||a.Sections.Length==0||a.Sources.Length==0||a.Sources.Any(s=>!SafeSource(s))||!DateOnly.TryParse(a.Verified,out var date)||date>DateOnly.FromDateTime(DateTime.UtcNow)||string.IsNullOrWhiteSpace(a.Context)||!new[]{"","farm","sales","statistics","normal","shiny","profile","backups"}.Contains(a.Action))throw new InvalidDataException("Article invalide : "+a.Id);}
    public GuideArticle? Find(string id)=>Articles.SingleOrDefault(x=>x.Id==id);
    public GuideArticle[] SearchArticles(string query)=>Articles.Where(x=>Search.Normalize(x.Title+" "+Categories[x.Category]+" "+x.Summary+" "+string.Join(" ",x.Sections.Select(s=>s.Text))).Contains(Search.Normalize(query))).ToArray();
}
