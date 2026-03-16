namespace Oms.Application.Services;

using Oms.Application.DTOs;
using Oms.Application.Interfaces;
using Oms.Application.Mapping;
using Oms.Domain.Interfaces;

public class ProductService(IProductRepository productRepository) : IProductService
{
    public async Task<IReadOnlyList<ProductDto>> GetAllProductsAsync(CancellationToken cancellationToken = default)
    {
        var products = await productRepository.GetAllAsync(cancellationToken).ConfigureAwait(false);
        return products.Select(ProductMapper.ToDto).ToList();
    }

    public async Task<ProductDto?> GetProductByIdAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var product = await productRepository.GetByIdAsync(id, cancellationToken).ConfigureAwait(false);
        return product is null ? null : ProductMapper.ToDto(product);
    }

    public async Task<IReadOnlyList<ProductDto>> SearchProductsAsync(string query, CancellationToken cancellationToken = default)
    {
        var products = await productRepository.SearchAsync(query, cancellationToken).ConfigureAwait(false);
        return products.Select(ProductMapper.ToDto).ToList();
    }

    public async Task<ProductDto> CreateProductAsync(CreateProductRequest request, CancellationToken cancellationToken = default)
    {
        var product = ProductMapper.ToEntity(request);
        await productRepository.AddAsync(product, cancellationToken).ConfigureAwait(false);
        return ProductMapper.ToDto(product);
    }

    public async Task<ProductDto> UpdateProductAsync(Guid id, UpdateProductRequest request, CancellationToken cancellationToken = default)
    {
        var product = await productRepository.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw new KeyNotFoundException($"Product {id} not found.");

        if (request.Name is not null) product.Name = request.Name;
        if (request.Description is not null) product.Description = request.Description;
        if (request.Price.HasValue) product.Price = request.Price.Value;
        if (request.StockQuantity.HasValue) product.StockQuantity = request.StockQuantity.Value;
        if (request.Category is not null) product.Category = request.Category;
        if (request.IsActive.HasValue) product.IsActive = request.IsActive.Value;

        await productRepository.UpdateAsync(product, cancellationToken).ConfigureAwait(false);
        return ProductMapper.ToDto(product);
    }

    public async Task DeleteProductAsync(Guid id, CancellationToken cancellationToken = default)
    {
        var product = await productRepository.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw new KeyNotFoundException($"Product {id} not found.");

        product.IsActive = false;
        await productRepository.UpdateAsync(product, cancellationToken).ConfigureAwait(false);
    }
}
