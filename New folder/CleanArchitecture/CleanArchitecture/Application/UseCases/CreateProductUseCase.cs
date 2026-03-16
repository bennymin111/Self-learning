using CleanArchitecture.Application.DTOs;
using CleanArchitecture.Domain.Entities;
using CleanArchitecture.Domain.Interfaces;

namespace CleanArchitecture.Application.UseCases;

/// <summary>
/// Use case: create a new product.
/// Delegates to Product.Create(...) — the domain factory for brand-new entities.
/// The use case never calls new Product() directly; it trusts the factory.
/// </summary>
public class CreateProductUseCase(IProductRepository repository)
{
    public async Task<ProductDto> ExecuteAsync(CreateProductRequest request, CancellationToken ct = default)
    {
        // Domain factory — generates Id, validates invariants, sets timestamps
        var product = Product.Create(
            request.Name,
            request.Description,
            request.Price,
            request.Stock);

        await repository.AddAsync(product, ct);

        return new ProductDto(
            product.Id, product.Name, product.Description,
            product.Price, product.Stock, product.CreatedAt, product.UpdatedAt);
    }
}
