using FluentAssertions;
using Moq;
using Oms.Application.Contracts;
using Oms.Application.DTOs;
using Oms.Application.Services;
using Oms.Domain.Entities;
using Oms.Domain.Enums;
using Oms.Domain.Interfaces;

namespace Oms.Application.Tests.Services;

// Mocks verify behavior — they assert that specific interactions occurred.
// Unlike stubs (which control inputs) or spies (which record outputs),
// mocks combine setup and verification in a single object managed by the framework.
public class OrderServiceTests
{
    private readonly Mock<IOrderRepository> _orderRepoMock = new();
    private readonly Mock<ICustomerRepository> _customerRepoMock = new();
    private readonly Mock<IProductRepository> _productRepoMock = new();
    private readonly Mock<ICacheService> _cacheMock = new();
    private readonly Mock<IMessageBus> _messageBusMock = new();
    private readonly OrderService _sut;

    public OrderServiceTests()
    {
        _sut = new OrderService(
            _orderRepoMock.Object,
            _customerRepoMock.Object,
            _productRepoMock.Object,
            _cacheMock.Object,
            _messageBusMock.Object);
    }

    [Fact]
    public async Task CreateOrderAsync_PublishesEvent()
    {
        // Arrange — set up the product repository to return a product for enrichment
        var productId = Guid.NewGuid();
        var customerId = Guid.NewGuid();
        var product = new Product
        {
            Id = productId,
            Name = "Widget",
            Description = "A widget",
            Price = 50m,
            Currency = "ZAR",
            StockQuantity = 100,
            Category = "Electronics",
            IsActive = true
        };

        _productRepoMock
            .Setup(r => r.GetByIdAsync(productId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        _customerRepoMock
            .Setup(r => r.GetByIdAsync(customerId, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Customer?)null);

        _orderRepoMock
            .Setup(r => r.AddAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _messageBusMock
            .Setup(m => m.PublishAsync(It.IsAny<string>(), It.IsAny<OrderCreatedMessage>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        var request = new CreateOrderRequest(
            customerId,
            new List<CreateOrderItemRequest> { new(productId, 2) },
            new AddressDto("123 Main St", "Cape Town", "Western Cape", "8001", "South Africa"));

        // Act
        var result = await _sut.CreateOrderAsync(request);

        // Assert — verify the message bus was called exactly once with an OrderCreatedMessage
        _messageBusMock.Verify(
            m => m.PublishAsync(It.IsAny<string>(), It.IsAny<OrderCreatedMessage>(), It.IsAny<CancellationToken>()),
            Times.Once,
            "Expected an OrderCreatedMessage to be published after creating an order.");
    }

    [Fact]
    public async Task GetOrderAsync_WhenCached_ReturnsCachedOrder()
    {
        // Arrange — set up the cache to return a cached DTO
        var orderId = Guid.NewGuid();
        var cachedDto = new OrderDto(
            orderId, Guid.NewGuid(), "Cached Customer",
            new List<OrderItemDto>(), "Pending", 100m,
            new AddressDto("1 St", "CT", "WC", "8001", "ZA"),
            DateTime.UtcNow, DateTime.UtcNow);

        _cacheMock
            .Setup(c => c.GetAsync<OrderDto>($"order:{orderId}", It.IsAny<CancellationToken>()))
            .ReturnsAsync(cachedDto);

        // Act
        var result = await _sut.GetOrderAsync(orderId);

        // Assert — the cached DTO should be returned directly
        result.Should().NotBeNull();
        result!.Id.Should().Be(orderId);
        result.CustomerName.Should().Be("Cached Customer");

        // Verify the repository was never called because the cache had the data
        _orderRepoMock.Verify(
            r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()),
            Times.Never,
            "Repository should not be called when the cache has the order.");
    }

    [Fact]
    public async Task GetOrderAsync_WhenNotCached_FetchesFromRepository()
    {
        // Arrange — cache returns null (miss), repository returns an order
        var orderId = Guid.NewGuid();
        var order = new Order
        {
            Id = orderId,
            CustomerId = Guid.NewGuid(),
            Status = OrderStatus.Pending,
            ShippingAddress = new Address
            {
                Street = "123 Main",
                City = "CT",
                Province = "WC",
                PostalCode = "8001",
                Country = "ZA"
            },
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _cacheMock
            .Setup(c => c.GetAsync<OrderDto>($"order:{orderId}", It.IsAny<CancellationToken>()))
            .ReturnsAsync((OrderDto?)null);

        _orderRepoMock
            .Setup(r => r.GetByIdAsync(orderId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(order);

        _customerRepoMock
            .Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Customer?)null);

        _cacheMock
            .Setup(c => c.SetAsync(It.IsAny<string>(), It.IsAny<OrderDto>(), It.IsAny<TimeSpan?>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        // Act
        var result = await _sut.GetOrderAsync(orderId);

        // Assert — verify the repository was called on cache miss
        _orderRepoMock.Verify(
            r => r.GetByIdAsync(orderId, It.IsAny<CancellationToken>()),
            Times.Once,
            "Repository should be queried when the cache does not have the order.");

        // Verify the result was also written to the cache
        _cacheMock.Verify(
            c => c.SetAsync($"order:{orderId}", It.IsAny<OrderDto>(), It.IsAny<TimeSpan?>(), It.IsAny<CancellationToken>()),
            Times.Once,
            "The order should be cached after fetching from the repository.");
    }

    [Fact]
    public async Task UpdateOrderStatusAsync_PublishesStatusChangedEvent()
    {
        // Arrange — set up an existing order in the repository
        var orderId = Guid.NewGuid();
        var order = new Order
        {
            Id = orderId,
            CustomerId = Guid.NewGuid(),
            Status = OrderStatus.Pending,
            ShippingAddress = new Address
            {
                Street = "123 Main",
                City = "CT",
                Province = "WC",
                PostalCode = "8001",
                Country = "ZA"
            },
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };

        _orderRepoMock
            .Setup(r => r.GetByIdAsync(orderId, It.IsAny<CancellationToken>()))
            .ReturnsAsync(order);

        _orderRepoMock
            .Setup(r => r.UpdateAsync(It.IsAny<Order>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _cacheMock
            .Setup(c => c.RemoveAsync(It.IsAny<string>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _messageBusMock
            .Setup(m => m.PublishAsync(It.IsAny<string>(), It.IsAny<OrderStatusChangedMessage>(), It.IsAny<CancellationToken>()))
            .Returns(Task.CompletedTask);

        _customerRepoMock
            .Setup(r => r.GetByIdAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>()))
            .ReturnsAsync((Customer?)null);

        // Act
        var result = await _sut.UpdateOrderStatusAsync(orderId, "Confirmed");

        // Assert — verify the status-changed event was published
        _messageBusMock.Verify(
            m => m.PublishAsync(It.IsAny<string>(), It.IsAny<OrderStatusChangedMessage>(), It.IsAny<CancellationToken>()),
            Times.Once,
            "Expected an OrderStatusChangedMessage to be published after updating order status.");

        // Verify the cache was invalidated
        _cacheMock.Verify(
            c => c.RemoveAsync($"order:{orderId}", It.IsAny<CancellationToken>()),
            Times.Once,
            "The cached order should be invalidated after a status change.");
    }
}
