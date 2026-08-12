namespace Task_3_7;

public class NetBankingPayment : IPaymentStrategy
{
    private readonly string _bankName;

    public NetBankingPayment(string bankName)
    {
        _bankName = bankName;
    }

    public void Pay(decimal amount)
    {
        Console.WriteLine($"[NetBanking] Paid {amount:C} via {_bankName} net banking.");
    }
}
