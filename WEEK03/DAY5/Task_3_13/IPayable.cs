namespace Task_3_13;

// Interface favors this scenario: Employee and Vendor are unrelated types
// with no shared implementation or state — they only need to agree on one
// capability (being payable). An interface expresses "can do X" without
// forcing a shared base class or any inherited state.
public interface IPayable
{
    decimal CalculatePayment();
}

public class Employee : IPayable
{
    public string Name { get; set; } = string.Empty;
    public decimal MonthlySalary { get; set; }

    public decimal CalculatePayment() => MonthlySalary;
}

public class Vendor : IPayable
{
    public string CompanyName { get; set; } = string.Empty;
    public decimal InvoiceTotal { get; set; }
    public decimal DiscountRate { get; set; }

    public decimal CalculatePayment() => InvoiceTotal - (InvoiceTotal * DiscountRate);
}
