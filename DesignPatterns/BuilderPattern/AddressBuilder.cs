namespace DesignPatterns.BuilderPattern;

public class AddressBuilder
{
    private string? _street;
    private string? _city;
    private string? _state;
    private string? _zip;
    private string? _country;

    private AddressBuilder()
    {
    }

    public static AddressBuilder Create() => new();

    public AddressBuilder SetStreet(string street)
    {
        _street = street;
        return this;
    }

    public AddressBuilder SetCity(string city)
    {
        _city = city;
        return this;
    }

    public AddressBuilder SetState(string state)
    {
        _state = state;
        return this;
    }

    public AddressBuilder SetZip(string zip)
    {
        _zip = zip;
        return this;
    }

    public AddressBuilder SetCountry(string country)
    {
        _country = country;
        return this;
    }

    public Address Build()
    {
        return new Address
        {
            Street = _street ?? "N/A",
            City = _city ?? "N/A",
            State = _state  ?? "N/A",
            Zip = _zip  ?? "N/A",
            Country = _country  ?? "N/A"
        };
    }
}