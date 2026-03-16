using Oms.Domain.Entities;

namespace Oms.Domain.Tests.Builders;

public class ProductBuilder
{
    private Guid _id = Guid.NewGuid();
    private string _name = "Widget";
    private string _description = "A high-quality widget";
    private decimal _price = 99.99m;
    private string _currency = "ZAR";
    private int _stockQuantity = 100;
    private string _category = "Electronics";
    private bool _isActive = true;

    public ProductBuilder WithId(Guid id) { _id = id; return this; }
    public ProductBuilder WithName(string name) { _name = name; return this; }
    public ProductBuilder WithDescription(string description) { _description = description; return this; }
    public ProductBuilder WithPrice(decimal price) { _price = price; return this; }
    public ProductBuilder WithCurrency(string currency) { _currency = currency; return this; }
    public ProductBuilder WithStockQuantity(int quantity) { _stockQuantity = quantity; return this; }
    public ProductBuilder WithCategory(string category) { _category = category; return this; }
    public ProductBuilder WithIsActive(bool isActive) { _isActive = isActive; return this; }

    public Product Build()
    {
        return new Product
        {
            Id = _id,
            Name = _name,
            Description = _description,
            Price = _price,
            Currency = _currency,
            StockQuantity = _stockQuantity,
            Category = _category,
            IsActive = _isActive
        };
    }
}
