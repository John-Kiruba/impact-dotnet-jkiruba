public class BankAccount
{
    private decimal balance;
    private readonly List<string> history = new List<string>();

    public BankAccount(decimal openingBalance)
    {
        balance = openingBalance;
        history.Add($"Account opened with balance {balance}");
    }

    public void Deposit(decimal amount)
    {
        if (amount <= 0)
        {
            history.Add($"Rejected deposit of {amount}");
            Console.WriteLine("Deposit amount must be positive");
            return;
        }

        balance += amount;
        history.Add($"Deposited {amount}, new balance {balance}");
    }

    public void Withdraw(decimal amount)
    {
        if (amount <= 0)
        {
            history.Add($"Rejected withdrawal of {amount}");
            Console.WriteLine("Withdrawal amount must be positive");
            return;
        }

        if (amount > balance)
        {
            history.Add($"Rejected overdraw attempt of {amount}");
            Console.WriteLine("Insufficient funds, withdrawal rejected");
            return;
        }

        balance -= amount;
        history.Add($"Withdrew {amount}, new balance {balance}");
    }

    public decimal GetBalance()
    {
        return balance;
    }

    public void PrintHistory()
    {
        foreach (var entry in history)
        {
            Console.WriteLine(entry);
        }
    }
}

public class Program
{
    public static void Main()
    {
        var account = new BankAccount(1000m);
        account.Deposit(500m);
        account.Withdraw(300m);
        account.Withdraw(5000m);
        account.Deposit(-50m);

        Console.WriteLine($"Final balance: {account.GetBalance()}");
        account.PrintHistory();
    }
}
