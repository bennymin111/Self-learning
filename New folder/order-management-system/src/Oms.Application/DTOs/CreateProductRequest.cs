namespace Oms.Application.DTOs;

public record CreateProductRequest(
    string Name,
    string Description,
    decimal Price,
    string Currency,
    int StockQuantity,
    string Category);
