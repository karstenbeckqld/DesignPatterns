namespace DesignPatterns.FactoryPattern2;

public class PaymentFactory
{
    public static IPayment Create(PaymentMethod paymentMethod)
    {
        switch (paymentMethod)
        {
            case PaymentMethod.CreditCard:
                return new CreditCardPayment();
            case PaymentMethod.PayPal:
                return new PayPalPayment();
            case PaymentMethod.GooglePay:
                return new GooglePayPayment();
            case PaymentMethod.ApplePay:
                return new ApplePayPayment();
            default:
                throw new NotSupportedException($"{paymentMethod} is currently not supported");
        }
    }
}