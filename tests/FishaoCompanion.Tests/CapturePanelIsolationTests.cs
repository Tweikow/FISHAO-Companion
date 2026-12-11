using FishaoCompanion.Core;
using Xunit;
namespace FishaoCompanion.Tests;
public sealed class CapturePanelIsolationTests
{
    [Theory]
    [InlineData("A",true)]
    [InlineData("B",false)]
    [InlineData("C",false)]
    public void OnlyCapturePanelIsRecognized(string name,bool expected)
    {
        using var file=System.IO.File.OpenRead(System.IO.Path.Combine(AppContext.BaseDirectory,"Fixtures","Escaped173",name+".bgra.gz"));
        using var gzip=new System.IO.Compression.GZipStream(file,System.IO.Compression.CompressionMode.Decompress);
        using var reader=new System.IO.BinaryReader(gzip);
        int width=reader.ReadInt32(),height=reader.ReadInt32();
        var pixels=reader.ReadBytes(checked(width*height*4));
        // The supplied screenshots are tightly cropped. The capture classifier
        // expects a 1000 x 700 reference region, not a crop of the dialog itself.
        const int frameWidth=1000,frameHeight=700;
        var frame=new byte[frameWidth*frameHeight*4];
        int left=(frameWidth-width)/2,top=(frameHeight-height)/2;
        Assert.True(left>=0&&top>=0);
        for(int y=0;y<height;y++)
            Buffer.BlockCopy(pixels,y*width*4,frame,((top+y)*frameWidth+left)*4,width*4);
        Assert.Equal(expected,ResultPanelVisual.IsCaptureResult(frame,frameWidth,frameHeight));
    }
}
