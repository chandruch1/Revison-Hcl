using ECommerce.Api.DTOs.Inventory;
using ECommerce.Api.Exceptions;
using ECommerce.Api.Models;
using ECommerce.Api.Repositories.Interfaces;
using ECommerce.Api.Services.Interfaces;

namespace ECommerce.Api.Services;

public sealed class InventoryService(IInventoryRepository repository) : IInventoryService
{
    public async Task<IReadOnlyList<InventoryResponse>> GetAllAsync(CancellationToken cancellationToken) =>
        (await repository.GetAllAsync(cancellationToken)).Select(Map).ToList();

    public async Task<InventoryResponse?> GetByProductIdAsync(int productId, CancellationToken cancellationToken)
    {
        var inventory = await repository.GetByProductIdAsync(productId, cancellationToken);
        return inventory is null ? null : Map(inventory);
    }

    public async Task<IReadOnlyList<InventoryResponse>> GetLowStockAsync(CancellationToken cancellationToken) =>
        (await repository.GetLowStockAsync(cancellationToken)).Select(Map).ToList();

    public async Task<IReadOnlyList<InventoryResponse>> GetOutOfStockAsync(CancellationToken cancellationToken) =>
        (await repository.GetOutOfStockAsync(cancellationToken)).Select(Map).ToList();

    public async Task<InventoryResponse?> UpdateAsync(int productId, UpdateInventoryRequest request, CancellationToken cancellationToken)
    {
        if (request.AvailableStock < 0) throw new ArgumentException("Available stock cannot be negative.");
        if (request.ReorderLevel < 0) throw new ArgumentException("Reorder level cannot be negative.");

        var inventory = await repository.GetByProductIdAsync(productId, cancellationToken);
        if (inventory is null) return null;
        inventory.AvailableStock = request.AvailableStock;
        inventory.ReorderLevel = request.ReorderLevel;
        inventory.LastUpdated = DateTimeOffset.UtcNow;
        await repository.SaveChangesAsync(cancellationToken);
        return Map(inventory);
    }

    public async Task<InventoryResponse?> AdjustAsync(int productId, AdjustInventoryRequest request, CancellationToken cancellationToken)
    {
        if (request.Adjustment == 0) throw new ArgumentException("Adjustment cannot be zero.");
        var inventory = await repository.GetByProductIdAsync(productId, cancellationToken);
        if (inventory is null) return null;
        var adjusted = inventory.AvailableStock + request.Adjustment;
        if (adjusted < 0) throw new BusinessRuleException("Insufficient stock.");
        inventory.AvailableStock = adjusted;
        inventory.LastUpdated = DateTimeOffset.UtcNow;
        await repository.SaveChangesAsync(cancellationToken);
        return Map(inventory);
    }

    private static InventoryResponse Map(Inventory inventory) =>
        new(inventory.InventoryId, inventory.ProductId, inventory.Product.ProductName,
            inventory.AvailableStock, inventory.ReorderLevel, inventory.LastUpdated);
}
