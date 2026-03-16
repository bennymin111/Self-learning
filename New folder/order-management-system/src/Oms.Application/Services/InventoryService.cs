namespace Oms.Application.Services;

using Oms.Application.DTOs;
using Oms.Application.Mapping;
using Oms.Domain.Entities;
using Oms.Domain.Interfaces;

/// <summary>
/// Demonstrates the critical difference between I/O-bound and CPU-bound async patterns.
///
/// KEY CONCEPT — I/O-bound vs CPU-bound:
///
/// I/O-bound operations (database queries, HTTP calls, file reads):
///   - Use "await" directly. The thread is released back to the thread pool while
///     waiting for the external system to respond. No thread is consumed during the wait.
///   - Example: await _repository.GetByIdAsync(id, ct)
///
/// CPU-bound operations (complex calculations, data processing, sorting):
///   - Use "await Task.Run(() => ..., ct)" to offload the work to a thread-pool thread.
///   - This prevents blocking the calling thread (e.g., an ASP.NET request thread),
///     keeping the application responsive to other incoming requests.
///   - Without Task.Run, a CPU-bound method would monopolise the calling thread
///     for the entire duration of the computation.
///   - Example: await Task.Run(() => HeavyCalculation(data), ct)
/// </summary>
public class InventoryService : IInventoryService
{
    private readonly IProductRepository _productRepository;

    public InventoryService(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    /// <summary>
    /// Checks whether sufficient stock is available for a product.
    ///
    /// This is I/O-bound: the await releases the thread while the database query executes.
    /// The thread is returned to the thread pool and can serve other requests.
    /// When the database responds, a thread pool thread picks up execution after the await.
    /// No Task.Run is needed — the database driver provides a truly async API.
    /// </summary>
    public async Task<bool> CheckStockAsync(Guid productId, int quantity, CancellationToken ct = default)
    {
        // I/O-bound: the thread is NOT blocked while waiting for the database.
        // The underlying database driver (e.g., Npgsql, MongoDB driver) uses
        // asynchronous I/O completion ports — no thread sits idle during the wait.
        var product = await _productRepository.GetByIdAsync(productId, ct).ConfigureAwait(false);

        if (product is null)
            return false;

        return product.StockQuantity >= quantity;
    }

    /// <summary>
    /// Reserves stock for a product by decrementing the available quantity.
    ///
    /// This is I/O-bound: both the read and the update are database operations.
    /// Each await yields the thread — no thread is consumed while waiting for I/O.
    /// </summary>
    public async Task<bool> ReserveStockAsync(Guid productId, int quantity, CancellationToken ct = default)
    {
        // I/O-bound: await releases the thread while the query runs against the database
        var product = await _productRepository.GetByIdAsync(productId, ct).ConfigureAwait(false);

        if (product is null || product.StockQuantity < quantity)
            return false;

        product.StockQuantity -= quantity;

        // I/O-bound: await releases the thread while the update is persisted
        await _productRepository.UpdateAsync(product, ct).ConfigureAwait(false);

        return true;
    }

    /// <summary>
    /// Calculates reorder points for all products. This method demonstrates BOTH patterns:
    ///
    /// Step 1 (I/O-bound): Fetch all products from the database.
    ///   - Uses a simple await — the thread is released during the network call.
    ///
    /// Step 2 (CPU-bound): Run a computationally expensive algorithm to calculate
    ///   reorder points, safety stock levels, and demand forecasting.
    ///   - Uses Task.Run to offload the work to a background thread-pool thread.
    ///   - WHY Task.Run? Without it, this CPU-intensive loop would block the calling
    ///     thread (e.g., an ASP.NET request thread) for the entire computation,
    ///     preventing it from handling other HTTP requests.
    ///   - The CancellationToken is passed to Task.Run so the work can be cancelled
    ///     if the HTTP request is aborted (e.g., client disconnects).
    /// </summary>
    public async Task<IReadOnlyList<ProductDto>> CalculateReorderPointsAsync(CancellationToken ct = default)
    {
        // STEP 1 — I/O-bound: fetch all products from the database.
        // No thread is blocked here. The thread returns to the pool while the DB query runs.
        var products = await _productRepository.GetAllAsync(ct).ConfigureAwait(false);

        // STEP 2 — CPU-bound: offload expensive computation to a thread-pool thread.
        // Task.Run is appropriate here because CalculateReorderPointsInternal performs
        // pure computation (mathematical calculations, sorting, iterating large collections).
        // Without Task.Run, this synchronous work would block the calling thread,
        // reducing the server's ability to handle concurrent requests.
        var reorderProducts = await Task.Run(
            () => CalculateReorderPointsInternal(products, ct), ct).ConfigureAwait(false);

        return reorderProducts;
    }

    /// <summary>
    /// Pure CPU-bound computation: calculates which products need reordering based on
    /// simulated demand forecasting and safety stock calculations.
    ///
    /// This method is synchronous — it does no I/O. It runs entirely on the CPU,
    /// processing in-memory data. That is why the caller wraps it in Task.Run:
    /// to avoid blocking an ASP.NET request thread with synchronous CPU work.
    ///
    /// IMPORTANT: CPU-bound code should check the CancellationToken periodically
    /// (e.g., inside loops) so it can exit early if the request is cancelled.
    /// </summary>
    private static List<ProductDto> CalculateReorderPointsInternal(
        IReadOnlyList<Product> products,
        CancellationToken ct)
    {
        var result = new List<ProductDto>();

        foreach (var product in products)
        {
            // Check cancellation inside the loop so we can abort long computations
            // if the client disconnects or the request times out
            ct.ThrowIfCancellationRequested();

            // Simulate a CPU-intensive reorder point calculation:
            // In a real system this might involve demand forecasting, lead time analysis,
            // safety stock formulas (e.g., Z * sigma_demand * sqrt(lead_time)), etc.
            var averageDailyDemand = product.StockQuantity * 0.1;
            var leadTimeDays = 7;
            var safetyStock = averageDailyDemand * 1.5;
            var reorderPoint = (averageDailyDemand * leadTimeDays) + safetyStock;

            if (product.StockQuantity <= reorderPoint)
            {
                result.Add(ProductMapper.ToDto(product));
            }
        }

        return result;
    }
}
