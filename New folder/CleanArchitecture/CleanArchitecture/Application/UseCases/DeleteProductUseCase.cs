using CleanArchitecture.Domain.Interfaces;

namespace CleanArchitecture.Application.UseCases;

/// <summary>
/// Use case: delete a product by ID.
/// Returns false when the product does not exist.
/// </summary>
public class DeleteProductUseCase(IProductRepository repository)
{
    public async Task<bool> ExecuteAsync(Guid id, CancellationToken ct = default)
    {
        var product = await repository.GetByIdAsync(id, ct);
        if (product is null) return false;

        await repository.DeleteAsync(id, ct);
        return true;
    }
}
