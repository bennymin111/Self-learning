using FluentAssertions;
using Oms.Domain.ValueObjects;

namespace Oms.Domain.Tests.ValueObjects;

public class MoneyTests
{
    [Fact]
    public void Addition_WithSameCurrency_ReturnsCorrectSum()
    {
        // Arrange
        var a = new Money(100.50m, "ZAR");
        var b = new Money(49.50m, "ZAR");

        // Act
        var result = a + b;

        // Assert
        result.Amount.Should().Be(150.00m);
        result.Currency.Should().Be("ZAR");
    }

    [Fact]
    public void Addition_WithDifferentCurrencies_ThrowsInvalidOperationException()
    {
        // Arrange
        var zar = new Money(100m, "ZAR");
        var usd = new Money(50m, "USD");

        // Act
        var act = () => zar + usd;

        // Assert
        act.Should().Throw<InvalidOperationException>()
            .WithMessage("*different currencies*");
    }

    [Fact]
    public void ToString_FormatsCorrectly()
    {
        // Arrange — use a simple amount to avoid culture-dependent thousands separators
        var money = new Money(99.99m, "ZAR");

        // Act
        var result = money.ToString();

        // Assert — N2 format always produces two decimal places; verify currency is appended
        result.Should().EndWith("ZAR");
        result.Should().Contain("99");
    }

    [Fact]
    public void Equality_WithSameValues_AreEqual()
    {
        // Arrange
        var a = new Money(99.99m, "ZAR");
        var b = new Money(99.99m, "ZAR");

        // Assert — Money is a record, so value equality applies
        a.Should().Be(b);
    }

    [Fact]
    public void Equality_WithDifferentAmounts_AreNotEqual()
    {
        // Arrange
        var a = new Money(100m, "ZAR");
        var b = new Money(200m, "ZAR");

        // Assert
        a.Should().NotBe(b);
    }
}
