namespace DesignPatterns.DecoratorPattern;

public class CloudStream : IStream
{
    public void Write(string text)
    {
        Console.WriteLine("Storing " + text);
    }
}