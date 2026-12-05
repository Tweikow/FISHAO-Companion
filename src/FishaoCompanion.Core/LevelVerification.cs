namespace FishaoCompanion.Core;

public static class LevelVerification
{
    // Larger jumps need explicit profile confirmation: repeated OCR can repeat 39 -> 89.
    public static bool CanApply(LevelObservation value,int current,LevelObservation? previous,DateTimeOffset now)=>
        value.Level>=current&&(value.Level<=Math.Max(1,current)+1||current==1&&previous==null)&&value.Percent is >=0 and <=100&&
        value.Level is >=1 and <=10000&&value.Utc<=now&&now-value.Utc<TimeSpan.FromSeconds(8)&&
        (previous==null||value.Utc>previous.Utc);

    public static async Task<LevelObservation?> Run(Func<CancellationToken,Task<LevelObservation?>> read,
        CancellationToken token,Func<CancellationToken,Task>? pause=null)
    {
        var gate=new LevelObservationGate();
        for(int i=0;i<5;i++){
            token.ThrowIfCancellationRequested();
            var value=await read(token);token.ThrowIfCancellationRequested();
            if(gate.Observe(value) is {} confirmed)return confirmed;
            if(i<4)await (pause?.Invoke(token)??Task.Delay(750,token));
        }
        return null;
    }
}
