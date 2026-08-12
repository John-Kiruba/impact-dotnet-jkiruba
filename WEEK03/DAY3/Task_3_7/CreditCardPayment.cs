namespace Task_3_7;

public class CreditCardPayment : IPaymentStrategy
{
    private readonly string _cardNumber;

    public CreditCardPayment(string cardNumber)
    {
        _cardNumber = cardNumber;
    }

    public void Pay(decimal amount)
    {
        var last4 = _cardNumber.Length >= 4 ? _cardNumber[^4..] : _cardNumber;
        Console.WriteLine($"[CreditCard] Charged {amount:C} to card ending in {last4}.");
    }
}
