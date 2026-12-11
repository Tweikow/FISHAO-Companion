using FishaoCompanion.Core;
using FishaoCompanion.Infrastructure;
using Xunit;
namespace FishaoCompanion.Tests;
public sealed class HistoricalFailureTests
{
    [Fact]
    public void LegacyFailureRemainsReadableWithoutChangingInventory()
    {
        string root=Path.Combine(Path.GetTempPath(),"Fishao-historical-failure-"+Guid.NewGuid());
        try{
            var store=new Store(root);var now=DateTimeOffset.UtcNow;
            store.SaveSession(new("history",now));
            store.AddFailure(new("escaped/legacy","history","Non observée","Non observé",false,0,0,0,now,CostKnown:false,EnergyKnown:false));
            var reopened=new Store(root);
            Assert.False(Assert.Single(reopened.Read<Attempt>("Attempts")).Success);
            Assert.Empty(reopened.Read<Catch>("Catches"));
            Assert.Empty(reopened.Read<Sale>("Sales"));
            Assert.Empty(reopened.ReadFishDex());
            Assert.Equal(1,new StatisticsProjection(reopened.ReadStatistics()).Build(new()).ObservedFailures);
        }finally{if(Directory.Exists(root))Directory.Delete(root,true);}
    }
}
