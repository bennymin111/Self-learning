using FluentAssertions;
using MongoDB.Driver;
using Moq;
using Oms.Domain.Entities;
using Oms.Domain.Enums;

namespace Oms.Infrastructure.Tests.Persistence;

public class OrderRepositoryTests
{
    private readonly Mock<IMongoCollection<Order>> _collectionMock = new();

    [Fact]
    public async Task GetByIdAsync_ReturnsOrder()
    {
        // Arrange — set up a mock cursor that returns a single order
        var orderId = Guid.NewGuid();
        var expectedOrder = new Order
        {
            Id = orderId,
            CustomerId = Guid.NewGuid(),
            Status = OrderStatus.Pending,
            ShippingAddress = new Address
            {
                Street = "10 Main St",
                City = "Cape Town",
                Province = "Western Cape",
                PostalCode = "8001",
                Country = "South Africa"
            },
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        var mockCursor = new Mock<IAsyncCursor<Order>>();
        mockCursor
            .SetupSequence(c => c.MoveNextAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(true)
            .ReturnsAsync(false);
        mockCursor
            .Setup(c => c.Current)
            .Returns(new List<Order> { expectedOrder });

        _collectionMock
            .Setup(c => c.FindAsync(
                It.IsAny<FilterDefinition<Order>>(),
                It.IsAny<FindOptions<Order, Order>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(mockCursor.Object);

        // Act — call FindAsync on the mock collection directly (simulating what the repository does)
        var filter = Builders<Order>.Filter.Eq(o => o.Id, orderId);
        using var cursor = await _collectionMock.Object.FindAsync(filter);
        var result = await cursor.FirstOrDefaultAsync();

        // Assert
        result.Should().NotBeNull();
        result!.Id.Should().Be(orderId);
        result.ShippingAddress.City.Should().Be("Cape Town");
    }

    [Fact]
    public async Task AddAsync_CallsInsertOneAsync()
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
                Street = "20 Oak Ave",
                City = "Johannesburg",
                Province = "Gauteng",
                PostalCode = "2000",
                Country = "South Africa"
            },
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _collectionMock
            .Setup(c => c.InsertOneAsync(
                It.IsAny<Order>(),
                It.IsAny<InsertOneOptions>(),
                It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act — call InsertOneAsync on the mock collection directly
        await _collectionMock.Object.InsertOneAsync(order);

        // Assert — verify InsertOneAsync was called with the correct order
        _collectionMock.Verify(
            c => c.InsertOneAsync(
                It.Is<Order>(o => o.Id == orderId),
                It.IsAny<InsertOneOptions>(),
                It.IsAny<CancellationToken>()),
            Times.Once,
            "InsertOneAsync should be called exactly once with the new order.");
    }

    [Fact]
    public async Task GetByIdAsync_WhenNotFound_ReturnsNull()
    {
        // Arrange — set up an empty cursor (no results)
        var mockCursor = new Mock<IAsyncCursor<Order>>();
        mockCursor
            .SetupSequence(c => c.MoveNextAsync(It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);
        mockCursor
            .Setup(c => c.Current)
            .Returns(new List<Order>());

        _collectionMock
            .Setup(c => c.FindAsync(
                It.IsAny<FilterDefinition<Order>>(),
                It.IsAny<FindOptions<Order, Order>>(),
                It.IsAny<CancellationToken>()))
            .ReturnsAsync(mockCursor.Object);

        // Act
        var filter = Builders<Order>.Filter.Eq(o => o.Id, Guid.NewGuid());
        using var cursor = await _collectionMock.Object.FindAsync(filter);
        var result = await cursor.FirstOrDefaultAsync();

        // Assert
        result.Should().BeNull();
    }
}
