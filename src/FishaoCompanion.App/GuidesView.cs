using System.ComponentModel;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using FishaoCompanion.Core;
using FishaoCompanion.Infrastructure;
using static FishaoCompanion.App.Ui;
namespace FishaoCompanion.App;
internal sealed class GuidesView:UserControl
{
    internal readonly GuideLibrary Library;
    private readonly string? loadError;
    private readonly OverlayWindow owner;private readonly Workspace model;
    private readonly TextBox search=Input();private readonly StackPanel body=Column();private readonly ScrollViewer scroll;
    private readonly HashSet<string> favorites;private string? article;private int? category;private bool favoriteOnly;
    internal string? ArticleId=>article;
    internal GuidesView(OverlayWindow owner,Workspace model,string? cataloguePath=null)
    {
        this.owner=owner;this.model=model;
        try{Library=JsonSerializer.Deserialize<GuideLibrary>(System.IO.File.ReadAllText(cataloguePath??System.IO.Path.Combine(AppContext.BaseDirectory,"assets","guides.json")),Store.Json)??throw new InvalidDataException("Catalogue vide");Library.Validate();}
        catch(Exception e)when(e is System.IO.IOException or InvalidDataException or UnauthorizedAccessException or JsonException or NullReferenceException or ArgumentException){Library=new([],[]);loadError="Guides indisponibles : le catalogue local est absent ou invalide. Réinstallez un paquet complet. Vos favoris sont conservés.";}
        favorites=model.Store.Get("guides-favorites-v1",Array.Empty<string>()).ToHashSet();
        var root=new Grid();root.RowDefinitions.Add(new(){Height=GridLength.Auto});root.RowDefinitions.Add(new());var heading=Column(Text("▤ Guides FISHAO",21,bold:true),Text("Apprendre, progresser et optimiser sa pêche · hors connexion",12,"#A8B9CA"),Text("Rechercher dans les guides",11,"#A8B9CA"),search,Row(Button("Bibliothèque",()=>{article=null;category=null;favoriteOnly=false;search.Clear();Render();}),Button("☆ Favoris",()=>{article=null;category=null;favoriteOnly=true;Render();}),Button("← Retour",Back)));root.Children.Add(heading);scroll=new(){Content=body,VerticalScrollBarVisibility=ScrollBarVisibility.Auto};Grid.SetRow(scroll,1);root.Children.Add(scroll);Content=root;
        search.ToolTip="Rechercher dans les guides : titre, catégorie et contenu";search.TextChanged+=(_,_)=>{article=null;category=null;Render();};Loaded+=(_,_)=>{model.PropertyChanged+=Changed;Render();};Unloaded+=(_,_)=>model.PropertyChanged-=Changed;SizeChanged+=(_,_)=>{if(article==null&&category==null&&!favoriteOnly&&search.Text.Length==0)Render();};Render();
    }
    private void Changed(object? s,PropertyChangedEventArgs e){if(e.PropertyName==nameof(Workspace.CurrentSession)&&article!=null)Render();}
    internal void Query(string text)=>search.Text=text;
    internal bool IsFavorite(string id)=>favorites.Contains(id);
    internal void ToggleFavorite(string id){if(Library.Find(id)==null)return;if(!favorites.Add(id))favorites.Remove(id);model.Store.Set("guides-favorites-v1",favorites.Order().ToArray());Render();}
    internal void OpenArticle(string id){article=id;Render();scroll.ScrollToTop();}
    internal void OpenCategory(int index){category=index;article=null;favoriteOnly=false;Render();scroll.ScrollToTop();}
    private void Back(){if(article!=null)article=null;else {category=null;favoriteOnly=false;search.Clear();}Render();scroll.ScrollToTop();}
    private void Render()
    {
        body.Children.Clear();if(loadError!=null){body.Children.Add(Text(loadError,14,"#FFD873"));return;}if(article is {} id){var a=Library.Find(id);if(a==null){body.Children.Add(Text("Article indisponible. Le favori conservé pourra redevenir disponible dans une prochaine version.",14,"#FFD873"));return;}
            var content=Column(Text(Library.Categories[a.Category],11,"#64DED4"),Row(Text(a.Title,20,bold:true),Button(IsFavorite(id)?"★ Retirer des favoris":"☆ Ajouter aux favoris",()=>ToggleFavorite(id))),Text(a.Summary,13,"#A8B9CA"));
            foreach(var s in a.Sections){content.Children.Add(Text(s.Title,15,bold:true));content.Children.Add(Text(s.Text,13));}Dynamic(content,a.Dynamic);
            if(a.Action.Length>0)content.Children.Add(Button(ActionLabel(a.Action),()=>Navigate(a.Action)));
            content.Children.Add(Text(a.Reliability+" · revue : "+a.Verified+"\nContexte : "+a.Context+"\nLimites : "+a.Restrictions,11,"#A8B9CA"));
            foreach(string source in a.Sources){if(source.StartsWith("https://"))content.Children.Add(Button(source,()=>Ui.OpenLink(source)));else content.Children.Add(Text("Source locale : "+source,11,"#A8B9CA"));}body.Children.Add(Card(content));return;
        }
        if(category==null&&!favoriteOnly&&search.Text.Length==0){body.Children.Add(Text("Découvrir : comparer ses ventes, vérifier les accès et distinguer estimation et revenu confirmé.",13,"#64DED4"));var grid=new Grid();int columns=ActualWidth>700?2:1;for(int i=0;i<columns;i++)grid.ColumnDefinitions.Add(new());for(int i=0;i<10;i++){int c=i;if(i%columns==0)grid.RowDefinitions.Add(new(){Height=GridLength.Auto});var b=Button("",()=>OpenCategory(c));b.Content=Column(Text(Library.Categories[i],14,bold:true),Text($"{Library.Articles.Count(x=>x.Category==c)} articles disponibles",11,"#A8B9CA"));b.HorizontalContentAlignment=HorizontalAlignment.Stretch;b.Margin=new Thickness(0,0,6,6);Grid.SetColumn(b,i%columns);Grid.SetRow(b,i/columns);grid.Children.Add(b);}body.Children.Add(grid);return;}
        var rows=Library.SearchArticles(search.Text).Where(x=>(category==null||x.Category==category)&&(!favoriteOnly||favorites.Contains(x.Id))).ToArray();body.Children.Add(Text(favoriteOnly?"Favoris":category is {} n?Library.Categories[n]:"Recherche",17,bold:true));body.Children.Add(Text($"{rows.Length} articles",11,"#A8B9CA"));
        foreach(var a in rows){var b=Button("",()=>OpenArticle(a.Id));b.Content=Column(Text((IsFavorite(a.Id)?"★ ":"")+a.Title,14,bold:true),Text(a.Summary+" · "+a.Reliability,11,"#A8B9CA"));b.HorizontalContentAlignment=HorizontalAlignment.Stretch;body.Children.Add(b);}if(rows.Length==0)body.Children.Add(Text("Aucun article trouvé.",14,"#A8B9CA"));
    }
    private void Dynamic(StackPanel panel,string kind)
    {
        if(kind=="sales"){var rows=InventoryItem.Build(model);var eligible=rows.Where(x=>x.Recommendation.Recommended).ToArray();panel.Children.Add(Card(Text("Mes opportunités actuelles",15,bold:true),Text($"Stock : {rows.Sum(x=>(decimal)(x.Price??0)):N0} FB"+(rows.Any(x=>x.Price==null)?" · partiel":""),18,"#FFD873"),Text($"Ventes conseillées : {eligible.Sum(x=>x.Recommendation.Value??0):N0} FB · {eligible.Sum(x=>x.Quantity)} poissons",16,"#64DED4"),Text("Calcul à la consultation ; prix anciens ou couverture insuffisante exclus des recommandations.",11,"#A8B9CA")));}
        if(kind=="level"){var observation=model.Store.Get<LevelObservation?>("player-level-observation",null);panel.Children.Add(Card(Text($"Niveau enregistré : {model.Profile.Level}",16,"#FFD873"),Text(observation==null?"Niveau non vérifié visuellement":$"Dernière observation : {observation.Utc.ToLocalTime():dd/MM HH:mm} · "+(DateTimeOffset.UtcNow-observation.Utc>TimeSpan.FromHours(6)?"ancienne":"à revalider selon le contexte"),12,"#A8B9CA")));}
        if(kind=="dex"){var p=model.FishDex.Progress();panel.Children.Add(Card(Text($"Normal : {p.Normal}/{p.NormalTotal} · Shiny : {p.Shiny}/{p.ShinyTotal}",16,"#64DED4"),Text("Totaux documentés ; la vente n’efface pas une preuve de collection.",11,"#A8B9CA")));}
        if(kind=="statistics"){var s=model.Statistics.Build(new());panel.Children.Add(Card(Text($"Flux confirmés : {s.Fb.Net:N0} FB / {s.Fc.Net:N0} FC",16,"#FFD873"),Text("Captures / heure observée : "+(s.CapturesPerHour?.ToString("N1")??"Inconnu"),12)));}
        if(kind is "areas" or "gear" or "bait"){
            if(kind=="areas")foreach(var area in model.Areas)panel.Children.Add(new Expander{Header=area.Name,Content=Column(Text($"Niveau : {area.Level?.ToString()??"inconnu"} · {area.Requirement}",12),Text("Source : "+area.Source,11,"#A8B9CA"),Text(string.Join(" · ",model.Fish.Where(f=>f.Areas.Contains(area.Name)).Select(f=>f.Name+" ("+string.Join(", ",f.Baits)+")")),12))});
            else foreach(var g in model.Gear.Where(g=>kind=="bait"?g.Category=="Bait":g.Category!="Bait"))panel.Children.Add(new Expander{Header=g.Name,Content=Column(Text(g.Price+" · "+g.Details,12),Text("Source : "+g.Source+" · possession inconnue",11,"#A8B9CA"))});
        }
    }
    internal static string ActionLabel(string action)=>action switch{"sales"=>"Ouvrir Inventaire · À vendre","farm"=>"Consulter Farm","statistics"=>"Ouvrir Statistiques","normal"=>"Ouvrir FishDex Normal","shiny"=>"Ouvrir FishDex Shiny","profile"=>"Ouvrir Profil","backups"=>"Gérer les sauvegardes",_=>"Consulter"};
    private void Navigate(string target){switch(target){case "farm":owner.OpenFarmPanel();break;case "sales":var v=new InventoryView(owner,model);owner.OpenPage("Inventaire",v,false,1000,900);v.SetTab(3);break;case "statistics":owner.OpenStatisticsPanel();break;case "profile":owner.OpenPage("Profil",new ProfileView(owner,model),false,800,900);break;case "normal":case "shiny":var d=new FishDexView(owner,model);d.SetVariantFilter(target=="normal"?FishDexVariantFilter.Normal:FishDexVariantFilter.Shiny);owner.OpenPage("FishDex",d,false,1000,900);break;case "backups":owner.OpenPage("Sauvegardes",new BackupManagementView(owner,model),false,1000,900);break;}}
}
