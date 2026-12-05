using System.Runtime.InteropServices.WindowsRuntime;
using System.Text.RegularExpressions;
using FishaoCompanion.Core;
using Windows.Graphics.Imaging;
using Windows.Media.Ocr;

namespace FishaoCompanion.App;

internal static class ManualSaleVisualReader
{
    internal static async Task<JohnSaleScreen> Read(OcrEngine engine,CapturedPixels frame,Fish[] fish,Action<string,SaleWord[][]>? diagnostic=null)
    {
        int factor=Math.Min(2,(int)OcrEngine.MaxImageDimension/Math.Max(frame.Width,frame.Height));
        if(factor<1)return new(JohnScreenKind.Uncertain,[]);
        async Task<SaleWord[][]> Pass(int mode)
        {
            int width=frame.Width*factor,height=frame.Height*factor;var pixels=new byte[width*height*4];
            for(int y=0;y<height;y++)for(int x=0;x<width;x++){
                int p=((y/factor)*frame.Width+x/factor)*4,q=(y*width+x)*4;
                byte b=frame.Bgra[p],g=frame.Bgra[p+1],r=frame.Bgra[p+2];
                if(mode>0){byte v=(mode==1?r>=110&&g>=75&&r-g>=15&&g-b>=25:r<180&&g<160&&b<140)?(byte)0:(byte)255;pixels[q]=pixels[q+1]=pixels[q+2]=v;}
                else Buffer.BlockCopy(frame.Bgra,p,pixels,q,4);
                pixels[q+3]=255;
            }
            using var bitmap=SoftwareBitmap.CreateCopyFromBuffer(pixels.AsBuffer(),BitmapPixelFormat.Bgra8,width,height,BitmapAlphaMode.Premultiplied);
            var result=await engine.RecognizeAsync(bitmap);
            var words=result.Lines.Select(l=>l.Words.Select(w=>new SaleWord(w.Text,w.BoundingRect.X/factor,w.BoundingRect.Y/factor,w.BoundingRect.Width/factor,w.BoundingRect.Height/factor)).ToArray()).ToArray();
            diagnostic?.Invoke(mode==0?"Raw":mode==1?"Gold":"Dark",words);
            return words;
        }
        string Text(SaleWord[] l)=>string.Join(" ",l.Select(w=>w.Text));
        var raw=await Pass(0);
        SaleWord[][]? gold=null;
        var headers=raw.Where(l=>JohnSaleVisual.IsHeader(Text(l))).ToArray();
        if(headers.Length==0){gold=await Pass(1);headers=gold.Where(l=>JohnSaleVisual.IsHeader(Text(l))).ToArray();}
        if(headers.Length==0)return new(JohnScreenKind.Other,[]);
        var body=raw.Where(l=>!JohnSaleVisual.IsHeader(Text(l))).Append(headers[0]).ToList();
        var screen=JohnSaleVisual.Parse(body,fish);
        if(screen.Kind==JohnScreenKind.Success)return screen;
        if(screen.Kind==JohnScreenKind.Quantity&&screen.Input is {} box){
            int? number=await ReadNumber(engine,frame,box,false,diagnostic);
            // A whole-frame digit, if present, must agree with the dedicated input crop.
            if(screen.Quantity!=null&&screen.Quantity!=number)number=null;
            return screen with{Quantity=number};
        }
        var dark=await Pass(2);
        var darkScreen=JohnSaleVisual.Parse(dark.Where(l=>!JohnSaleVisual.IsHeader(Text(l))).Append(headers[0]).ToArray(),fish);
        // A contrast pass can recover a success/quantity popup. Do not silently
        // convert it back to a list just because the RGB pass was inconclusive.
        if(darkScreen.Kind==JohnScreenKind.Success)return darkScreen;
        if(darkScreen.Kind==JohnScreenKind.Quantity&&darkScreen.Input is {} darkInput){
            int? number=await ReadNumber(engine,frame,darkInput,false,diagnostic);
            return darkScreen with{Quantity=darkScreen.Quantity!=null&&darkScreen.Quantity!=number?null:number};
        }
        // Dedicated contrast for the fixed Sell label. Never borrow numeric data from another row.
        var buttons=new List<SaleVisualButton>();
        foreach(var button in JohnSaleButtons.Find(frame.Bgra,frame.Width,frame.Height)){
            var crop=new SaleBox(button.X+button.Width*.12,button.Y+button.Height*.12,button.Width*.43,button.Height*.76);
            int? price=await ReadNumber(engine,frame,crop,true,diagnostic);
            buttons.Add(new(button,price));
        }
        var normal=JohnSaleVisual.Parse(body,fish,buttons);
        var contrast=JohnSaleVisual.Parse(dark.Where(l=>!JohnSaleVisual.IsHeader(Text(l))).Append(headers[0]).ToArray(),fish,buttons);
        // The gold pass used to supply only the header, discarding the names it
        // recovered. Reuse it; acquire it lazily if a button still has no row.
        if(gold==null&&buttons.Any(b=>!normal.Rows.Concat(contrast.Rows).Any(r=>r.Sell==b.Box)))gold=await Pass(1);
        var goldScreen=gold==null?new JohnSaleScreen(JohnScreenKind.Uncertain,[]):JohnSaleVisual.Parse(gold.Where(l=>!JohnSaleVisual.IsHeader(Text(l))).Append(headers[0]).ToArray(),fish,buttons);
        if(goldScreen.Kind==JohnScreenKind.Success)return goldScreen;
        // An unresolved success popup must retain its text and must not become a background list.
        if(screen.ConfirmationText!=null)return screen;
        if(darkScreen.ConfirmationText!=null)return darkScreen;
        if(goldScreen.ConfirmationText!=null)return goldScreen;
        var rows=normal.Rows.Concat(contrast.Rows).Concat(goldScreen.Rows).GroupBy(r=>r.Sell).Where(g=>g.Select(r=>(r.FishId,r.Variant,r.Owned)).Distinct().Count()==1).Select(g=>g.First() with{UnitPrice=g.Where(r=>r.UnitPrice!=null).Select(r=>r.UnitPrice).Distinct().Count()==1?g.First(r=>r.UnitPrice!=null).UnitPrice:null}).ToArray();
        return normal with{Rows=rows,Kind=rows.Length>0?JohnScreenKind.List:JohnScreenKind.Uncertain};
    }

