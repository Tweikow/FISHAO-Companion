using System.Text.Json;
using FishaoCompanion.Core;
using Xunit;

namespace FishaoCompanion.Tests;

public class QteDecisionReplayTests
{
    private sealed class Emitter:IQteArrowEmitter
    {
        internal QteDirection? Held;
        public void Press(QteDirection d)=>Held=d;
        public void Release(QteDirection d){if(Held==d)Held=null;}
        public void Synchronize(QteDirection? d)=>Held=d;
    }
    [Fact]public void BothControllersReceiveExactlyTheSameRecordedSequenceWithFakeInputs()
    {
        // Generated recordings exercise decisions and safety. They cannot prove
        // interactive wins because the decisions do not alter these recordings.
        (string Name,double?[] Positions,int Interval,int[] Ages)[] sequences=[
            ("fast reversal",[.5,.6,.7,.62,.48,.3,.2,.4,.55],16,[3]),
            ("limits narrow target",[.04,.02,.14,.35,.6,.92,.97,.8],35,[3]),
            ("missing frames",[.3,.32,null,null,.35,.4,.5],35,[3]),
            ("variable latency",[.3,.35,.42,.49,.5,.65,.6],120,[3,20,90,110,10,3]),
            ("successive qte",[.3,.35,.5,null,.85,.82,.7,.5,null],35,[3])];
        var decisions=new List<object>();
        foreach(var sequence in sequences){
            var a=new Emitter();var b=new Emitter();var old=new QteBaselineController(a);var next=new FishingQteController(b);
            for(int i=0;i<sequence.Positions.Length;i++){
                long sampled=10+i*sequence.Interval,now=sampled+sequence.Ages[i%sequence.Ages.Length];
                FishingQteReading? r=sequence.Positions[i] is {} p?new(p,100,40,188,sequence.Name.Contains("narrow")?.47:.3,sequence.Name.Contains("narrow")?.53:.7):null;
                old.Update(r,true,true,now,sampled);next.Update(r,true,true,now,sampled);
                if(r==null||now-sampled>100){Assert.Null(a.Held);Assert.Null(b.Held);}
                decisions.Add(new{Sequence=sequence.Name,SampledMs=sampled,DecisionMs=now,Reading=r,Old=a.Held?.ToString(),New=b.Held?.ToString()});
            }
            old.Stop();next.Stop();Assert.Null(a.Held);Assert.Null(b.Held);
        }
        string? path=Environment.GetEnvironmentVariable("FISHAO_QTE_DECISION_REPORT");
        if(path!=null)File.WriteAllText(path,JsonSerializer.Serialize(new{ReplayOnly=true,RealInput=false,Decisions=decisions},new JsonSerializerOptions{WriteIndented=true}));
        Assert.Equal(40,decisions.Count);
    }
}
