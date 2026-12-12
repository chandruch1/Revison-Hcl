using ECommerce.Api.Data;
using ECommerce.Api.DTOs.Inventory;
using ECommerce.Api.Exceptions;
using ECommerce.Api.Models;
using ECommerce.Api.Repositories;
using ECommerce.Api.Services;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Tests.Services;

public class InventoryServiceTests
{
    private static (AppDbContext Context, InventoryService Service) Create(string name)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(name).Options;
        var context = new AppDbContext(options);
        var service = new InventoryService(new InventoryRepository(context));
        return (context, service);
    }

    [Fact]
    public async Task RetrievesAndUpdatesInventory()
    {
        var (context, service) = Create(nameof(RetrievesAndUpdatesInventory));
        context.Products.Add(new Product { ProductId = 1, ProductName = "Phone", Price = 500m, CategoryId = 1 });
        context.Inventories.Add(new Inventory { InventoryId = 1, ProductId = 1, AvailableStock = 10, ReorderLevel = 3 });
        await context.SaveChangesAsync();

        var updated = await service.UpdateAsync(1, new UpdateInventoryRequest { AvailableStock = 15, ReorderLevel = 5 }, CancellationToken.None);

        Assert.NotNull(updated);
        Assert.Equal(15, updated.AvailableStock);
        Assert.Equal(5, updated.ReorderLevel);
    }

    [Fact]
    public async Task PreventsNegativeAdjustment()
    {
        var (context, service) = Create(nameof(PreventsNegativeAdjustment));
        context.Products.Add(new Product { ProductId = 1, ProductName = "Phone", Price = 500m, CategoryId = 1 });
        context.Inventories.Add(new Inventory { InventoryId = 1, ProductId = 1, AvailableStock = 2, ReorderLevel = 1 });
        await context.SaveChangesAsync();

        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            service.AdjustAsync(1, new AdjustInventoryRequest { Adjustment = -3 }, CancellationToken.None));
        Assert.Equal(2, context.Inventories.Single().AvailableStock);
    }

    [Fact]
    public async Task PreventsNegativeStockUpdate()
    {
        var (context, service) = Create(nameof(PreventsNegativeStockUpdate));
        context.Products.Add(new Product { ProductId = 1, ProductName = "Phone", Price = 500m, CategoryId = 1 });
        context.Inventories.Add(new Inventory { InventoryId = 1, ProductId = 1, AvailableStock = 2 });
        await context.SaveChangesAsync();

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.UpdateAsync(1, new UpdateInventoryRequest { AvailableStock = -1 }, CancellationToken.None));
    }

    [Fact]
    public async Task RetrievesLowStockAndOutOfStock()
    {
        var (context, service) = Create(nameof(RetrievesLowStockAndOutOfStock));
        context.Products.AddRange(
            new Product { ProductId = 1, ProductName = "Low", Price = 10m, CategoryId = 1 },
            new Product { ProductId = 2, ProductName = "Zero", Price = 10m, CategoryId = 1 },
            new Product { ProductId = 3, ProductName = "Good", Price = 10m, CategoryId = 1 });
        context.Inventories.AddRange(
            new Inventory { ProductId = 1, AvailableStock = 2, ReorderLevel = 5 },
            new Inventory { ProductId = 2, AvailableStock = 0, ReorderLevel = 5 },
            new Inventory { ProductId = 3, AvailableStock = 20, ReorderLevel = 5 });
        await context.SaveChangesAsync();

        Assert.Single(await service.GetLowStockAsync(CancellationToken.None));
        Assert.Single(await service.GetOutOfStockAsync(CancellationToken.None));
    }
}
