public class Money
{
    public decimal Amount { get; set; }
    public string Currency { get; set; }

    public Money(decimal amount, string currency)
    {
        Amount = amount;
        Currency = currency;
    }

    public static Money operator +(Money left, Money right)
    {
        if (left.Currency != right.Currency)
        {
            throw new InvalidOperationException("Cannot add money with different currencies");
        }
        return new Money(left.Amount + right.Amount, left.Currency);
    }

    public static bool operator ==(Money left, Money right)
    {
        return left.Amount == right.Amount && left.Currency == right.Currency;
    }

    public static bool operator !=(Money left, Money right)
    {
        return !(left == right);
    }

    public static bool operator >(Money left, Money right)
    {
        if (left.Currency != right.Currency)
        {
            throw new InvalidOperationException("Cannot compare money with different currencies");
        }
        return left.Amount > right.Amount;
    }

    public static bool operator <(Money left, Money right)
    {
        if (left.Currency != right.Currency)
        {
            throw new InvalidOperationException("Cannot compare money with different currencies");
        }
        return left.Amount < right.Amount;
    }

    public override bool Equals(object? obj)
    {
        return obj is Money other && this == other;
    }

    public override int GetHashCode()
    {
        return HashCode.Combine(Amount, Currency);
    }

    public override string ToString()
    {
        return $"{Amount} {Currency}";
    }
}

public class Program
{
    public static void Main()
    {
        var tenUsd = new Money(10m, "USD");
        var fiveUsd = new Money(5m, "USD");
        var fiveEur = new Money(5m, "EUR");

        Console.WriteLine(tenUsd + fiveUsd);
        Console.WriteLine(tenUsd == fiveUsd);
        Console.WriteLine(tenUsd != fiveUsd);
        Console.WriteLine(tenUsd > fiveUsd);
        Console.WriteLine(fiveUsd < tenUsd);

        try
        {
            var result = tenUsd + fiveEur;
        }
        catch (InvalidOperationException ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }
}
