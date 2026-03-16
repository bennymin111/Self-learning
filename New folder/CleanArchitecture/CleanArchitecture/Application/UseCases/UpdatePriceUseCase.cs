using CleanArchitecture.Application.DTOs;
using CleanArchitecture.Domain.Interfaces;

namespace CleanArchitecture.Application.UseCases;

/// <summary>
/// Use case: update a product's price.
/// Loads the entity (reconstituted from storage via the repository factory),
/// calls the domain behaviour, then persists the change.
/// </summary>
public class UpdatePriceUseCase(IProductRepository repository)
{
    public async Task<ProductDto?> ExecuteAsync(Guid id, UpdatePriceRequest request, CancellationToken ct = default)
    {
        // Repository uses Product.Reconstitute(...) internally — existing entity, no new Id
        var product = await repository.GetByIdAsync(id, ct);
        if (product is null) return null;

        // Domain behaviour — entity validates and updates its own state
        product.UpdatePrice(request.NewPrice);

        await repository.UpdateAsync(product, ct);

        return new ProductDto(
            product.Id, product.Name, product.Description,
            product.Price, product.Stock, product.CreatedAt, product.UpdatedAt);
    }
}
