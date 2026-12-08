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
    private int inventorySyncActive;
    internal bool TryBeginInventorySync()=>Interlocked.CompareExchange(ref inventorySyncActive,1,0)==0;
    internal void EndInventorySync()=>Interlocked.Exchange(ref inventorySyncActive,0);
    private int pendingDataOperations;
    internal bool HasPendingDataOperations=>Volatile.Read(ref pendingDataOperations)!=0||Busy;
    internal IDisposable BeginDataOperation(){Interlocked.Increment(ref pendingDataOperations);return new DataOperation(()=>Interlocked.Decrement(ref pendingDataOperations));}
    private sealed class DataOperation(Action finished):IDisposable{private Action? end=finished;public void Dispose()=>Interlocked.Exchange(ref end,null)?.Invoke();}
    internal async Task<string> UpdateMarket(nint owner,CancellationToken cancellation=default,bool force=false)
    {
        using var operation=BeginDataOperation();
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
    private StatisticsProjection? statistics;
    private System.Windows.Threading.DispatcherTimer? sessionClock;
    private bool journalProfile;
    internal StatisticsProjection Statistics=>statistics??=new StatisticsProjection(Store.ReadStatistics());
    private FishDexProof[]? fishDexProofs;
    private int fishDexRestoreGeneration;
    public FishDexCatalogue FishDex { get;private set; }=new([],[],[],[]);
    public event Action<string,Variant>? FishDexDiscovered;
    public void SetFishDexManual(string id,Variant variant,bool value){Store.SetFishDexManual(id,variant,value);fishDexProofs=null;Reload();}
    public Fish[] Fish { get;private set; }=[];
    public Area[] Areas { get;private set; }=[];
    public Gear[] Gear { get;private set; }=[];
    public Price[] Prices { get;private set; }=[];
    private Dictionary<(string,Variant),Price> latestPrices=[];
    private Dictionary<(string,Variant),Price[]> priceHistories=[];
    public Catch[] Catches { get;private set; }=[];
    public Catch[] Inventory { get;private set; }=[];
    public Attempt[] Attempts { get;private set; }=[];
    public Sale[] Sales { get;private set; }=[];
    public Profile Profile { get;private set; }=new();
    public Session? CurrentSession { get;private set; }
    [ObservableProperty] private string status="Application indépendante · données locales · aucun accès au jeu";
    [ObservableProperty] private bool busy;
    public Workspace(Store store){Store=store;FarmOdds=System.Text.Json.JsonSerializer.Deserialize<FarmOddsData>(System.IO.File.ReadAllText(System.IO.Path.Combine(AppContext.BaseDirectory,"assets","farm-odds.json")),Store.Json)??throw new System.IO.InvalidDataException("Données Dough absentes.");FarmPlans=System.Text.Json.JsonSerializer.Deserialize<FarmPlanData>(System.IO.File.ReadAllText(System.IO.Path.Combine(AppContext.BaseDirectory,"assets","farm-plans.json")),Store.Json)??throw new System.IO.InvalidDataException("Données farm absentes.");Sync=new(store);journalProfile=store.HasJournal;Reload();if(journalProfile){sessionClock=new(){Interval=TimeSpan.FromSeconds(30)};sessionClock.Tick+=(_,_)=>{if(CurrentSession==null)return;try{if(Store.CloseInactiveFishingSessions(DateTimeOffset.UtcNow))Reload();}catch(Exception e){Status="Sessions : "+e.Message;}};sessionClock.Start();}}
    public void Reload()
    {
        statistics=null;
        Fish=Store.Read<Fish>("Fish");Areas=Store.Read<Area>("Areas");Gear=Store.Read<Gear>("Gear");Prices=Store.Read<Price>("Prices");
        priceHistories=Prices.GroupBy(p=>(p.FishId,p.Variant)).ToDictionary(g=>g.Key,g=>g.OrderBy(p=>p.Day).ToArray());
        latestPrices=priceHistories.ToDictionary(g=>g.Key,g=>g.Value[^1]);
        var all=Store.Read<Catch>("Catches");Inventory=all.Where(c=>c.Held).ToArray();Catches=all.Where(c=>c.Origin!=InventorySnapshot.Origin).ToArray();Attempts=Store.Read<Attempt>("Attempts");Sales=Store.EffectiveSales();Profile=Store.Get("profile",new Profile());
        if(fishDexRestoreGeneration!=Store.RestoreGeneration){fishDexProofs=null;fishDexRestoreGeneration=Store.RestoreGeneration;}
        fishDexProofs=Store.SynchronizeFishDex(Fish,all,Sales,fishDexProofs);
        FishDex=new(Fish,Areas,Prices,fishDexProofs);
        CurrentSession=(journalProfile?Store.FishingSessions().Where(x=>!x.Archived&&x.Kind is "Observed" or "Manual").Select(x=>x.Session):Store.Read<Session>("Sessions")).Where(s=>s.End==null).OrderByDescending(s=>s.Start).FirstOrDefault();
        foreach(var rule in Store.Read<AlertRule>("Alerts")) {
            var price=Latest(rule.FishId,rule.Variant);if(price==null)continue;
            if(rule.Above?price.Value>=rule.Threshold:price.Value<=rule.Threshold)
                Store.Notify(new($"{rule.Id}/{price.Day:yyyy-MM-dd}",$"{Name(rule.FishId)} ({rule.Variant}) : {price.Value:N0} FB, seuil {(rule.Above?"≥":"≤")} {rule.Threshold:N0} FB. Observation du {price.Day:dd/MM/yyyy}.",DateTimeOffset.UtcNow));
        }
        OnPropertyChanged(nameof(CurrentSession));
    }
    public string Name(string id)=>Fish.FirstOrDefault(f=>f.Id==id)?.Name??id;
    public Price? Latest(string id,Variant variant=Variant.Normal)=>latestPrices.GetValueOrDefault((id,variant));
    public Price[] History(string id,Variant variant=Variant.Normal)=>priceHistories.TryGetValue((id,variant),out var rows)?(Price[])rows.Clone():[];
    public Session StartSession(DateTimeOffset? observed=null){if(journalProfile){var active=Store.BeginFishingSession(observed??DateTimeOffset.UtcNow,manual:observed==null);CurrentSession=active;return active;}var day=(observed??DateTimeOffset.UtcNow).UtcDateTime.Date;string id="auto-"+day.ToString("yyyy-MM-dd");if(CurrentSession?.Id==id)return CurrentSession;var session=Store.Read<Session>("Sessions").FirstOrDefault(s=>s.Id==id)??new(id,new DateTimeOffset(day,TimeSpan.Zero));Store.SaveSession(session);Reload();return session;}
    public void RecordAutomatic(RecognizedCatch result)
    {
        if(result.ObservationId is {} known&&Store.CatchExists(known)){Reload();return;}
        bool already=FishDex.State(result.FishId,result.Variant).Unlocked;
        var observed=result.ObservedUtc??DateTimeOffset.UtcNow;var session=StartSession(observed);var observedPrice=result.ObservedUtc==null?Latest(result.FishId,result.Variant):Prices.Where(p=>p.FishId==result.FishId&&p.Variant==result.Variant&&p.ObservedUtc<=observed).OrderByDescending(p=>p.Day).FirstOrDefault();var item=new Catch(result.ObservationId??Guid.NewGuid().ToString(),session.Id,result.FishId,result.Variant,result.SizeCm,"Non observée","Non observé",observed,observedPrice?.Value,0,result.Xp,Origin:"Ocr");
        Store.AddCatch(item,new(Guid.NewGuid().ToString(),item.SessionId,item.Area,item.Bait,true,0,0,0,item.Utc,item.Id,CostKnown:false,EnergyKnown:false),result.Signature);Reload();
        if(!already&&FishDex.State(result.FishId,result.Variant).Unlocked)FishDexDiscovered?.Invoke(result.FishId,result.Variant);
    }
    public void EndSession(){if(CurrentSession==null)return;if(journalProfile)Store.EndFishingSession(CurrentSession.Id,DateTimeOffset.UtcNow);else Store.SaveSession(CurrentSession with{End=DateTimeOffset.UtcNow});Reload();}
    public void SaveProfile(Profile p){Store.Set("profile",p);Reload();}
    internal bool RecordObservedLevel(LevelObservation value)
    {
        var old=Store.Get<LevelObservation?>("player-level-observation",null);
        if(!LevelVerification.CanApply(value,Profile.Level,old,DateTimeOffset.UtcNow))return false;
        bool changed=value.Level!=Profile.Level;
        Store.Set("player-level-observation",value);
        if(value.Level!=Profile.Level)Store.Set("profile",Profile with{Level=value.Level,CurrentXp=0,RequiredXp=null});
        if(changed)Reload();
        return true;
    }
    public DateTimeOffset? ServerNow(){if(string.IsNullOrWhiteSpace(Profile.ServerTimeZone))return null;return TimeZoneInfo.ConvertTime(DateTimeOffset.UtcNow,TimeZoneInfo.FindSystemTimeZoneById(Profile.ServerTimeZone));}
    public bool MarketClosed()=>ServerNow()?.DayOfWeek==DayOfWeek.Sunday;
    public void Dispose(){sessionClock?.Stop();marketLifetime.Cancel();Sync.Dispose();}
}
