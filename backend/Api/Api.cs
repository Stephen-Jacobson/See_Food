using Microsoft.ML.OnnxRuntime;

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
    }

    public static bool AskHotdogExpert(Stream prospectivehotdogstream)
    {
        
    }
}