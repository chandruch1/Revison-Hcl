using ECommerce.Api.Data;
using ECommerce.Api.Models;
using ECommerce.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Api.Repositories;

public sealed class InventoryRepository(AppDbContext dbContext) : IInventoryRepository
{
    public async Task<List<Inventory>> GetAllAsync(CancellationToken cancellationToken) =>
        await dbContext.Inventories.AsNoTracking().Include(i => i.Product)
            .OrderBy(i => i.Product.ProductName).ToListAsync(cancellationToken);

    public async Task<Inventory?> GetByProductIdAsync(int productId, CancellationToken cancellationToken) =>
        await dbContext.Inventories.Include(i => i.Product)
            .FirstOrDefaultAsync(i => i.ProductId == productId, cancellationToken);

    public async Task<List<Inventory>> GetLowStockAsync(CancellationToken cancellationToken) =>
        await dbContext.Inventories.AsNoTracking().Include(i => i.Product)
            .Where(i => i.AvailableStock > 0 && i.AvailableStock <= i.ReorderLevel)
            .OrderBy(i => i.AvailableStock).ThenBy(i => i.Product.ProductName)
            .ToListAsync(cancellationToken);

    public async Task<List<Inventory>> GetOutOfStockAsync(CancellationToken cancellationToken) =>
        await dbContext.Inventories.AsNoTracking().Include(i => i.Product)
            .Where(i => i.AvailableStock == 0)
            .OrderBy(i => i.Product.ProductName).ToListAsync(cancellationToken);

    public Task SaveChangesAsync(CancellationToken cancellationToken) =>
        dbContext.SaveChangesAsync(cancellationToken);
}
