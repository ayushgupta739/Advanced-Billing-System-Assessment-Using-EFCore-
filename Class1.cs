public class Tenant
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    private readonly List<Subscription> _subscriptions = new();
    public IReadOnlyCollection<Subscription> Subscriptions => _subscriptions;
    private Tenant() { }
    public Tenant(string name)
    {
        Id = Guid.NewGuid();
        Name = name;
    }
    public Subscription Subscribe(Plan plan, BillingStrategy strategy)
    {
        var subscription = new Subscription(this, plan, strategy);
        _subscriptions.Add(subscription);
        return subscription;
    }
}