namespace Oms.Application.Services;

using Oms.Application.DTOs;

public interface IOrderService
{
    Task<OrderDto?> GetOrderAsync(Guid id, CancellationToken ct = default);
    Task<IReadOnlyList<OrderDto>> GetOrdersByCustomerAsync(Guid customerId, CancellationToken ct = default);
    Task<IReadOnlyList<OrderDto>> GetAllOrdersAsync(CancellationToken ct = default);
    Task<OrderDto> CreateOrderAsync(CreateOrderRequest request, CancellationToken ct = default);
    Task<OrderDto> UpdateOrderStatusAsync(Guid id, string newStatus, CancellationToken ct = default);
    Task CancelOrderAsync(Guid id, CancellationToken ct = default);
}
