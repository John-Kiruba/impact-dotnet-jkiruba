using Task_3_13;

Console.WriteLine("=== Interface vs Abstract Class ===\n");

IPayable[] payables =
{
    new Employee { Name = "Neha", MonthlySalary = 55000m },
    new Vendor { CompanyName = "Acme Supplies", InvoiceTotal = 20000m, DiscountRate = 0.05m }
};

foreach (var p in payables)
{
    Console.WriteLine($"{p.GetType().Name} payment due: {p.CalculatePayment():C}");
}

Console.WriteLine();

Shape[] shapes = { new Circle(4), new Rectangle(3, 5) };
foreach (var s in shapes)
{
    Console.WriteLine(s.Describe());
}

Console.WriteLine("\n=== Static vs Instance ===\n");

Console.WriteLine($"MathHelper.Factorial(6) = {MathHelper.Factorial(6)}");
Console.WriteLine($"MathHelper.IsPrime(17)  = {MathHelper.IsPrime(17)}");
Console.WriteLine($"MathHelper.GCD(48, 18)  = {MathHelper.GCD(48, 18)}");

var processor = new OrderProcessor(discountRate: 0.10m);
processor.AddLineItem(1200m);
processor.AddLineItem(800m);
Console.WriteLine($"OrderProcessor total (10% discount) = {processor.GetTotal():C}");

Console.WriteLine("\nSee COMPARISON.md for the full write-up.");
