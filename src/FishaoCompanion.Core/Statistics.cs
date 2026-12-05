namespace FishaoCompanion.Core;

public sealed record FishingInterval(DateTimeOffset Start,DateTimeOffset End,string Kind,string? Area=null,string? Bait=null,string? Reference=null);
public sealed record FishingSessionInfo(Session Session,string Kind,string Name,FishingInterval[] Intervals,DateTimeOffset? LastActivity=null,string? EndReason=null,bool Archived=false,string? Equipment=null,string AttemptCoverage="Unknown",long Revision=0,string? AttemptCoverageReference=null);
public sealed record SessionAssignment(string Entity,string Id,string SessionId);
public sealed record FinanceAllocation(string SessionId,long Amount);
public sealed record FinanceEntry(string Id,string EventId,DateTimeOffset Utc,string Currency,string Direction,string Category,long? Amount,string Origin,string Description,string? SessionId=null,string? ReversesId=null,bool Legacy=false,string[]? CatchIds=null,FinanceAllocation[]? Allocations=null);
public sealed record StatisticsInput(Catch[] Catches,Attempt[] Attempts,FishingSessionInfo[] Sessions,SessionAssignment[] Assignments,FinanceEntry[] Finance,Fish[] Fish,Price[] Prices,FishDexProof[] Proofs);
public sealed record StatisticsFilter(DateTimeOffset? From=null,DateTimeOffset? Until=null,string? Area=null,string? Bait=null,string? SessionId=null,int? Stars=null,Variant? Variant=null)
{
    public bool Contains(DateTimeOffset utc)=>(From==null||utc>=From)&&(Until==null||utc<Until);
    public void Validate(){if(From!=null&&Until!=null&&Until<=From)throw new ArgumentException("La fin de période doit suivre le début.");if(Stars is <1 or >5||Variant==FishaoCompanion.Core.Variant.Unknown)throw new ArgumentException("Filtre de rareté ou variante invalide.");}
}
public sealed record FinanceTotals(string Currency,long Income,long Expenses,int UnknownIncome,int UnknownExpenses)
{
    public long Net=>checked(Income-Expenses);
    public int Unknown=>UnknownIncome+UnknownExpenses;
    public bool Complete=>Unknown==0;
}
public sealed record StatisticsPoint(string Label,double? Value,string? Note=null);
public sealed record FishingPerformance(string Area,string Bait,int Captures,int Attempts,double? ActiveSeconds,double? CapturesPerHour,decimal? EstimatedNet,long ConfirmedCostFb,int UnknownTransactions,string Quality,long ConfirmedNetFb=0,long ConfirmedNetFc=0,double? NetPerObservedHourFb=null,bool FinancialComplete=false);
public sealed record StatisticsResult(Catch[] Catches,Attempt[] Attempts,int Normal,int Shiny,double? ObservedSeconds,double? EstimatedSeconds,double? DeclaredSeconds,double BreakSeconds,double UnobservableSeconds,double? CapturesPerHour,double? SuccessRate,decimal KnownCaptureValue,int UnknownCaptureValues,decimal? EstimatedNet,FinanceTotals Fb,FinanceTotals Fc,int NewNormal,int NewShiny,StatisticsPoint[] Activity,StatisticsPoint[] Hourly,StatisticsPoint[] Rarity,StatisticsPoint[] Variants,StatisticsPoint[] Dex,FishingPerformance[] Performances,FinanceEntry[] Transactions,string Quality,int UnattributedTransactions=0)
{
    public int ObservedFailures=>Attempts.Count(x=>!x.Success&&x.Id.StartsWith("escaped/",StringComparison.Ordinal));
    public int ObservedSuccesses=>Catches.Count(x=>x.Origin=="Ocr");
    public double? ObservedResultsRate=>ObservedFailures+ObservedSuccesses>0?100d*ObservedSuccesses/(ObservedFailures+ObservedSuccesses):null;
    public decimal? EstimatedNetPerHour=>EstimatedNet is {} net&&CapturesPerHour!=null&&ObservedSeconds is >0?net*3600/(decimal)ObservedSeconds.Value:null;
    public decimal KnownAttemptCosts=>Attempts.Where(x=>x.CostKnown).Sum(x=>(decimal)x.Cost);
    public int UnknownAttemptCosts=>Attempts.Count(x=>!x.CostKnown);
}

