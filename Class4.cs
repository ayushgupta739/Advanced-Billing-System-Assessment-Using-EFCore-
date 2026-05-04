public class FlatRateBilling : BillingStrategy
{
    public decimal FixedAmount { get; private set; }
    public FlatRateBilling(decimal fixedAmount)
    {
        Id = Guid.NewGuid();
        FixedAmount = fixedAmount;
    }
    public override decimal Calculate(decimal usage)
    {
        return FixedAmount;
    }
}