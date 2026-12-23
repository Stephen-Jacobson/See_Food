using Microsoft.ML.OnnxRuntime;

public static class Model
{
    public static InferenceSession? Session {get; private set;}
    public static void SetModel(string path)
    {
        Session?.Dispose();
        Session = new InferenceSession(path);
    }
}