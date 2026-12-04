using FishaoCompanion.Core;
using Xunit;
using System.Diagnostics;
using System.Text.Json;

namespace FishaoCompanion.Tests;

public class FishingQteVisualTests
{
    [Fact]public void RegionReplayPreservesDetectionAcrossMovementScaleAndFastReversals()
    {
        var fullTimes=new List<double>();var regionTimes=new List<double>();int frames=0;
        foreach(double scale in new[]{.75,1d,1.25,2d})foreach(double green in new[]{.04,.1,.33}){
            FishingQteRegion? region=null;
            foreach(double pointer in new[]{.1,.3,.49,.8,.93,.6,.51,.22}){
                var source=Panel(green,pointer);int pw=(int)(219*scale),ph=(int)(121*scale),w=3440,h=1392;
                int ox=130+(frames%3)*400,oy=80+(frames%2)*200;var full=new byte[w*h*4];
                for(int y=0;y<ph;y++)for(int x=0;x<pw;x++)Buffer.BlockCopy(source,((int)(y/scale)*219+(int)(x/scale))*4,full,((y+oy)*w+x+ox)*4,4);
                long start=Stopwatch.GetTimestamp();var expected=FishingQteVisual.Read(full,w,h);fullTimes.Add(Stopwatch.GetElapsedTime(start).TotalMilliseconds);
                Assert.NotNull(expected);
                // A moved panel requires fresh full discovery, just like the host.
                region=FishingQteRegion.Around(expected,w,h);var r=region.Value;
                var cropped=new byte[r.Width*r.Height*4];for(int y=0;y<r.Height;y++)Buffer.BlockCopy(full,((y+r.Y)*w+r.X)*4,cropped,y*r.Width*4,r.Width*4);
                start=Stopwatch.GetTimestamp();var actual=FishingQteVisual.Read(cropped,r.Width,r.Height);regionTimes.Add(Stopwatch.GetElapsedTime(start).TotalMilliseconds);
                Assert.NotNull(actual);actual=actual with{X=actual.X+r.X,Y=actual.Y+r.Y};
                Assert.InRange(Math.Abs(actual.Position-expected.Position),0,.015);Assert.InRange(Math.Abs(actual.GreenLeft-expected.GreenLeft),0,.015);
                Assert.InRange(Math.Abs(actual.Y-expected.Y),0,3);frames++;
                // Missing pointer within an old ROI must fail, never reuse the last reading.
                Array.Clear(cropped);Assert.Null(FishingQteVisual.Read(cropped,r.Width,r.Height));
            }
        }
        string? path=Environment.GetEnvironmentVariable("FISHAO_QTE_REPLAY_REPORT");
        if(path!=null)File.WriteAllText(path,JsonSerializer.Serialize(new{Frames=frames,FullAnalysisMs=fullTimes,RegionAnalysisMs=regionTimes,NativeCaptureMeasured=false,RealInput=false},new JsonSerializerOptions{WriteIndented=true}));
        Assert.Equal(96,frames);
    }
    [Theory][InlineData(0,0)][InlineData(3200,1200)]
    public void RegionStaysInsideClientBounds(int x,int y)
    {
        var r=FishingQteRegion.Around(new(.5,x,y,188),3440,1392);
        Assert.InRange(r.X,0,3440-r.Width);Assert.InRange(r.Y,0,1392-r.Height);
    }
    [Theory][InlineData(130,70)][InlineData(131,71)]
    public void RepeatedRegionTrackingCannotInventMotionFromPixelGridPhase(int ox,int oy)
    {
        const int w=600,h=350;var source=Panel(.04,.5);var full=new byte[w*h*4];
        for(int y=0;y<121;y++)Buffer.BlockCopy(source,y*219*4,full,((y+oy)*w+ox)*4,219*4);
        var original=FishingQteVisual.Read(full,w,h);Assert.NotNull(original);var current=original;
        for(int frame=0;frame<20;frame++){
            var r=FishingQteRegion.Around(current,w,h);var cropped=new byte[r.Width*r.Height*4];
            for(int y=0;y<r.Height;y++)Buffer.BlockCopy(full,((y+r.Y)*w+r.X)*4,cropped,y*r.Width*4,r.Width*4);
            var found=FishingQteVisual.Read(cropped,r.Width,r.Height);Assert.NotNull(found);
            current=found with{X=found.X+r.X,Y=found.Y+r.Y};Assert.Equal(original,current);
        }
    }
    [Theory][InlineData(90,90,90)][InlineData(255,190,40)][InlineData(80,140,210)]
    public void PressedAndHoveredDirectionButtonsDoNotHideTheQte(byte r,byte g,byte b)
    {
        var pixels=Panel(.1,.5);for(int y=60;y<89;y++)for(int x=10;x<35;x++)foreach(int px in new[]{x,x+170}){int i=(y*219+px)*4;pixels[i]=b;pixels[i+1]=g;pixels[i+2]=r;}
        Assert.NotNull(FishingQteVisual.Read(pixels,219,121));
    }
    // Code-generated panel, no game sprites or private screenshots in the repository.
    private static byte[] Panel(double greenWidth,double pointer)
    {
        const int w=219,h=121;var p=new byte[w*h*4];
        void Paint(int x,int y,int r,int g,int b){int i=(y*w+x)*4;p[i]=(byte)b;p[i+1]=(byte)g;p[i+2]=(byte)r;p[i+3]=255;}
        for(int y=0;y<h;y++)for(int x=0;x<w;x++)Paint(x,y,241,234,187);
        for(int y=34;y<=46;y++)for(int x=14;x<=200;x++){
            double distance=Math.Abs((x-14)/187d-.5),edge=greenWidth/2;
            double ramp=Math.Clamp((distance-edge)/Math.Max(.01,.5-edge),0,1);
            int r=distance<=edge?20:255,g=distance<=edge?255:(int)(255*(1-ramp));Paint(x,y,r,g,0);
        }
        for(int y=60;y<89;y++)for(int x=10;x<35;x++){Paint(x,y,240,240,240);Paint(x+170,y,240,240,240);}
        for(int y=100;y<=110;y++)for(int x=80;x<=171;x++)Paint(x,y,80,100,120);
        int cx=14+(int)(pointer*187);
        for(int y=30;y<=35;y++)for(int x=cx-2;x<=cx+2;x++)Paint(x,y,10,90,200);
        for(int y=45;y<=50;y++)for(int x=cx-2;x<=cx+2;x++)Paint(x,y,10,90,200);
        return p;
    }
    [Theory]
    [InlineData(.04,.1)][InlineData(.04,.5)][InlineData(.04,.9)]
    [InlineData(.1,.1)][InlineData(.1,.5)][InlineData(.1,.9)]
    [InlineData(.33,.1)][InlineData(.33,.5)][InlineData(.33,.9)]
    public void DifficultyAndPointerPositionAreIndependent(double green,double position)
    {
        var r=FishingQteVisual.Read(Panel(green,position),219,121);Assert.NotNull(r);
        Assert.InRange(Math.Abs(r.Position-position),0,.02);Assert.InRange(r.GreenRight-r.GreenLeft,green-.02,green+.02);
    }
    [Theory][InlineData(.75)][InlineData(1.25)][InlineData(2)]
    public void NarrowGaugeSurvivesDpiScaleAndWindowMovement(double scale)
    {
        var source=Panel(.04,.1);int w=(int)(219*scale),h=(int)(121*scale),fw=w+220,fh=h+150;var pixels=new byte[fw*fh*4];
        for(int y=0;y<h;y++)for(int x=0;x<w;x++)Buffer.BlockCopy(source,((int)(y/scale)*219+(int)(x/scale))*4,pixels,((y+70)*fw+x+130)*4,4);
        var r=FishingQteVisual.Read(pixels,fw,fh);Assert.NotNull(r);Assert.InRange(r.Position,.08,.12);Assert.InRange(r.GreenRight-r.GreenLeft,.015,.07);
    }
    [Fact]public void ControlsMustBePresentInAdditionToTheGauge()
    {
        var pixels=Panel(.1,.5);for(int y=56;y<121;y++)for(int x=0;x<219;x++){int i=(y*219+x)*4;pixels[i]=187;pixels[i+1]=234;pixels[i+2]=241;}
        Assert.Null(FishingQteVisual.Read(pixels,219,121));
    }
    [Fact]public void TwoCompletePanelsAreAmbiguous()
    {
        var panel=Panel(.33,.5);var p=new byte[600*300*4];
        for(int y=0;y<121;y++){Buffer.BlockCopy(panel,y*219*4,p,((y+20)*600+20)*4,219*4);Buffer.BlockCopy(panel,y*219*4,p,((y+150)*600+310)*4,219*4);}
        Assert.Null(FishingQteVisual.Read(p,600,300));
    }
    [Fact]public void MissingPointerCannotGenerateACommand()
    {
        var panel=Panel(.1,.5);for(int y=0;y<121;y++)for(int x=0;x<219;x++){int i=(y*219+x)*4;if(panel[i]>150&&panel[i+2]<100){panel[i]=0;panel[i+1]=255;}}
        Assert.Null(FishingQteVisual.Read(panel,219,121));
    }
}
