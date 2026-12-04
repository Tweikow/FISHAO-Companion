using System.IO.Compression;
using FishaoCompanion.Core;
namespace FishaoCompanion.Infrastructure;

// Private durable inbox. A slow OCR or an unanswered name question never evicts another catch image.
public sealed class CatchCaptureInbox
{
    public string Root {get;}
    public CatchCaptureInbox(string root){Root=Path.GetFullPath(root);Directory.CreateDirectory(Root);}
    private string FileFor(string id){if(!Guid.TryParseExact(id,"N",out _))throw new ArgumentException("Identifiant de capture invalide.");return Path.Combine(Root,id+".fcp");}
    public void Save(CatchCaptureBatch batch,bool uncompressed=false)
    {
        if(batch.Frames.Length is <1 or >4)throw new ArgumentException("Une à quatre images attendues.");
        var path=FileFor(batch.Id);var temp=path+".tmp";
        using(var file=new FileStream(temp,FileMode.Create,FileAccess.Write,FileShare.None))
        using(var zipped=new DeflateStream(file,uncompressed?CompressionLevel.NoCompression:CompressionLevel.Fastest))
        using(var writer=new BinaryWriter(zipped)){
            writer.Write("FISHAO-CAPTURE-1");writer.Write(batch.ObservedUtc.UtcTicks);writer.Write(batch.ResumeSignature??"");writer.Write(batch.Frames.Length);
            foreach(var frame in batch.Frames){
                if(frame.Width<=0||frame.Height<=0||frame.Bgra.Length!=(long)frame.Width*frame.Height*4||frame.Bgra.Length>64_000_000)throw new ArgumentException("Image de capture invalide.");
                writer.Write(frame.Width);writer.Write(frame.Height);writer.Write(frame.ClientX);writer.Write(frame.ClientY);writer.Write(frame.ClientWidth);writer.Write(frame.ClientHeight);writer.Write(frame.Dpi);writer.Write(frame.Bgra.Length);writer.Write(frame.Bgra);
            }
        }
        File.Move(temp,path,true);
    }
    public CatchCaptureBatch Load(string id)
    {
        using var file=new FileStream(FileFor(id),FileMode.Open,FileAccess.Read,FileShare.ReadWrite|FileShare.Delete);
        using var zipped=new DeflateStream(file,CompressionMode.Decompress);using var reader=new BinaryReader(zipped);
        if(reader.ReadString()!="FISHAO-CAPTURE-1")throw new InvalidDataException("Capture locale inconnue.");
        var observed=new DateTimeOffset(reader.ReadInt64(),TimeSpan.Zero);var resume=reader.ReadString();int count=reader.ReadInt32();
        if(count is <1 or >4)throw new InvalidDataException("Nombre d’images invalide.");
        var frames=new CatchCaptureFrame[count];for(int i=0;i<count;i++){
            int width=reader.ReadInt32(),height=reader.ReadInt32(),x=reader.ReadInt32(),y=reader.ReadInt32(),cw=reader.ReadInt32(),ch=reader.ReadInt32();double dpi=reader.ReadDouble();int length=reader.ReadInt32();
            if(width<=0||height<=0||length<=0||length>64_000_000||length!=(long)width*height*4)throw new InvalidDataException("Image locale invalide.");
            var bytes=reader.ReadBytes(length);if(bytes.Length!=length)throw new EndOfStreamException("Capture locale tronquée.");frames[i]=new(bytes,width,height,x,y,cw,ch,dpi);
        }
        return new(id,observed,frames,string.IsNullOrEmpty(resume)?null:resume);
    }
    public string[] Pending()=>Directory.EnumerateFiles(Root,"*.fcp").OrderBy(File.GetCreationTimeUtc).Select(Path.GetFileNameWithoutExtension).Where(id=>Guid.TryParseExact(id,"N",out _)).Select(id=>id!).ToArray();
    public void Complete(string id)=>File.Delete(FileFor(id));
    // Quarantine a proven false positive without deleting its pixels or touching other work.
    public void RejectPanel(string id)
    {
        string source=FileFor(id),destination=Path.Combine(Root,"rejected-panels",id+".fcp");
        Directory.CreateDirectory(Path.GetDirectoryName(destination)!);
        File.Move(source,destination); // Never overwrite an earlier observation.
    }
}
