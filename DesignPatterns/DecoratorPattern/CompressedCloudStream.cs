namespace DesignPatterns.DecoratorPattern;

public class CompressedCloudStream : IStream
{
    private IStream _stream;

    public CompressedCloudStream(IStream stream)
    {
        _stream = stream;
    }

    public void Write(string text)
    {
        var compressed = Compress(text);
        _stream.Write(compressed);
    }

    private static String Compress(String text)
    {
        return text.Substring(0, 5);
    }
}