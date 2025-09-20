namespace DesignPatterns.BuilderPattern;

public class HouseBuilder
{
    private int _stories = 0;
    private string _doorType = "";
    private string _roofType = "";

    public HouseBuilder SetStories(int stories)
    {
        _stories = stories;
        return this;
    }

    public HouseBuilder SetDoorType(string doorType)
    {
        _doorType = doorType;
        return this;
    }

    public HouseBuilder SetRoofType(string roofType)
    {
        _roofType = roofType;
        return this;
    }


    public int GetStories()
    {
        return _stories;
    }

    public string GetDoorType()
    {
        return _doorType;
    }

    public string GetRoofType()
    {
        return _roofType;
    }

    public House Build()
    {
        return new House(this);
    }
}