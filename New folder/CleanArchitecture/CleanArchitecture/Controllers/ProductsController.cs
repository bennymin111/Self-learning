using CleanArchitecture.Application.DTOs;
using CleanArchitecture.Application.UseCases;
using Microsoft.AspNetCore.Mvc;

namespace CleanArchitecture.Controllers;

/// <summary>
/// API layer — the outermost ring in Clean Architecture.
///
/// The controller's only job is HTTP translation:
///   - map HTTP input  → call the right use case
///   - map use case result → HTTP response
///
/// It has zero business logic. It never touches the repository or the
/// domain entity directly — those live in inner layers.
/// </summary>
[ApiController]
[Route("api/[controller]")]
public class ProductsController(
    GetAllProductsUseCase getAllProducts,
    GetProductUseCase     getProduct,
    CreateProductUseCase  createProduct,
    UpdatePriceUseCase    updatePrice,
    AdjustStockUseCase    adjustStock,
    DeleteProductUseCase  deleteProduct) : ControllerBase
{
    // GET /api/products
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var products = await getAllProducts.ExecuteAsync(ct);
        return Ok(products);
    }

    // GET /api/products/{id}
    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken ct)
    {
        var product = await getProduct.ExecuteAsync(id, ct);
        return product is null ? NotFound() : Ok(product);
    }

    // POST /api/products
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProductRequest request, CancellationToken ct)
    {
        try
        {
            // Use case calls Product.Create(...) — the "new entity" factory
            var product = await createProduct.ExecuteAsync(request, ct);
            return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    // PATCH /api/products/{id}/price
    [HttpPatch("{id:guid}/price")]
    public async Task<IActionResult> UpdatePrice(Guid id, [FromBody] UpdatePriceRequest request, CancellationToken ct)
    {
        try
        {
            // Use case loads via Product.Reconstitute(...) then calls domain behaviour
            var product = await updatePrice.ExecuteAsync(id, request, ct);
            return product is null ? NotFound() : Ok(product);
        }
        catch (ArgumentException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    // PATCH /api/products/{id}/stock
    [HttpPatch("{id:guid}/stock")]
    public async Task<IActionResult> AdjustStock(Guid id, [FromBody] AdjustStockRequest request, CancellationToken ct)
    {
        try
        {
            var product = await adjustStock.ExecuteAsync(id, request, ct);
            return product is null ? NotFound() : Ok(product);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = ex.Message });
        }
    }

    // DELETE /api/products/{id}
    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id, CancellationToken ct)
    {
        var deleted = await deleteProduct.ExecuteAsync(id, ct);
        return deleted ? NoContent() : NotFound();
    }
}
