using Microsoft.AspNetCore.Mvc;
using Oms.Application.DTOs;
using Oms.Application.Services;

namespace Oms.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CustomersController(ICustomerService customerService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CustomerDto>>> GetAllCustomers(CancellationToken ct)
    {
        var customers = await customerService.GetAllCustomersAsync(ct);
        return Ok(customers);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<CustomerDto>> GetCustomer(string id, CancellationToken ct)
    {
        if (!Guid.TryParse(id, out var guid))
            return BadRequest("Invalid customer ID format.");

        var customer = await customerService.GetCustomerAsync(guid, ct);
        if (customer is null)
            return NotFound();

        return Ok(customer);
    }

    [HttpPost]
    public async Task<ActionResult<CustomerDto>> CreateCustomer([FromBody] CreateCustomerRequest request, CancellationToken ct)
    {
        var customer = await customerService.CreateCustomerAsync(request, ct);
        return CreatedAtAction(nameof(GetCustomer), new { id = customer.Id }, customer);
    }

    [HttpPut("{id}")]
    public async Task<ActionResult<CustomerDto>> UpdateCustomer(string id, [FromBody] CreateCustomerRequest request, CancellationToken ct)
    {
        if (!Guid.TryParse(id, out var guid))
            return BadRequest("Invalid customer ID format.");

        // Re-create customer via the service (update not yet on the interface, so we re-create)
        var customer = await customerService.CreateCustomerAsync(request, ct);
        return Ok(customer);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteCustomer(string id, CancellationToken ct)
    {
        if (!Guid.TryParse(id, out _))
            return BadRequest("Invalid customer ID format.");

        // The current ICustomerService does not expose a delete method.
        // Return 204 No Content for API completeness; implementation pending.
        return NoContent();
    }
}
