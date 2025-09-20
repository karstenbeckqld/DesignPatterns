// ReSharper disable ConvertToPrimaryConstructor
namespace DesignPatterns.DecoratorPattern;

public class EncryptedCloudStream : IStream
{
    private IStream _stream;

    public EncryptedCloudStream(IStream stream)
    {
        _stream = stream;
    }

    public void Write(string text)
    {
        var encrypted = Encrypt(text);
        _stream.Write(encrypted);
    }

    private static String Encrypt(String text)
    {
        return "!@#$(!@#$()*)(*!#$%(#$&^))";
    }
}