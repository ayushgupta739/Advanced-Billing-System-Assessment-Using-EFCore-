public class Invoice
{
    public Guid Id { get; private set; }
    public decimal Amount { get; private set; }
    public InvoiceStatus Status { get; private set; }

    public void SetAmount(decimal amount)
    {
        if (Status != InvoiceStatus.Draft)
            throw new InvalidOperationException("Cannot modify finalized invoice.");

        Amount = amount;
    }

    public void Finalize()
    {
        if (Status != InvoiceStatus.Draft)
            throw new InvalidOperationException("Only draft invoices can be finalized.");

        Status = InvoiceStatus.Finalized;
    }

    public void MarkAsPaid()
    {
        if (Status != InvoiceStatus.Finalized)
            throw new InvalidOperationException("Only finalized invoices can be paid.");

        Status = InvoiceStatus.Paid;
    }
}