public sealed class StatisticsProjection
{
    public StatisticsInput Data {get;}
    private readonly Dictionary<string,string> assignments;
    private readonly Dictionary<string,Catch> catches;
    private readonly Dictionary<string,Fish> fish;
    private readonly Dictionary<string,FinanceEntry> finance;
    public StatisticsProjection(StatisticsInput data){Data=data;assignments=data.Assignments.ToDictionary(x=>x.Entity+"/"+x.Id,x=>x.SessionId);catches=data.Catches.ToDictionary(x=>x.Id);fish=data.Fish.ToDictionary(x=>x.Id);finance=data.Finance.ToDictionary(x=>x.Id);}
    public string SessionOf(string entity,string id,string original)=>assignments.GetValueOrDefault(entity+"/"+id,original);
    private bool Attributes(Catch c,StatisticsFilter f)=>c.Origin!=InventorySnapshot.Origin&&(f.Area==null||c.Area==f.Area)&&(f.Bait==null||c.Bait==f.Bait)&&(f.Variant==null||c.Variant==f.Variant)&&(f.Stars==null||fish.GetValueOrDefault(c.FishId)?.Stars==f.Stars)&&(f.SessionId==null||SessionOf("Catch",c.Id,c.SessionId)==f.SessionId);
    private string? EffectiveFinanceSession(FinanceEntry entry)
    {
        if(assignments.TryGetValue("Finance/"+entry.Id,out var session))return session;
        if(entry.ReversesId is {} parent&&finance.TryGetValue(parent,out var original))return EffectiveFinanceSession(original);
        if(entry.SessionId!=null)return entry.SessionId;
        var ids=(entry.CatchIds??[]).Where(catches.ContainsKey).Select(id=>SessionOf("Catch",id,catches[id].SessionId)).Distinct().ToArray();return ids.Length==1?ids[0]:null;
    }
    private FinanceEntry[] FilterFinance(StatisticsFilter filter)
    {
        var rows=new List<FinanceEntry>();
        foreach(var entry in Data.Finance.Where(x=>filter.Contains(x.Utc))){
            if(filter.Area!=null||filter.Bait!=null||filter.Stars!=null||filter.Variant!=null){if(entry.CatchIds is not {Length:>0} ids||!ids.All(id=>catches.TryGetValue(id,out var c)&&Attributes(c,filter with{SessionId=null})))continue;}
            if(filter.SessionId is {} session){
                if(entry.Allocations is {Length:>0}){var allocation=entry.Allocations.SingleOrDefault(x=>x.SessionId==session);if(allocation==null)continue;rows.Add(entry with{Amount=allocation.Amount,SessionId=session});continue;}
                if(EffectiveFinanceSession(entry)!=session)continue;
            }
            rows.Add(entry);
        }
        return rows.ToArray();
    }
    private bool UnknownAttribution(FinanceEntry entry,StatisticsFilter filter)
    {
        if(!filter.Contains(entry.Utc))return false;
        if(filter.Area!=null||filter.Bait!=null||filter.Stars!=null||filter.Variant!=null){var ids=entry.CatchIds??[];if(ids.Length==0||ids.Any(id=>!catches.ContainsKey(id)))return true;int matching=ids.Count(id=>Attributes(catches[id],filter with{SessionId=null}));if(matching>0&&matching<ids.Length)return true;}
        return filter.SessionId!=null&&((entry.Allocations is not {Length:>0}&&EffectiveFinanceSession(entry)==null)||(entry.Amount is {} amount&&entry.Allocations is {Length:>0} allocation&&allocation.Sum(x=>(decimal)x.Amount)<amount));
    }
    private FinanceEntry Root(FinanceEntry row){var seen=new HashSet<string>();while(row.ReversesId is {} parent&&finance.TryGetValue(parent,out var original)&&seen.Add(row.Id))row=original;return row;}
    private FinanceTotals Money(FinanceEntry[] entries,string currency)
    {
        long income=0,expenses=0;int unknownIn=0,unknownOut=0;
        foreach(var row in entries.Where(x=>x.Currency==currency)){
            var root=Root(row);bool incoming=root.Direction=="In";int sign=row.Direction==root.Direction?1:-1;
            if(row.Amount is long amount){if(incoming)income=checked(income+sign*amount);else expenses=checked(expenses+sign*amount);}else {if(incoming)unknownIn++;else unknownOut++;}
        }
        // A chain with unknown amount remains explicitly unknown even when counter-written.
        return new(currency,income,expenses,unknownIn,unknownOut);
    }
    private static double UnionSeconds(IEnumerable<(DateTimeOffset Start,DateTimeOffset End)> ranges)
    {
        var rows=ranges.Where(x=>x.End>x.Start).OrderBy(x=>x.Start).ToArray();if(rows.Length==0)return 0;double total=0;var from=rows[0].Start;var until=rows[0].End;foreach(var row in rows.Skip(1)){if(row.Start>until){total+=(until-from).TotalSeconds;from=row.Start;until=row.End;}else if(row.End>until)until=row.End;}return total+(until-from).TotalSeconds;
    }
    public StatisticsResult Build(StatisticsFilter filter)
    {
        filter.Validate();var selected=Data.Catches.Where(c=>filter.Contains(c.Utc)&&Attributes(c,filter)).ToArray();
        var attempts=Data.Attempts.Where(a=>filter.Contains(a.Utc)&&(filter.Area==null||a.Area==filter.Area)&&(filter.Bait==null||a.Bait==filter.Bait)&&(filter.SessionId==null||SessionOf("Attempt",a.Id,a.SessionId)==filter.SessionId)&&(filter.Stars==null&&filter.Variant==null||a.CatchId is {} id&&catches.TryGetValue(id,out var c)&&Attributes(c,filter))).ToArray();
        var sessionIds=selected.Select(c=>SessionOf("Catch",c.Id,c.SessionId)).Concat(attempts.Select(a=>SessionOf("Attempt",a.Id,a.SessionId))).ToHashSet();
        var sessions=Data.Sessions.Where(x=>!x.Archived&&(filter.SessionId==null||x.Session.Id==filter.SessionId)).ToArray();
        var intervals=sessions.SelectMany(s=>s.Intervals).Where(x=>(filter.Area==null||x.Area==filter.Area)&&(filter.Bait==null||x.Bait==filter.Bait)).Select(x=>x with{Start=filter.From is {} from&&x.Start<from?from:x.Start,End=filter.Until is {} until&&x.End>until?until:x.End}).Where(x=>x.End>x.Start).ToArray();
        double? Seconds(string kind){var matches=intervals.Where(x=>x.Kind==kind).ToArray();return matches.Length==0?null:UnionSeconds(matches.Select(x=>(x.Start,x.End)));}
        double? observed=Seconds("Observed"),estimated=Seconds("Estimated"),declared=Seconds("Declared");
        bool covered=selected.All(c=>intervals.Any(x=>x.Kind=="Observed"&&c.Utc>=x.Start&&c.Utc<x.End));
        double? hourly=observed is >0&&covered?selected.Length*3600/observed.Value:null;
        bool denominator=filter.Stars==null&&filter.Variant==null&&attempts.Length>0&&selected.All(c=>attempts.Any(a=>a.CatchId==c.Id))&&sessionIds.Count>0&&sessionIds.All(id=>sessions.Any(s=>s.Session.Id==id&&s.AttemptCoverage=="Observed"));
        double? success=denominator?100d*attempts.Count(x=>x.Success)/attempts.Length:null;
        decimal value=selected.Where(x=>x.ValueAtCatch!=null).Sum(x=>(decimal)x.ValueAtCatch!.Value);int missing=selected.Count(x=>x.ValueAtCatch==null);
        decimal? net=selected.Length>0&&missing==0&&attempts.Length>0&&attempts.All(x=>x.CostKnown)&&selected.All(x=>attempts.Any(a=>a.CatchId==x.Id))?value-attempts.Sum(x=>(decimal)x.Cost):null;
        var transactions=FilterFinance(filter);var fb=Money(transactions,"FB");var fc=Money(transactions,"FC");
        var selectedIds=selected.Select(x=>x.Id).ToHashSet();
        // Earliest dated proof across all history wins; imports/manual evidence never become new catches.
        var firstProofs=Data.Proofs.Where(x=>x.Active).GroupBy(x=>(x.FishId,x.Variant)).Select(g=>{
            var first=g.Where(x=>x.KnownUtc!=null).OrderBy(x=>x.KnownUtc).ThenBy(x=>x.RecordedUtc).FirstOrDefault();
            return first==null||g.Any(x=>(x.Imported&&x.RecordedUtc<=first.RecordedUtc)||(x.KnownUtc==null&&x.RecordedUtc<=first.KnownUtc))?null:first;
        }).Where(x=>x!=null).Select(x=>x!).Where(x=>!x.Imported&&x.Source is "Capture reconnue" or "Capture saisie"&&filter.Contains(x.KnownUtc!.Value)&&selected.Any(c=>c.FishId==x.FishId&&c.Variant==x.Variant&&c.Utc==x.KnownUtc)).ToArray();
        var activity=selected.GroupBy(x=>x.Utc.UtcDateTime.Date).OrderBy(x=>x.Key).Select(g=>new StatisticsPoint(g.Key.ToString("dd/MM/yy"),g.Count())).ToArray();
        var hourlyPoints=selected.GroupBy(x=>x.Utc.UtcDateTime.Date).OrderBy(x=>x.Key).Select(g=>{var day=new DateTimeOffset(g.Key,TimeSpan.Zero);var ranges=intervals.Where(x=>x.Kind=="Observed").Select(x=>(Start:x.Start>day?x.Start:day,End:x.End<day.AddDays(1)?x.End:day.AddDays(1)));double sec=UnionSeconds(ranges);return new StatisticsPoint(g.Key.ToString("dd/MM/yy"),sec>0&&g.All(c=>intervals.Any(x=>x.Kind=="Observed"&&c.Utc>=x.Start&&c.Utc<x.End))?g.Count()*3600/sec:null,"Durée active observée uniquement");}).ToArray();
        var rarity=Enumerable.Range(1,5).Select(stars=>new StatisticsPoint(new string('★',stars),selected.Length==0?null:100d*selected.Count(x=>fish.GetValueOrDefault(x.FishId)?.Stars==stars)/selected.Length)).ToArray();
        var variants=new[]{new StatisticsPoint("Normal",selected.Count(x=>x.Variant==Variant.Normal)),new StatisticsPoint("Shiny",selected.Count(x=>x.Variant==Variant.Shiny)),new StatisticsPoint("Inconnue",selected.Count(x=>x.Variant==Variant.Unknown))};
        var dex=firstProofs.GroupBy(x=>x.KnownUtc!.Value.UtcDateTime.Date).OrderBy(x=>x.Key).Select(g=>new StatisticsPoint(g.Key.ToString("dd/MM/yy"),g.Count(),"Nouvelles preuves de capture datées")).ToArray();
        var performances=selected.GroupBy(x=>(x.Area,x.Bait)).Select(g=>{
            var a=attempts.Where(x=>x.Area==g.Key.Area&&x.Bait==g.Key.Bait).ToArray();var ranges=intervals.Where(x=>x.Kind=="Observed"&&x.Area==g.Key.Area&&x.Bait==g.Key.Bait).ToArray();double seconds=UnionSeconds(ranges.Select(x=>(x.Start,x.End)));bool known=seconds>0&&g.All(c=>ranges.Any(x=>c.Utc>=x.Start&&c.Utc<x.End));var tx=transactions.Where(t=>t.CatchIds is {Length:>0} ids&&ids.All(id=>g.Any(c=>c.Id==id))).ToArray();var cash=Money(tx,"FB");var coins=Money(tx,"FC");bool financialComplete=cash.Complete&&coins.Complete&&!Data.Finance.Any(x=>UnknownAttribution(x,filter with{Area=g.Key.Area,Bait=g.Key.Bait}));decimal? margin=g.All(x=>x.ValueAtCatch!=null)&&a.Length>0&&a.All(x=>x.CostKnown)?g.Sum(x=>(decimal)x.ValueAtCatch!.Value)-a.Sum(x=>(decimal)x.Cost):null;
            return new FishingPerformance(g.Key.Area,g.Key.Bait,g.Count(),a.Length,known?seconds:null,known?g.Count()*3600/seconds:null,margin,cash.Expenses,cash.Unknown,(known?"Durée observée · échantillon descriptif":"Durée inconnue / couverture partielle")+(financialComplete?"":" · finances partielles"),cash.Net,coins.Net,known&&financialComplete?cash.Net*3600/seconds:null,financialComplete);}).ToArray();
        return new(selected,attempts,selected.Count(x=>x.Variant==Variant.Normal),selected.Count(x=>x.Variant==Variant.Shiny),observed,estimated,declared,Seconds("Break")??0,Seconds("Unobservable")??0,hourly,success,value,missing,net,fb,fc,firstProofs.Count(x=>x.Variant==Variant.Normal),firstProofs.Count(x=>x.Variant==Variant.Shiny),activity,hourlyPoints,rarity,variants,dex,performances,transactions,observed==null?"Temps actif inconnu":"Temps observé disponible · couverture "+(covered?"des captures sélectionnées":"partielle"),Data.Finance.Count(x=>UnknownAttribution(x,filter)));
    }
    public decimal? StockEstimate()=>Data.Catches.Where(x=>x.Held).GroupBy(x=>(x.FishId,x.Variant)).Select(g=>MarketFinance.Build(Data.Prices.Where(p=>p.FishId==g.Key.FishId&&p.Variant==g.Key.Variant),3,DateOnly.FromDateTime(DateTime.UtcNow),g.Count(),0).StockValue).Aggregate((decimal?)0,(sum,x)=>sum==null||x==null?null:sum+x);
    public StatisticsPoint[] FinanceByDay(StatisticsFilter filter,string currency,bool expenses)=>FilterFinance(filter).Where(x=>x.Currency==currency).GroupBy(x=>x.Utc.UtcDateTime.Date).OrderBy(g=>g.Key).Select(g=>{var money=Money(g.ToArray(),currency);return new StatisticsPoint(g.Key.ToString("dd/MM/yy"),(expenses?money.UnknownExpenses:money.UnknownIncome)>0&&!g.Any(x=>x.Amount!=null&&Root(x).Direction==(expenses?"Out":"In"))?null:expenses?money.Expenses:money.Income,money.Complete?"Montants confirmés":"Sous-total confirmé · montants inconnus exclus");}).ToArray();
    public StatisticsPoint[] ExpenseCategories(StatisticsFilter filter,string currency)=>FilterFinance(filter).Where(x=>x.Currency==currency&&Root(x).Direction=="Out").GroupBy(x=>Root(x).Category).Select(g=>new StatisticsPoint(g.Key,g.All(x=>x.Amount==null)?null:Money(g.ToArray(),currency).Expenses)).ToArray();
}
