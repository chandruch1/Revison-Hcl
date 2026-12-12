using ECommerce.Api.Data;
using ECommerce.Api.DTOs.Auth;
using ECommerce.Api.DTOs.Cart;
using ECommerce.Api.Exceptions;
using ECommerce.Api.Models;
using ECommerce.Api.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace ECommerce.Tests.Services;

public class AuthAndCartServiceTests
{
    private static AppDbContext CreateContext(string name)
    {
        var options = new DbContextOptionsBuilder<AppDbContext>().UseInMemoryDatabase(name).Options;
        return new AppDbContext(options);
    }

    [Fact]
    public async Task RegisterRejectsDuplicateEmail()
    {
        await using var context = CreateContext(nameof(RegisterRejectsDuplicateEmail));
        context.Users.Add(new User { Name = "Existing", Email = "same@test.local", PasswordHash = "hash", Role = "Customer" });
        await context.SaveChangesAsync();
        var config = new ConfigurationBuilder().AddInMemoryCollection(new Dictionary<string,string?>
        {
            ["Jwt:Key"] = "TestSigningKey-LongEnough-For-HmacSha256",
            ["Jwt:Issuer"] = "Test",
            ["Jwt:Audience"] = "Test"
        }).Build();
        var service = new AuthService(context, config);

        await Assert.ThrowsAsync<ConflictException>(() =>
            service.RegisterAsync(new RegisterRequest { Name = "Other", Email = "same@test.local", Password = "Password123!" }, CancellationToken.None));
    }

    [Fact]
    public async Task CartRejectsNegativeQuantity()
    {
        await using var context = CreateContext(nameof(CartRejectsNegativeQuantity));
        var service = new CartService(context);

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.AddOrUpdateAsync(1, new UpdateCartItemRequest { ProductId = 1, Quantity = -1 }, CancellationToken.None));
    }

    [Fact]
    public async Task CartRejectsInsufficientStock()
    {
        await using var context = CreateContext(nameof(CartRejectsInsufficientStock));
        context.Categories.Add(new Category { CategoryId = 1, CategoryName = "Test" });
        context.Products.Add(new Product { ProductId = 1, ProductName = "Test", Price = 10m, CategoryId = 1 });
        context.Inventories.Add(new Inventory { ProductId = 1, AvailableStock = 1, ReorderLevel = 1 });
        await context.SaveChangesAsync();
        var service = new CartService(context);

        await Assert.ThrowsAsync<BusinessRuleException>(() =>
            service.AddOrUpdateAsync(1, new UpdateCartItemRequest { ProductId = 1, Quantity = 2 }, CancellationToken.None));
    }

    [Fact]
    public async Task CustomerCannotAccessOrCancelAnotherCustomersOrder()
    {
        await using var context = CreateContext(nameof(CustomerCannotAccessOrCancelAnotherCustomersOrder));
        context.Users.AddRange(
            new User { UserId = 1, Name = "One", Email = "one@test.local", PasswordHash = "", Role = "Customer" },
            new User { UserId = 2, Name = "Two", Email = "two@test.local", PasswordHash = "", Role = "Customer" });
        context.Categories.Add(new Category { CategoryId = 1, CategoryName = "Test" });
        context.Products.Add(new Product { ProductId = 1, ProductName = "Test", Price = 10m, CategoryId = 1 });
        context.Orders.Add(new Order { OrderId = 1, UserId = 2, DeliveryAddress = "Another address", OrderStatus = "Confirmed" });
        await context.SaveChangesAsync();
        var service = new OrderService(context);

        Assert.Null(await service.GetDetailsAsync(1, 1, CancellationToken.None));
        await Assert.ThrowsAsync<UnauthorizedAccessException>(() =>
            service.CancelAsync(1, 1, CancellationToken.None));
    }
}
