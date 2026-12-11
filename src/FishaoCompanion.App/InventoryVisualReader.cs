using System.Runtime.InteropServices.WindowsRuntime;
using Windows.Graphics.Imaging;
using Windows.Media.Ocr;
using FishaoCompanion.Core;
using System.Text.RegularExpressions;

namespace FishaoCompanion.App;

internal sealed record InventoryWord(string Text,double X,double Y,double Width,double Height,string Source="Original");
internal sealed record InventoryScreen(int Page,int TotalPages,InventoryStack? Selected,int Slots,InventoryWord[] Words,string? Issue=null,string[]? Headers=null,string[]? Descriptions=null,int? Quantity=null,Variant Variant=Variant.Normal,InventoryIdentity? Identity=null,int? SelectedSlot=null);
internal sealed record InventoryLayout(double X,double Y,double Scale)
{
    public (int X,int Y) Card(int slot)=>((int)Math.Round(X+(-140+102*(slot%5))*Scale),(int)Math.Round(Y+(294+102*(slot/5))*Scale));
    public (int X,int Y) Arrow(bool next)=>((int)Math.Round(X+(next?308:201)*Scale),(int)Math.Round(Y+477*Scale));
}
internal static class InventoryVisualReader
{
    internal static string Diagnostics="";
    internal static string? DebugDirectory;
    internal static OcrEngine Engine()=>OcrEngine.TryCreateFromLanguage(new Windows.Globalization.Language("en-US"))??OcrEngine.TryCreateFromUserProfileLanguages()??throw new InvalidOperationException("Reconnaissance Windows indisponible.");
    internal static async Task<InventoryWord[]> Words(OcrEngine engine,CapturedPixels frame,bool thorough=false,InventoryWord[]? anchors=null)
    {
        using var bitmap=SoftwareBitmap.CreateCopyFromBuffer(frame.Bgra.AsBuffer(),BitmapPixelFormat.Bgra8,frame.Width,frame.Height,BitmapAlphaMode.Premultiplied);
        var result=anchors==null?await engine.RecognizeAsync(bitmap):null;
        Diagnostics="";var words=(anchors??result!.Lines.SelectMany(l=>l.Words).Select(w=>new InventoryWord(w.Text,w.BoundingRect.X,w.BoundingRect.Y,w.BoundingRect.Width,w.BoundingRect.Height)).ToArray()).ToList();
        var titleCandidates=words.Where(w=>Search.Normalize(w.Text)=="inventory"||w.Source=="VisualAnchor").ToArray();
        if(titleCandidates.Length>1)return words.ToArray(); // Ambiguous panel: Parse rejects and Read retries.
        var title=titleCandidates.SingleOrDefault();
        if(title==null&&frame.Width*2<=OcrEngine.MaxImageDimension&&frame.Height*2<=OcrEngine.MaxImageDimension){
            int enlargedWidth=frame.Width*2,enlargedHeight=frame.Height*2;var enlargedPixels=new byte[enlargedWidth*enlargedHeight*4];
            for(int row=0;row<enlargedHeight;row++)for(int col=0;col<enlargedWidth;col++)Buffer.BlockCopy(frame.Bgra,((row/2)*frame.Width+col/2)*4,enlargedPixels,(row*enlargedWidth+col)*4,4);
            using var enlargedFrame=SoftwareBitmap.CreateCopyFromBuffer(enlargedPixels.AsBuffer(),BitmapPixelFormat.Bgra8,enlargedWidth,enlargedHeight,BitmapAlphaMode.Premultiplied);
            var enlargedResult=await engine.RecognizeAsync(enlargedFrame);
            var enlargedAnchors=enlargedResult.Lines.SelectMany(l=>l.Words).Where(w=>Search.Normalize(w.Text)=="inventory").ToArray();
            if(enlargedAnchors.Length==1){var anchor=enlargedAnchors[0];title=new(anchor.Text,anchor.BoundingRect.X/2,anchor.BoundingRect.Y/2,anchor.BoundingRect.Width/2,anchor.BoundingRect.Height/2);words.Add(title);}
        }
        if(title==null){
            double unit=frame.Width/1000d;
            double MidX(InventoryWord w)=>w.X+w.Width/2;
            double MidY(InventoryWord w)=>w.Y+w.Height/2;
            var labels=new[]{("rods",112d),("bait",56d),("decoratio",-56d),("items",-112.5d),("looks",-168d)};
            var candidates=words.Where(w=>Search.Normalize(w.Text)=="fish"&&labels.Count(label=>words.Any(other=>Search.Normalize(other.Text).StartsWith(label.Item1,StringComparison.Ordinal)&&Math.Abs(MidX(other)-MidX(w))<25*unit&&Math.Abs(MidY(w)-MidY(other)-label.Item2*unit)<10*unit))>=2).ToArray();
            if(candidates.Length==1){
                var menu=candidates[0];double centerX=MidX(menu)+285*unit,centerY=MidY(menu)-179.5*unit;
                bool ColorAt(double dx,double dy,Func<byte,byte,byte,bool> predicate){int px=(int)(centerX+dx*unit),py=(int)(centerY+dy*unit);if(px<0||py<0||px>=frame.Width||py>=frame.Height)return false;int p=(py*frame.Width+px)*4;return predicate(frame.Bgra[p+2],frame.Bgra[p+1],frame.Bgra[p]);}
                if(ColorAt(-325,182,(r,g,b)=>r>220&&g>75&&g<190&&b<60)&&ColorAt(-75,-15,(r,g,b)=>r>130&&g>60&&g<190&&b<100)&&ColorAt(325,490,(r,g,b)=>r>220&&g>210&&b>170)){
                    // Geometry anchor, not an OCR claim: three sidebar labels and panel colors agree.
                    title=new("__panel_anchor",centerX-74*unit,centerY-11*unit,148*unit,22*unit,"VisualAnchor");words.Add(title);
                }
            }
        }
        if(title==null)return words.ToArray();
        double x=title.X+title.Width/2,y=title.Y+title.Height/2,scale=frame.Width/1000d;
        // Full-frame OCR can omit the active tab when the selected fish description changes.
        // Read only the observed sidebar region as a fallback; never fabricate the word Fish.
        bool HasFishTab()=>words.Any(w=>InventoryPanelReadPolicy.IsFishTabWord(Search.Normalize(w.Text),w.X,w.Y,w.Width,w.Height,x,y,scale));
        if(!HasFishTab()){
            words.AddRange(await ReadExtra(engine,frame,x,y,scale,-370,140,-200,220,"FishTabRaw",false));
            if(!HasFishTab())words.AddRange(await ReadExtra(engine,frame,x,y,scale,-370,140,-200,220,"FishTabContrast",true));
        }
        foreach(var (left,top,right,bottom,mode) in new[]{(-125,38,205,100,0),(235,55,320,98,1),(225,450,285,495,2)}){
            if(anchors!=null&&mode==2)continue;
            int cx=(int)(x+left*scale),cy=(int)(y+top*scale),cw=(int)((right-left)*scale),ch=(int)((bottom-top)*scale),factor=3;
            if(cx<0||cy<0||cx+cw>frame.Width||cy+ch>frame.Height)continue;
            const int pad=32,leftPad=240;int outWidth=cw*factor+leftPad+240,outHeight=ch*factor+pad*2;
            var pixels=Enumerable.Repeat((byte)255,outWidth*outHeight*4).ToArray();
            for(int iy=0;iy<ch*factor;iy++)for(int ix=0;ix<cw*factor;ix++){
                int source=((cy+iy/factor)*frame.Width+cx+ix/factor)*4;byte b=frame.Bgra[source],g=frame.Bgra[source+1],r=frame.Bgra[source+2];
                bool ink=mode switch{0=>r>=150&&g>=100&&b<=190&&r-g>=18&&g-b>=35,1=>r>220&&g>220&&b>210,_=>r<180&&g<160&&b<140};
                int p=((iy+pad)*outWidth+ix+leftPad)*4;pixels[p]=pixels[p+1]=pixels[p+2]=ink?(byte)0:(byte)255;pixels[p+3]=255;
            }
            // Windows' layout detector drops isolated short fields. A fixed label supplies context;
            // its pixels and words stay outside the measured source region and never supply digits.
            var inkPoints=Enumerable.Range(0,pixels.Length/4).Where(i=>pixels[i*4]==0).ToArray();
            if(inkPoints.Length>0){
                int minX=inkPoints.Min(i=>i%outWidth),maxX=inkPoints.Max(i=>i%outWidth),minY=inkPoints.Min(i=>i/outWidth),maxY=inkPoints.Max(i=>i/outWidth);
                System.Windows.Application.Current.Dispatcher.Invoke(()=>{
                    var visual=new System.Windows.Media.DrawingVisual();using(var dc=visual.RenderOpen()){
                        dc.DrawImage(System.Windows.Media.Imaging.BitmapSource.Create(outWidth,outHeight,96,96,System.Windows.Media.PixelFormats.Bgra32,null,pixels,outWidth*4),new System.Windows.Rect(0,0,outWidth,outHeight));
                        var label=new System.Windows.Media.FormattedText(mode==0?"Fish":mode==1?"Count":"Page",System.Globalization.CultureInfo.InvariantCulture,System.Windows.FlowDirection.LeftToRight,new System.Windows.Media.Typeface("Segoe UI"),Math.Max(24,(maxY-minY+1)*1.3),System.Windows.Media.Brushes.Black,1);
                        dc.DrawText(label,new System.Windows.Point(Math.Max(0,minX-label.Width-(mode>0?2:12)),minY-label.Baseline+(maxY-minY+1)));
                        if(mode>0){var suffix=new System.Windows.Media.FormattedText(mode==2?"pages":"fish",System.Globalization.CultureInfo.InvariantCulture,System.Windows.FlowDirection.LeftToRight,new System.Windows.Media.Typeface("Segoe UI"),Math.Max(24,(maxY-minY+1)*1.3),System.Windows.Media.Brushes.Black,1);dc.DrawText(suffix,new System.Windows.Point(maxX+3,minY-suffix.Baseline+(maxY-minY+1)));}
                    }
                    var rendered=new System.Windows.Media.Imaging.RenderTargetBitmap(outWidth,outHeight,96,96,System.Windows.Media.PixelFormats.Pbgra32);rendered.Render(visual);rendered.CopyPixels(pixels,outWidth*4,0);
                });
            }
            using var crop=SoftwareBitmap.CreateCopyFromBuffer(pixels.AsBuffer(),BitmapPixelFormat.Bgra8,outWidth,outHeight,BitmapAlphaMode.Premultiplied);
            if(DebugDirectory!=null){System.IO.Directory.CreateDirectory(DebugDirectory);var png=new System.Windows.Media.Imaging.PngBitmapEncoder();png.Frames.Add(System.Windows.Media.Imaging.BitmapFrame.Create(System.Windows.Media.Imaging.BitmapSource.Create(outWidth,outHeight,96,96,System.Windows.Media.PixelFormats.Bgra32,null,pixels,outWidth*4)));using var output=System.IO.File.Create(System.IO.Path.Combine(DebugDirectory,$"field-{mode}.png"));png.Save(output);}
            var enlarged=await engine.RecognizeAsync(crop);
            Diagnostics+=$"mode={mode}, crop={cx},{cy},{cw},{ch}, ink={Enumerable.Range(0,pixels.Length/4).Count(i=>pixels[i*4]==0)}, text={enlarged.Text}; ";
            if(mode!=0)words.RemoveAll(w=>w.X>=cx&&w.X+w.Width<=cx+cw&&w.Y>=cy&&w.Y+w.Height<=cy+ch);
            words.AddRange(enlarged.Lines.SelectMany(l=>l.Words).Where(w=>w.BoundingRect.X>=leftPad).Select(w=>new InventoryWord(w.Text,cx+(w.BoundingRect.X-leftPad)/factor,cy+(w.BoundingRect.Y-pad)/factor,w.BoundingRect.Width/factor,w.BoundingRect.Height/factor,"Enhanced")));
            if(mode==2){var page=Regex.Match(enlarged.Text,@"^Page\s*([\dIl]+)\s*of\s*([\dIl]+)\s*pages$",RegexOptions.IgnoreCase);if(page.Success){words.RemoveAll(w=>w.X>=cx&&w.X+w.Width<=cx+cw&&w.Y>=cy&&w.Y+w.Height<=cy+ch);string Digit(string raw)=>raw.Replace('I','1').Replace('l','1');words.Add(new($"{Digit(page.Groups[1].Value)} of {Digit(page.Groups[2].Value)}",cx,cy+5,cw,ch-10));}}
            if(mode==1){var quantity=Regex.Match(enlarged.Text,@"^Count\s*([\dIl]+)\s*fish$",RegexOptions.IgnoreCase);if(quantity.Success){words.RemoveAll(w=>w.X>=cx&&w.X+w.Width<=cx+cw&&w.Y>=cy&&w.Y+w.Height<=cy+ch);words.Add(new(quantity.Groups[1].Value.Replace('I','1').Replace('l','1'),cx,cy+5,cw,ch-10));}}
            if(mode==0){var header=Regex.Match(enlarged.Text,@"^Fish\s*(.+)$",RegexOptions.IgnoreCase|RegexOptions.Singleline);if(header.Success){words.RemoveAll(w=>w.Source=="Enhanced"&&w.X>=cx&&w.X+w.Width<=cx+cw&&w.Y>=cy&&w.Y+w.Height<=cy+ch);words.Add(new(header.Groups[1].Value.Trim(),cx+5,cy+5,cw-10,ch-10,"Enhanced"));}}
        }
        words.AddRange(await ReadExtra(engine,frame,x,y,scale,-125,38,205,100,"TitleRaw",false));
        if(thorough||anchors!=null){
            words.AddRange(await ReadExtra(engine,frame,x,y,scale,-125,38,205,100,"TitleOutline",true));
            words.AddRange(await ReadExtra(engine,frame,x,y,scale,-215,135,335,238,"DescriptionGray",true));
        }
        return words.ToArray();
    }
    internal static InventoryWord[] Anchors(InventoryScreen screen,InventoryLayout layout)=>screen.Words.Where(w=>
        Search.Normalize(w.Text)=="inventory"||w.Source=="VisualAnchor"||
        (Search.Normalize(w.Text)=="fish"&&w.X<layout.X-200*layout.Scale)||
        (w.X>=layout.X+225*layout.Scale&&w.Y>=layout.Y+450*layout.Scale)).ToArray();
    internal static bool SamePanel(CapturedPixels before,CapturedPixels after,InventoryLayout layout)
    {
        if(before.Width!=after.Width||before.Height!=after.Height||before.ClientX!=after.ClientX||before.ClientY!=after.ClientY||before.Window!=after.Window)return false;
        // Reuse structural OCR only while title, active tab and page counter pixels agree.
        foreach(var (left,top,right,bottom) in new[]{(-95,-18,95,20),(-355,155,-235,205),(225,450,290,495)})
        for(int y=(int)(layout.Y+top*layout.Scale);y<(int)(layout.Y+bottom*layout.Scale);y++)
        for(int x=(int)(layout.X+left*layout.Scale);x<(int)(layout.X+right*layout.Scale);x++){
            if(x<0||y<0||x>=after.Width||y>=after.Height)return false;
            int p=(y*after.Width+x)*4;
            for(int c=0;c<3;c++)if((before.Bgra[p+c]>>3)!=(after.Bgra[p+c]>>3))return false;
        }
        return true;
    }
    private static async Task<InventoryWord[]> ReadExtra(OcrEngine engine,CapturedPixels frame,double x,double y,double scale,int left,int top,int right,int bottom,string source,bool threshold)
    {
        int cx=(int)(x+left*scale),cy=(int)(y+top*scale),cw=(int)((right-left)*scale),ch=(int)((bottom-top)*scale),pad=24;
        int factor=Math.Min(3,((int)OcrEngine.MaxImageDimension-pad*2)/Math.Max(cw,ch));
        if(factor<1||cx<0||cy<0||cx+cw>frame.Width||cy+ch>frame.Height)return [];
        int width=cw*factor+pad*2,height=ch*factor+pad*2;var pixels=Enumerable.Repeat((byte)255,width*height*4).ToArray();
        for(int iy=0;iy<ch*factor;iy++)for(int ix=0;ix<cw*factor;ix++){
            int p=((cy+iy/factor)*frame.Width+cx+ix/factor)*4,q=((iy+pad)*width+ix+pad)*4;
            if(threshold){byte value=(frame.Bgra[p+2]*299+frame.Bgra[p+1]*587+frame.Bgra[p]*114)/1000<180?(byte)0:(byte)255;pixels[q]=pixels[q+1]=pixels[q+2]=value;}
            else Buffer.BlockCopy(frame.Bgra,p,pixels,q,4);
            pixels[q+3]=255;
        }
        using var bitmap=SoftwareBitmap.CreateCopyFromBuffer(pixels.AsBuffer(),BitmapPixelFormat.Bgra8,width,height,BitmapAlphaMode.Premultiplied);
        var result=await engine.RecognizeAsync(bitmap);
        return result.Lines.SelectMany(l=>l.Words).Select(w=>new InventoryWord(w.Text,cx+(w.BoundingRect.X-pad)/factor,cy+(w.BoundingRect.Y-pad)/factor,w.BoundingRect.Width/factor,w.BoundingRect.Height/factor,source)).ToArray();
    }
    internal static (InventoryScreen Screen,InventoryLayout Layout) Parse(CapturedPixels frame,InventoryWord[] words,Fish[] fish)
    {
        var titles=words.Where(w=>Search.Normalize(w.Text)=="inventory"||(w.Source=="VisualAnchor"&&w.Text=="__panel_anchor")).ToArray();
        if(titles.Length!=1)throw new InvalidOperationException("Ouvrez l’inventaire du jeu, onglet Fish, puis laissez-le visible.");
        var title=titles[0];double scale=frame.Width/1000d;
        var layout=new InventoryLayout(title.X+title.Width/2,title.Y+title.Height/2,scale);
        double x=layout.X,y=layout.Y;
        bool Near(InventoryWord w,double left,double top,double right,double bottom)=>w.X>=x+left*scale&&w.X+w.Width<=x+right*scale&&w.Y>=y+top*scale&&w.Y+w.Height<=y+bottom*scale;
        bool Pixel(double rx,double ry,Func<byte,byte,byte,bool> test){int px=(int)(x+rx*scale),py=(int)(y+ry*scale);if(px<0||py<0||px>=frame.Width||py>=frame.Height)return false;int p=(py*frame.Width+px)*4;return test(frame.Bgra[p+2],frame.Bgra[p+1],frame.Bgra[p]);}
        // Both the Fish tab and pale inventory panel must match the observed client layout.
        if(!words.Any(w=>InventoryPanelReadPolicy.IsFishTabWord(Search.Normalize(w.Text),w.X,w.Y,w.Width,w.Height,x,y,scale)))
            throw new InvalidOperationException("Onglet Fish : libellé OCR absent dans la zone attendue. Aucun changement effectué.");
        if(!Pixel(-325,182,(r,g,b)=>r>220&&g>75&&g<190&&b<60))
            throw new InvalidOperationException("Onglet Fish : couleur orange de sélection non confirmée. Aucun changement effectué.");
        if(!Pixel(325,490,(r,g,b)=>r>220&&g>210&&b>170))
            throw new InvalidOperationException("Inventaire : fond clair du panneau non confirmé. Aucun changement effectué.");
        string footer=string.Join(" ",words.Where(w=>Near(w,225,450,290,500)).OrderBy(w=>w.X).Select(w=>w.Text));
        var pageMatch=Regex.Match(footer,@"^\s*(\d+)\s*(?:of|/)\s*(\d+)\s*$",RegexOptions.IgnoreCase);
        if(!pageMatch.Success||!int.TryParse(pageMatch.Groups[1].Value,out int page)||!int.TryParse(pageMatch.Groups[2].Value,out int total)||page<1||page>total||total>100)
            throw new InvalidOperationException("Numéro de page illisible. L’inventaire actuel est conservé.");
        var occupied=new bool[10];
        for(int i=0;i<10;i++){
            var point=layout.Card(i);int matches=0;
            foreach(var (dx,dy) in new[]{(-28,-28),(28,-28),(-28,28),(28,28)}){
                int px=point.X+(int)(dx*scale),py=point.Y+(int)(dy*scale);
                if(px<0||py<0||px>=frame.Width||py>=frame.Height)throw new InvalidOperationException("L’inventaire dépasse la région lisible.");
                int p=(py*frame.Width+px)*4;if(frame.Bgra[p]>205&&frame.Bgra[p+1]>218&&frame.Bgra[p+2]>225)matches++;
            }
            occupied[i]=matches>=3;
        }
        int slots=occupied.TakeWhile(v=>v).Count();
        if(slots==0||occupied.Skip(slots).Any(v=>v)||(page<total&&slots!=10))throw new InvalidOperationException("Grille vide ou incomplète : aucune remise à zéro automatique sans lecture vérifiée.");
        var headers=words.Where(w=>Near(w,-128,36,205,120)).GroupBy(w=>w.Source).Select(g=>string.Join(" ",g.Select(w=>w.Text))).ToArray();
        var titlesWithoutAnnotations=headers.Select(InventoryRecognition.WithoutParentheticalAnnotations).ToArray();
        bool shiny=titlesWithoutAnnotations.Any(h=>Regex.IsMatch(h,@"\bshiny\b",RegexOptions.IgnoreCase));
        var names=titlesWithoutAnnotations.Select(h=>Regex.Replace(h,@"\bshiny\b","",RegexOptions.IgnoreCase).Trim()).ToArray();
        var descriptions=words.Where(w=>Near(w,-215,135,335,238)&&w.Source is "Original" or "DescriptionGray").GroupBy(w=>w.Source).Select(g=>string.Join(" ",g.Select(w=>w.Text))).ToArray();
        var identity=InventoryRecognition.Analyze(names,descriptions,fish);var found=identity.Fish;
        string quantity=string.Join("",words.Where(w=>Near(w,230,40,330,110)).OrderBy(w=>w.X).Select(w=>w.Text));
        InventoryStack? selected=found!=null&&int.TryParse(quantity,out int count)&&count is >0 and <=100000?new(found.Id,shiny?Variant.Shiny:Variant.Normal,count):null;
        var highlighted=new List<int>();
        for(int slot=0;slot<slots;slot++){
            var point=layout.Card(slot);int orange=0;
            foreach(var (dx,dy) in new[]{(-41,-28),(41,-28),(-28,-41),(28,-41),(-41,0),(41,0),(0,-41),(0,41)}){
                int px=point.X+(int)(dx*scale),py=point.Y+(int)(dy*scale);if(px<0||py<0||px>=frame.Width||py>=frame.Height)continue;
                int p=(py*frame.Width+px)*4;if(frame.Bgra[p+2]>210&&frame.Bgra[p+1] is >100 and <215&&frame.Bgra[p]<140)orange++;
            }
            if(orange>=2)highlighted.Add(slot);
        }
        return(new(page,total,selected,slots,words,selected==null?$"{identity.Evidence} Nom lu : {string.Join(" / ",headers)} · quantité : {quantity}":null,names,descriptions,int.TryParse(quantity,out int amount)&&amount is >0 and <=100000?amount:null,shiny?Variant.Shiny:Variant.Normal,identity,highlighted.Count==1?highlighted[0]:null),layout);
    }
}
