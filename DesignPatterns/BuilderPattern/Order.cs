namespace DesignPatterns.BuilderPattern;

public class Order
{
    public int Number { get; init; }
    public DateTime CreatedOn { get; init; }
    public Address? ShippingAddress { get; init; }

    public void PrintOrder()
    {
        Console.WriteLine($"Order number {Number} was created on {CreatedOn}");
    }

    public override string ToString()
    {
        return $"Order with number {Number} was created on {CreatedOn}, and has shipping address {ShippingAddress}";
    }
}