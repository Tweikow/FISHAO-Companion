using FishaoCompanion.Core;
using Xunit;

namespace FishaoCompanion.Tests;
public class RecognitionTests
{
    private static Fish[] Catalogue=[new("1121","Common Nase",1,8,50,["Laketown"],["Dough"],"https://www.fishao.net/wiki/fish/1121"),new("2","Common Dace",1,8,50,[],[],"https://www.fishao.net/wiki/fish/2")];
    private const string Text="Common Nase CAUGHT!\n19 cm\nYou've gained\n10 exp";
    private static CaptureReading Valid()=>CatchRecognition.Parse(Text,Catalogue);
    [Fact] public void RealObservedPanelFieldsAreParsed(){var reading=Valid();Assert.True(reading.PanelPresent);Assert.Equal("1121",reading.Catch!.FishId);Assert.Equal(19,reading.Catch.SizeCm);Assert.Equal(10,reading.Catch.Xp);Assert.Equal(Variant.Normal,reading.Catch.Variant);}
    [Fact] public void FailureIsNotACapture()=>Assert.False(CatchRecognition.Parse("THE FISH ESCAPED!",Catalogue).PanelPresent);
    [Fact] public void MinigameIsNotACapture()=>Assert.False(CatchRecognition.Parse("YOU HAVE A BITE!\nPROGRESS 19",Catalogue).PanelPresent);
    [Fact] public void InventoryOrOverlayTextCannotCreateACapture()=>Assert.False(CatchRecognition.Parse("Common Nase\n19 cm\nPrix 5 FB",Catalogue).PanelPresent);
    [Fact] public void UnknownSpeciesIsNotInvented(){var r=CatchRecognition.Parse("Unknown Test Fish CAUGHT!\n19 cm",Catalogue);Assert.True(r.PanelPresent);Assert.Null(r.Catch);}
    [Fact] public void AmbiguousOrMissingSizeIsNotRecorded(){Assert.Null(CatchRecognition.Parse("Common Nase CAUGHT!",Catalogue).Catch);Assert.Null(CatchRecognition.Parse("Common Nase CAUGHT!\n19 cm\n20 cm",Catalogue).Catch);}
    [Fact] public void ImplausibleSizeIsNotSilentlyCorrected()=>Assert.Null(CatchRecognition.Parse("Common Nase CAUGHT!\n190 cm",Catalogue).Catch);
    [Fact] public void DecimalCommaIsAccepted()=>Assert.Equal(19.5,CatchRecognition.Parse("Common Nase CAUGHT!\n19,5 cm",Catalogue).Catch!.SizeCm);
    [Fact] public void ShinyIsRecognizedOnlyWhenMarked()=>Assert.Equal(Variant.Shiny,CatchRecognition.Parse("Shiny Common Nase CAUGHT!\n19 cm",Catalogue).Catch!.Variant);
    [Fact] public void MissingXpStaysUnknown()=>Assert.Null(CatchRecognition.Parse("Common Nase CAUGHT!\n19 cm",Catalogue).Catch!.Xp);
    [Fact] public void TwoStableReadingsAreRequired(){var gate=new CaptureEventGate();Assert.False(gate.Observe(Valid()));Assert.True(gate.Observe(Valid()));}
    [Fact] public void PersistentPanelCannotDuplicate(){var gate=new CaptureEventGate();gate.Observe(Valid());Assert.True(gate.Observe(Valid()));for(int i=0;i<20;i++)Assert.False(gate.Observe(Valid()));}
    [Fact] public void TransientOcrFailureDoesNotRearm(){var gate=new CaptureEventGate();gate.Observe(Valid());gate.Observe(Valid());gate.Observe(new(true,null));Assert.False(gate.Observe(Valid()));}
    [Fact] public void TwoMissingFramesCannotRearm(){var gate=new CaptureEventGate();gate.Observe(Valid());gate.Observe(Valid());gate.Observe(new(false,null));gate.Observe(new(false,null));Assert.False(gate.Observe(Valid()));}
    [Fact] public void IdenticalSuccessiveFishAreAllowedAfterPanelDisappears(){var gate=new CaptureEventGate();gate.Observe(Valid());gate.Observe(Valid());for(int i=0;i<3;i++)gate.Observe(new(false,null));Assert.False(gate.Observe(Valid()));Assert.True(gate.Observe(Valid()));}
    [Fact] public void RestartDoesNotDuplicateAnAlreadySavedPanel(){var gate=new CaptureEventGate(Valid().Catch!.Signature);Assert.False(gate.Observe(Valid()));Assert.False(gate.Observe(Valid()));}
    [Fact] public void FailedStorageCanRetry(){var gate=new CaptureEventGate();gate.Observe(Valid());gate.Observe(Valid());gate.RetryAfterSaveFailure();Assert.False(gate.Observe(Valid()));Assert.True(gate.Observe(Valid()));}
    [Fact] public void RealGoldFontCToGOcrConfusionIsHandled()=>Assert.NotNull(CatchRecognition.Parse("Common Nase GAUGHT!\n19 cm",Catalogue).Catch);
    [Fact] public void NewDifferentPanelAtRestartCanBeRecorded(){var gate=new CaptureEventGate("another/Normal/10");Assert.False(gate.Observe(Valid()));Assert.True(gate.Observe(Valid()));}
    [Fact] public void UnstableOptionalXpDoesNotPreventCapture(){var gate=new CaptureEventGate();Assert.False(gate.Observe(Valid()));Assert.True(gate.Observe(Valid() with{Catch=Valid().Catch! with{Xp=null}}));}
    [Fact] public void BriefExactPanelCanBeSavedFromOneRetainedFrame(){var gate=new CaptureEventGate();Assert.True(gate.Observe(Valid(),acceptExactSingleFrame:true));Assert.False(gate.Observe(Valid(),acceptExactSingleFrame:true));}
    [Fact] public void FuzzyNameStillRequiresTwoReadingsInFastMode(){var gate=new CaptureEventGate();var approximate=Valid() with{ExactName=false};Assert.False(gate.Observe(approximate,true));Assert.True(gate.Observe(approximate,true));}
    [Fact] public void FastModeStillRejectsIncompleteCapture()=>Assert.False(new CaptureEventGate().Observe(new(true,null),true));
    [Fact] public void VisualBackdropRejectsBlankAndMalformedImages(){Assert.False(ResultPanelVisual.IsPresent(new byte[16],2,2));Assert.False(ResultPanelVisual.IsPresent([],1000,700));}
    [Fact] public void RealBreamOutlineErrorsConvergeAcrossPreprocessing(){var fish=new Fish("64","Bream",2,8,80,[],[],"https://www.fishao.net/wiki/fish/64");var r=CatchRecognition.Parse("Brearn CAUGHT!\nBrécm 'CAUGHT!\n35 cm\n21 exp",[fish]);Assert.Equal("64",r.Catch!.FishId);Assert.Equal(35,r.Catch.SizeCm);Assert.True(r.ExactName);}
    [Fact] public void ContradictoryNamesAreNeverRecorded(){var r=CatchRecognition.Parse("Common Nase CAUGHT!\nCommon Dace CAUGHT!\n19 cm",Catalogue);Assert.True(r.PanelPresent);Assert.Null(r.Catch);}
    [Theory]
    [InlineData("DABI")][InlineData("DABL")][InlineData("DAB1")]
    public void ShortNameWithExtraOutlineStrokeResolvesToRealFish(string raw){
        Fish[] fish=[new("dab","Dab",1,5,50,[],[],"source"),new("dace","Dace",1,5,50,[],[],"source")];
        var r=CatchRecognition.Parse(raw+" CAUGHT!\n19 cm",fish);
        Assert.Equal("dab",r.Catch!.FishId);Assert.Equal("Dab",r.Catch.Name);Assert.False(r.ExactName);
        var gate=new CaptureEventGate();Assert.False(gate.Observe(r,true));Assert.True(gate.Observe(r,true));
    }
    [Fact] public void TwoRenderingsOfDabAllowOneRetainedFrame(){
        Fish[] fish=[new("dab","Dab",1,5,50,[],[],"source"),new("dace","Dace",1,5,50,[],[],"source")];
        var r=CatchRecognition.Parse("DABI CAUGHT!\nDABL CAUGHT!\n19 cm",fish);
        Assert.Equal("Dab",r.Catch!.Name);Assert.True(new CaptureEventGate().Observe(r,true));
    }
    [Fact] public void MissingQueuedAbsenceCannotBlockNextFish(){var gate=new CaptureEventGate();Assert.True(gate.Observe(Valid(),true,1));Assert.False(gate.Observe(Valid(),true,1));Assert.True(gate.Observe(Valid(),true,2));Assert.False(gate.Observe(Valid(),true,2));}
    [Fact] public void SequenceChangeDoesNotAcceptUnreadableFish(){var gate=new CaptureEventGate();Assert.True(gate.Observe(Valid(),true,1));Assert.False(gate.Observe(new(true,null),true,2));Assert.True(gate.Observe(Valid(),true,2));}
    [Fact] public void EveryCatalogueNameHandlesAnAddedVerticalStroke(){
        var fish=FishaoCompanion.Infrastructure.Exchange.ReadJson(Path.Combine(AppContext.BaseDirectory,"seed.json")).Fish;
        foreach(var f in fish){double size=((f.MinCm??1)+(f.MaxCm??100))/2;string cm=size.ToString("0.##",System.Globalization.CultureInfo.InvariantCulture);
            var r=CatchRecognition.Parse(f.Name.ToUpperInvariant()+"I CAUGHT!\n"+cm+" cm",fish);Assert.True(r.Catch?.FishId==f.Id,$"Nom non reconnu : {f.Name}");}
    }
    [Theory][InlineData(0,0)][InlineData(32,-48)][InlineData(-32,48)]
    public void CreamPanelCanMoveWithinCapture(int ox,int oy){
        int width=1000,height=700;var pixels=new byte[width*height*4];
        for(int y=350-230+oy;y<=350+230+oy;y++)for(int x=500-330+ox;x<=500+330+ox;x++){
            if(y>350-190+oy&&y<350+190+oy&&x>500-290+ox&&x<500+290+ox)continue;
            int p=(y*width+x)*4;pixels[p]=190;pixels[p+1]=230;pixels[p+2]=245;pixels[p+3]=255;
        }
        Assert.True(ResultPanelVisual.IsPresent(pixels,width,height));
    }
    [Theory][InlineData("12 exp")][InlineData("240 exp")][InlineData("unreadable xp")][InlineData("")]
    public void LiveNameRecognitionIgnoresXpAndAllowsUnknownSize(string xp){
        var r=CatchRecognition.Parse("Common Nase CAUGHT!\n"+xp,Catalogue,allowUnknownSize:true,ignoreXp:true);
        Assert.Equal("1121",r.Catch!.FishId);Assert.Null(r.Catch.SizeCm);Assert.Null(r.Catch.Xp);Assert.True(new CaptureEventGate().Observe(r,true,1));
    }
    [Fact]public void LiveConflictingNamesRemainRejectedWithoutSize(){Assert.Null(CatchRecognition.Parse("Common Nase CAUGHT!\nCommon Dace CAUGHT!",Catalogue,true,true).Catch);}
    [Fact]public void LiveAmbiguousSizeStaysUnknown(){var r=CatchRecognition.Parse("Common Nase CAUGHT!\n11 cm\n17 cm",Catalogue,true,true);Assert.Null(r.Catch!.SizeCm);}
    [Fact]public void RestartWithNewlyReadableSizeDoesNotDuplicateUnknownSize(){var saved=CatchRecognition.Parse("Common Nase CAUGHT!",Catalogue,true,true).Catch!;var gate=new CaptureEventGate(saved.Signature);Assert.False(gate.Observe(Valid(),true,1));Assert.True(gate.IsRecorded(Valid().Catch!));}
    [Fact]public void LiveIdentityDependsOnNameAndPanelNotSizeOrXp(){
        var first=Valid();var other=first with{Catch=first.Catch! with{SizeCm=27,Xp=150}};var gate=new CaptureEventGate(nameOnly:true);
        Assert.True(gate.Observe(first,true,1));Assert.False(gate.Observe(other,true,1));Assert.True(gate.IsRecorded(other.Catch!));
        Assert.True(gate.Observe(other,true,2));Assert.False(gate.Observe(first,true,2));
    }
    [Fact]public void RestartDoesNotRecountSameSpeciesWhenSizeReadingChanges(){var gate=new CaptureEventGate(Valid().Catch!.Signature,nameOnly:true);var next=Valid() with{Catch=Valid().Catch! with{SizeCm=null,Xp=null}};Assert.False(gate.Observe(next,true,1));Assert.True(gate.IsRecorded(next.Catch!));}
}
