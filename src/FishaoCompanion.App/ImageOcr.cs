using System.IO;
using Windows.Graphics.Imaging;
using Windows.Media.Ocr;
using Windows.Storage;

namespace FishaoCompanion.App;
public static class ImageOcr
{
    public static async Task<string> Recognize(string path)
    {
        if(new System.IO.FileInfo(path).Length>25_000_000)throw new InvalidDataException("Image limitée à 25 Mo.");
        var engine=OcrEngine.TryCreateFromUserProfileLanguages()??throw new InvalidOperationException("Aucun moteur OCR Windows pour les langues installées. Installez une langue de reconnaissance dans les paramètres Windows.");
        var file=await StorageFile.GetFileFromPathAsync(System.IO.Path.GetFullPath(path));using var stream=await file.OpenReadAsync();var decoder=await BitmapDecoder.CreateAsync(stream);
        if(decoder.PixelWidth>OcrEngine.MaxImageDimension||decoder.PixelHeight>OcrEngine.MaxImageDimension)throw new InvalidDataException($"Image trop grande : maximum {OcrEngine.MaxImageDimension} pixels par dimension. Recadrez manuellement le panneau.");
        using var bitmap=await decoder.GetSoftwareBitmapAsync(BitmapPixelFormat.Bgra8,BitmapAlphaMode.Premultiplied);var result=await engine.RecognizeAsync(bitmap);return result.Text;
    }
}
