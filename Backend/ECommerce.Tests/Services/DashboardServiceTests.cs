using ECommerce.Api.Data;
using ECommerce.Api.Models;
using ECommerce.Api.Repositories;
using ECommerce.Api.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using ECommerce.Api.Controllers;

namespace ECommerce.Tests.Services;

public class DashboardServiceTests
{
    [Fact]
    public void DashboardControllerRequiresAdminRole()
    {
        var authorize = typeof(DashboardController).GetCustomAttributes(typeof(AuthorizeAttribute), true)
            .Cast<AuthorizeAttribute>().Single();
        Assert.Equal("Admin", authorize.Roles);
    }

    [Fact]
    public async Task CalculatesDashboardSummaryFromDatabaseRecords()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(nameof(CalculatesDashboardSummaryFromDatabaseRecords)).Options;
        await using var context = new AppDbContext(options);
        context.Users.AddRange(
            new User { UserId = 1, Name = "Customer", Email = "customer@test.local", PasswordHash = "", Role = "Customer", IsActive = true },
            new User { UserId = 2, Name = "Admin", Email = "admin@test.local", PasswordHash = "", Role = "Admin", IsActive = true });
        context.Categories.Add(new Category { CategoryId = 1, CategoryName = "Test" });
        context.Products.Add(new Product { ProductId = 1, ProductName = "Phone", Price = 500m, CategoryId = 1, IsActive = true });
        context.Inventories.Add(new Inventory { ProductId = 1, AvailableStock = 2, ReorderLevel = 5 });
        context.Orders.AddRange(
            new Order { OrderId = 1, UserId = 1, OrderStatus = "Confirmed", TotalAmount = 1000m, OrderDate = DateTimeOffset.UtcNow },
            new Order { OrderId = 2, UserId = 1, OrderStatus = "Cancelled", TotalAmount = 200m, OrderDate = DateTimeOffset.UtcNow });
        context.OrderItems.Add(new OrderItem { OrderId = 1, ProductId = 1, Quantity = 2, UnitPrice = 500m });
        await context.SaveChangesAsync();
        var service = new DashboardService(new DashboardRepository(context));

        var summary = await service.GetSummaryAsync(CancellationToken.None);

        Assert.Equal(1000m, summary.TotalSales);
        Assert.Equal(2, summary.TotalOrders);
        Assert.Equal(1, summary.TotalProducts);
        Assert.Equal(1, summary.TotalCustomers);
        Assert.Single(summary.OrderStatusSummary, x => x.Status == "Confirmed");
        Assert.Single(summary.LowStockProducts);
        Assert.Equal(2, summary.ProductSales.Single().QuantitySold);
    }
}
