using FluentAssertions;
using Oms.Domain.ValueObjects;

namespace Oms.Domain.Tests.ValueObjects;

public class EmailAddressTests
{
    [Theory]
    [InlineData("user@example.com")]
    [InlineData("john.doe@company.co.za")]
    [InlineData("test+tag@domain.org")]
    public void Constructor_WithValidEmail_CreatesInstance(string email)
    {
        // Act
        var emailAddress = new EmailAddress(email);

        // Assert
        emailAddress.Value.Should().NotBeNullOrEmpty();
    }

    [Fact]
    public void Constructor_NormalizesToLowercase()
    {
        // Arrange & Act
        var emailAddress = new EmailAddress("John.Doe@Example.COM");

        // Assert
        emailAddress.Value.Should().Be("john.doe@example.com");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    [InlineData(null)]
    public void Constructor_WithEmptyOrNull_ThrowsArgumentException(string? email)
    {
        // Act
        var act = () => new EmailAddress(email!);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("*empty*");
    }

    [Theory]
    [InlineData("notanemail")]
    [InlineData("missing@")]
    [InlineData("@nodomain.com")]
    [InlineData("spaces in@email.com")]
    public void Constructor_WithInvalidFormat_ThrowsArgumentException(string email)
    {
        // Act
        var act = () => new EmailAddress(email);

        // Assert
        act.Should().Throw<ArgumentException>()
            .WithMessage("*not a valid email*");
    }

    [Fact]
    public void ToString_ReturnsValue()
    {
        // Arrange
        var email = new EmailAddress("test@example.com");

        // Act & Assert
        email.ToString().Should().Be("test@example.com");
    }
}
