using ECommerce.Api.DTOs.Orders;
using ECommerce.Api.Exceptions;
using ECommerce.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using System.Security.Authentication;

namespace ECommerce.Api.Controllers;

[ApiController]
[Route("api/orders")]
[Authorize]
public sealed class OrdersController(IOrderService orderService, ILogger<OrdersController> logger) : ControllerBase
{
    [HttpPost("checkout")]
    public async Task<ActionResult<OrderResponse>> Checkout(CheckoutRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var order = await orderService.CheckoutAsync(GetUserId(), request, cancellationToken);
            logger.LogInformation("Checkout completed for order {OrderId}.", order.OrderId);
            return CreatedAtAction(nameof(GetById), new { id = order.OrderId }, order);
        }
        catch (BusinessRuleException ex) { return Problem(statusCode: StatusCodes.Status400BadRequest, title: "Invalid Request", detail: ex.Message); }
        catch (ArgumentException ex) { return Problem(statusCode: StatusCodes.Status400BadRequest, title: "Invalid Request", detail: ex.Message); }
    }

    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<OrderResponse>>> GetHistory(CancellationToken cancellationToken) =>
        Ok(await orderService.GetHistoryAsync(GetUserId(), cancellationToken));

    [HttpGet("admin")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<IReadOnlyList<OrderResponse>>> GetAllForAdmin(CancellationToken cancellationToken) =>
        Ok(await orderService.GetAllAsync(cancellationToken));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<OrderResponse>> GetById(int id, CancellationToken cancellationToken)
    {
        var order = await orderService.GetDetailsAsync(GetUserId(), id, cancellationToken);
        return order is null ? Problem(statusCode: StatusCodes.Status404NotFound, title: "Not Found", detail: "Order not found.") : Ok(order);
    }

    [HttpPatch("{id:int}/status")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<OrderResponse>> UpdateStatus(int id, UpdateOrderStatusRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var order = await orderService.UpdateStatusAsync(id, request, cancellationToken);
            if (order is null)
                return Problem(statusCode: StatusCodes.Status404NotFound, title: "Not Found", detail: "Order not found.");
            logger.LogInformation("Order {OrderId} status changed to {OrderStatus}.", order.OrderId, order.OrderStatus);
            return Ok(order);
        }
        catch (ArgumentException ex) { return Problem(statusCode: StatusCodes.Status400BadRequest, title: "Invalid Request", detail: ex.Message); }
    }

    [HttpPost("{id:int}/cancel")]
    public async Task<ActionResult<OrderResponse>> Cancel(int id, CancellationToken cancellationToken)
    {
        try
        {
            var order = await orderService.CancelAsync(GetUserId(), id, cancellationToken);
            if (order is null)
                return Problem(statusCode: StatusCodes.Status404NotFound, title: "Not Found", detail: "Order not found.");
            logger.LogInformation("Order {OrderId} was cancelled.", order.OrderId);
            return Ok(order);
        }
        catch (UnauthorizedAccessException) { return Problem(statusCode: StatusCodes.Status403Forbidden, title: "Forbidden", detail: "You are not allowed to cancel this order."); }
        catch (BusinessRuleException ex) { return Problem(statusCode: StatusCodes.Status400BadRequest, title: "Invalid Request", detail: ex.Message); }
    }

    private int GetUserId()
    {
        var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (int.TryParse(claim, out var userId) && userId > 0) return userId;
        throw new AuthenticationException("The authenticated user identity is invalid.");
    }
}
