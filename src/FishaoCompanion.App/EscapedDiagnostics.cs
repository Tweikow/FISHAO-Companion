namespace FishaoCompanion.App;

// Latest observations only, per running overlay; never persisted and no OCR text/handle.
internal sealed record EscapedDiagnosticSnapshot(
    DateTimeOffset? ReadUtc=null,bool? Panel=null,bool? Title=null,bool? Explanation=null,
    DateTimeOffset? RecordUtc=null,bool? Recorded=null,DateTimeOffset? SimulatedUtc=null);
internal sealed class EscapedDiagnostics
{
    private readonly object sync=new();private EscapedDiagnosticSnapshot latest=new();
    internal EscapedDiagnosticSnapshot Snapshot {get{lock(sync)return latest;}}
    internal void Read(DateTimeOffset utc,bool panel,bool title,bool explanation){lock(sync)latest=latest with{ReadUtc=utc,Panel=panel,Title=title,Explanation=explanation};}
    internal void Record(DateTimeOffset utc,bool recorded){lock(sync)latest=latest with{RecordUtc=utc,Recorded=recorded};}
    // Called only by the isolated diagnostic after its simulated emitter accepts a request.
    internal void Simulated(DateTimeOffset utc){lock(sync)latest=latest with{SimulatedUtc=utc};}
}
