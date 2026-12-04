namespace FishaoCompanion.Core;

public sealed record CaptureFrameQuality(ResultPanelLayout? Layout,bool Clipped,int GoldPixels,int InkWidth,int InkHeight,int SharpEdges,double InkOccupancy)
{
    // Eligibility for study, not a promise that every catalogue name will OCR.
    public bool TextAvailable=>Layout is {} l&&!Clipped&&GoldPixels>=80*l.Scale*l.Scale&&InkWidth>=80*l.Scale&&InkHeight>=7*l.Scale&&SharpEdges>=30*l.Scale&&InkOccupancy is >.025 and <.7;
    public static CaptureFrameQuality Read(byte[] pixels,int width,int height,bool studyFaded=false)
    {
        var layout=ResultPanelVisual.LocateCaptureResult(pixels,width,height,studyFaded);
        if(layout is not {} p)return new(null,true,0,0,0,0,0);
        return ReadAt(pixels,width,height,p);
    }
    public static CaptureFrameQuality ReadAt(byte[] pixels,int width,int height,ResultPanelLayout p)
    {
        if(width<=0||height<=0||pixels.Length!=(long)width*height*4||p.Scale<=0||!double.IsFinite(p.Scale))return new(null,true,0,0,0,0,0);
        double s=p.Scale;int left=(int)(p.CenterX-370*s),right=(int)(p.CenterX+300*s),top=(int)(p.CenterY-242*s),bottom=(int)(p.CenterY-178*s);
        bool clipped=p.CenterX-335*s<0||p.CenterX+335*s>=width||p.CenterY-242*s<0||p.CenterY+242*s>=height||left<1||right>=width-1||top<1||bottom>=height-1;
        if(clipped)return new(p,true,0,0,0,0,0);
        int minX=right,maxX=left,minY=bottom,maxY=top,count=0,edges=0;
        int[] neighbours=[-4,4,-width*4,width*4];
        bool Gold(int x,int y){int i=(y*width+x)*4;return pixels[i+2]>=150&&pixels[i+1]>=100&&pixels[i]<=190&&pixels[i+2]-pixels[i+1]>=18&&pixels[i+1]-pixels[i]>=35;}
        for(int y=top;y<bottom;y++)for(int x=left;x<right;x++)if(Gold(x,y)){
            count++;minX=Math.Min(minX,x);maxX=Math.Max(maxX,x);minY=Math.Min(minY,y);maxY=Math.Max(maxY,y);
            int i=(y*width+x)*4,luminance=pixels[i]+pixels[i+1]+pixels[i+2];
            int contrast=0;foreach(int offset in neighbours)contrast=Math.Max(contrast,Math.Abs(luminance-pixels[i+offset]-pixels[i+offset+1]-pixels[i+offset+2]));
            if(contrast>=60)edges++;
        }
        int w=Math.Max(0,maxX-minX+1),h=Math.Max(0,maxY-minY+1);
        return new(p,false,count,w,h,edges,w*h==0?0:count/(double)(w*h));
    }
}
