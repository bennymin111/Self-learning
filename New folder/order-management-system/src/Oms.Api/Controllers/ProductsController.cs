using Microsoft.AspNetCore.Mvc;
using Oms.Application.DTOs;
using Oms.Application.Interfaces;

namespace Oms.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController(IProductService productService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ProductDto>>> GetAllProducts(CancellationToken ct)
    {
        var products = await productService.GetAllProductsAsync(ct);
        return Ok(products);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<ProductDto>> GetProduct(string id, CancellationToken ct)
    {
        if (!Guid.TryParse(id, out var guid))
            return BadRequest("Invalid product ID format.");

        var product = await productService.GetProductByIdAsync(guid, ct);
        if (product is null)
            return NotFound();

        return Ok(product);
    }

    [HttpGet("search")]
    public async Task<ActionResult<IReadOnlyList<ProductDto>>> SearchProducts([FromQuery] string query, CancellationToken ct)
    {
        var products = await productService.SearchProductsAsync(query, ct);
        return Ok(products);
    }

    [HttpPost]
    public async Task<ActionResult<ProductDto>> CreateProduct([FromBody] CreateProductRequest request, CancellationToken ct)
    {
        var product = await productService.CreateProductAsync(request, ct);
        return CreatedAtAction(nameof(GetProduct), new { id = product.Id }, product);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<ProductDto>> UpdateProduct(string id, [FromBody] UpdateProductRequest request, CancellationToken ct)
    {
        if (!Guid.TryParse(id, out var guid))
            return BadRequest("Invalid product ID format.");

        var product = await productService.UpdateProductAsync(guid, request, ct);
        return Ok(product);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProduct(string id, CancellationToken ct)
    {
        if (!Guid.TryParse(id, out var guid))
            return BadRequest("Invalid product ID format.");

        await productService.DeleteProductAsync(guid, ct);
        return NoContent();
    }
}
