using FluentAssertions;
using Oms.Domain.Entities;
using Oms.Domain.Tests.Builders;

namespace Oms.Domain.Tests.Entities;

public class CustomerTests
{
    [Fact]
    public void CreateCustomer_WithValidData_SetsProperties()
    {
        // Arrange & Act
        var customerId = Guid.NewGuid();
        var customer = new CustomerBuilder()
            .WithId(customerId)
            .WithName("Jane Smith")
            .WithEmail("jane@example.com")
            .Build();

        // Assert
        customer.Id.Should().Be(customerId);
        customer.Name.Should().Be("Jane Smith");
        customer.Email.Should().Be("jane@example.com");
        customer.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void UpdateEmail_ChangesEmail()
    {
        // Arrange
        var customer = new CustomerBuilder().Build();

        // Act
        customer.Email = "newemail@example.com";

        // Assert
        customer.Email.Should().Be("newemail@example.com");
    }

    [Fact]
    public void UpdateName_ChangesName()
    {
        // Arrange
        var customer = new CustomerBuilder().Build();

        // Act
        customer.Name = "Updated Name";

        // Assert
        customer.Name.Should().Be("Updated Name");
    }

    [Fact]
    public void UpdateAddress_ChangesShippingAddress()
    {
        // Arrange
        var customer = new CustomerBuilder().Build();
        var newAddress = new Address
        {
            Street = "789 Pine Rd",
            City = "Durban",
            Province = "KwaZulu-Natal",
            PostalCode = "4001",
            Country = "South Africa"
        };

        // Act
        customer.ShippingAddress = newAddress;

        // Assert
        customer.ShippingAddress.Should().Be(newAddress);
        customer.ShippingAddress.City.Should().Be("Durban");
    }

    [Fact]
    public void DefaultValues_AreSetCorrectly()
    {
        // Arrange & Act
        var customer = new Customer();

        // Assert
        customer.Name.Should().BeEmpty();
        customer.Email.Should().BeEmpty();
        customer.ShippingAddress.Should().BeNull();
    }
}
