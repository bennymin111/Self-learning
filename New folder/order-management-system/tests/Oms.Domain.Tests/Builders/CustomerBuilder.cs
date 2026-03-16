using Oms.Domain.Entities;

namespace Oms.Domain.Tests.Builders;

public class CustomerBuilder
{
    private Guid _id = Guid.NewGuid();
    private string _name = "John Doe";
    private string _email = "john@example.com";
    private Address _address = new()
    {
        Street = "123 Main St",
        City = "Cape Town",
        Province = "Western Cape",
        PostalCode = "8001",
        Country = "South Africa"
    };

    public CustomerBuilder WithId(Guid id) { _id = id; return this; }
    public CustomerBuilder WithName(string name) { _name = name; return this; }
    public CustomerBuilder WithEmail(string email) { _email = email; return this; }
    public CustomerBuilder WithAddress(Address address) { _address = address; return this; }

    public Customer Build()
    {
        return new Customer
        {
            Id = _id,
            Name = _name,
            Email = _email,
            ShippingAddress = _address,
            CreatedAt = DateTime.UtcNow
        };
    }
}
