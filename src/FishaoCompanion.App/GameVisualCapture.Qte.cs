using System.Runtime.InteropServices;
using FishaoCompanion.Core;

namespace FishaoCompanion.App;

internal static partial class GameVisualCapture
{
    // Single-owner synchronous surface: pixels are valid until the next Read.
    // Existing result/HUD readers retain their independent capture paths.
    internal sealed class QteCapture:IDisposable
    {
        private nint destination,bitmap,old,pixels;
        private byte[] data=[];
        private int width,height;
        internal CapturedPixels? Read(nint window,FishingQteRegion? region)
        {
            if(!IsForegroundGame(window)||ClientGeometry(window) is not {} geometry)return null;
            int x=region?.X??0,y=region?.Y??0,w=region?.Width??geometry.Width,h=region?.Height??geometry.Height;
            if(w<110||h<65||w>6000||h>4000||x<0||y<0||x+w>geometry.Width||y+h>geometry.Height)return null;
            nint source=GetDC(window);if(source==0)throw new InvalidOperationException("Capture QTE indisponible.");
            try{
                if(w!=width||h!=height){
                    Dispose();destination=CreateCompatibleDC(source);
                    var info=new BitmapInfo{Header=new BitmapHeader{Size=(uint)Marshal.SizeOf<BitmapHeader>(),Width=w,Height=-h,Planes=1,BitCount=32}};
                    bitmap=CreateDIBSection(destination,ref info,0,out pixels,0,0);
                    if(destination==0||bitmap==0){Dispose();throw new InvalidOperationException("Allocation de la capture QTE impossible.");}
                    old=SelectObject(destination,bitmap);width=w;height=h;data=new byte[checked(w*h*4)];
                }
                long acquired=System.Diagnostics.Stopwatch.GetTimestamp();
                if(!BitBlt(destination,0,0,w,h,source,x,y,0x00CC0020))throw new InvalidOperationException("Capture QTE indisponible.");
                if(!IsForegroundGame(window)||ClientGeometry(window)!=geometry)return null;
                Marshal.Copy(pixels,data,0,data.Length);
                return new(data,w,h,x,y,window,geometry.Width,geometry.Height,geometry.Dpi,acquired);
            }finally{ReleaseDC(window,source);}
        }
        public void Dispose()
        {
            if(old!=0)SelectObject(destination,old);
            if(bitmap!=0)DeleteObject(bitmap);
            if(destination!=0)DeleteDC(destination);
            destination=bitmap=old=pixels=0;width=height=0;data=[];
        }
    }
}
