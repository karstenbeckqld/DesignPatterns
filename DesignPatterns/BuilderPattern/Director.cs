namespace DesignPatterns.BuilderPattern;

public class Director(HouseBuilder houseBuilder)
{
    public House BuildOneStoryHouse()
    {
        return houseBuilder.SetStories(1).SetDoorType("single").SetRoofType("pointy").Build();
    }
    
    public House BuildTwoStoryHouse()
    {
        return houseBuilder.SetStories(2).SetDoorType("double").SetRoofType("flat").Build();
    }
}