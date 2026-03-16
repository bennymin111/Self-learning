using FluentAssertions;
using Oms.Domain.Entities;
using Oms.Domain.Enums;
using Oms.Domain.Tests.Builders;

namespace Oms.Domain.Tests.Entities;

public class OrderTests
{
    [Fact]
    public void CreateOrder_WithValidData_SetsProperties()
    {
        // Arrange
        var orderId = Guid.NewGuid();
        var customerId = Guid.NewGuid();
        var address = new Address
        {
            Street = "456 Oak Ave",
            City = "Johannesburg",
            Province = "Gauteng",
            PostalCode = "2000",
            Country = "South Africa"
        };

        // Act
        var order = new OrderBuilder()
            .WithId(orderId)
            .WithCustomerId(customerId)
            .WithAddress(address)
            .Build();

        // Assert
        order.Id.Should().Be(orderId);
        order.CustomerId.Should().Be(customerId);
        order.ShippingAddress.Should().Be(address);
        order.Status.Should().Be(OrderStatus.Pending);
        order.CreatedAt.Should().BeCloseTo(DateTime.UtcNow, TimeSpan.FromSeconds(5));
    }

    [Fact]
    public void AddItem_WhenPending_AddsSuccessfully()
    {
        // Arrange
        var order = new OrderBuilder().Build();
        var item = new OrderItem
        {
            ProductId = Guid.NewGuid(),
            ProductName = "Widget",
            Quantity = 2,
            UnitPrice = 50m,
            TotalPrice = 100m
        };

        // Act
        order.Items.Add(item);

        // Assert
        order.Items.Should().ContainSingle();
        order.Items[0].ProductName.Should().Be("Widget");
        order.Items[0].Quantity.Should().Be(2);
    }

    [Fact]
    public void AddItem_WhenNotPending_StillAddsToList()
    {
        // Arrange — the POCO Order allows adding items regardless of status
        var order = new OrderBuilder()
            .WithStatus(OrderStatus.Confirmed)
            .Build();
        var item = new OrderItem
        {
            ProductId = Guid.NewGuid(),
            ProductName = "Widget",
            Quantity = 1,
            UnitPrice = 25m,
            TotalPrice = 25m
        };

        // Act — POCO entities do not enforce invariants
        order.Items.Add(item);

        // Assert
        order.Items.Should().ContainSingle();
        order.Status.Should().Be(OrderStatus.Confirmed);
    }

    [Fact]
    public void TotalAmount_CalculatesCorrectly()
    {
        // Arrange — two items: 3 x R50.00 + 1 x R100.00 = R250.00
        var order = new OrderBuilder()
            .WithItem(new OrderItem { ProductId = Guid.NewGuid(), ProductName = "Widget", Quantity = 3, UnitPrice = 50m, TotalPrice = 150m })
            .WithItem(new OrderItem { ProductId = Guid.NewGuid(), ProductName = "Gadget", Quantity = 1, UnitPrice = 100m, TotalPrice = 100m })
            .Build();

        // Act & Assert — the builder sums TotalPrice of items into TotalAmount
        order.TotalAmount.Should().Be(250m);
    }

    [Fact]
    public void Confirm_SetStatusToConfirmed()
    {
        // Arrange
        var order = new OrderBuilder().Build();
        order.Status.Should().Be(OrderStatus.Pending);

        // Act
        order.Status = OrderStatus.Confirmed;

        // Assert
        order.Status.Should().Be(OrderStatus.Confirmed);
    }

    [Fact]
    public void Cancel_WhenShipped_CanStillSetStatus()
    {
        // Arrange — POCO entities allow direct status changes
        var order = new OrderBuilder()
            .WithStatus(OrderStatus.Shipped)
            .Build();

        // Act — no invariant enforcement on POCOs
        order.Status = OrderStatus.Cancelled;

        // Assert
        order.Status.Should().Be(OrderStatus.Cancelled);
    }

    [Fact]
    public void SetFlag_And_HasFlag_WorkCorrectly()
    {
        // Arrange — test bitwise flag operations directly on the enum
        var flags = OrderStatusFlags.None;

        // Act
        flags |= OrderStatusFlags.PaymentReceived;

        // Assert
        flags.HasFlag(OrderStatusFlags.PaymentReceived).Should().BeTrue();
        flags.HasFlag(OrderStatusFlags.Packed).Should().BeFalse();
    }

    [Fact]
    public void ClearFlag_RemovesFlag()
    {
        // Arrange — set two flags, then clear one
        var flags = OrderStatusFlags.PaymentReceived | OrderStatusFlags.InventoryReserved;

        // Act
        flags &= ~OrderStatusFlags.PaymentReceived;

        // Assert
        flags.HasFlag(OrderStatusFlags.PaymentReceived).Should().BeFalse();
        flags.HasFlag(OrderStatusFlags.InventoryReserved).Should().BeTrue();
    }
}
