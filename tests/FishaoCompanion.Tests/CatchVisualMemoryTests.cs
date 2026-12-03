using FishaoCompanion.Core;
using Xunit;
namespace FishaoCompanion.Tests;
public class CatchVisualMemoryTests
{
    private static Fish[] Fish=[new("a","Fish A",1,1,100,[],[],"source"),new("b","Fish B",1,1,100,[],[],"source")];
    private static CatchVisualKey Key(string title="A"){var h=new double[64];h[0]=1;return new(new string(title[0],64),h);}
    [Fact]public void RememberedChoiceResolvesAfterJsonRoundTrip(){var memory=CatchVisualMemory.Remember([],Key(),"a",Variant.Normal,DateTimeOffset.UtcNow);var stored=System.Text.Json.JsonSerializer.Serialize(memory);var loaded=System.Text.Json.JsonSerializer.Deserialize<CatchVisualConfirmation[]>(stored)!;Assert.Equal("a",CatchVisualMemory.Resolve(loaded,Key(),Variant.Normal,Fish)!.Id);}
    [Fact]public void OtherTitleDoesNotUseAnOcrAlias(){var memory=CatchVisualMemory.Remember([],Key(),"a",Variant.Normal,DateTimeOffset.UtcNow);Assert.Null(CatchVisualMemory.Match(memory,Key("B")));}
    [Fact]public void AnotherPortraitWithSameTitleCannotMatch(){var memory=CatchVisualMemory.Remember([],Key(),"a",Variant.Normal,DateTimeOffset.UtcNow);var changed=Key();changed.Portrait[0]=0;changed.Portrait[1]=1;Assert.Null(CatchVisualMemory.Match(memory,changed));}
    [Fact]public void VariantChosenByUserIsRemembered(){var memory=CatchVisualMemory.Remember([],Key(),"a",Variant.Shiny,DateTimeOffset.UtcNow);Assert.Equal(Variant.Shiny,CatchVisualMemory.Match(memory,Key())!.Variant);Assert.Null(CatchVisualMemory.Resolve(memory,Key(),Variant.Normal,Fish));}
    [Fact]public void ConflictingChoicesDoNotGuess(){CatchVisualConfirmation[] memory=[new("a",Variant.Normal,Key(),DateTimeOffset.UtcNow),new("b",Variant.Normal,Key(),DateTimeOffset.UtcNow)];Assert.Null(CatchVisualMemory.Match(memory,Key()));}
    [Fact]public void ExplicitCorrectionReplacesPreviousChoice(){var memory=CatchVisualMemory.Remember([],Key(),"a",Variant.Normal,DateTimeOffset.UtcNow);memory=CatchVisualMemory.Remember(memory,Key(),"b",Variant.Normal,DateTimeOffset.UtcNow);Assert.Single(memory);Assert.Equal("b",CatchVisualMemory.Match(memory,Key())!.FishId);}
    [Fact]public void BlankOrMalformedFramesCannotBeMemorized(){Assert.Null(CatchVisualMemory.From([],1000,700,new(830,130,16)));Assert.Null(CatchVisualMemory.From(new byte[1000*700*4],1000,700,new(830,130,16)));}
    [Fact]public void PixelsExcludeSizeXpAndMovingBlueBackground(){
        int w=1000,h=700;var pixels=new byte[w*h*4];
        void Paint(byte[] p,int x,int y,byte r,byte g,byte b){int i=(y*w+x)*4;p[i]=b;p[i+1]=g;p[i+2]=r;p[i+3]=255;}
        for(int y=0;y<h;y++)for(int x=0;x<w;x++)Paint(pixels,x,y,10,140,220);
        for(int y=140;y<160;y++)for(int x=300;x<650;x++)if((x/5)%2==0)Paint(pixels,x,y,250,190,20);
        for(int y=250;y<300;y++)for(int x=480;x<580;x++)Paint(pixels,x,y,180,120,40);
        var first=CatchVisualMemory.From(pixels,w,h,new(830,130,16));Assert.NotNull(first);
        var changed=(byte[])pixels.Clone();for(int y=500;y<650;y++)for(int x=200;x<900;x++)Paint(changed,x,y,250,190,20);
        for(int y=210;y<430;y++)for(int x=230;x<760;x++){int i=(y*w+x)*4;if(changed[i]>changed[i+2])Paint(changed,x,y,5,160,230);}
        var second=CatchVisualMemory.From(changed,w,h,new(830,130,16));Assert.NotNull(second);Assert.Equal(first.Title,second.Title);
        var memory=CatchVisualMemory.Remember([],first,"a",Variant.Normal,DateTimeOffset.UtcNow);Assert.Equal("a",CatchVisualMemory.Match(memory,second)!.FishId);
    }
}
