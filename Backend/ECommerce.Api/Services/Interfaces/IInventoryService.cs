using ECommerce.Api.DTOs.Inventory;

namespace ECommerce.Api.Services.Interfaces;

public interface IInventoryService
{
    Task<IReadOnlyList<InventoryResponse>> GetAllAsync(CancellationToken cancellationToken);
    Task<InventoryResponse?> GetByProductIdAsync(int productId, CancellationToken cancellationToken);
    Task<IReadOnlyList<InventoryResponse>> GetLowStockAsync(CancellationToken cancellationToken);
    Task<IReadOnlyList<InventoryResponse>> GetOutOfStockAsync(CancellationToken cancellationToken);
    Task<InventoryResponse?> UpdateAsync(int productId, UpdateInventoryRequest request, CancellationToken cancellationToken);
    Task<InventoryResponse?> AdjustAsync(int productId, AdjustInventoryRequest request, CancellationToken cancellationToken);
}
