namespace FishaoCompanion.Core;

// A saved result remains eligible after an OCR wobble or a temporary focus/occlusion loss.
public sealed class CatchClosureGate
{
    private long? savedSequence,closedSequence;
    private string? signature;
    private DateTimeOffset lastAttempt=DateTimeOffset.MinValue;
    private int attempts;
    public void Saved(long sequence,string value){if(savedSequence==sequence)return;savedSequence=sequence;signature=value;attempts=0;lastAttempt=DateTimeOffset.MinValue;}
    public bool CanAttempt(long sequence,bool enabled,DateTimeOffset now)=>enabled&&savedSequence==sequence&&closedSequence!=sequence&&attempts<3&&now-lastAttempt>=TimeSpan.FromMilliseconds(250);
    public void Sent(DateTimeOffset now){attempts++;lastAttempt=now;}
    public bool ConfirmAbsent(long sequence){if(savedSequence!=sequence||attempts==0)return false;closedSequence=sequence;return true;}
    public string? Signature=>signature;
}
