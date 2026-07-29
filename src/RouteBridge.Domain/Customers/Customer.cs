using RouteBridge.Domain.Common;

namespace RouteBridge.Domain.Customers;

public sealed class Customer
{
    public Customer(Guid id, string name, bool isActive = true)
    {
        if (id == Guid.Empty)
            throw new DomainRuleException("CustomerIdRequired", "A customer identifier is required.");
        if (string.IsNullOrWhiteSpace(name))
            throw new DomainRuleException("CustomerNameRequired", "Customer name is required.");

        Id = id;
        Name = name.Trim();
        IsActive = isActive;
    }

    public Guid Id { get; }
    public string Name { get; }
    public bool IsActive { get; private set; }
}
