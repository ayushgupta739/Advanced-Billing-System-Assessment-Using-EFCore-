public class BillingService
{
    private readonly DiscountService _discountService;

    public BillingService(DiscountService discountService)
    {
        _discountService = discountService;
    }

    public Invoice GenerateInvoice(Subscription sub, decimal usage, IEnumerable<IDiscountPolicy> discounts)
    {
        var baseAmount = sub.BillingStrategy.Calculate(usage, sub.Plan);

        var finalAmount = _discountService.ApplyAll(baseAmount, usage, discounts);

        var invoice = new Invoice();
        invoice.SetAmount(finalAmount);

        return invoice;
    }
}