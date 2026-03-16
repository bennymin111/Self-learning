namespace Oms.Application.Services;

using Oms.Application.DTOs;

public interface IInventoryService
{
    Task<bool> CheckStockAsync(Guid productId, int quantity, CancellationToken ct = default);
    Task<bool> ReserveStockAsync(Guid productId, int quantity, CancellationToken ct = default);
    Task<IReadOnlyList<ProductDto>> CalculateReorderPointsAsync(CancellationToken ct = default);
}
