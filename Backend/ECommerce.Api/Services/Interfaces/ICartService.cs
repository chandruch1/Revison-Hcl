using ECommerce.Api.DTOs.Cart;

namespace ECommerce.Api.Services.Interfaces;

public interface ICartService
{
    Task<CartResponse> GetAsync(int userId, CancellationToken cancellationToken);
    Task<CartResponse> AddOrUpdateAsync(int userId, UpdateCartItemRequest request, CancellationToken cancellationToken);
    Task<CartResponse> RemoveAsync(int userId, int productId, CancellationToken cancellationToken);
}
