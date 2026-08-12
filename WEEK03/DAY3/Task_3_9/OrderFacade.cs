namespace Task_3_9;

public class InventoryService
{
    public bool CheckAndReserve(string productName, int quantity)
    {
        Console.WriteLine($"[Inventory] Checking stock for '{productName}' x{quantity}...");
        Console.WriteLine($"[Inventory] Reserved {quantity} unit(s) of '{productName}'.");
        return true;
    }
}

public class PaymentService
{
    public bool Charge(string customerName, decimal amount)
    {
        Console.WriteLine($"[Payment] Charging {customerName} {amount:C}...");
        Console.WriteLine("[Payment] Payment successful.");
        return true;
    }
}

public class ShippingService
{
    public void ScheduleShipment(string customerName, string productName)
    {
        Console.WriteLine($"[Shipping] Scheduling shipment of '{productName}' to {customerName}.");
    }
}

// Facade: a single, simple entry point that hides the coordination of three
// independent subsystems (Inventory, Payment, Shipping) from the caller.
public class OrderFacade
{
    private readonly InventoryService _inventory = new();
    private readonly PaymentService _payment = new();
    private readonly ShippingService _shipping = new();

    public bool PlaceOrder(string customerName, string productName, int quantity, decimal unitPrice)
    {
        Console.WriteLine($"=== Placing order for {customerName}: {quantity}x {productName} ===");

        if (!_inventory.CheckAndReserve(productName, quantity))
        {
            Console.WriteLine("[OrderFacade] Order failed: insufficient stock.");
            return false;
        }

        var total = unitPrice * quantity;
        if (!_payment.Charge(customerName, total))
        {
            Console.WriteLine("[OrderFacade] Order failed: payment declined.");
            return false;
        }

        _shipping.ScheduleShipment(customerName, productName);
        Console.WriteLine("[OrderFacade] Order placed successfully.");
        return true;
    }
}
