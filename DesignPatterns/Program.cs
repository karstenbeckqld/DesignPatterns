using DesignPatterns.BuilderPattern;
using DesignPatterns.DecoratorPattern;
using DesignPatterns.FacadePattern;
using DesignPatterns.FactoryPattern;
using DesignPatterns.FactoryPattern2;
using DesignPatterns.SingletonPattern;

namespace DesignPatterns;

public class Program
{
    public static void Main(string[] args)
    {
        var order = OrderBuilder.Create()
            .SetOrderNumber(10)
            .SetOrderCreatedOn(DateTime.Now)
            .SetShippingAddress(b => b
                .SetStreet("street")
                .SetCity("city")
                .SetCountry("country")
                .SetState("state")
            )
            .Build();

        Console.WriteLine(order.ToString());

        // Builder Pattern
        // Director director = new Director(new HouseBuilder());
        // var house = director.BuildTwoStoryHouse();
        // house.GetSpecs();

        // For Factory Pattern 2
        // IPayment payment = PaymentFactory.Create(PaymentMethod.ApplePay);
        // payment.Pay(1000);

        // For Decorator Pattern
        //StoreCreditCard(new EncryptedCloudStream(new CloudStream()));

        // For Singleton Pattern
        // ConfigManager manager = ConfigManager.GetInstance();
        // manager.Set("name", "Karsten");
        //
        // ConfigManager other = ConfigManager.GetInstance();
        // Console.WriteLine(other.Get("name"));

        // For Factory Pattern 1
        // new ProductsController().ListProducts();

        // Facade Pattern
        // var service = new NotificationService();
        // service.Send("Hello World!", "target");
    }

    // private static void StoreCreditCard(IStream stream)
    // {
    //     stream.Write("1234-1234-1234-1234");
    // }
}