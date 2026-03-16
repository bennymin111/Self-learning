namespace Oms.Application.Mapping;

using Oms.Application.DTOs;
using Oms.Domain.Entities;

public static class ProductMapper
{
    public static ProductDto ToDto(Product product) =>
        new(
            Id: product.Id,
            Name: product.Name,
            Description: product.Description,
            Price: product.Price,
            Currency: product.Currency,
            StockQuantity: product.StockQuantity,
            Category: product.Category,
            IsActive: product.IsActive);

    public static Product ToEntity(CreateProductRequest request) =>
        new()
        {
            Id = Guid.NewGuid(),
            Name = request.Name,
            Description = request.Description,
            Price = request.Price,
            Currency = request.Currency,
            StockQuantity = request.StockQuantity,
            Category = request.Category,
            IsActive = true
        };
}
