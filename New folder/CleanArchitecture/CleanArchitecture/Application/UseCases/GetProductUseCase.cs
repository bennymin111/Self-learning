using CleanArchitecture.Application.DTOs;
using CleanArchitecture.Domain.Interfaces;

namespace CleanArchitecture.Application.UseCases;

/// <summary>
/// Use case: retrieve a single product by ID.
/// Returns null when not found — the Controller decides the HTTP status code.
/// </summary>
public class GetProductUseCase(IProductRepository repository)
{
    public async Task<ProductDto?> ExecuteAsync(Guid id, CancellationToken ct = default)
    {
        // Repository returns a domain entity rebuilt via Product.Reconstitute(...)
        var product = await repository.GetByIdAsync(id, ct);
        if (product is null) return null;

        return new ProductDto(
            product.Id, product.Name, product.Description,
            product.Price, product.Stock, product.CreatedAt, product.UpdatedAt);
    }
}
