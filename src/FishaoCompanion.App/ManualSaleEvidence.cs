using System.IO;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace FishaoCompanion.App;

internal static class ManualSaleEvidence
{
    // Private, bounded archive for unresolved gestures only. No deletion/eviction,
    // no acquisition changes, and an unavailable archive never validates a sale.
    internal static string? Save(string? directory,string id,CapturedPixels? frame)
    {
        if(directory==null||frame==null||frame.Width<1||frame.Height<1||frame.Bgra.Length!=(long)frame.Width*frame.Height*4||
            !System.Text.RegularExpressions.Regex.IsMatch(id,@"^[a-f0-9]{32}(?:-success)?$"))return null;
        try{
            Directory.CreateDirectory(directory);string path=Path.Combine(directory,id+".png");
            if(File.Exists(path))return path;
            var files=new DirectoryInfo(directory).EnumerateFiles().ToArray();
            if(files.Length>=128||files.Sum(f=>f.Length)+frame.Bgra.Length>64L*1024*1024)return null;
            var source=BitmapSource.Create(frame.Width,frame.Height,96,96,PixelFormats.Bgra32,null,frame.Bgra,frame.Width*4);
            var encoder=new PngBitmapEncoder();encoder.Frames.Add(BitmapFrame.Create(source));
            string staging=path+".pending";
            using(var stream=new FileStream(staging,FileMode.CreateNew,FileAccess.Write,FileShare.None))encoder.Save(stream);
            File.Move(staging,path);return path;
        }catch(IOException){return null;}catch(UnauthorizedAccessException){return null;}
    }
}
