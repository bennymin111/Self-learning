using FluentAssertions;
using Oms.Application.Tests.Stubs;
using Oms.Domain.Entities;
using Oms.Domain.Enums;
using Oms.Domain.Interfaces;

namespace Oms.Application.Tests.Services;

// Demonstrates using a Stub instead of Moq.
// Stubs provide canned answers — they always return the same data regardless of input.
// This is useful when we want to control what the dependency returns without asserting
// how it was called.
public class OrderServiceWithStubTests
{
    [Fact]
    public async Task GetByIdAsync_WithStub_ReturnsHardcodedOrder()
    {
        // Arrange — the stub always returns this order, no matter what ID is passed
        var expectedOrder = new Order
        {
            Id = Guid.NewGuid(),
            CustomerId = Guid.NewGuid(),
            Status = OrderStatus.Pending,
            ShippingAddress = new Address
            {
                Street = "10 Stub St",
                City = "Stellenbosch",
                Province = "Western Cape",
                PostalCode = "7600",
                Country = "South Africa"
            },
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        IOrderRepository repository = new StubOrderRepository(expectedOrder);

        // Act
        var result = await repository.GetByIdAsync(Guid.NewGuid());

        // Assert — the stub returns the same order regardless of the ID
        result.Should().NotBeNull();
        result!.Id.Should().Be(expectedOrder.Id);
    }

    [Fact]
    public async Task GetByIdAsync_WhenStubReturnsNull_ReturnsNull()
    {
        // Arrange — a stub configured to return null simulates a "not found" scenario
        IOrderRepository repository = new StubOrderRepository(orderToReturn: null);

        // Act
        var result = await repository.GetByIdAsync(Guid.NewGuid());

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task GetAllAsync_WithStub_ReturnsSingleOrder()
    {
        // Arrange
        var order = new Order
        {
            Id = Guid.NewGuid(),
            CustomerId = Guid.NewGuid(),
            Status = OrderStatus.Pending,
            ShippingAddress = new Address { Street = "1 Main", City = "CT", Province = "WC", PostalCode = "8001", Country = "ZA" },
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        IOrderRepository repository = new StubOrderRepository(order);

        // Act
        var result = await repository.GetAllAsync();

        // Assert
        result.Should().HaveCount(1);
    }

    [Fact]
    public async Task AddAsync_WithStub_DoesNotThrow()
    {
        // Arrange — stubs accept writes silently (they discard the data)
        IOrderRepository repository = new StubOrderRepository();
        var order = new Order
        {
            Id = Guid.NewGuid(),
            CustomerId = Guid.NewGuid(),
            Status = OrderStatus.Pending,
            ShippingAddress = new Address { Street = "1 Main", City = "CT", Province = "WC", PostalCode = "8001", Country = "ZA" }
        };

        // Act — adding to a stub does nothing but should not fail
        var act = () => repository.AddAsync(order);

        // Assert
        await act.Should().NotThrowAsync();
    }
}
