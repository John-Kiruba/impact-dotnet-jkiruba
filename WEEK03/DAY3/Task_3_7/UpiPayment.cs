namespace Task_3_7;

public class UpiPayment : IPaymentStrategy
{
    private readonly string _upiId;

    public UpiPayment(string upiId)
    {
        _upiId = upiId;
    }

    public void Pay(decimal amount)
    {
        Console.WriteLine($"[UPI] Paid {amount:C} via UPI ID {_upiId}.");
    }
}
