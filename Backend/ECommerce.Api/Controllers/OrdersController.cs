using ECommerce.Api.DTOs.Orders;
using ECommerce.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace ECommerce.Api.Controllers;

[ApiController]
[Route("api/orders")]
[Authorize]
public sealed class OrdersController(IOrderService orderService) : ControllerBase
{
    [HttpPost("checkout")]
    public async Task<ActionResult<OrderResponse>> Checkout(CheckoutRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var order = await orderService.CheckoutAsync(GetUserId(), request, cancellationToken);
            return CreatedAtAction(nameof(GetById), new { id = order.OrderId }, order);
        }
        catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
        catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<OrderResponse>>> GetHistory(CancellationToken cancellationToken) =>
        Ok(await orderService.GetHistoryAsync(GetUserId(), cancellationToken));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<OrderResponse>> GetById(int id, CancellationToken cancellationToken)
    {
        var order = await orderService.GetDetailsAsync(GetUserId(), id, cancellationToken);
        return order is null ? NotFound(new { message = "Order not found." }) : Ok(order);
    }

    [HttpPatch("{id:int}/status")]
    public async Task<ActionResult<OrderResponse>> UpdateStatus(int id, UpdateOrderStatusRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var order = await orderService.UpdateStatusAsync(GetUserId(), id, request, cancellationToken);
            return order is null ? NotFound(new { message = "Order not found." }) : Ok(order);
        }
        catch (UnauthorizedAccessException ex) { return StatusCode(StatusCodes.Status403Forbidden, new { message = ex.Message }); }
        catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }
    }

    [HttpPost("{id:int}/cancel")]
    public async Task<ActionResult<OrderResponse>> Cancel(int id, CancellationToken cancellationToken)
    {
        try
        {
            var order = await orderService.CancelAsync(GetUserId(), id, cancellationToken);
            return order is null ? NotFound(new { message = "Order not found." }) : Ok(order);
        }
        catch (UnauthorizedAccessException ex) { return StatusCode(StatusCodes.Status403Forbidden, new { message = ex.Message }); }
        catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
    }

    private int GetUserId()
    {
        var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return int.TryParse(claim, out var userId) ? userId : 1;
    }
}
