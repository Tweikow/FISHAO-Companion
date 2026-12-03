using FishaoCompanion.Core;
using Xunit;

namespace FishaoCompanion.Tests;
public class CatchCloseVisualTests
{
    private static byte[] Frame(int width,int height){
        var pixels=new byte[width*height*4];
        for(int y=height/2-230;y<=height/2+230;y++)for(int x=width/2-330;x<=width/2+330;x++){
            if(y>height/2-190&&y<height/2+190&&x>width/2-290&&x<width/2+290)continue;
            Paint(pixels,width,x,y,true);
        }
        return pixels;
    }
    private static void Paint(byte[] pixels,int width,int x,int y,bool cream){int i=(y*width+x)*4;pixels[i]=(byte)(cream?190:55);pixels[i+1]=(byte)(cream?230:85);pixels[i+2]=(byte)(cream?245:115);pixels[i+3]=255;}
    private static void Badge(byte[] pixels,int width,int x,int y,int radius,bool cross=true){
        for(int dy=-radius;dy<=radius;dy++)for(int dx=-radius;dx<=radius;dx++){
            bool border=Math.Max(Math.Abs(dx),Math.Abs(dy))>=radius-1;
            bool stroke=cross&&Math.Abs(dx)<=radius*.45&&Math.Abs(dy)<=radius*.45&&Math.Abs(Math.Abs(dx)-Math.Abs(dy))<=1.5;
            Paint(pixels,width,x+dx,y+dy,!border&&!stroke);
        }
    }
    [Theory][InlineData(1000,700,822,134,12)][InlineData(1000,700,838,182,16)][InlineData(1250,875,1035,176,20)][InlineData(1500,1050,1240,260,24)]
    public void FindsBadgeAtDifferentPositionsAndScales(int width,int height,int x,int y,int radius){
        var pixels=Frame(width,height);
        // Scale the cream panel backdrop for the existing detector on larger captures.
        if(width!=1000){var original=Frame(1000,700);for(int row=0;row<height;row++)for(int col=0;col<width;col++)Array.Copy(original,((row*700/height)*1000+col*1000/width)*4,pixels,(row*width+col)*4,4);}
        Badge(pixels,width,x,y,radius);var result=CatchCloseVisual.Locate(pixels,width,height);
        Assert.NotNull(result);Assert.InRange(result.Value.X,x-2,x+2);Assert.InRange(result.Value.Y,y-2,y+2);
    }
    [Fact]public void CreamPanelWithoutCrossCannotBeClicked(){var pixels=Frame(1000,700);Badge(pixels,1000,830,130,16,false);Assert.Null(CatchCloseVisual.Locate(pixels,1000,700));}
    [Fact]public void CrossWithoutResultPanelCannotBeClicked(){var pixels=new byte[1000*700*4];Badge(pixels,1000,830,130,16);Assert.Null(CatchCloseVisual.Locate(pixels,1000,700));}
    [Fact]public void TwoSeparateBadgesAreAmbiguous(){var pixels=Frame(1000,700);Badge(pixels,1000,830,130,16);Badge(pixels,1000,730,130,16);Assert.Null(CatchCloseVisual.Locate(pixels,1000,700));}
    [Fact]public void MalformedFramesAreRejected(){Assert.Null(CatchCloseVisual.Locate([],1000,700));Assert.Null(CatchCloseVisual.Locate([],0,0));}
    [Fact]public void HeaderComparisonIgnoresXpAndAnimatedFish(){
        var a=Frame(1000,700);Badge(a,1000,830,130,16);var b=(byte[])a.Clone();
        for(int y=200;y<570;y++)for(int x=250;x<800;x++)Paint(b,1000,x,y,false);
        Assert.True(CatchCloseVisual.SameHeader(a,1000,700,new(830,130,16),b,1000,700,new(830,130,16)));
    }
    [Fact]public void ChangedTitleCannotCloseTheNextFish(){
        var a=Frame(1000,700);Badge(a,1000,830,130,16);var b=(byte[])a.Clone();
        for(int y=136;y<160;y++)for(int x=350;x<730;x++)Paint(b,1000,x,y,false);
        Assert.False(CatchCloseVisual.SameHeader(a,1000,700,new(830,130,16),b,1000,700,new(830,130,16)));
    }
    [Fact]public void EvenASmallNameChangeInvalidatesTheSavedTitle(){
        var a=Frame(1000,700);Badge(a,1000,830,130,16);var b=(byte[])a.Clone();
        for(int y=140;y<154;y++)for(int x=550;x<562;x++)Paint(b,1000,x,y,false);
        Assert.False(CatchCloseVisual.SameHeader(a,1000,700,new(830,130,16),b,1000,700,new(830,130,16)));
    }
    [Theory][InlineData(-2,-1,14)][InlineData(2,1,15)][InlineData(0,2,16)]
    public void SameTitleSurvivesBadgeCenterAndHitRadiusJitter(int ox,int oy,int radius){
        var a=Frame(1000,700);Badge(a,1000,830,130,16);
        for(int y=137;y<158;y++)for(int x=380;x<700;x++)if(x%13<5)Paint(a,1000,x,y,false);
        Assert.True(CatchCloseVisual.SameHeader(a,1000,700,new(830,130,14),a,1000,700,new(830+ox,130+oy,radius)));
    }
}
