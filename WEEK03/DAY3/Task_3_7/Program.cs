using Task_3_7;

var cart = new ShoppingCart();
cart.AddItem("Mechanical Keyboard", 3499.00m);
cart.AddItem("USB-C Cable", 299.00m);

Console.WriteLine("=== Checkout #1: Credit Card ===");
cart.SetPaymentStrategy(new CreditCardPayment("4111111111111234"));
cart.Checkout();

Console.WriteLine();
Console.WriteLine("=== Checkout #2: UPI (strategy swapped at runtime) ===");
cart.SetPaymentStrategy(new UpiPayment("user@okbank"));
cart.Checkout();

Console.WriteLine();
Console.WriteLine("=== Checkout #3: Net Banking (strategy swapped again) ===");
cart.SetPaymentStrategy(new NetBankingPayment("HDFC Bank"));
cart.Checkout();
