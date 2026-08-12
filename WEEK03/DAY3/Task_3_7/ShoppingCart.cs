namespace Task_3_7;

public class ShoppingCart
{
    private readonly List<(string Item, decimal Price)> _items = new();
    private IPaymentStrategy? _paymentStrategy;

    public void AddItem(string name, decimal price)
    {
        _items.Add((name, price));
    }

    // The strategy can be swapped at runtime; ShoppingCart's code never changes.
    public void SetPaymentStrategy(IPaymentStrategy strategy)
    {
        _paymentStrategy = strategy;
    }

    public decimal GetTotal() => _items.Sum(i => i.Price);

    public void Checkout()
    {
        if (_paymentStrategy is null)
            throw new InvalidOperationException("No payment strategy selected.");

        var total = GetTotal();
        Console.WriteLine($"Cart total: {total:C} ({_items.Count} item(s))");
        _paymentStrategy.Pay(total);
    }
}
