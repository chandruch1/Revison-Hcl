using ECommerce.Api.Data;
using ECommerce.Api.DTOs.Orders;
using ECommerce.Api.Exceptions;
using ECommerce.Api.Models;
using ECommerce.Api.Services;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Tests.Services;

public class OrderServiceTests
{
    private static AppDbContext CreateContext(string name)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(name)
            .Options;
        return new AppDbContext(options);
    }

    [Fact]
    public async Task CheckoutRejectsEmptyCart()
    {
        await using var context = CreateContext(nameof(CheckoutRejectsEmptyCart));
        context.Users.Add(new User { UserId = 1, Name = "Customer", Email = "one@test.local", PasswordHash = "", Role = "Customer" });
        await context.SaveChangesAsync();
        var service = new OrderService(context);

        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            service.CheckoutAsync(1, new CheckoutRequest { DeliveryAddress = "123 Test Street", PaymentMethod = "Card" }, CancellationToken.None));
    }

    [Fact]
    public async Task CheckoutCalculatesSnapshotTotalAndUpdatesStock()
    {
        await using var context = CreateContext(nameof(CheckoutCalculatesSnapshotTotalAndUpdatesStock));
        context.Users.Add(new User { UserId = 1, Name = "Customer", Email = "two@test.local", PasswordHash = "", Role = "Customer" });
        context.Categories.Add(new Category { CategoryId = 1, CategoryName = "Test" });
        context.Products.Add(new Product { ProductId = 1, ProductName = "Laptop", Price = 1500m, CategoryId = 1 });
        context.Inventories.Add(new Inventory { ProductId = 1, AvailableStock = 5, ReorderLevel = 2 });
        context.Carts.Add(new Cart { CartId = 1, UserId = 1 });
        context.CartItems.Add(new CartItem { CartId = 1, ProductId = 1, Quantity = 2 });
        await context.SaveChangesAsync();
        var service = new OrderService(context);

        var order = await service.CheckoutAsync(1, new CheckoutRequest { DeliveryAddress = "456 Long Street", PaymentMethod = "UPI" }, CancellationToken.None);

        Assert.Equal(3000m, order.TotalAmount);
        Assert.Equal("Paid", order.Payment?.PaymentStatus);
        Assert.Equal(3, context.Inventories.Single(i => i.ProductId == 1).AvailableStock);
    }

    [Fact]
    public async Task CheckoutRejectsInsufficientStock()
    {
        await using var context = CreateContext(nameof(CheckoutRejectsInsufficientStock));
        context.Users.Add(new User { UserId = 1, Name = "Customer", Email = "three@test.local", PasswordHash = "", Role = "Customer" });
        context.Categories.Add(new Category { CategoryId = 1, CategoryName = "Test" });
        context.Products.Add(new Product { ProductId = 1, ProductName = "Phone", Price = 500m, CategoryId = 1 });
        context.Inventories.Add(new Inventory { ProductId = 1, AvailableStock = 1, ReorderLevel = 2 });
        context.Carts.Add(new Cart { CartId = 1, UserId = 1 });
        context.CartItems.Add(new CartItem { CartId = 1, ProductId = 1, Quantity = 2 });
        await context.SaveChangesAsync();
        var service = new OrderService(context);

        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            service.CheckoutAsync(1, new CheckoutRequest { DeliveryAddress = "789 Delivery Road", PaymentMethod = "Card" }, CancellationToken.None));
        Assert.Equal(1, context.Inventories.Single(i => i.ProductId == 1).AvailableStock);
    }

    [Fact]
    public async Task CancellationRestoresStockAndRefundsPayment()
    {
        await using var context = CreateContext(nameof(CancellationRestoresStockAndRefundsPayment));
        context.Users.Add(new User { UserId = 1, Name = "Customer", Email = "cancel@test.local", PasswordHash = "", Role = "Customer" });
        context.Categories.Add(new Category { CategoryId = 1, CategoryName = "Test" });
        context.Products.Add(new Product { ProductId = 1, ProductName = "Phone", Price = 500m, CategoryId = 1 });
        context.Inventories.Add(new Inventory { ProductId = 1, AvailableStock = 3, ReorderLevel = 1 });
        var order = new Order { OrderId = 1, UserId = 1, OrderStatus = "Confirmed" };
        order.Items.Add(new OrderItem { OrderItemId = 1, ProductId = 1, Quantity = 2, UnitPrice = 500m });
        order.Payment = new Payment { PaymentId = 1, OrderId = 1, PaymentMethod = "Card", Amount = 1000m, PaymentStatus = "Paid" };
        context.Orders.Add(order);
        await context.SaveChangesAsync();
        var service = new OrderService(context);

        var cancelled = await service.CancelAsync(1, 1, CancellationToken.None);

        Assert.Equal("Cancelled", cancelled?.OrderStatus);
        Assert.Equal("Refunded", cancelled?.Payment?.PaymentStatus);
        Assert.Equal(5, context.Inventories.Single(i => i.ProductId == 1).AvailableStock);
    }
}
