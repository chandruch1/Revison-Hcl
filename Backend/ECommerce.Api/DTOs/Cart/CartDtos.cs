namespace ECommerce.Api.DTOs.Cart;

/// <summary>Request to add or update a cart item.</summary>
public sealed record UpdateCartItemRequest
{
    public int ProductId { get; init; }
    public int Quantity { get; init; }
}

/// <summary>Cart item returned by the API.</summary>
public sealed record CartItemResponse(int CartItemId, int ProductId, string ProductName, decimal UnitPrice, int Quantity, decimal LineTotal);

/// <summary>Shopping cart returned by the API.</summary>
public sealed record CartResponse(int CartId, IReadOnlyList<CartItemResponse> Items, decimal TotalAmount);
