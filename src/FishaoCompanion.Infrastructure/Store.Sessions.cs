using System.Text.Json;
using FishaoCompanion.Core;
using Microsoft.Data.Sqlite;

namespace FishaoCompanion.Infrastructure;
public sealed partial class Store
{
    private const string SessionPrefix="fishing-session-v2/";
    private const string AssignmentPrefix="session-assignment-v2/";
    private static void Put(SqliteConnection c,SqliteTransaction tx,string key,object value)=>Execute(c,tx,"INSERT INTO Settings VALUES($key,$json) ON CONFLICT(Key) DO UPDATE SET Json=excluded.Json",("$key",key),("$json",JsonSerializer.Serialize(value,value.GetType(),Json)));
    private static void RequireJournal(SqliteConnection c){if(!IsJournal(c))throw new InvalidOperationException("Écriture réservée à une copie v2 isolée ; ce profil v1 reste conservé.");}
    public FishingSessionInfo[] FishingSessions()
    {
        using var operation=EnterProfile();return Read<Session>("Sessions").Select(s=>Get(SessionPrefix+s.Id,new FishingSessionInfo(s,s.Id.StartsWith("inventory-",StringComparison.Ordinal)||s.Id.StartsWith("compensation-",StringComparison.Ordinal)?"InventoryImport":"LegacyDaily",$"Historique UTC · {s.Start:dd/MM/yyyy}",[])) with{Session=s}).ToArray();
    }
    public SessionAssignment[] SessionAssignments()
    {
        using var operation=EnterProfile();using var c=Open();using var q=c.CreateCommand();q.CommandText="SELECT Json FROM Settings WHERE Key LIKE 'session-assignment-v2/%'";using var r=q.ExecuteReader();var rows=new List<SessionAssignment>();while(r.Read())rows.Add(JsonSerializer.Deserialize<SessionAssignment>(r.GetString(0),Json)!);return rows.ToArray();
    }
    private static void WriteSession(SqliteConnection c,SqliteTransaction tx,FishingSessionInfo info,string action)
    {
        string evidence=Guid.NewGuid().ToString("N");Execute(c,tx,"INSERT INTO EvidenceSources VALUES($id,$origin,$utc,$ref,$json)",("$id",evidence),("$origin",action is "begin" or "idle"&&info.Kind=="Observed"?"System":"Manual"),("$utc",DateTimeOffset.UtcNow.ToString("O")),("$ref","session/"+action+"/"+evidence),("$json",Serialize(info)));
        Execute(c,tx,"INSERT INTO Sessions VALUES($id,$json) ON CONFLICT(Id) DO UPDATE SET Json=excluded.Json",("$id",info.Session.Id),("$json",Serialize(info.Session)));
        double seconds=info.Intervals.Where(x=>x.Kind=="Observed").Sum(x=>(x.End-x.Start).TotalSeconds);
        Execute(c,tx,"INSERT INTO SessionDetails VALUES($id,$kind,$start,$end,$active,$quality,$evidence) ON CONFLICT(SessionId) DO UPDATE SET Kind=excluded.Kind,StartUtc=excluded.StartUtc,EndUtc=excluded.EndUtc,ActiveSeconds=excluded.ActiveSeconds,DurationQuality=excluded.DurationQuality,EvidenceId=excluded.EvidenceId",("$id",info.Session.Id),("$kind",info.Kind),("$start",info.Session.Start.ToUniversalTime().ToString("O")),("$end",info.Session.End?.ToUniversalTime().ToString("O")),("$active",info.Intervals.Any(x=>x.Kind=="Observed")?seconds:(double?)null),("$quality",info.Intervals.Any(x=>x.Kind=="Observed")?"Observed":"Unknown"),("$evidence",evidence));Put(c,tx,SessionPrefix+info.Session.Id,info);
    }
    public Session BeginFishingSession(DateTimeOffset utc,bool manual=false,string? name=null)
    {
        using var operation=EnterProfile();using var c=Open();RequireJournal(c);
        if(utc==default||utc>DateTimeOffset.UtcNow.AddMinutes(1)||name!=null&&(string.IsNullOrWhiteSpace(name)||name.Length>160))throw new InvalidDataException("Début ou nom de session invalide.");
        int timeout=Get("fishing-session-idle-minutes",15);if(timeout is <1 or >1440)timeout=15;
        var active=FishingSessions().Where(x=>!x.Archived&&x.Kind is "Observed" or "Manual"&&x.Session.End==null).OrderByDescending(x=>x.Session.Start).FirstOrDefault();
        using var tx=c.BeginTransaction();
        if(active!=null){var last=active.LastActivity??active.Session.Start;if(utc<active.Session.Start){var earlier=FishingSessions().Where(x=>!x.Archived&&x.Kind is "Observed" or "Manual"&&x.Session.Start<=utc&&(x.Session.End==null||utc<=x.Session.End)).OrderByDescending(x=>x.Session.Start).FirstOrDefault();if(earlier!=null)return earlier.Session;var replay=new Session("fishing-"+Guid.NewGuid().ToString("N"),utc,utc);WriteSession(c,tx,new(replay,manual?"Manual":"Observed","Activité reprise · "+utc.ToLocalTime().ToString("dd/MM HH:mm"),[],EndReason:"Observation différée"),"replay");tx.Commit();return replay;}if(utc-last<TimeSpan.FromMinutes(timeout))return active.Session;WriteSession(c,tx,active with{Session=active.Session with{End=last},EndReason="Inactivité",Revision=active.Revision+1},"idle");}
        var session=new Session("fishing-"+Guid.NewGuid().ToString("N"),utc);var info=new FishingSessionInfo(session,manual?"Manual":"Observed",name??$"Pêche · {utc.ToLocalTime():dd/MM HH:mm}",[]);WriteSession(c,tx,info,"begin");tx.Commit();return session;
    }
    private void TouchFishingSession(SqliteConnection c,SqliteTransaction tx,string sessionId,DateTimeOffset utc)
    {
        if(!IsJournal(c))return;var info=Get<FishingSessionInfo?>(SessionPrefix+sessionId,null);if(info==null||info.Archived||info.Kind is not ("Manual" or "Observed"))return;
        if(utc<info.Session.Start||(info.Session.End is {} end&&utc>end))throw new InvalidDataException("Activité hors des bornes de session.");
        Put(c,tx,SessionPrefix+sessionId,info with{LastActivity=info.LastActivity is {} last&&last>utc?last:utc,Revision=info.Revision+1});
    }
    public bool CloseInactiveFishingSessions(DateTimeOffset now)
    {
        using var operation=EnterProfile();using var c=Open();RequireJournal(c);int minutes=Math.Clamp(Get("fishing-session-idle-minutes",15),1,1440);
        var expired=FishingSessions().Where(x=>!x.Archived&&x.Kind is "Observed" or "Manual"&&x.Session.End==null&&now-(x.LastActivity??x.Session.Start)>=TimeSpan.FromMinutes(minutes)).ToArray();if(expired.Length==0)return false;
        using var tx=c.BeginTransaction();foreach(var info in expired)WriteSession(c,tx,info with{Session=info.Session with{End=info.LastActivity??info.Session.Start},EndReason="Inactivité",Revision=info.Revision+1},"idle");tx.Commit();return true;
    }
    public void EndFishingSession(string id,DateTimeOffset utc)
    {
        var info=FishingSessions().Single(x=>x.Session.Id==id);EditFishingSession(info with{Session=info.Session with{End=utc},EndReason="Arrêt manuel"},info.Revision);
    }
    private void ValidateSession(FishingSessionInfo info)
    {
        if(string.IsNullOrWhiteSpace(info.Name)||info.Name.Length>160||info.Session.Start==default||info.Session.End<info.Session.Start||info.Kind is not ("Manual" or "Observed" or "LegacyDaily" or "InventoryImport")||info.AttemptCoverage is not ("Unknown" or "Declared" or "Observed"))throw new InvalidDataException("Session invalide.");
        if(info.AttemptCoverage=="Observed"&&string.IsNullOrWhiteSpace(info.AttemptCoverageReference))throw new InvalidDataException("Une couverture observée des tentatives nécessite une référence de preuve.");
        if(info.Intervals==null||info.Intervals.Length>10000)throw new InvalidDataException("Intervalles invalides.");
        var sorted=info.Intervals.OrderBy(x=>x.Start).ToArray();for(int i=0;i<sorted.Length;i++){var interval=sorted[i];if(interval.End<=interval.Start||interval.Start<info.Session.Start||(info.Session.End!=null&&interval.End>info.Session.End)||interval.Kind is not ("Observed" or "Estimated" or "Declared" or "Break" or "Unobservable")||(interval.Kind=="Observed"&&string.IsNullOrWhiteSpace(interval.Reference))||(i>0&&sorted[i-1].End>interval.Start))throw new InvalidDataException("Intervalles hors session, chevauchants ou sans preuve observée.");}
        var assignments=SessionAssignments().ToDictionary(x=>x.Entity+"/"+x.Id,x=>x.SessionId);bool Assigned(string kind,string id,string original)=>assignments.GetValueOrDefault(kind+"/"+id,original)==info.Session.Id;
        var dates=Read<Catch>("Catches").Where(c=>Assigned("Catch",c.Id,c.SessionId)).Select(x=>x.Utc).Concat(Read<Attempt>("Attempts").Where(a=>Assigned("Attempt",a.Id,a.SessionId)).Select(x=>x.Utc));
        if(dates.Any(utc=>utc<info.Session.Start||(info.Session.End!=null&&utc>info.Session.End)))throw new InvalidDataException("Les bornes corrigées excluraient une capture ou tentative associée.");
    }
    public void EditFishingSession(FishingSessionInfo info,long expectedRevision)
    {
        using var operation=EnterProfile();using var c=Open();RequireJournal(c);var old=FishingSessions().Single(x=>x.Session.Id==info.Session.Id);if(old.Revision!=expectedRevision)throw new InvalidOperationException("Session modifiée entre-temps. Actualisez.");ValidateSession(info);
        using var tx=c.BeginTransaction();SaveSessionAudit(c,tx,"edit",new{Before=old,After=info});WriteSession(c,tx,info with{Revision=old.Revision+1},"edit");tx.Commit();
    }
    private static void SaveSessionAudit(SqliteConnection c,SqliteTransaction tx,string action,object payload){string id=Guid.NewGuid().ToString("N");Execute(c,tx,"INSERT INTO EvidenceSources VALUES($id,'Manual',$utc,$ref,$json)",("$id",id),("$utc",DateTimeOffset.UtcNow.ToString("O")),("$ref","session-correction/"+action+"/"+id),("$json",JsonSerializer.Serialize(payload,payload.GetType(),Json)));}
    private static void Assign(SqliteConnection c,SqliteTransaction tx,string entity,string id,string session)=>Put(c,tx,AssignmentPrefix+entity+"/"+id,new SessionAssignment(entity,id,session));
    public Session MergeFishingSessions(string[] ids,string name)
    {
        using var operation=EnterProfile();using var c=Open();RequireJournal(c);if(ids.Distinct().Count()<2||ids.Length!=ids.Distinct().Count())throw new InvalidDataException("Choisissez au moins deux sessions distinctes.");var infos=FishingSessions().Where(x=>ids.Contains(x.Session.Id)).ToArray();if(infos.Length!=ids.Length||infos.Any(x=>x.Archived||x.Kind=="InventoryImport"))throw new InvalidDataException("Sessions non fusionnables.");
        var session=new Session("fishing-"+Guid.NewGuid().ToString("N"),infos.Min(x=>x.Session.Start),infos.Any(x=>x.Session.End==null)?null:infos.Max(x=>x.Session.End));var merged=new FishingSessionInfo(session,"Manual",name,infos.SelectMany(x=>x.Intervals).OrderBy(x=>x.Start).ToArray(),infos.Max(x=>x.LastActivity),"Fusion",Equipment:infos.Select(x=>x.Equipment).Distinct().Count()==1?infos[0].Equipment:null,AttemptCoverage:infos.All(x=>x.AttemptCoverage=="Observed")?"Observed":"Unknown");ValidateSession(merged);
        var data=ReadStatistics();var projection=new StatisticsProjection(data);using var tx=c.BeginTransaction();SaveSessionAudit(c,tx,"merge",new{Before=infos,After=merged,Assignments=data.Assignments,Allocations=data.Finance.Where(x=>x.Allocations is {Length:>0}).Select(x=>new{x.Id,x.Allocations}).ToArray()});WriteSession(c,tx,merged,"merge");foreach(var info in infos)WriteSession(c,tx,info with{Archived=true,Revision=info.Revision+1},"merged-source");
        foreach(var item in data.Catches.Where(x=>ids.Contains(projection.SessionOf("Catch",x.Id,x.SessionId))))Assign(c,tx,"Catch",item.Id,session.Id);foreach(var item in data.Attempts.Where(x=>ids.Contains(projection.SessionOf("Attempt",x.Id,x.SessionId))))Assign(c,tx,"Attempt",item.Id,session.Id);
        foreach(var entry in data.Finance){if(entry.SessionId!=null&&ids.Contains(projection.SessionOf("Finance",entry.Id,entry.SessionId)))Assign(c,tx,"Finance",entry.Id,session.Id);if(entry.Allocations is {Length:>0}){long amount=entry.Allocations.Where(x=>ids.Contains(x.SessionId)).Sum(x=>x.Amount);if(amount>0){foreach(string id in ids)Execute(c,tx,"DELETE FROM FinancialAllocations WHERE TransactionId=$tx AND SessionId=$s",("$tx",entry.Id),("$s",id));Execute(c,tx,"INSERT INTO FinancialAllocations VALUES($tx,$s,$amount)",("$tx",entry.Id),("$s",session.Id),("$amount",amount));}}}
        tx.Commit();return session;
    }
    public Session[] SplitFishingSession(string id,DateTimeOffset at)
    {
        using var operation=EnterProfile();using var c=Open();RequireJournal(c);var old=FishingSessions().Single(x=>x.Session.Id==id);if(old.Archived||old.Kind=="InventoryImport"||at<=old.Session.Start||(old.Session.End!=null&&at>=old.Session.End))throw new InvalidDataException("La séparation doit être à l’intérieur de la session.");
        var left=new Session("fishing-"+Guid.NewGuid().ToString("N"),old.Session.Start,at);var right=new Session("fishing-"+Guid.NewGuid().ToString("N"),at,old.Session.End);
        FishingInterval[] Intervals(bool first)=>old.Intervals.Select(x=>x with{Start=first?x.Start:(x.Start<at?at:x.Start),End=first?(x.End>at?at:x.End):x.End}).Where(x=>x.End>x.Start).ToArray();
        var l=old with{Session=left,Kind="Manual",Name=old.Name+" · 1",Intervals=Intervals(true),LastActivity=old.LastActivity<at?old.LastActivity:null,Revision=0};var r=old with{Session=right,Kind="Manual",Name=old.Name+" · 2",Intervals=Intervals(false),Revision=0};ValidateSession(l);ValidateSession(r);
        var data=ReadStatistics();var projection=new StatisticsProjection(data);using var tx=c.BeginTransaction();SaveSessionAudit(c,tx,"split",new{Before=old,Left=l,Right=r,Assignments=data.Assignments,Allocations=data.Finance.Where(x=>x.Allocations is {Length:>0}).Select(x=>new{x.Id,x.Allocations}).ToArray()});WriteSession(c,tx,l,"split");WriteSession(c,tx,r,"split");WriteSession(c,tx,old with{Archived=true,Revision=old.Revision+1},"split-source");
        foreach(var item in data.Catches.Where(x=>projection.SessionOf("Catch",x.Id,x.SessionId)==id))Assign(c,tx,"Catch",item.Id,item.Utc<at?left.Id:right.Id);foreach(var item in data.Attempts.Where(x=>projection.SessionOf("Attempt",x.Id,x.SessionId)==id))Assign(c,tx,"Attempt",item.Id,item.Utc<at?left.Id:right.Id);
        foreach(var entry in data.Finance){string target=entry.Utc<at?left.Id:right.Id;if(entry.SessionId!=null&&projection.SessionOf("Finance",entry.Id,entry.SessionId)==id)Assign(c,tx,"Finance",entry.Id,target);if(entry.Allocations?.SingleOrDefault(x=>x.SessionId==id) is {} allocation){Execute(c,tx,"DELETE FROM FinancialAllocations WHERE TransactionId=$tx AND SessionId=$old",("$tx",entry.Id),("$old",id));Execute(c,tx,"INSERT INTO FinancialAllocations VALUES($tx,$s,$amount)",("$tx",entry.Id),("$s",target),("$amount",allocation.Amount));}}
        tx.Commit();return [left,right];
    }
    public StatisticsInput ReadStatistics(){using var operation=EnterProfile();return new(Read<Catch>("Catches"),Read<Attempt>("Attempts"),FishingSessions(),SessionAssignments(),FinancialLedger(),Read<Fish>("Fish"),Read<Price>("Prices"),ReadFishDex());}
}
