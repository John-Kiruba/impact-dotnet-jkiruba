using System.Reflection;
using Task_3_11;

Type invoiceType = typeof(Invoice);

Console.WriteLine($"Class name: {invoiceType.Name}");

Console.WriteLine("\nProperties:");
foreach (PropertyInfo prop in invoiceType.GetProperties())
{
    Console.WriteLine($"  {prop.PropertyType.Name} {prop.Name}");
}

Console.WriteLine("\nMethods (declared on Invoice only):");
foreach (MethodInfo method in invoiceType.GetMethods(BindingFlags.Public | BindingFlags.Instance | BindingFlags.DeclaredOnly))
{
    var parameters = string.Join(", ", method.GetParameters().Select(p => $"{p.ParameterType.Name} {p.Name}"));
    Console.WriteLine($"  {method.ReturnType.Name} {method.Name}({parameters})");
}

Console.WriteLine("\nConstructors:");
foreach (ConstructorInfo ctor in invoiceType.GetConstructors())
{
    var parameters = string.Join(", ", ctor.GetParameters().Select(p => $"{p.ParameterType.Name} {p.Name}"));
    Console.WriteLine($"  {invoiceType.Name}({parameters})");
}

// Create an instance entirely via reflection (parameterless constructor).
Console.WriteLine("\nCreating an instance via Activator.CreateInstance...");
object? instance = Activator.CreateInstance(invoiceType);

// Set each property via reflection.
invoiceType.GetProperty(nameof(Invoice.InvoiceNumber))?.SetValue(instance, 1001);
invoiceType.GetProperty(nameof(Invoice.CustomerName))?.SetValue(instance, "Aditi Sharma");
invoiceType.GetProperty(nameof(Invoice.Amount))?.SetValue(instance, 2599.50m);
invoiceType.GetProperty(nameof(Invoice.IssuedOn))?.SetValue(instance, DateTime.Now);
invoiceType.GetProperty(nameof(Invoice.IsPaid))?.SetValue(instance, false);

Console.WriteLine($"Instance built entirely via reflection: {instance}");
