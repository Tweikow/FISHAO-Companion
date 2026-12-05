using FishaoCompanion.Core;
using FishaoCompanion.Infrastructure;
using Xunit;

namespace FishaoCompanion.Tests;

public class SaleRecognitionTests
{
    private static Fish F(string name,string id="fish")=>new(id,name,3,1,50,[],[],"https://www.fishao.net/wiki/fish/test");
    private static SaleWord[] L(string text,double x,double y,double width=300,double height=25)=>[new(text,x,y,width,height)];
    private static SaleWord[] Header=>L("JOHN'S BIDS FOR TODAY!",1200,400);
    [Theory]
    [InlineData("Longhorn Cowfish","Longhorn Cowfish(s)!")]
    [InlineData("Longhorn Cowfish","LONGHORN   COWFISH ( s ) !")]
    [InlineData("Potter's Angelfish","Potter’s Angelfish(s)!")]
    [InlineData("Three-spined Stickleback","Three spined Stickleback(s)!")]
    [InlineData("Asp","Asps!")]
    [InlineData("Bass","Bass!")]
    public void ConfirmationUsesCatalogueAndPreservesRealFinalS(string name,string observed)
    {
        var result=JohnSaleVisual.Parse([Header,L("You've successfully sold your",1450,610),L(observed,1450,640)],[F(name)]);
        Assert.Equal(JohnScreenKind.Success,result.Kind);Assert.Equal("fish",result.SuccessFishId);Assert.NotNull(result.ConfirmationText);Assert.NotNull(result.ExtractedName);
    }
    [Fact]public void BackgroundRowsAndOtherColumnsCannotPollutePopupName()
    {
        var result=JohnSaleVisual.Parse([Header,L("You've successfully sold your",1450,610),L("Deepwater Sculpin",60,625),L("Normal",220,630),L("Longhorn Cowfish(s)!",1450,640),L("Lemonpeel Angelfish (75)",1450,480)],[F("Longhorn Cowfish")]);
        Assert.Equal("fish",result.SuccessFishId);
    }
    [Fact]public void PopupNameMaySpanThreeLines()
    {
        var result=JohnSaleVisual.Parse([Header,L("You've successfully sold your",1450,610),L("Shiny Three-spined",1450,640),L("Stickleback(s)!",1450,670)],[F("Three-spined Stickleback")]);
        Assert.Equal(Variant.Shiny,result.SuccessVariant);Assert.Equal("fish",result.SuccessFishId);
    }
    [Theory][InlineData("Longhorn Cowflsh(s)!")][InlineData("Longhorn Cowfish")][InlineData("Longhorn Cowfish(s)! Another")]
    public void UnknownOrIncompleteNameDoesNotUseStockOrNearestName(string name)
    {
        var result=JohnSaleVisual.Parse([Header,L("You've successfully sold your",1450,610),L(name,1450,640)],[F("Longhorn Cowfish")]);
        if(name.EndsWith("Another"))Assert.Equal("fish",result.SuccessFishId);else Assert.Null(result.SuccessFishId);
    }
    [Fact]public void TwoSuccessMessagesAreAmbiguousEvenWhenSameSpecies()
    {
        var result=JohnSaleVisual.Parse([Header,L("You've successfully sold your Longhorn Cowfish(s)!",1450,610),L("You've successfully sold your Longhorn Cowfish(s)!",1450,710)],[F("Longhorn Cowfish")]);
        Assert.Equal(JohnScreenKind.Uncertain,result.Kind);
    }
    [Fact]public void WrappedRowUsesExactFullNameAndFinalLineGeometry()
    {
        var result=JohnSaleVisual.Parse([Header,L("Three-spined",1400,480,200),L("Stickleback (12)",1400,510,200)],[F("Three-spined Stickleback")],[new(new(1640,560,100,40),12)]);
        var row=Assert.Single(result.Rows);Assert.Equal(12,row.Owned);Assert.Equal("fish",row.FishId);
    }
    [Fact]public void ConflictingCanonicalNamesCannotChooseFirstMatch()
    {
        var result=JohnSaleVisual.Parse([Header,L("You've successfully sold your A-B(s)!",1450,610)],[F("A-B","one"),F("A B","two")]);
        Assert.Null(result.SuccessFishId);
    }
    [Fact]public void TimedOutReviewKeepsConfirmationWithoutChangingQuantity()
    {
        var t=new ManualSaleTracker();var now=DateTimeOffset.UtcNow;
        t.Click(new(JohnScreenKind.List,[new("fish",Variant.Normal,75,111,new(0,0,100,40))]),50,20,now);
        t.Click(new(JohnScreenKind.Quantity,[],5,new(0,0,100,40)),50,20,now);
        var screen=JohnSaleVisual.Parse([Header,L("You've successfully sold your Longhorn Cowfish(s)!",1450,610)],[F("Longhorn Cowfish")]);
        Assert.Null(t.Observe(screen,now.AddSeconds(1)));t.Observe(new(JohnScreenKind.Uncertain,[]),now.AddSeconds(13));
        var review=Assert.IsType<UnresolvedManualSale>(t.TakeUnresolved());Assert.Contains("Longhorn Cowfish",review.Confirmation);Assert.Equal(5,review.Sale.Quantity);
    }
    [Fact]public void LegacyReviewJsonRemainsReadable()
    {
        var review=new UnresolvedManualSale(new("id","fish",Variant.Normal,1,null,DateTimeOffset.UtcNow),"timeout");
        var restored=System.Text.Json.JsonSerializer.Deserialize<UnresolvedManualSale>(System.Text.Json.JsonSerializer.Serialize(review,Store.Json),Store.Json)!;
        Assert.Null(restored.Confirmation);Assert.Equal(review.Sale,restored.Sale);
    }
}
