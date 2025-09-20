using System.Runtime.InteropServices.JavaScript;

namespace DesignPatterns.FactoryPattern2;

public interface IPayment
{
    void Pay(Double amount);
}