using CleanArchitecture.Application.DTOs;
using CleanArchitecture.Domain.Interfaces;

namespace CleanArchitecture.Application.UseCases;

/// <summary>
/// Use case: adjust stock by a positive or negative delta.
/// The domain entity enforces the "no negative stock" invariant.
/// </summary>
public class AdjustStockUseCase(IProductRepository repository)
{
    public async Task<ProductDto?> ExecuteAsync(Guid id, AdjustStockRequest request, CancellationToken ct = default)
    {
        var product = await repository.GetByIdAsync(id, ct);
        if (product is null) return null;

        product.AdjustStock(request.Delta);

        await repository.UpdateAsync(product, ct);

        return new ProductDto(
            product.Id, product.Name, product.Description,
            product.Price, product.Stock, product.CreatedAt, product.UpdatedAt);
    }
}
