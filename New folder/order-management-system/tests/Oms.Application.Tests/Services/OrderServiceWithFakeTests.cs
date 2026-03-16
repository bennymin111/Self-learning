using FluentAssertions;
using Oms.Application.Tests.Fakes;
using Oms.Domain.Entities;
using Oms.Domain.Enums;

namespace Oms.Application.Tests.Services;

// Demonstrates using a Fake instead of Moq.
// Unlike stubs, fakes have a working implementation — here an in-memory Dictionary
// that actually stores and retrieves orders. This enables tests that verify real
// persistence behavior without a database.
public class OrderServiceWithFakeTests
{
    private readonly FakeOrderRepository _fakeRepo = new();

    [Fact]
    public async Task AddAsync_ThenGetByIdAsync_PersistsOrder()
    {
        // Arrange
        var orderId = Guid.NewGuid();
        var order = new Order
        {
            Id = orderId,
            CustomerId = Guid.NewGuid(),
            Status = OrderStatus.Pending,
            ShippingAddress = new Address
            {
                Street = "55 Fake Ave",
                City = "Pretoria",
                Province = "Gauteng",
                PostalCode = "0001",
                Country = "South Africa"
            },
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        // Act — the fake actually stores the order in its internal dictionary
        await _fakeRepo.AddAsync(order);
        var retrieved = await _fakeRepo.GetByIdAsync(orderId);

        // Assert — the fake returned the same order we stored
        retrieved.Should().NotBeNull();
        retrieved!.Id.Should().Be(orderId);
    }

    [Fact]
    public async Task GetByIdAsync_WhenNotStored_ReturnsNull()
    {
        // Act — no orders have been added
        var result = await _fakeRepo.GetByIdAsync(Guid.NewGuid());

        // Assert
        result.Should().BeNull();
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllStoredOrders()
    {
        // Arrange — add multiple orders
        var address = new Address { Street = "1 Main", City = "CT", Province = "WC", PostalCode = "8001", Country = "ZA" };
        await _fakeRepo.AddAsync(new Order { Id = Guid.NewGuid(), CustomerId = Guid.NewGuid(), ShippingAddress = address });
        await _fakeRepo.AddAsync(new Order { Id = Guid.NewGuid(), CustomerId = Guid.NewGuid(), ShippingAddress = address });
        await _fakeRepo.AddAsync(new Order { Id = Guid.NewGuid(), CustomerId = Guid.NewGuid(), ShippingAddress = address });

        // Act
        var all = await _fakeRepo.GetAllAsync();

        // Assert — all three orders are stored and retrievable
        all.Should().HaveCount(3);
    }

    [Fact]
    public async Task GetByCustomerIdAsync_FiltersCorrectly()
    {
        // Arrange
        var customerId = Guid.NewGuid();
        var otherCustomerId = Guid.NewGuid();
        var address = new Address { Street = "1 Main", City = "CT", Province = "WC", PostalCode = "8001", Country = "ZA" };

        await _fakeRepo.AddAsync(new Order { Id = Guid.NewGuid(), CustomerId = customerId, ShippingAddress = address });
        await _fakeRepo.AddAsync(new Order { Id = Guid.NewGuid(), CustomerId = otherCustomerId, ShippingAddress = address });
        await _fakeRepo.AddAsync(new Order { Id = Guid.NewGuid(), CustomerId = customerId, ShippingAddress = address });

        // Act — filter by customer ID
        var result = await _fakeRepo.GetByCustomerIdAsync(customerId);

        // Assert
        result.Should().HaveCount(2);
        result.Should().AllSatisfy(o => o.CustomerId.Should().Be(customerId));
    }

    [Fact]
    public async Task DeleteAsync_RemovesOrder()
    {
        // Arrange
        var orderId = Guid.NewGuid();
        var order = new Order
        {
            Id = orderId,
            CustomerId = Guid.NewGuid(),
            ShippingAddress = new Address { Street = "1 Main", City = "CT", Province = "WC", PostalCode = "8001", Country = "ZA" }
        };
        await _fakeRepo.AddAsync(order);

        // Act
        await _fakeRepo.DeleteAsync(orderId);

        // Assert — the order should no longer be retrievable
        var result = await _fakeRepo.GetByIdAsync(orderId);
        result.Should().BeNull();
        _fakeRepo.Store.Should().BeEmpty();
    }

    [Fact]
    public async Task UpdateAsync_OverwritesExistingOrder()
    {
        // Arrange — add an order, then modify and update it
        var orderId = Guid.NewGuid();
        var address = new Address { Street = "1 Main", City = "CT", Province = "WC", PostalCode = "8001", Country = "ZA" };
        var order = new Order
        {
            Id = orderId,
            CustomerId = Guid.NewGuid(),
            Status = OrderStatus.Pending,
            ShippingAddress = address
        };
        await _fakeRepo.AddAsync(order);

        order.Status = OrderStatus.Confirmed;
        await _fakeRepo.UpdateAsync(order);

        // Act
        var retrieved = await _fakeRepo.GetByIdAsync(orderId);

        // Assert
        retrieved.Should().NotBeNull();
        retrieved!.Status.Should().Be(OrderStatus.Confirmed);
    }
}
