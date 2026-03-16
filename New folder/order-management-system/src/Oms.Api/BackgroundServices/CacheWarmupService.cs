using Oms.Application.Interfaces;
using Oms.Application.Services;

namespace Oms.Api.BackgroundServices;

public class CacheWarmupService(IServiceScopeFactory scopeFactory, ILogger<CacheWarmupService> logger) : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stoppingToken)
    {
        logger.LogInformation("CacheWarmupService starting — warming up caches in parallel");

        try
        {
            using var scope = scopeFactory.CreateScope();
            var productService = scope.ServiceProvider.GetRequiredService<IProductService>();
            var customerService = scope.ServiceProvider.GetRequiredService<ICustomerService>();

            await Task.WhenAll(
                WarmUpProductsAsync(productService, stoppingToken),
                WarmUpCustomersAsync(customerService, stoppingToken));

            logger.LogInformation("CacheWarmupService completed — all caches warmed up successfully");
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            logger.LogError(ex, "CacheWarmupService failed during cache warmup");
        }
    }

    private async Task WarmUpProductsAsync(IProductService productService, CancellationToken ct)
    {
        logger.LogInformation("Warming up products cache");
        var products = await productService.GetAllProductsAsync(ct);
        logger.LogInformation("Products cache warmed up with {Count} products", products.Count);
    }

    private async Task WarmUpCustomersAsync(ICustomerService customerService, CancellationToken ct)
    {
        logger.LogInformation("Warming up customers cache");
        var customers = await customerService.GetAllCustomersAsync(ct);
        logger.LogInformation("Customers cache warmed up with {Count} customers", customers.Count);
    }
}
