using System.Globalization;
using System.IO;
using System.Windows;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using FishaoCompanion.Core;

namespace FishaoCompanion.App;

public partial class App
{
    private sealed record SaleNumericResult(bool Success,string Engine,object[] Results);
    // Generated fixtures, never edited user captures. Exercise the real Windows OCR engine.
    private async Task<SaleNumericResult> ManualSaleNumericChecks(string output)
    {
        var engine=InventoryVisualReader.Engine();var results=new List<object>();bool success=true;
        foreach(var (value,caret,white,expected) in new (string,bool,bool,int?)[]{("1",false,false,1),("1",true,false,1),("7",true,false,7),("12",false,false,12),("6",false,true,6),("14",false,true,14),("-1",false,false,null),("I",false,false,null)}){
            const int width=248,height=62;var visual=new DrawingVisual();
            using(var dc=visual.RenderOpen()){
                dc.DrawRectangle(new SolidColorBrush(white?Color.FromRgb(255,173,0):Color.FromRgb(253,236,177)),null,new Rect(0,0,width,height));
                var text=new FormattedText(value,CultureInfo.InvariantCulture,FlowDirection.LeftToRight,new Typeface(new FontFamily("Segoe UI"),FontStyles.Normal,FontWeights.Bold,FontStretches.Normal),34,white?Brushes.White:new SolidColorBrush(Color.FromRgb(119,82,49)),1);
                dc.DrawText(text,new Point(9,8));
                if(caret)dc.DrawRectangle(Brushes.Black,null,new Rect(13+text.Width,9,1,39));
            }
            var bitmap=new RenderTargetBitmap(width,height,96,96,PixelFormats.Pbgra32);bitmap.Render(visual);var pixels=new byte[width*height*4];bitmap.CopyPixels(pixels,width*4,0);
            var passes=new List<object>();int? actual=await ManualSaleVisualReader.ReadNumber(engine,new(pixels,width,height),new(0,0,width,height),white,(pass,words)=>passes.Add(new{Pass=pass,Words=words}));
            results.Add(new{Value=value,Caret=caret,White=white,Expected=expected,Actual=actual,Passed=actual==expected,Passes=passes});
            success&=actual==expected;
            if(actual!=expected){var png=new PngBitmapEncoder();png.Frames.Add(BitmapFrame.Create(bitmap));using var file=File.Create(Path.Combine(output,$"sale-number-{results.Count}.png"));png.Save(file);}
        }
        return new(success,engine.RecognizerLanguage.LanguageTag,results.ToArray());
    }
}