    internal static async Task<int?> ReadNumber(OcrEngine engine,CapturedPixels frame,SaleBox region,bool white,Action<string,SaleWord[][]>? diagnostic=null)
    {
        int x=(int)region.X,y=(int)region.Y,w=(int)region.Width,h=(int)region.Height;
        if(x<0||y<0||w<1||h<1||x+w>frame.Width||y+h>frame.Height)return null;
        int factor=Math.Min(4,((int)OcrEngine.MaxImageDimension-300)/Math.Max(w,h));if(factor<1)return null;
        const int pad=30;int width=w*factor,height=h*factor;var pixels=Enumerable.Repeat((byte)255,width*height*4).ToArray();
        bool clipped=false;int minX=width,maxX=0,minY=height,maxY=0;
        for(int iy=0;iy<h*factor;iy++)for(int ix=0;ix<w*factor;ix++){
            int p=((y+iy/factor)*frame.Width+x+ix/factor)*4,q=(iy*width+ix)*4;
            byte b=frame.Bgra[p],g=frame.Bgra[p+1],r=frame.Bgra[p+2];
            bool ink=white?r>225&&g>220&&b>180:r<180&&g<160&&b<140;
            byte v=ink?(byte)0:(byte)255;pixels[q]=pixels[q+1]=pixels[q+2]=v;
        }
        if(!white)SaleNumericInk.RemoveCarets(pixels,width,height,factor);
        for(int iy=0;iy<height;iy++)for(int ix=0;ix<width;ix++)if(pixels[(iy*width+ix)*4]==0){
            if(ix<factor||ix>=(w-1)*factor||iy<factor||iy>=(h-1)*factor)clipped=true;
            minX=Math.Min(minX,ix);maxX=Math.Max(maxX,ix);minY=Math.Min(minY,iy);maxY=Math.Max(maxY,iy);
        }
        if(clipped||minX>maxX||minY>maxY)return null;
        int inkWidth=maxX-minX+1,inkHeight=maxY-minY+1,left=0,outputWidth=0,outputHeight=inkHeight+pad*2;byte[] output=[];
        // Fixed context helps Windows OCR read isolated digits; no label supplies a digit.
        System.Windows.Application.Current.Dispatcher.Invoke(()=>{
            System.Windows.Media.FormattedText Label(string text)=>new(text,System.Globalization.CultureInfo.InvariantCulture,System.Windows.FlowDirection.LeftToRight,new System.Windows.Media.Typeface("Segoe UI"),inkHeight*1.25,System.Windows.Media.Brushes.Black,1);
            var prefix=Label("Count");var suffix=Label("fish");left=(int)Math.Ceiling(prefix.Width)+pad*2;outputWidth=left+inkWidth+(int)Math.Ceiling(suffix.Width)+pad*3;
            var visual=new System.Windows.Media.DrawingVisual();using(var dc=visual.RenderOpen()){
                dc.DrawRectangle(System.Windows.Media.Brushes.White,null,new System.Windows.Rect(0,0,outputWidth,outputHeight));
                var source=System.Windows.Media.Imaging.BitmapSource.Create(width,height,96,96,System.Windows.Media.PixelFormats.Bgra32,null,pixels,width*4);
                dc.DrawImage(new System.Windows.Media.Imaging.CroppedBitmap(source,new System.Windows.Int32Rect(minX,minY,inkWidth,inkHeight)),new System.Windows.Rect(left,pad,inkWidth,inkHeight));
                dc.DrawText(prefix,new System.Windows.Point(pad,pad+inkHeight-prefix.Baseline));
                dc.DrawText(suffix,new System.Windows.Point(left+inkWidth+pad,pad+inkHeight-suffix.Baseline));
            }
            output=new byte[outputWidth*outputHeight*4];var rendered=new System.Windows.Media.Imaging.RenderTargetBitmap(outputWidth,outputHeight,96,96,System.Windows.Media.PixelFormats.Pbgra32);rendered.Render(visual);rendered.CopyPixels(output,outputWidth*4,0);
        });
        if(outputWidth>OcrEngine.MaxImageDimension||outputHeight>OcrEngine.MaxImageDimension)return null;
        using var bitmap=SoftwareBitmap.CreateCopyFromBuffer(output.AsBuffer(),BitmapPixelFormat.Bgra8,outputWidth,outputHeight,BitmapAlphaMode.Premultiplied);
        var result=await engine.RecognizeAsync(bitmap);var words=result.Lines.Select(l=>l.Words.Select(v=>new SaleWord(v.Text,v.BoundingRect.X,v.BoundingRect.Y,v.BoundingRect.Width,v.BoundingRect.Height)).ToArray()).ToArray();diagnostic?.Invoke(white?"PriceCrop":"QuantityCrop",words);
        // OCR boxes can extend beyond the narrow ink of a '1'. Require the complete
        // contextual reading instead; the fixed labels contain no numeric information.
        return JohnSaleVisual.ContextNumber(result.Text);
    }
}
