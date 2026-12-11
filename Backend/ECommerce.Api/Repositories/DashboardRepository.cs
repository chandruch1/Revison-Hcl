using ECommerce.Api.Data;
using ECommerce.Api.DTOs.Dashboard;
using ECommerce.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Api.Repositories;

public sealed class DashboardRepository(AppDbContext dbContext) : IDashboardRepository
{
    public async Task<DashboardSummary> GetSummaryAsync(CancellationToken cancellationToken)
    {
        var activeOrders = dbContext.Orders.AsNoTracking()
            .Where(o => o.OrderStatus != "Cancelled");

        var totalSales = await activeOrders.SumAsync(o => (decimal?)o.TotalAmount, cancellationToken) ?? 0m;
        var totalOrders = await dbContext.Orders.AsNoTracking().CountAsync(cancellationToken);
        var totalProducts = await dbContext.Products.AsNoTracking().CountAsync(p => p.IsActive, cancellationToken);
        var totalCustomers = await dbContext.Users.AsNoTracking()
            .CountAsync(u => u.Role == "Customer" && u.IsActive, cancellationToken);

        var salesByMonth = await activeOrders
            .GroupBy(o => new { o.OrderDate.Year, o.OrderDate.Month })
            .Select(g => new { g.Key.Year, g.Key.Month, Total = g.Sum(o => o.TotalAmount), Count = g.Count() })
            .OrderByDescending(x => x.Year).ThenByDescending(x => x.Month)
            .Take(12).ToListAsync(cancellationToken);

        var salesStatistics = salesByMonth
            .OrderBy(x => x.Year).ThenBy(x => x.Month)
            .Select(x => new SalesStatistic($"{x.Year}-{x.Month:D2}", x.Total, x.Count))
            .ToList();

        var orderStatuses = await dbContext.Orders.AsNoTracking()
            .GroupBy(o => o.OrderStatus)
            .Select(g => new { Status = g.Key, Count = g.Count() })
            .OrderBy(x => x.Status).ToListAsync(cancellationToken);

        var lowStock = await dbContext.Inventories.AsNoTracking()
            .Include(i => i.Product)
            .Where(i => i.AvailableStock <= i.ReorderLevel)
            .OrderBy(i => i.AvailableStock).ThenBy(i => i.Product.ProductName)
            .Select(i => new LowStockDashboardItem(i.ProductId, i.Product.ProductName,
                i.AvailableStock, i.ReorderLevel))
            .ToListAsync(cancellationToken);

        var soldItems = await dbContext.OrderItems.AsNoTracking()
            .Include(i => i.Product)
            .Include(i => i.Order)
            .Where(i => i.Order.OrderStatus != "Cancelled")
            .ToListAsync(cancellationToken);

        var productSales = soldItems
            .GroupBy(i => new { i.ProductId, i.Product.ProductName })
            .Select(g => new ProductSalesStatistic(
                g.Key.ProductId,
                g.Key.ProductName,
                g.Sum(i => i.Quantity),
                g.Sum(i => i.Quantity * i.UnitPrice)))
            .OrderByDescending(x => x.Revenue)
            .ToList();

        return new DashboardSummary(
            totalSales,
            totalOrders,
            totalProducts,
            totalCustomers,
            salesStatistics,
            orderStatuses.Select(x => new OrderStatusStatistic(x.Status, x.Count)).ToList(),
            lowStock,
            productSales);
    }
}
