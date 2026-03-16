namespace CleanArchitecture.Domain.Entities;

/// <summary>
/// Product is the core domain entity. It has no knowledge of databases,
/// HTTP, or any infrastructure concern.
///
/// Two factory functions control how a Product comes to life:
///
///   Product.Create(...)        — builds a brand-new product (generates Id, sets CreatedAt)
///   Product.Reconstitute(...)  — rebuilds an existing product from stored data (no side-effects)
///
/// The private constructor enforces that every Product is created through
/// one of these two controlled paths.
/// </summary>
public class Product
{
    public Guid Id { get; private set; }
    public string Name { get; private set; }
    public string Description { get; private set; }
    public decimal Price { get; private set; }
    public int Stock { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    // Private constructor — no one outside this class can call new Product(...)
    private Product() { Name = string.Empty; Description = string.Empty; }

    /// <summary>
    /// Factory: Create a brand-new product.
    /// Generates a new Id and timestamps — used when handling a CreateProduct request.
    /// </summary>
    public static Product Create(string name, string description, decimal price, int stock)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Product name is required.", nameof(name));

        if (price < 0)
            throw new ArgumentException("Price cannot be negative.", nameof(price));

        if (stock < 0)
            throw new ArgumentException("Stock cannot be negative.", nameof(stock));

        var now = DateTime.UtcNow;

        return new Product
        {
            Id          = Guid.NewGuid(),
            Name        = name.Trim(),
            Description = description?.Trim() ?? string.Empty,
            Price       = price,
            Stock       = stock,
            CreatedAt   = now,
            UpdatedAt   = now,
        };
    }

    /// <summary>
    /// Factory: Reconstitute an existing product from persisted data.
    /// Accepts the stored Id and timestamps — used when loading from a repository.
    /// No business rules are re-validated here; the data is already trusted.
    /// </summary>
    public static Product Reconstitute(
        Guid id, string name, string description,
        decimal price, int stock,
        DateTime createdAt, DateTime updatedAt)
    {
        return new Product
        {
            Id          = id,
            Name        = name,
            Description = description,
            Price       = price,
            Stock       = stock,
            CreatedAt   = createdAt,
            UpdatedAt   = updatedAt,
        };
    }

    // Domain behaviour — the entity owns its own state changes
    public void UpdatePrice(decimal newPrice)
    {
        if (newPrice < 0)
            throw new ArgumentException("Price cannot be negative.");

        Price     = newPrice;
        UpdatedAt = DateTime.UtcNow;
    }

    public void AdjustStock(int delta)
    {
        if (Stock + delta < 0)
            throw new InvalidOperationException("Insufficient stock.");

        Stock     += delta;
        UpdatedAt  = DateTime.UtcNow;
    }
}
