using FishaoCompanion.Core;
using Xunit;

namespace FishaoCompanion.Tests;
public class LevelVerificationTests
{
    private static readonly DateTimeOffset Now=DateTimeOffset.UtcNow;
    [Theory][InlineData(39,40,true)][InlineData(40,41,true)][InlineData(40,40,true)]
    [InlineData(40,39,false)][InlineData(39,89,false)][InlineData(39,0,false)][InlineData(39,10001,false)]
    public void ProtectConfirmedLevel(int current,int read,bool valid)=>Assert.Equal(valid,LevelVerification.CanApply(new(read,1,Now),current,null,Now));
    [Fact]public void FirstUnconfiguredProfileCanInitialize()=>Assert.True(LevelVerification.CanApply(new(40,1,Now),1,null,Now));
    [Fact]public void OldFutureAndOutOfOrderFramesRejected(){
        Assert.False(LevelVerification.CanApply(new(40,1,Now.AddSeconds(-9)),39,null,Now));
        Assert.False(LevelVerification.CanApply(new(40,1,Now.AddSeconds(1)),39,null,Now));
        Assert.False(LevelVerification.CanApply(new(40,1,Now),39,new(39,98,Now),Now));
    }
    [Fact]public async Task ReopenAlwaysStartsNewConsensus(){
        int reads=0;
        Task<LevelObservation?> Read(CancellationToken t)=>Task.FromResult<LevelObservation?>(new(40,1,Now.AddSeconds(reads++)));
        for(int i=0;i<3;i++)Assert.Equal(40,(await LevelVerification.Run(Read,default,_=>Task.CompletedTask))?.Level);
        Assert.Equal(9,reads);
    }
    [Fact]public async Task UnavailableOrUnreadableHasBoundedRetries(){int n=0;Assert.Null(await LevelVerification.Run(t=>{n++;return Task.FromResult<LevelObservation?>(null);},default,_=>Task.CompletedTask));Assert.Equal(5,n);}
    [Fact]public async Task ConflictingReadingCannotCompleteConsensus(){int n=0;Assert.Null(await LevelVerification.Run(t=>Task.FromResult<LevelObservation?>(new(n%2==0?40:89,1,Now.AddSeconds(n++))),default,_=>Task.CompletedTask));}
    [Fact]public async Task NavigationCancellationDiscardsCompletedOcr(){using var c=new CancellationTokenSource();await Assert.ThrowsAnyAsync<OperationCanceledException>(()=>LevelVerification.Run(t=>{c.Cancel();return Task.FromResult<LevelObservation?>(new(40,1,Now));},c.Token));}
}
