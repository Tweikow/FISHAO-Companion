using System.Runtime.InteropServices.WindowsRuntime;
using System.Text.RegularExpressions;
using FishaoCompanion.Core;
using Windows.Graphics.Imaging;
using Windows.Media.Ocr;

namespace FishaoCompanion.App;

internal static class LevelVisualReader
{
    internal static string Diagnostics="";
    internal static string? DebugPath;
    internal static async Task<LevelObservation?> Read(OcrEngine engine,CapturedPixels frame)
    {
        using var original=SoftwareBitmap.CreateCopyFromBuffer(frame.Bgra.AsBuffer(),BitmapPixelFormat.Bgra8,frame.Width,frame.Height,BitmapAlphaMode.Premultiplied);
        var originalResult=await engine.RecognizeAsync(original);
        // The level badge is at the right of the top HUD. Enlarge that strip so the percentage
        // and the small digits inside the star survive Windows OCR layout detection.
        int sourceWidth=Math.Min(frame.Width,1300),start=frame.Width-sourceWidth,scale=Math.Max(1,Math.Min(3,(int)OcrEngine.MaxImageDimension/sourceWidth));
        int expandedWidth=sourceWidth*scale,expandedHeight=frame.Height*scale;
        var enlarged=new byte[expandedWidth*expandedHeight*4];
        for(int iy=0;iy<expandedHeight;iy++)for(int ix=0;ix<expandedWidth;ix++)
            Buffer.BlockCopy(frame.Bgra,((iy/scale)*frame.Width+start+ix/scale)*4,enlarged,(iy*expandedWidth+ix)*4,4);
        frame=new(enlarged,expandedWidth,expandedHeight);
        using var bitmap=SoftwareBitmap.CreateCopyFromBuffer(frame.Bgra.AsBuffer(),BitmapPixelFormat.Bgra8,frame.Width,frame.Height,BitmapAlphaMode.Premultiplied);
        var result=await engine.RecognizeAsync(bitmap);Diagnostics=$"raw={originalResult.Text}; enlarged={result.Text}";
        string PercentText(string value)=>Regex.Replace(value,@"(?<=\d)[0oO]\s*/\s*[0oO]$","%");
        (int Percent,Windows.Foundation.Rect Box)[] Percentages(OcrResult reading,double offset,double factor){
            var found=new List<(int,Windows.Foundation.Rect)>();
            foreach(var line in reading.Lines)for(int i=0;i<line.Words.Count;i++){
                var word=line.Words[i];string normalized=PercentText(word.Text);if(!normalized.Contains('%'))continue;
                string text=(i>0?line.Words[i-1].Text+" ":"")+normalized;
                var match=Regex.Match(text,@"(?<!\d)(\d{1,3})\s*%$");if(!match.Success||!int.TryParse(match.Groups[1].Value,out int value)||value>100)continue;
                var box=normalized.Trim()=="%"&&i>0?line.Words[i-1].BoundingRect:word.BoundingRect;
                found.Add((value,new((box.X-offset)*factor,box.Y*factor,box.Width*factor,box.Height*factor)));
            }
            return found.ToArray();
        }
        var percentages=Percentages(result,0,1);if(percentages.Length==0)percentages=Percentages(originalResult,start,scale);
        if(percentages.Length!=1)return null;int percent=percentages[0].Percent;var percentWord=percentages[0].Box;
        var words=result.Lines.SelectMany(l=>l.Words).Select(w=>(w.Text,Box:w.BoundingRect)).ToArray();
        bool IsCandidate((string Text,Windows.Foundation.Rect Box) word)=>Regex.IsMatch(word.Text,@"^\d{1,4}$")&&
            word.Box.Right<percentWord.X&&percentWord.X-word.Box.Right<percentWord.Height*4&&Math.Abs(word.Box.Y-percentWord.Y)<percentWord.Height*.8;
        var candidates=words.Where(IsCandidate).ToArray();
        if(candidates.Length==0)candidates=originalResult.Lines.SelectMany(l=>l.Words).Select(w=>(w.Text,Box:new Windows.Foundation.Rect((w.BoundingRect.X-start)*scale,w.BoundingRect.Y*scale,w.BoundingRect.Width*scale,w.BoundingRect.Height*scale))).Where(IsCandidate).ToArray();
        if(candidates.Length!=1)return null;
        var word=candidates[0];if(!int.TryParse(word.Text,out int level)||level<1)return null;
        var box=word.Box;
        int x=Math.Max(0,(int)box.X-2),y=Math.Max(0,(int)box.Y-2),w=Math.Min(frame.Width-x,(int)Math.Ceiling(box.Width)+4),h=Math.Min(frame.Height-y,(int)Math.Ceiling(box.Height)+4);
        int gold=0,total=0;
        for(int iy=Math.Max(0,y-h/2);iy<Math.Min(frame.Height,y+h+h/2);iy++)for(int ix=Math.Max(0,x-w/2);ix<Math.Min(frame.Width,x+w+w/2);ix++){
            int k=(iy*frame.Width+ix)*4;int r=frame.Bgra[k+2],g=frame.Bgra[k+1],b=frame.Bgra[k];total++;if(r>180&&g>110&&b<140&&r-g>10)gold++;
        }
        if(gold<total*.12)return null;
        var originalCandidates=originalResult.Lines.SelectMany(l=>l.Words).Select(w=>(w.Text,Box:new Windows.Foundation.Rect((w.BoundingRect.X-start)*scale,w.BoundingRect.Y*scale,w.BoundingRect.Width*scale,w.BoundingRect.Height*scale))).Where(IsCandidate).ToArray();
        if(originalCandidates.Length==1&&int.TryParse(originalCandidates[0].Text,out int originalLevel)&&originalLevel==level&&words.Count(w=>IsCandidate(w)&&w.Text==word.Text)==1){
            Diagnostics+=$" | badge={level}; gold={gold}/{total}; original/enlarged agree";
            return new(level,percent,DateTimeOffset.UtcNow);
        }
        const int factor=2,pad=24;int left=Math.Max(200,h*6),width=left+w*factor+32,height=h*factor+pad*2;
        var pixels=Enumerable.Repeat((byte)255,width*height*4).ToArray();
        for(int iy=0;iy<h*factor;iy++)for(int ix=0;ix<w*factor;ix++){
            int source=((y+iy/factor)*frame.Width+x+ix/factor)*4,target=((iy+pad)*width+ix+left)*4;
            bool ink=frame.Bgra[source+2]<165&&frame.Bgra[source+1]<150&&frame.Bgra[source]<140;
            pixels[target]=pixels[target+1]=pixels[target+2]=ink?(byte)0:(byte)255;
        }
        System.Windows.Application.Current.Dispatcher.Invoke(()=>{
            var visual=new System.Windows.Media.DrawingVisual();using(var dc=visual.RenderOpen()){
                dc.DrawImage(System.Windows.Media.Imaging.BitmapSource.Create(width,height,96,96,System.Windows.Media.PixelFormats.Bgra32,null,pixels,width*4),new System.Windows.Rect(0,0,width,height));
                var label=new System.Windows.Media.FormattedText("Level",System.Globalization.CultureInfo.InvariantCulture,System.Windows.FlowDirection.LeftToRight,new System.Windows.Media.Typeface("Segoe UI"),h*1.6,System.Windows.Media.Brushes.Black,1);
                dc.DrawText(label,new System.Windows.Point(Math.Max(0,left-label.Width-14),pad+h*factor-label.Baseline-5));
            }
            var render=new System.Windows.Media.Imaging.RenderTargetBitmap(width,height,96,96,System.Windows.Media.PixelFormats.Pbgra32);render.Render(visual);render.CopyPixels(pixels,width*4,0);
        });
        using var enhanced=SoftwareBitmap.CreateCopyFromBuffer(pixels.AsBuffer(),BitmapPixelFormat.Bgra8,width,height,BitmapAlphaMode.Premultiplied);
        if(DebugPath!=null){var encoder=new System.Windows.Media.Imaging.PngBitmapEncoder();encoder.Frames.Add(System.Windows.Media.Imaging.BitmapFrame.Create(System.Windows.Media.Imaging.BitmapSource.Create(width,height,96,96,System.Windows.Media.PixelFormats.Bgra32,null,pixels,width*4)));using var output=System.IO.File.Create(DebugPath);encoder.Save(output);}
        var verified=await engine.RecognizeAsync(enhanced);
        var digits=verified.Lines.SelectMany(l=>l.Words).Where(w=>w.BoundingRect.X>=left&&Regex.IsMatch(w.Text,@"^\d{1,4}$")).Select(w=>int.Parse(w.Text)).ToArray();
        Diagnostics+=$" | badge={word.Text}; gold={gold}/{total}; enhanced={verified.Text}";
        return digits.Length==1&&digits[0]==level?new(level,percent,DateTimeOffset.UtcNow):null;
    }
}
