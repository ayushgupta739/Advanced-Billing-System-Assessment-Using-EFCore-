public class Plan
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }

    public Plan(string name)
    {
        Id = Guid.NewGuid();
        Name = name;
    }
}