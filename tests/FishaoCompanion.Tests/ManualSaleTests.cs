using FishaoCompanion.Core;
using FishaoCompanion.Infrastructure;
using Xunit;

namespace FishaoCompanion.Tests;

public class ManualSaleTests:IDisposable
{
    private readonly string root=Path.Combine(Path.GetTempPath(),"Fishao-john-tests-"+Guid.NewGuid());
    private static readonly DateTimeOffset Now=DateTimeOffset.UtcNow;
    private static readonly Fish Fish=new("fish","Blackfin Dartfish",3,1,50,[],[],"https://www.fishao.net/wiki/fish/test");
    private static JohnSaleScreen List(int owned=2,Variant variant=Variant.Normal)=>new(JohnScreenKind.List,[new("fish",variant,owned,12,new(560,180,110,45))]);
    private static JohnSaleScreen Quantity(int? quantity=2)=>new(JohnScreenKind.Quantity,[],quantity,new(300,315,120,45),new(240,245,248,62));
    private static JohnSaleScreen Success(string id="fish",Variant variant=Variant.Normal)=>new(JohnScreenKind.Success,[],SuccessFishId:id,SuccessVariant:variant);
    private static ManualSaleTracker Begin(int? quantity=2,Variant variant=Variant.Normal)
    {
        var t=new ManualSaleTracker();t.Click(List(2,variant),590,200,Now);t.Observe(Quantity(),Now);t.Click(Quantity(quantity),350,335,Now);return t;
    }
    [Theory][InlineData(1)][InlineData(2)]public void UsesFinalQuantityAndRequiresTwoSuccessReadings(int quantity)
    {
        var t=Begin(quantity);Assert.Null(t.Observe(Success(),Now));var sale=t.Observe(Success(),Now)!;Assert.Equal(quantity,sale.Quantity);Assert.Equal(12,sale.UnitPrice);Assert.Null(t.Observe(Success(),Now));
    }
    [Fact]public void ExactDecreaseConfirmsPartialSale(){var t=Begin(1);Assert.Null(t.Observe(List(1),Now));Assert.Equal(1,t.Observe(List(1),Now)!.Quantity);}
    [Fact]public void DisappearanceAloneDoesNotProveCompleteSale(){var t=Begin();Assert.Null(t.Observe(new(JohnScreenKind.List,[]),Now));Assert.False(t.Pending);}
    [Theory][InlineData(null)][InlineData(0)][InlineData(-1)][InlineData(3)]public void InvalidFinalQuantityPreservesStock(int? quantity){var t=Begin(quantity);Assert.False(t.Pending);Assert.Null(t.Observe(Success(),Now));}
    [Fact]public void AClickWithoutSuccessCannotCommit(){var t=Begin();Assert.Null(t.Observe(Quantity(),Now));Assert.Null(t.Observe(Quantity(),Now.AddSeconds(13)));Assert.False(t.Pending);}
    [Fact]public void WrongSpeciesCannotConfirm(){var t=Begin();Assert.Null(t.Observe(Success("other"),Now));Assert.False(t.Pending);}
    [Fact]public void WrongVariantCannotConfirm(){var t=Begin();Assert.Null(t.Observe(Success(variant:Variant.Shiny),Now));Assert.False(t.Pending);}
    [Fact]public void ShinyNeverRemovesNormal(){var t=Begin(1,Variant.Shiny);t.Observe(Success(variant:Variant.Shiny),Now);Assert.Equal(Variant.Shiny,t.Observe(Success(variant:Variant.Shiny),Now)!.Variant);}
    [Fact]public void FocusLossCancelsAllEvidence(){var t=Begin();t.Observe(Success(),Now);t.Cancel();Assert.Null(t.Observe(Success(),Now));}
    [Fact]public void RestartCannotReviveOldSuccess(){Assert.Null(new ManualSaleTracker().Observe(Success(),Now));}
    [Fact]public void ClosingDialogCancels(){var t=new ManualSaleTracker();t.Click(List(),590,200,Now);t.Click(Quantity(),575,195,Now);Assert.False(t.Pending);}
    [Fact]public void EditingInputDoesNotCommitOrCancel(){var t=new ManualSaleTracker();t.Click(List(),590,200,Now);t.Click(Quantity(),250,260,Now);Assert.True(t.Pending);Assert.Null(t.Observe(Quantity(1),Now));t.Click(Quantity(1),350,335,Now);t.Observe(Success(),Now);Assert.Equal(1,t.Observe(Success(),Now)!.Quantity);}
    [Fact]public void ClickingFishNameIsNotSell(){var t=new ManualSaleTracker();t.Click(List(),350,125,Now);Assert.False(t.Pending);}
    [Fact]public void DoubleClickDoesNotCommit(){var t=Begin();t.Click(Quantity(),350,335,Now);Assert.False(t.Pending);}
    [Fact]public void SuccessiveSalesHaveDistinctIds(){var t=Begin(1);t.Observe(Success(),Now);var a=t.Observe(Success(),Now)!;t.Click(List(),590,200,Now);t.Click(Quantity(1),350,335,Now);t.Observe(Success(),Now);Assert.NotEqual(a.Id,t.Observe(Success(),Now)!.Id);}
    [Fact]public void ContextChangeBeforeConfirmationCancels(){var t=new ManualSaleTracker();t.Click(List(),590,200,Now);t.Observe(new(JohnScreenKind.Other,[]),Now);Assert.False(t.Pending);}
    private static SaleWord[] Line(string text,double x,double y,double width=200,double height=25)=>[new(text,x,y,width,height)];
    [Theory][InlineData("Count 1 fish",1)][InlineData("Count 2 fish",2)][InlineData("Count\n7\nfish",7)][InlineData("Count I fish",null)][InlineData("Count 1 2 fish",null)][InlineData("Count 1 fish 7",null)]
    public void ContextDigitsRequireExactLabelsAndAnUnambiguousNumber(string text,int? expected)=>Assert.Equal(expected,JohnSaleVisual.ContextNumber(text));
    [Theory][InlineData(1)][InlineData(2)][InlineData(4)]public void NumericMaskRemovesCaretAndPreservesNarrowDigitsAndMinus(int scale)
    {
        int width=100*scale,height=62*scale;var pixels=Enumerable.Repeat((byte)255,width*height*4).ToArray();
        void Ink(int x,int y,int w,int h){for(int iy=y*scale;iy<(y+h)*scale;iy++)for(int ix=x*scale;ix<(x+w)*scale;ix++){int p=(iy*width+ix)*4;pixels[p]=pixels[p+1]=pixels[p+2]=0;}}
        Ink(10,15,8,25);Ink(25,15,8,25);Ink(38,9,1,39);Ink(55,30,16,2);
        SaleNumericInk.RemoveCarets(pixels,width,height,scale);
        Assert.Equal((8*25*2+16*2)*scale*scale,Enumerable.Range(0,width*height).Count(p=>pixels[p*4]==0));
    }
    [Fact]public void VisualListResolvesExactNameAndUnitPrice()
    {
        var result=JohnSaleVisual.Parse([Line("JOHN'S BIDS FOR TODAY!",140,35),Line("Blackfin Dartfish (2)",315,115),[new("Sell:",518,196,45,22),new("12",588,196,22,22)]],[Fish]);
        var row=Assert.Single(result.Rows);Assert.Equal("fish",row.FishId);Assert.Equal(2,row.Owned);Assert.Equal(12,row.UnitPrice);Assert.True(row.Sell.Contains(600,205));
    }
    [Fact]public void VisualUnknownNameNeverUsesNearestFish(){var result=JohnSaleVisual.Parse([Line("JOHN'S BIDS FOR TODAY!",140,35),Line("Blackfin Dartflsh (2)",315,115),Line("Sell: 12",518,196)],[Fish]);Assert.Empty(result.Rows);}
    [Fact]public void VisualQuantityIsNotReadFromBackgroundOwnedCount()
    {
        var result=JohnSaleVisual.Parse([Line("JOHN'S BIDS FOR TODAY!",140,35),Line("Blackfin Dartfish (2)",315,115),Line("Number to sell",292,217,154,22),Line("1",249,262,20,28),Line("Ok",349,329,28,25)],[Fish]);
        Assert.Equal(JohnScreenKind.Quantity,result.Kind);Assert.Equal(1,result.Quantity);Assert.True(result.Ok!.Contains(360,340));
    }
    [Fact]public void VisualSuccessRequiresExactSpeciesInMessage(){var lines=new[]{Line("JOHN'S BIDS FOR TODAY!",140,35),Line("You've successfully sold your Blackfin",246,250),Line("Dartfish(s)!",246,278)};Assert.Equal("fish",JohnSaleVisual.Parse(lines,[Fish]).SuccessFishId);}
    [Fact]public void VisualOtherContextCannotConfirm(){Assert.Equal(JohnScreenKind.Other,JohnSaleVisual.Parse([Line("You've successfully sold your Blackfin Dartfish(s)!",200,200)],[Fish]).Kind);}
    [Fact]public void OrangeButtonDetectorRejectsFrameAndSmallDecoration()
    {
        const int width=300,height=160;var pixels=new byte[width*height*4];
        void Paint(int left,int top,int w,int h){for(int y=top;y<top+h;y++)for(int x=left;x<left+w;x++){int p=(y*width+x)*4;pixels[p]=20;pixels[p+1]=160;pixels[p+2]=245;pixels[p+3]=255;}}
        Paint(150,80,100,40);Paint(5,5,20,20);Paint(0,0,2,160);
        var box=Assert.Single(JohnSaleButtons.Find(pixels,width,height));Assert.True(box.Contains(150,80));Assert.True(box.Contains(250,120));Assert.InRange(box.Width,100,106);
    }
    [Fact]public void HoverYellowAndButtonTopRemainClickable()
    {
        const int width=300,height=160;var pixels=new byte[width*height*4];
        for(int y=80;y<123;y++)for(int x=150;x<250;x++){int p=(y*width+x)*4;pixels[p]=45;pixels[p+1]=y<95?(byte)235:(byte)205;pixels[p+2]=255;pixels[p+3]=255;}
        var box=Assert.Single(JohnSaleButtons.Find(pixels,width,height));Assert.True(box.Contains(190,81));
    }
    [Fact]public void VisualButtonCannotBeBorrowedFromAnotherRow()
    {
        var result=JohnSaleVisual.Parse([Line("JOHN'S BIDS FOR TODAY!",140,35),Line("Blackfin Dartfish (2)",315,115)],[Fish],[new(new(560,320,100,40),6)]);Assert.Empty(result.Rows);
    }
    [Fact]public void AmbiguousOverlappingButtonsRejectRow()
    {
        var result=JohnSaleVisual.Parse([Line("JOHN'S BIDS FOR TODAY!",140,35),Line("Blackfin Dartfish (2)",315,115)],[Fish],[new(new(560,180,100,40),12),new(new(570,185,100,40),14)]);Assert.Empty(result.Rows);
    }
    private Store Fixture(int normal=3,int shiny=1)
    {
        var s=new Store(root);s.Import(new(1,[Fish],[],[],[]));s.SaveSession(new("session",Now));
        for(int i=0;i<normal+shiny;i++){var item=new Catch("c"+i,"session","fish",i<normal?Variant.Normal:Variant.Shiny,5,"Lake","Dough",Now,null,0,null);s.AddCatch(item,new("a"+i,"session","Lake","Dough",true,0,0,0,Now,item.Id));}return s;
    }
    private static ObservedManualSale Observation(int quantity=2,Variant variant=Variant.Normal,long? price=12)=>new("observation","fish",variant,quantity,price,Now);
    [Fact]public void RecordsExactStockRevenueAndPreservesCaptureHistory()
    {
        var s=Fixture();Assert.True(s.RecordObservedSale(Observation()));Assert.Equal(2,s.Read<Catch>("Catches").Count(x=>x.Held));Assert.Equal(4,s.Read<Catch>("Catches").Length);Assert.Equal(4,s.Read<Attempt>("Attempts").Length);Assert.Equal(24,s.Read<Sale>("Sales").Sum(x=>x.Revenue));Assert.Single(s.Read<Catch>("Catches"),x=>x.Held&&x.Variant==Variant.Shiny);
    }
    [Fact]public void ReopenAndRepeatedFramesCannotRecordTwice(){var s=Fixture();s.RecordObservedSale(Observation());Assert.False(new Store(root).RecordObservedSale(Observation()));Assert.Equal(2,s.Read<Sale>("Sales").Length);}
    [Fact]public void InsufficientStockRollsBackEverything(){var s=Fixture(1,4);Assert.Throws<InvalidOperationException>(()=>s.RecordObservedSale(Observation()));Assert.All(s.Read<Catch>("Catches"),x=>Assert.True(x.Held));Assert.Empty(s.Read<Sale>("Sales"));}
    [Fact]public void UnknownRevenueIsExplicit(){var s=Fixture();s.RecordObservedSale(Observation(price:null));Assert.All(s.Read<Sale>("Sales"),x=>{Assert.False(x.RevenueKnown);Assert.Null(x.PriceSource);});}
    [Fact]public void OverflowCannotChangeStock(){var s=Fixture();Assert.Throws<OverflowException>(()=>s.RecordObservedSale(Observation(price:long.MaxValue)));Assert.Empty(s.Read<Sale>("Sales"));}
    [Fact]public void UndoRestoresExactIdsAndRetainsReplayProtection(){var s=Fixture();s.RecordObservedSale(Observation());Assert.Equal(2,s.UndoObservedSale());Assert.All(s.Read<Catch>("Catches"),x=>Assert.True(x.Held));Assert.Empty(s.Read<Sale>("Sales"));Assert.False(new Store(root).RecordObservedSale(Observation()));Assert.Equal(0,s.UndoObservedSale());}
    [Fact]public void ShinySaleOnlyRemovesShiny(){var s=Fixture();s.RecordObservedSale(Observation(1,Variant.Shiny));Assert.Equal(3,s.Read<Catch>("Catches").Count(x=>x.Held&&x.Variant==Variant.Normal));Assert.Equal(Variant.Shiny,s.Read<Catch>("Catches").Single(x=>!x.Held).Variant);}
    [Fact]public void OnlineBackupExistsBeforeMutation(){var s=Fixture();s.RecordObservedSale(Observation());string backup=Directory.GetFiles(Path.Combine(root,"backups"),"*.db").Single();var isolated=new Store(Path.Combine(root,"restore"));isolated.Restore(backup);Assert.Equal(4,isolated.Read<Catch>("Catches").Count(x=>x.Held));Assert.Empty(isolated.Read<Sale>("Sales"));}
    [Fact]public void UndoCannotDuplicateStockAfterInventoryResynchronization(){var s=Fixture();s.RecordObservedSale(Observation());s.ReplaceInventory(new("new-snapshot",DateTimeOffset.UtcNow,[new(1,1,[new("fish",Variant.Normal,1)])]));Assert.Throws<InvalidOperationException>(()=>s.UndoObservedSale());Assert.Single(s.Read<Catch>("Catches"),c=>c.Held);Assert.Equal(2,s.Read<Sale>("Sales").Length);}
    [Fact]public async Task ConcurrentDuplicateObservationsCommitOnlyOnce(){var s=Fixture();var results=await Task.WhenAll(Task.Run(()=>s.RecordObservedSale(Observation())),Task.Run(()=>new Store(root).RecordObservedSale(Observation())));Assert.Single(results,r=>r);Assert.Equal(2,s.Read<Sale>("Sales").Length);}
    [Fact]public void UnknownVariantIsRejectedBeforeMutation(){var s=Fixture();Assert.Throws<InvalidDataException>(()=>s.RecordObservedSale(Observation(variant:Variant.Unknown)));Assert.All(s.Read<Catch>("Catches"),c=>Assert.True(c.Held));}
    [Fact]public void LegacySalesHaveKnownRevenueByDefault(){var sale=System.Text.Json.JsonSerializer.Deserialize<Sale>("""{"Id":"old","CatchId":"c","Revenue":12,"Utc":"2026-12-01T00:00:00Z","Kind":"Vente"}""",Store.Json)!;Assert.True(sale.RevenueKnown);Assert.Null(sale.ObservationId);}
    [Fact]public void TransientUncertainFrameDoesNotDiscardConfirmedGesture(){var t=Begin(1);Assert.Null(t.Observe(new(JohnScreenKind.Uncertain,[]),Now));Assert.True(t.Pending);Assert.Null(t.Observe(Success(),Now));Assert.NotNull(t.Observe(Success(),Now));Assert.Null(t.TakeUnresolved());}
    [Fact]public void UncertainFrameResetsConsecutiveEvidence(){var t=Begin(1);t.Observe(Success(),Now);t.Observe(new(JohnScreenKind.Uncertain,[]),Now);Assert.Null(t.Observe(Success(),Now));Assert.NotNull(t.Observe(Success(),Now));}
    [Fact]public void TimeoutPreservesCandidateForExplicitReview(){var t=Begin(1);t.Observe(new(JohnScreenKind.Uncertain,[]),Now.AddSeconds(13));var pending=Assert.IsType<UnresolvedManualSale>(t.TakeUnresolved());Assert.Equal(1,pending.Sale.Quantity);Assert.False(t.Pending);Assert.Null(t.TakeUnresolved());}
    [Fact]public void TransitionalListBeforeQuantityDoesNotLoseSelection(){var t=new ManualSaleTracker();t.Click(List(),590,200,Now);t.Observe(List(),Now);t.Click(Quantity(1),350,335,Now);t.Observe(Success(),Now);Assert.NotNull(t.Observe(Success(),Now));}
    [Fact]public void OneAmbiguousRowDoesNotBlockIndependentKnownRow(){var screen=JohnSaleVisual.Parse([Line("JOHN'S BIDS FOR TODAY!",140,35),Line("Unknown species (3)",315,80),Line("Blackfin Dartfish (2)",315,220)],[Fish],[new(new(560,140,100,40),4),new(new(560,280,100,40),12)]);Assert.Single(screen.Rows);Assert.Equal("fish",screen.Rows[0].FishId);}
    [Fact]public void NextUnknownNamePreventsBorrowingItsButton(){var screen=JohnSaleVisual.Parse([Line("JOHN'S BIDS FOR TODAY!",140,35),Line("Blackfin Dartfish (2)",315,80),Line("Unknown fish (3)",315,130)],[Fish],[new(new(560,160,100,40),12)]);Assert.Empty(screen.Rows);}
    [Fact]public void ReviewSurvivesRestartAndCannotDeductTwice(){var s=Fixture();var sale=Observation(1);s.SaveUnresolvedSale(new(sale,"timeout"));Assert.Single(new Store(root).UnresolvedSales());Assert.True(s.RecordObservedSale(sale));Assert.Empty(s.UnresolvedSales());Assert.False(s.RecordObservedSale(sale));Assert.Equal(3,s.Read<Catch>("Catches").Count(c=>c.Held));}
    [Fact]public void DismissedReviewPreservesStockAndAudit(){var s=Fixture();s.SaveUnresolvedSale(new(Observation(),"uncertain"));s.DismissUnresolvedSale("observation");Assert.Empty(s.UnresolvedSales());Assert.Equal(4,s.Read<Catch>("Catches").Count(c=>c.Held));}
    [Fact]public void TwoIdenticalButDistinctSalesAreBothApplied(){var s=Fixture();Assert.True(s.RecordObservedSale(Observation(1)));Assert.True(s.RecordObservedSale(Observation(1) with{Id="second-event"}));Assert.Equal(2,s.Read<Sale>("Sales").Length);}
    [Theory][InlineData("Count 1,000 fish",1000)][InlineData("Count 12 345 fish",12345)][InlineData("Count 1 2 fish",null)][InlineData("Count 1,00 fish",null)][InlineData("Count 1.000 fish",null)][InlineData("Count 1,000 000 fish",null)]
    public void GroupedDigitsRequireExactGroupsAndOneSeparator(string text,int? expected)=>Assert.Equal(expected,JohnSaleVisual.ContextNumber(text));
    [Fact]public void FailureAfterFirstWriteRollsBackWholeSale()
    {
        var store=Fixture();
        // Install the fault on the live fixture AFTER the verified backup snapshot.
        // Unsupported triggers must not be accepted inside a restorable v1 backup.
        store.ProtectionFault=stage=>{if(stage!="backup-before-publish")return;using var connection=new Microsoft.Data.Sqlite.SqliteConnection("Pooling=False;Data Source="+store.DatabasePath);connection.Open();using var cmd=connection.CreateCommand();cmd.CommandText="CREATE TRIGGER reject_second BEFORE INSERT ON Sales WHEN NEW.CatchId='c1' BEGIN SELECT RAISE(ABORT,'simulated interruption'); END";cmd.ExecuteNonQuery();};
        Assert.Throws<Microsoft.Data.Sqlite.SqliteException>(()=>store.RecordObservedSale(Observation()));
        Assert.All(store.Read<Catch>("Catches"),c=>Assert.True(c.Held));Assert.Empty(store.Read<Sale>("Sales"));
    }
    [Fact]public void CandidateExistsOnlyAfterFinalOkForDurableReview(){var tracker=new ManualSaleTracker();tracker.Click(List(),590,200,Now);Assert.Null(tracker.Candidate);tracker.Click(Quantity(1),350,335,Now);Assert.Equal(1,tracker.Candidate!.Quantity);tracker.Observe(Success(),Now);var sale=tracker.Observe(Success(),Now);Assert.NotNull(sale);Assert.Null(tracker.Candidate);}
    [Fact]public void LaterStorageIssueCannotEraseRecognizedConfirmation(){var s=Fixture();s.SaveUnresolvedSale(new(Observation(),"waiting","You've successfully sold your Blackfin Dartfish(s)!","Blackfin Dartfish"));s.SaveUnresolvedSale(new(Observation(),"stock insufficient"));var review=Assert.Single(s.UnresolvedSales());Assert.Equal("stock insufficient",review.Reason);Assert.Equal("Blackfin Dartfish",review.ExtractedName);Assert.Contains("successfully sold",review.Confirmation);}
    [Fact]public void UnreadableNextQuantityStillBoundsThePreviousRow(){var screen=JohnSaleVisual.Parse([Line("JOHN'S BIDS FOR TODAY!",140,35),Line("Blackfin Dartfish (2)",315,80),Line("Unknown fish (I)",315,130)],[Fish],[new(new(560,160,100,40),12)]);Assert.Empty(screen.Rows);}
    public void Dispose(){if(Directory.Exists(root))Directory.Delete(root,true);}
}
