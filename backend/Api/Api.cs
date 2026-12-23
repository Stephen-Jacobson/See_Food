using System.Runtime.ConstrainedExecution;
using Microsoft.ML.OnnxRuntime;
using SkiaSharp;

public static class Model
{
    public static InferenceSession? Session {get; private set;}
    public static void SetModel(string path)
    {
        Session?.Dispose();
        Session = new InferenceSession(path);
    }

    public static byte[] DecodeDogStream(Stream prospectivehotdogstream)
    {
        using SKBitmap? photo = SKBitmap.Decode(prospectivehotdogstream);
        if (photo is null)
        {
            throw new ArgumentException("Not a valid image");
        }

        int size = Math.Min(photo.Width, photo.Height);
        int left = (photo.Width - side) / 2;
        int top = (photo.Height - side) / 2;

        //crop to square of smallest width or height
        using var croppeddog = new SKBitmap();
        photo.ExtractSubset(croppeddog, SKRectI.Create(left, top, side, side));

        //resize to 96 by 96
        using SKBitmap smalldog = croppeddog.Resize(
            new SKImageInfo(96, 96),
            new SKSamplingOptions(SKFilterMode.Linear, SKMipmapMode.Linear));

        byte[] decodeddog = new byte[96 * 96 * 3];
        // TODO: fill decoded dog with pixels from smalldog
        return decodeddog;

    }

    public static bool AskHotdogExpert(Stream prospectivehotdogstream)
    {
        
    }
}