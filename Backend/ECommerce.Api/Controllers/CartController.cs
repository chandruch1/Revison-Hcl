using ECommerce.Api.DTOs.Cart;
using ECommerce.Api.Exceptions;
using ECommerce.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;
using System.Security.Authentication;

namespace ECommerce.Api.Controllers;

[ApiController]
[Route("api/cart")]
[Authorize]
public sealed class CartController(ICartService cartService) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<CartResponse>> Get(CancellationToken cancellationToken)
    {
        var userId = GetUserId();
        return Ok(await cartService.GetAsync(userId, cancellationToken));
    }

    [HttpPost("items")]
    public async Task<ActionResult<CartResponse>> AddOrUpdate(UpdateCartItemRequest request, CancellationToken cancellationToken)
    {
        try { return Ok(await cartService.AddOrUpdateAsync(GetUserId(), request, cancellationToken)); }
        catch (ArgumentException ex) { return Problem(statusCode: StatusCodes.Status400BadRequest, title: "Invalid Request", detail: ex.Message); }
        catch (BusinessRuleException ex) { return Problem(statusCode: StatusCodes.Status400BadRequest, title: "Invalid Request", detail: ex.Message); }
        catch (KeyNotFoundException ex) { return Problem(statusCode: StatusCodes.Status404NotFound, title: "Not Found", detail: ex.Message); }
    }

    [HttpDelete("items/{productId:int}")]
    public async Task<ActionResult<CartResponse>> Remove(int productId, CancellationToken cancellationToken) =>
        Ok(await cartService.RemoveAsync(GetUserId(), productId, cancellationToken));

    private int GetUserId()
    {
        var claim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        if (int.TryParse(claim, out var userId) && userId > 0) return userId;
        throw new AuthenticationException("The authenticated user identity is invalid.");
    }
}
