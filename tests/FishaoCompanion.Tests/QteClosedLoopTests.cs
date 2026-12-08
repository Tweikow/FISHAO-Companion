using System.Text.Json;
using FishaoCompanion.Core;
using Xunit;
using Xunit.Abstractions;

namespace FishaoCompanion.Tests;

// Deliberately approximate plant, not the game client. Position input + damped
// stochastic drift; unknown render/input scheduling and fish parameters remain
// outside this model. Common random numbers are indexed by simulated time, so
// different controller choices cannot change the random sequence.
public class QteClosedLoopTests(ITestOutputHelper output)
{
    private sealed class Emitter:IQteArrowEmitter
    {
        public QteDirection? Held;
        public int Changes;
        public int Commands;
        public int Redundant;
        public int Reversals;
        private QteDirection? lastDirection;
        public void Press(QteDirection direction){Commands++;if(Held==direction)Redundant++;if(Held!=direction)Changes++;if(lastDirection!=null&&lastDirection!=direction)Reversals++;lastDirection=direction;Held=direction;}
        public void Release(QteDirection direction){Commands++;if(Held!=direction)Redundant++;if(Held==direction)Held=null;}
        public void Synchronize(QteDirection? direction){Commands++;if(Held==direction)Redundant++;Held=direction;}
    }
    private sealed record Scenario(string Name,double Green,double Noise,double Authority,bool Jitter=false,bool Drops=false,bool Edge=false);
    private sealed record Trace(int Ms,double Position,double Drift,string? Held,double Progress);
    private sealed record Result(string Scenario,int Seed,string Logic,int Cadence,bool Win,string End,int DurationMs,double InZone,int Exits,int Recoveries,int LostFrames,int Changes,double MaxAgeMs,
        double FinalPosition,double FinalDrift,int MaxExcursionMs,double MaxAbsDrift,int Reversals,int Commands,int Redundant,Trace[] FailureTail);
    private static Result Run(Scenario s,int seed,bool modern,int cadence)
    {
        var emitter=new Emitter();var next=new FishingQteController(emitter);var old=new QteBaselineController(emitter);
        var random=new Random(seed);double[] disturbances=Enumerable.Range(0,2000).Select(_=>(random.NextDouble()-.5)*2).ToArray();
        double p=s.Edge?.07:.5,drift=0,progress=s.Edge?180:0;int sampleAt=1,delivery=0,inside=0,total=0,exits=0,recoveries=0,lost=0;
        bool wasInside=true;double maxAge=0,maxDrift=0;int lastDelivered=0,outsideSince=0,maxExcursion=0;
        var tail=new Queue<Trace>();FishingQteReading? pending=null;int acquired=0;bool pendingDelivery=false,tracking=false;
        void Observe(FishingQteReading? r,int now,int sampled){
            lastDelivered=now;
            if(modern){next.Update(r,true,true,now,sampled);if(r==null&&!tracking)sampleAt=Math.Max(sampleAt,acquired+100);tracking=r!=null;}
            else old.Update(r,true,true,now,sampled);
        }
        for(int t=1;t<=30000;t++){
            // Same periodic and impulsive perturbations for both controllers.
            if(t%35==0){
                double shock=disturbances[t/35];drift=.94*drift+shock*s.Noise;
                if(t%875==0)drift+=Math.Sign(shock)*s.Noise*7;
                if(emitter.Held!=null)drift*=.8;
                maxDrift=Math.Max(maxDrift,Math.Abs(drift));
                p+=drift+(emitter.Held==QteDirection.Right?s.Authority:emitter.Held==QteDirection.Left?-s.Authority:0);
                bool good=Math.Abs(p-.5)<=s.Green/2;total++;if(good)inside++;
                if(wasInside&&!good){exits++;outsideSince=t;}if(!wasInside&&good){recoveries++;maxExcursion=Math.Max(maxExcursion,t-outsideSince);outsideSince=0;}wasInside=good;
                progress+=good?1:Math.Abs(p-.5)<s.Green? -1:-3;
                tail.Enqueue(new(t,p,drift,emitter.Held?.ToString(),progress));if(tail.Count>24)tail.Dequeue();
                if(progress>=250)return Finish(true,"progress",t);
                if(p<0||p>1)return Finish(false,"boundary",t);
                if(progress< -20)return Finish(false,"progress exhausted",t);
            }
            if(modern&&t%10==0){if(t-lastDelivered>100)next.Stop();else next.ReleaseIfDue(t);}
            if(!modern&&t%50==0&&t-lastDelivered>100)old.Stop();
            if(pendingDelivery&&t>=delivery){Observe(pending,t,acquired);maxAge=Math.Max(maxAge,t-acquired);pendingDelivery=false;}
            if(t>=sampleAt&&!pendingDelivery){
                acquired=t;pending=new(p,100,40,188,.5-s.Green/2,.5+s.Green/2);
                int age=s.Jitter?5+(int)(Math.Abs(disturbances[t/35])*90):3;
                if(s.Drops&&t%1700<180){pending=null;lost++;}
                delivery=t+age;pendingDelivery=true;
                sampleAt=t+cadence+(s.Jitter?(int)(Math.Abs(disturbances[t/35])*20):0);
            }
        }
        return Finish(false,"timeout",30000);
        Result Finish(bool win,string end,int t)=>new(s.Name,seed,modern?"new":"1.0.38",cadence,win,end,t,total==0?0:inside/(double)total,exits,recoveries,lost,emitter.Changes,maxAge,
            p,drift,Math.Max(maxExcursion,outsideSince==0?0:t-outsideSince),maxDrift,emitter.Reversals,emitter.Commands,emitter.Redundant,win?[]:tail.ToArray());
    }
    [Fact]public void FixedSeedProducesTheSameOfflineTrace()
    {
        var scenario=new Scenario("delays and losses",.18,.005,.006,Jitter:true,Drops:true);
        Assert.Equal(JsonSerializer.Serialize(Run(scenario,42,true,16)),JsonSerializer.Serialize(Run(scenario,42,true,16)));
    }
    [Fact]public void CompareOldAndNewWithIdenticalDisturbancesAndReportEveryFailure()
    {
        Scenario[] cases=[new("wide",.33,.002,.005),new("fast reversals",.25,.007,.005),new("narrow",.06,.004,.006),
            new("near edge",.25,.004,.008,Edge:true),new("variable delays",.18,.005,.006,Jitter:true),new("missed images",.18,.005,.006,Drops:true),
            new("beyond control authority",.08,.018,.002,Jitter:true,Drops:true)];
        var results=new List<Result>();
        foreach(var s in cases)for(int seed=1;seed<=200;seed++)foreach(int cadence in new[]{62,16})foreach(bool modern in new[]{false,true})results.Add(Run(s,seed,modern,cadence));
        var summaries=results.GroupBy(r=>new{Cohort=r.Seed<=40?"development 1-40":r.Seed<=120?"validation 41-120":"holdout 121-200",r.Logic,r.Cadence}).Select(g=>new{g.Key,Trials=g.Count(),Wins=g.Count(r=>r.Win),SimulatedWinRate=g.Count(r=>r.Win)/(double)g.Count(),DurationSeconds=g.Sum(r=>r.DurationMs)/1000d,Commands=g.Sum(r=>r.Commands),CommandsPerSecond=g.Sum(r=>r.Commands)/(g.Sum(r=>r.DurationMs)/1000d),RedundantCommands=g.Sum(r=>r.Redundant),InZone=g.Average(r=>r.InZone),Exits=g.Sum(r=>r.Exits),Recoveries=g.Sum(r=>r.Recoveries),LostFrames=g.Sum(r=>r.LostFrames),Changes=g.Sum(r=>r.Changes),Reversals=g.Sum(r=>r.Reversals),MaxAgeMs=g.Max(r=>r.MaxAgeMs),MaxExcursionMs=g.Max(r=>r.MaxExcursionMs)}).ToArray();
        string report=JsonSerializer.Serialize(new{Model="Approximate 35ms position-input and damped stochastic drift, NOT a real-game win rate",Limitations="No rendering/transport latency model, exact fish physics, or manual interference. Includes host stop watchdogs. Nominal 16ms/62ms acquisitions and 3-94ms delivery ages. Parameters chosen for stress testing, not fish rarity.",Scenarios=cases,Summaries=summaries,Results=results},new JsonSerializerOptions{WriteIndented=true});
        output.WriteLine(JsonSerializer.Serialize(summaries));
        string? path=Environment.GetEnvironmentVariable("FISHAO_QTE_REPORT");if(path!=null)File.WriteAllText(path,report);
        Assert.Equal(5600,results.Count);
        Assert.All(results, r=>Assert.InRange(r.InZone,0,1));
        // Performance is reported, not encoded as a threshold selected to hide
        // regressions or impossible-to-control cases. Safety has separate tests.
    }
}
