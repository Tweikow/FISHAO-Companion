using CommunityToolkit.Mvvm.ComponentModel;
using FishaoCompanion.Core;
using FishaoCompanion.Infrastructure;

namespace FishaoCompanion.App;
public partial class Workspace : ObservableObject,IDisposable
{
    public FarmOddsData FarmOdds { get; }
    public FarmPlanData FarmPlans { get; }
    public Store Store { get; }
    public WikiSync Sync { get; }
    private readonly SemaphoreSlim marketUpdate=new(1,1);
    private readonly CancellationTokenSource marketLifetime=new();
    internal async Task<string> UpdateMarket(nint owner,CancellationToken cancellation=default,bool force=false)
    {
        using var linked=CancellationTokenSource.CreateLinkedTokenSource(cancellation,marketLifetime.Token);cancellation=linked.Token;
        if(!await marketUpdate.WaitAsync(0,cancellation))return "Une actualisation est déjà en cours.";
        try{
            try{return await Sync.SyncMarket(cancellation,force);}
            catch(System.Net.Http.HttpRequestException ex)when(ex.StatusCode==System.Net.HttpStatusCode.Forbidden){
                int count=await MarketPriceReader.Read(this,owner,cancellation);
                return $"Prix actualisés : {count} relevés publics.";
            }
        }finally{marketUpdate.Release();}
    }
    public Fish[] Fish { get;private set; }=[];
    public Area[] Areas { get;private set; }=[];
    public Gear[] Gear { get;private set; }=[];
    public Price[] Prices { get;private set; }=[];
    public Catch[] Catches { get;private set; }=[];
    public Catch[] Inventory { get;private set; }=[];
    public Attempt[] Attempts { get;private set; }=[];
    public Sale[] Sales { get;private set; }=[];
    public Profile Profile { get;private set; }=new();
    public Session? CurrentSession { get;private set; }
    [ObservableProperty] private string status="Application indépendante · données locales · aucun accès au jeu";
    [ObservableProperty] private bool busy;
    public Workspace(Store store){Store=store;FarmOdds=System.Text.Json.JsonSerializer.Deserialize<FarmOddsData>(System.IO.File.ReadAllText(System.IO.Path.Combine(AppContext.BaseDirectory,"assets","farm-odds.json")),Store.Json)??throw new System.IO.InvalidDataException("Données Dough absentes.");FarmPlans=System.Text.Json.JsonSerializer.Deserialize<FarmPlanData>(System.IO.File.ReadAllText(System.IO.Path.Combine(AppContext.BaseDirectory,"assets","farm-plans.json")),Store.Json)??throw new System.IO.InvalidDataException("Données farm absentes.");Sync=new(store);Reload();}
    public void Reload()
    {
        Fish=Store.Read<Fish>("Fish");Areas=Store.Read<Area>("Areas");Gear=Store.Read<Gear>("Gear");Prices=Store.Read<Price>("Prices");
        var all=Store.Read<Catch>("Catches");Inventory=all.Where(c=>c.Held).ToArray();Catches=all.Where(c=>c.Origin!=InventorySnapshot.Origin).ToArray();Attempts=Store.Read<Attempt>("Attempts");Sales=Store.Read<Sale>("Sales");Profile=Store.Get("profile",new Profile());
        CurrentSession=Store.Read<Session>("Sessions").Where(s=>s.End==null).OrderByDescending(s=>s.Start).FirstOrDefault();
        foreach(var rule in Store.Read<AlertRule>("Alerts")) {
            var price=Latest(rule.FishId,rule.Variant);if(price==null)continue;
            if(rule.Above?price.Value>=rule.Threshold:price.Value<=rule.Threshold)
                Store.Notify(new($"{rule.Id}/{price.Day:yyyy-MM-dd}",$"{Name(rule.FishId)} ({rule.Variant}) : {price.Value:N0} FB, seuil {(rule.Above?"≥":"≤")} {rule.Threshold:N0} FB. Observation du {price.Day:dd/MM/yyyy}.",DateTimeOffset.UtcNow));
        }
        OnPropertyChanged(nameof(CurrentSession));
    }
    public string Name(string id)=>Fish.FirstOrDefault(f=>f.Id==id)?.Name??id;
    public Price? Latest(string id,Variant variant=Variant.Normal)=>Prices.Where(p=>p.FishId==id&&p.Variant==variant).OrderByDescending(p=>p.Day).FirstOrDefault();
    public Price[] History(string id,Variant variant=Variant.Normal)=>Prices.Where(p=>p.FishId==id&&p.Variant==variant).OrderBy(p=>p.Day).ToArray();
    public Session StartSession(DateTimeOffset? observed=null){var day=(observed??DateTimeOffset.UtcNow).UtcDateTime.Date;string id="auto-"+day.ToString("yyyy-MM-dd");if(CurrentSession?.Id==id)return CurrentSession;var session=Store.Read<Session>("Sessions").FirstOrDefault(s=>s.Id==id)??new(id,new DateTimeOffset(day,TimeSpan.Zero));Store.SaveSession(session);Reload();return session;}
    public void RecordAutomatic(RecognizedCatch result)
    {
        if(result.ObservationId is {} known&&Store.CatchExists(known)){Reload();return;}
        var observed=result.ObservedUtc??DateTimeOffset.UtcNow;var session=StartSession(observed);var observedPrice=result.ObservedUtc==null?Latest(result.FishId,result.Variant):Prices.Where(p=>p.FishId==result.FishId&&p.Variant==result.Variant&&p.ObservedUtc<=observed).OrderByDescending(p=>p.Day).FirstOrDefault();var item=new Catch(result.ObservationId??Guid.NewGuid().ToString(),session.Id,result.FishId,result.Variant,result.SizeCm,"Non observée","Non observé",observed,observedPrice?.Value,0,result.Xp,Origin:"Ocr");
        Store.AddCatch(item,new(Guid.NewGuid().ToString(),item.SessionId,item.Area,item.Bait,true,0,0,0,item.Utc,item.Id,CostKnown:false,EnergyKnown:false),result.Signature);Reload();
    }
    public void EndSession(){if(CurrentSession==null)return;Store.SaveSession(CurrentSession with{End=DateTimeOffset.UtcNow});Reload();}
    public void SaveProfile(Profile p){Store.Set("profile",p);Reload();}
    internal void RecordObservedLevel(LevelObservation value)
    {
        if(value.Level is <1 or >10000||value.Percent is <0 or >100)return;
        var old=Store.Get<LevelObservation?>("player-level-observation",null);
        if(old?.Level==value.Level&&old.Percent==value.Percent&&Profile.Level==value.Level)return;
        Store.Set("player-level-observation",value);
        if(value.Level!=Profile.Level)Store.Set("profile",Profile with{Level=value.Level,CurrentXp=0,RequiredXp=null});
        Reload();
    }
    public DateTimeOffset? ServerNow(){if(string.IsNullOrWhiteSpace(Profile.ServerTimeZone))return null;return TimeZoneInfo.ConvertTime(DateTimeOffset.UtcNow,TimeZoneInfo.FindSystemTimeZoneById(Profile.ServerTimeZone));}
    public bool MarketClosed()=>ServerNow()?.DayOfWeek==DayOfWeek.Sunday;
    public void Dispose(){marketLifetime.Cancel();Sync.Dispose();}
}
