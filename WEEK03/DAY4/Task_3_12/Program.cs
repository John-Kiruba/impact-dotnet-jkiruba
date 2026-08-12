using Task_3_12;

var validUser = new User { Name = "Ravi", Email = "ravi@example.com" };
var invalidUser = new User { Name = "Alexandria Rodriguez", Email = "alex@example.com" };

foreach (var user in new[] { validUser, invalidUser })
{
    Console.WriteLine($"Validating User(Name=\"{user.Name}\")...");
    var warnings = AttributeValidator.Validate(user);

    if (warnings.Count == 0)
    {
        Console.WriteLine("  OK: all fields within limits.");
    }
    else
    {
        foreach (var w in warnings)
            Console.WriteLine($"  {w}");
    }

    Console.WriteLine();
}
