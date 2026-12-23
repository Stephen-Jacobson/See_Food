using Microsoft.ML.OnnxRuntime;
using Microsoft.ML.OnnxRuntime.Tensors;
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

        int side = Math.Min(photo.Width, photo.Height);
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
        
        for (int y = 0; y < 96; y++)
        {
            for (int x = 0; x < 96; x++)
            {
                SKColor colour = smalldog.GetPixel(x,y);
                int i = (y * 96 + x) * 3;
                decodeddog[i] = colour.Red;
                decodeddog[i+1] = colour.Green;
                decodeddog[i+2] = colour.Blue;
            }
        }

        return decodeddog;

    }

    public static bool AskHotdogExpert(Stream prospectivehotdogstream)
    {
        byte[] decodeddog = DecodeDogStream(prospectivehotdogstream);
        var tensor = new DenseTensor<byte>(decodeddog, new[] {1, 96, 96, 3});

        var input = NamedOnnxValue.CreateFromTensor("image". tensor);
        using var results = Session!.Run(new[] {input});
        var output = results.First(r => r.Name == "is_hotdog");
        return output.AsTensor<bool>()[0];
    }
}