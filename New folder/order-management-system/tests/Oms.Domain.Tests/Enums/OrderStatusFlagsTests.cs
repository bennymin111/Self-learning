using FluentAssertions;
using Oms.Domain.Enums;

namespace Oms.Domain.Tests.Enums;

public class OrderStatusFlagsTests
{
    [Fact]
    public void CombineFlags_WithBitwiseOr()
    {
        // Act — combine PaymentReceived (1) and Packed (4) using bitwise OR
        var combined = OrderStatusFlags.PaymentReceived | OrderStatusFlags.Packed;

        // Assert — result should be 5 (1 | 4)
        ((int)combined).Should().Be(5);
        combined.HasFlag(OrderStatusFlags.PaymentReceived).Should().BeTrue();
        combined.HasFlag(OrderStatusFlags.Packed).Should().BeTrue();
        combined.HasFlag(OrderStatusFlags.Shipped).Should().BeFalse();
    }

    [Fact]
    public void CheckFlag_WithBitwiseAnd()
    {
        // Arrange
        var flags = OrderStatusFlags.PaymentReceived | OrderStatusFlags.InventoryReserved | OrderStatusFlags.Packed;

        // Act — check if PaymentReceived is set using bitwise AND
        var hasPayment = (flags & OrderStatusFlags.PaymentReceived) == OrderStatusFlags.PaymentReceived;
        var hasShipped = (flags & OrderStatusFlags.Shipped) == OrderStatusFlags.Shipped;

        // Assert
        hasPayment.Should().BeTrue();
        hasShipped.Should().BeFalse();
    }

    [Fact]
    public void RemoveFlag_WithBitwiseAndNot()
    {
        // Arrange
        var flags = OrderStatusFlags.PaymentReceived | OrderStatusFlags.InventoryReserved | OrderStatusFlags.Packed;

        // Act — remove InventoryReserved using AND NOT (~)
        flags &= ~OrderStatusFlags.InventoryReserved;

        // Assert
        flags.HasFlag(OrderStatusFlags.PaymentReceived).Should().BeTrue();
        flags.HasFlag(OrderStatusFlags.InventoryReserved).Should().BeFalse();
        flags.HasFlag(OrderStatusFlags.Packed).Should().BeTrue();
    }

    [Fact]
    public void ReadyForShipment_CombinesCorrectFlags()
    {
        // ReadyForShipment = PaymentReceived | InventoryReserved | Packed = 7
        var ready = OrderStatusFlags.ReadyForShipment;

        // Assert — verify the composite flag contains all three components
        ((int)ready).Should().Be(7);
        ready.HasFlag(OrderStatusFlags.PaymentReceived).Should().BeTrue();
        ready.HasFlag(OrderStatusFlags.InventoryReserved).Should().BeTrue();
        ready.HasFlag(OrderStatusFlags.Packed).Should().BeTrue();
        ready.HasFlag(OrderStatusFlags.Shipped).Should().BeFalse();
        ready.HasFlag(OrderStatusFlags.Delivered).Should().BeFalse();
    }

    [Fact]
    public void ToggleFlag_WithBitwiseXor()
    {
        // Arrange
        var flags = OrderStatusFlags.PaymentReceived;

        // Act — toggle Packed on using XOR
        flags ^= OrderStatusFlags.Packed;
        flags.HasFlag(OrderStatusFlags.Packed).Should().BeTrue();

        // Act — toggle Packed off using XOR again
        flags ^= OrderStatusFlags.Packed;
        flags.HasFlag(OrderStatusFlags.Packed).Should().BeFalse();
    }
}
