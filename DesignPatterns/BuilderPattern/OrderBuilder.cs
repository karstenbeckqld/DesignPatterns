namespace DesignPatterns.BuilderPattern;

public class OrderBuilder
{
    private int _number;
    private DateTime _createdOn;
    private readonly AddressBuilder _addressBuilder = AddressBuilder.Create();

    private OrderBuilder()
    {
    }

    public static OrderBuilder Create() => new();

    public OrderBuilder SetOrderNumber(int number)
    {
        _number = number;
        return this;
    }

    public OrderBuilder SetOrderCreatedOn(DateTime createdOn)
    {
        _createdOn = createdOn;
        return this;
    }

    public OrderBuilder SetShippingAddress(Action<AddressBuilder> builder)
    {
        builder(_addressBuilder);
        return this;
    }

    public Order Build()
    {
        return new Order
        {
            Number = _number,
            CreatedOn = _createdOn,
            ShippingAddress = _addressBuilder.Build(),
        };
    }
}