namespace CleanArchitecture.Application.DTOs;

// Outbound — what callers receive
public record ProductDto(
    Guid     Id,
    string   Name,
    string   Description,
    decimal  Price,
    int      Stock,
    DateTime CreatedAt,
    DateTime UpdatedAt);

// Inbound — what callers send to create a product
public record CreateProductRequest(
    string  Name,
    string  Description,
    decimal Price,
    int     Stock);

// Inbound — what callers send to update price / stock
public record UpdatePriceRequest(decimal NewPrice);
public record AdjustStockRequest(int Delta);
