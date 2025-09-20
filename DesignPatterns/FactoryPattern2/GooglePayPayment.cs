namespace DesignPatterns.FactoryPattern2;

public class GooglePayPayment : IPayment
{
    public void Pay(double amount)
    {
        Console.WriteLine($"Successfully paid ${amount} to merchant using Google Pay");
    }
}