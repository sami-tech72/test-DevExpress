namespace DevExpress.Domain.Entities;

public sealed class Customer
{
    public Customer(Guid id, string name, string industry, string region, string accountManager)
    {
        Id = id;
        Name = name;
        Industry = industry;
        Region = region;
        AccountManager = accountManager;
    }

    public Guid Id { get; }
    public string Name { get; }
    public string Industry { get; }
    public string Region { get; }
    public string AccountManager { get; }
}
