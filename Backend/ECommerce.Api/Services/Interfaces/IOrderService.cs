using ECommerce.Api.DTOs.Orders;

namespace ECommerce.Api.Services.Interfaces;

public interface IOrderService
{
    Task<OrderResponse> CheckoutAsync(int userId, CheckoutRequest request, CancellationToken cancellationToken);
    Task<IReadOnlyList<OrderResponse>> GetHistoryAsync(int userId, CancellationToken cancellationToken);
    Task<IReadOnlyList<OrderResponse>> GetAllAsync(CancellationToken cancellationToken);
    Task<OrderResponse?> GetDetailsAsync(int userId, int orderId, CancellationToken cancellationToken);
    Task<OrderResponse?> UpdateStatusAsync(int orderId, UpdateOrderStatusRequest request, CancellationToken cancellationToken);
    Task<OrderResponse?> CancelAsync(int userId, int orderId, CancellationToken cancellationToken);
}
