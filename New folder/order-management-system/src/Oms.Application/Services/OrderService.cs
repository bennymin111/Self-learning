namespace Oms.Application.Services;

using Oms.Application.Contracts;
using Oms.Application.DTOs;
using Oms.Application.Mapping;
using Oms.Domain.Entities;
using Oms.Domain.Enums;
using Oms.Domain.Interfaces;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly ICustomerRepository _customerRepository;
    private readonly IProductRepository _productRepository;
    private readonly ICacheService _cache;
    private readonly IMessageBus _messageBus;

    public OrderService(
        IOrderRepository orderRepository,
        ICustomerRepository customerRepository,
        IProductRepository productRepository,
        ICacheService cache,
        IMessageBus messageBus)
    {
        _orderRepository = orderRepository;
        _customerRepository = customerRepository;
        _productRepository = productRepository;
        _cache = cache;
        _messageBus = messageBus;
    }

    /// <summary>
    /// Retrieves an order by ID using the cache-aside pattern.
    /// 1. Check the cache first (I/O-bound — awaits Redis without blocking a thread).
    /// 2. On cache miss, query the database (I/O-bound — awaits MongoDB/PostgreSQL).
    /// 3. Store the result in cache for subsequent reads.
    /// </summary>
    public async Task<OrderDto?> GetOrderAsync(Guid id, CancellationToken ct = default)
    {
        var cacheKey = $"order:{id}";

        // I/O-bound: no thread blocked while awaiting the cache (e.g., Redis network call)
        var cached = await _cache.GetAsync<OrderDto>(cacheKey, ct).ConfigureAwait(false);
        if (cached is not null)
            return cached;

        // I/O-bound: no thread blocked while awaiting the database query
        var order = await _orderRepository.GetByIdAsync(id, ct).ConfigureAwait(false);
        if (order is null)
            return null;

        // I/O-bound: fetch the customer to enrich the DTO with the customer name
        var customer = await _customerRepository.GetByIdAsync(order.CustomerId, ct).ConfigureAwait(false);

        var dto = OrderMapper.ToDto(order, customer);

        // I/O-bound: store in cache for future reads (fire-and-await, not fire-and-forget,
        // so we know the cache write completed before returning)
        await _cache.SetAsync(cacheKey, dto, TimeSpan.FromMinutes(10), ct).ConfigureAwait(false);

        return dto;
    }

    /// <summary>
    /// Retrieves all orders for a given customer.
    /// Each repository call is I/O-bound — the thread is returned to the pool
    /// while waiting for the database response.
    /// </summary>
    public async Task<IReadOnlyList<OrderDto>> GetOrdersByCustomerAsync(Guid customerId, CancellationToken ct = default)
    {
        // I/O-bound: no thread blocked while awaiting the database
        var orders = await _orderRepository.GetByCustomerIdAsync(customerId, ct).ConfigureAwait(false);
        var customer = await _customerRepository.GetByIdAsync(customerId, ct).ConfigureAwait(false);

        return orders.Select(o => OrderMapper.ToDto(o, customer)).ToList();
    }

    /// <summary>
    /// Retrieves all orders. For each order we look up the customer to populate CustomerName.
    /// All awaits are I/O-bound — no threads are blocked while waiting for responses.
    /// </summary>
    public async Task<IReadOnlyList<OrderDto>> GetAllOrdersAsync(CancellationToken ct = default)
    {
        // I/O-bound: no thread blocked while awaiting the database
        var orders = await _orderRepository.GetAllAsync(ct).ConfigureAwait(false);

        var result = new List<OrderDto>(orders.Count);
        foreach (var order in orders)
        {
            // I/O-bound: each customer lookup releases the thread back to the pool while waiting
            var customer = await _customerRepository.GetByIdAsync(order.CustomerId, ct).ConfigureAwait(false);
            result.Add(OrderMapper.ToDto(order, customer));
        }

        return result;
    }

    /// <summary>
    /// Creates an order: maps the request to a domain entity, enriches line items
    /// with product data, persists to the database, and publishes an event.
    /// Every await is I/O-bound — the calling thread is never blocked.
    /// </summary>
    public async Task<OrderDto> CreateOrderAsync(CreateOrderRequest request, CancellationToken ct = default)
    {
        var order = OrderMapper.ToEntity(request);

        // Enrich each line item with product details (name, price) from the product repository
        foreach (var item in order.Items)
        {
            // I/O-bound: no thread blocked while awaiting the product lookup
            var product = await _productRepository.GetByIdAsync(item.ProductId, ct).ConfigureAwait(false)
                ?? throw new InvalidOperationException($"Product {item.ProductId} not found.");

            item.ProductName = product.Name;
            item.UnitPrice = product.Price;
            item.TotalPrice = product.Price * item.Quantity;
        }

        order.TotalAmount = order.Items.Sum(i => i.TotalPrice);

        // I/O-bound: no thread blocked while persisting the order to the database
        await _orderRepository.AddAsync(order, ct).ConfigureAwait(false);

        // I/O-bound: publish an event to the message bus (e.g., RabbitMQ, Azure Service Bus)
        // so downstream services (inventory, notifications) can react asynchronously
        await _messageBus.PublishAsync(
            "order.created",
            new OrderCreatedMessage(order.Id, order.CustomerId, order.TotalAmount, order.CreatedAt),
            ct).ConfigureAwait(false);

        var customer = await _customerRepository.GetByIdAsync(order.CustomerId, ct).ConfigureAwait(false);
        return OrderMapper.ToDto(order, customer);
    }

    /// <summary>
    /// Updates the status of an existing order and publishes a status-changed event.
    /// Demonstrates parsing an enum from a string and invalidating the cache entry.
    /// </summary>
    public async Task<OrderDto> UpdateOrderStatusAsync(Guid id, string newStatus, CancellationToken ct = default)
    {
        // I/O-bound: no thread blocked while awaiting the database
        var order = await _orderRepository.GetByIdAsync(id, ct).ConfigureAwait(false)
            ?? throw new KeyNotFoundException($"Order {id} not found.");

        if (!Enum.TryParse<OrderStatus>(newStatus, ignoreCase: true, out var parsedStatus))
            throw new ArgumentException($"Invalid order status: {newStatus}");

        var oldStatus = order.Status;
        order.Status = parsedStatus;
        order.UpdatedAt = DateTime.UtcNow;

        // I/O-bound: persist the updated order to the database
        await _orderRepository.UpdateAsync(order, ct).ConfigureAwait(false);

        // I/O-bound: invalidate the cached order so the next read fetches fresh data
        await _cache.RemoveAsync($"order:{id}", ct).ConfigureAwait(false);

        // I/O-bound: publish a status-changed event to the message bus
        await _messageBus.PublishAsync(
            "order.status-changed",
            new OrderStatusChangedMessage(order.Id, oldStatus.ToString(), parsedStatus.ToString(), DateTime.UtcNow),
            ct).ConfigureAwait(false);

        var customer = await _customerRepository.GetByIdAsync(order.CustomerId, ct).ConfigureAwait(false);
        return OrderMapper.ToDto(order, customer);
    }

    /// <summary>
    /// Cancels an order by setting its status to Cancelled.
    /// Invalidates the cache and publishes a status-changed event.
    /// </summary>
    public async Task CancelOrderAsync(Guid id, CancellationToken ct = default)
    {
        // I/O-bound: no thread blocked while awaiting the database
        var order = await _orderRepository.GetByIdAsync(id, ct).ConfigureAwait(false)
            ?? throw new KeyNotFoundException($"Order {id} not found.");

        if (order.Status == OrderStatus.Cancelled)
            throw new InvalidOperationException("Order is already cancelled.");

        var oldStatus = order.Status;
        order.Status = OrderStatus.Cancelled;
        order.UpdatedAt = DateTime.UtcNow;

        // I/O-bound: persist the cancellation to the database
        await _orderRepository.UpdateAsync(order, ct).ConfigureAwait(false);

        // I/O-bound: remove stale cache entry
        await _cache.RemoveAsync($"order:{id}", ct).ConfigureAwait(false);

        // I/O-bound: notify downstream services that the order was cancelled
        await _messageBus.PublishAsync(
            "order.status-changed",
            new OrderStatusChangedMessage(order.Id, oldStatus.ToString(), OrderStatus.Cancelled.ToString(), DateTime.UtcNow),
            ct).ConfigureAwait(false);
    }
}
