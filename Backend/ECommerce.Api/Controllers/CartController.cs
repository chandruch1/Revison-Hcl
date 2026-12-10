using ECommerce.Api.DTOs.Cart;
using ECommerce.Api.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace ECommerce.Api.Controllers;

[ApiController]
[Route("api/cart")]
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
        catch (ArgumentException ex) { return BadRequest(new { message = ex.Message }); }
        catch (InvalidOperationException ex) { return BadRequest(new { message = ex.Message }); }
        catch (KeyNotFoundException ex) { return NotFound(new { message = ex.Message }); }
    }

    [HttpDelete("items/{productId:int}")]
    public async Task<ActionResult<CartResponse>> Remove(int productId, CancellationToken cancellationToken) =>
        Ok(await cartService.RemoveAsync(GetUserId(), productId, cancellationToken));

    private int GetUserId()
    {
        if (Request.Headers.TryGetValue("X-User-Id", out var value) && int.TryParse(value, out var userId) && userId > 0)
            return userId;
        return 1;
    }
}
