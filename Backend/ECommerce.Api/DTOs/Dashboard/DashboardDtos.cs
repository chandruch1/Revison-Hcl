namespace ECommerce.Api.DTOs.Dashboard;

public sealed record SalesStatistic(string Period, decimal TotalSales, int OrderCount);

public sealed record OrderStatusStatistic(string Status, int Count);

public sealed record ProductSalesStatistic(int ProductId, string ProductName, int QuantitySold, decimal Revenue);

public sealed record LowStockDashboardItem(int ProductId, string ProductName, int AvailableStock, int ReorderLevel);

public sealed record DashboardSummary(
    decimal TotalSales,
    int TotalOrders,
    int TotalProducts,
    int TotalCustomers,
    IReadOnlyList<SalesStatistic> SalesStatistics,
    IReadOnlyList<OrderStatusStatistic> OrderStatusSummary,
    IReadOnlyList<LowStockDashboardItem> LowStockProducts,
    IReadOnlyList<ProductSalesStatistic> ProductSales);
