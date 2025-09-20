namespace DesignPatterns.BuilderPattern;

public class House(HouseBuilder builder)
{
    private readonly int _stories = builder.GetStories();
    private readonly string _doorType = builder.GetDoorType();
    private readonly string _roofType = builder.GetRoofType();

    public void GetSpecs()
    {
        Console.WriteLine($"Stories: {_stories}, Door: {_doorType}, Roof: {_roofType}");
    }
}