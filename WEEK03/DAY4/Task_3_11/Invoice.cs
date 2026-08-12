namespace Task_3_11;

public class Invoice
{
    public int InvoiceNumber { get; set; }
    public string CustomerName { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime IssuedOn { get; set; }
    public bool IsPaid { get; set; }

    public Invoice()
    {
    }

    public Invoice(int invoiceNumber, string customerName)
    {
        InvoiceNumber = invoiceNumber;
        CustomerName = customerName;
        IssuedOn = DateTime.Now;
    }

    public decimal ApplyDiscount(decimal percentage)
    {
        Amount -= Amount * percentage / 100;
        return Amount;
    }

    public void MarkAsPaid()
    {
        IsPaid = true;
    }

    public override string ToString()
        => $"Invoice #{InvoiceNumber} | {CustomerName} | {Amount:C} | Paid={IsPaid} | Issued={IssuedOn:d}";
}
