using FishaoCompanion.Core;
using Xunit;

namespace FishaoCompanion.Tests;

public sealed class InventoryPanelReadPolicyTests
{
    [Theory]
    [InlineData("fish", 200, 230, 40, 20, true)]
    [InlineData("fish", 130, 200, 170, 80, true)]
    [InlineData("fish", 500, 220, 40, 20, false)]
    [InlineData("fish", 200, 300, 40, 20, false)]
    [InlineData("fish", 129, 200, 40, 20, false)]
    [InlineData("fish", 280, 220, 21, 20, false)]
    [InlineData("bait", 200, 230, 40, 20, false)]
    [InlineData("fish", 200, 230, 0, 20, false)]
    public void TabWordMustBeInsideTheObservedSidebar(string word,double left,double top,double width,double height,bool expected) =>
        Assert.Equal(expected,InventoryPanelReadPolicy.IsFishTabWord(word,left,top,width,height,500,60,1));
}
