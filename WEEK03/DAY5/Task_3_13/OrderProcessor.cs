namespace Task_3_13;

// Instance-based: each OrderProcessor accumulates its own state (line items)
// across multiple calls and can be configured differently (its own discount
// rate). Two processors can exist independently with different state at the
// same time, which static methods cannot express.
public class OrderProcessor
{
    private readonly List<decimal> _lineItems = new();

    public decimal DiscountRate { get; }

    public OrderProcessor(decimal discountRate = 0m)
    {
        DiscountRate = discountRate;
    }

    public void AddLineItem(decimal amount)
    {
        _lineItems.Add(amount);
    }

    public decimal GetTotal()
    {
        var subtotal = _lineItems.Sum();
        return subtotal - (subtotal * DiscountRate);
    }
}
