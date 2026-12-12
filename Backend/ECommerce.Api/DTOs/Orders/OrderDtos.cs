using System.ComponentModel.DataAnnotations;

namespace ECommerce.Api.DTOs.Orders;

/// <summary>Checkout request containing delivery and payment details.</summary>
public sealed record CheckoutRequest
{
    [Required, MinLength(10), MaxLength(500)]
    public required string DeliveryAddress { get; init; }
    [Required, RegularExpression("^(Card|Cash|UPI)$")]
    public required string PaymentMethod { get; init; }
}

/// <summary>Order item snapshot returned by the API.</summary>
public sealed record OrderItemResponse(int OrderItemId, int ProductId, string ProductName, int Quantity, decimal UnitPrice, decimal LineTotal);

/// <summary>Payment result returned for an order.</summary>
public sealed record PaymentResponse(int PaymentId, string PaymentMethod, decimal Amount, string PaymentStatus);

/// <summary>Order returned by the API.</summary>
public sealed record OrderResponse(int OrderId, DateTimeOffset OrderDate, decimal TotalAmount, string OrderStatus, string DeliveryAddress, IReadOnlyList<OrderItemResponse> Items, PaymentResponse? Payment);

/// <summary>Request to change an order status.</summary>
public sealed record UpdateOrderStatusRequest
{
    [Required, RegularExpression("^(Pending|Confirmed|Processing|Shipped|Delivered|Cancelled)$")]
    public required string OrderStatus { get; init; }
}
