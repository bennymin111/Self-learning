using CleanArchitecture.Application.DTOs;
using CleanArchitecture.Domain.Interfaces;

namespace CleanArchitecture.Application.UseCases;

/// <summary>
/// Use case: retrieve every product.
/// Each use case class has a single responsibility — one public Execute method.
/// It depends only on the Domain interface, never on Infrastructure directly.
/// </summary>
public class GetAllProductsUseCase(IProductRepository repository)
{
    public async Task<IReadOnlyList<ProductDto>> ExecuteAsync(CancellationToken ct = default)
    {
        var products = await repository.GetAllAsync(ct);

        return products
            .Select(p => new ProductDto(
                p.Id, p.Name, p.Description, p.Price, p.Stock, p.CreatedAt, p.UpdatedAt))
            .ToList();
    }
}
