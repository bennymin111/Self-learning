using Microsoft.AspNetCore.Mvc;
using Oms.Application.DTOs;
using Oms.Application.Services;

namespace Oms.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class OrdersController(IOrderService orderService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<OrderDto>>> GetAllOrders(CancellationToken ct)
    {
        var orders = await orderService.GetAllOrdersAsync(ct);
        return Ok(orders);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<OrderDto>> GetOrder(string id, CancellationToken ct)
    {
        if (!Guid.TryParse(id, out var guid))
            return BadRequest("Invalid order ID format.");

        var order = await orderService.GetOrderAsync(guid, ct);
        if (order is null)
            return NotFound();

        return Ok(order);
    }

    [HttpGet("customer/{customerId}")]
    public async Task<ActionResult<IReadOnlyList<OrderDto>>> GetOrdersByCustomer(string customerId, CancellationToken ct)
    {
        if (!Guid.TryParse(customerId, out var guid))
            return BadRequest("Invalid customer ID format.");

        var orders = await orderService.GetOrdersByCustomerAsync(guid, ct);
        return Ok(orders);
    }

    [HttpPost]
    public async Task<ActionResult<OrderDto>> CreateOrder([FromBody] CreateOrderRequest request, CancellationToken ct)
    {
        var order = await orderService.CreateOrderAsync(request, ct);
        return CreatedAtAction(nameof(GetOrder), new { id = order.Id }, order);
    }

    [HttpPatch("{id}/status")]
    public async Task<ActionResult<OrderDto>> UpdateStatus(string id, [FromBody] UpdateStatusRequest request, CancellationToken ct)
    {
        if (!Guid.TryParse(id, out var guid))
            return BadRequest("Invalid order ID format.");

        var order = await orderService.UpdateOrderStatusAsync(guid, request.Status, ct);
        return Ok(order);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> CancelOrder(string id, CancellationToken ct)
    {
        if (!Guid.TryParse(id, out var guid))
            return BadRequest("Invalid order ID format.");

        await orderService.CancelOrderAsync(guid, ct);
        return NoContent();
    }
}

public record UpdateStatusRequest(string Status);
