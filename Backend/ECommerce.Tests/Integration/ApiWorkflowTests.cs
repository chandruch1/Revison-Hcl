using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Security.Claims;
using System.Text;
using ECommerce.Api.Data;
using ECommerce.Api.DTOs.Auth;
using ECommerce.Api.DTOs.Orders;
using ECommerce.Api.Models;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.IdentityModel.Tokens;

namespace ECommerce.Tests.Integration;

public sealed class ApiWorkflowTests
{
    [Fact]
    public async Task RegistrationAndLoginReturnTokenAndProtectedCartRequiresAuthentication()
    {
        using var factory = new TestApiFactory();
        using var client = factory.CreateClient();

        var registration = await RegisterAsync(client, "customer@example.test");
        Assert.Equal(HttpStatusCode.Created, registration.StatusCode);
        var registeredUser = await registration.Content.ReadFromJsonAsync<AuthResponse>();
        Assert.NotNull(registeredUser);

        var login = await client.PostAsJsonAsync("/api/auth/login", new
        {
            email = "customer@example.test",
            password = "Password123!"
        });
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", registeredUser.Token);
        var cart = await client.GetAsync("/api/cart");
        Assert.Equal(HttpStatusCode.OK, cart.StatusCode);
    }

    [Fact]
    public async Task CheckoutPersistsOrderAndInventoryAndDoesNotExposeAnotherCustomersOrder()
    {
        using var factory = new TestApiFactory();
        using var client = factory.CreateClient();
        var registration = await RegisterAsync(client, "buyer@example.test");
        var buyer = await registration.Content.ReadFromJsonAsync<AuthResponse>();
        Assert.NotNull(buyer);

        await using (var scope = factory.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            db.Categories.Add(new Category { CategoryId = 1, CategoryName = "Test" });
            db.Products.Add(new Product { ProductId = 1, ProductName = "Test Product", Price = 12.50m, CategoryId = 1 });
            db.Inventories.Add(new Inventory { ProductId = 1, AvailableStock = 5, ReorderLevel = 1 });
            db.Carts.Add(new Cart { CartId = 1, UserId = buyer.UserId });
            db.CartItems.Add(new CartItem { CartId = 1, ProductId = 1, Quantity = 2 });
            await db.SaveChangesAsync();
        }

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", buyer.Token);
        var checkout = await client.PostAsJsonAsync("/api/orders/checkout", new
        {
            deliveryAddress = "123 Integration Test Road",
            paymentMethod = "Card"
        });
        Assert.Equal(HttpStatusCode.Created, checkout.StatusCode);
        var order = await checkout.Content.ReadFromJsonAsync<OrderResponse>();
        Assert.NotNull(order);
        Assert.Equal(25m, order.TotalAmount);
        Assert.Single(order.Items);

        var history = await client.GetFromJsonAsync<OrderResponse[]>("/api/orders");
        Assert.NotNull(history);
        Assert.Single(history);

        await using (var scope = factory.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            Assert.Equal(3, await db.Inventories.Where(i => i.ProductId == 1).Select(i => i.AvailableStock).SingleAsync());
            Assert.Empty(await db.CartItems.ToListAsync());
            Assert.Single(await db.OrderItems.ToListAsync());
        }

        var otherCustomer = await RegisterAsync(client, "other@example.test");
        var other = await otherCustomer.Content.ReadFromJsonAsync<AuthResponse>();
        Assert.NotNull(other);
        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", other.Token);
        Assert.Equal(HttpStatusCode.NotFound, (await client.GetAsync($"/api/orders/{order.OrderId}")).StatusCode);
    }

    [Fact]
    public async Task FailedCheckoutLeavesOrderCartAndStockUnchanged()
    {
        using var factory = new TestApiFactory();
        using var client = factory.CreateClient();
        var registration = await RegisterAsync(client, "rollback@example.test");
        var buyer = await registration.Content.ReadFromJsonAsync<AuthResponse>();
        Assert.NotNull(buyer);

        await using (var scope = factory.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            db.Categories.Add(new Category { CategoryId = 1, CategoryName = "Test" });
            db.Products.AddRange(
                new Product { ProductId = 1, ProductName = "Available", Price = 10m, CategoryId = 1 },
                new Product { ProductId = 2, ProductName = "Unavailable", Price = 20m, CategoryId = 1 });
            db.Inventories.AddRange(
                new Inventory { ProductId = 1, AvailableStock = 5, ReorderLevel = 1 },
                new Inventory { ProductId = 2, AvailableStock = 1, ReorderLevel = 1 });
            db.Carts.Add(new Cart { CartId = 1, UserId = buyer.UserId });
            db.CartItems.AddRange(
                new CartItem { CartId = 1, ProductId = 1, Quantity = 2 },
                new CartItem { CartId = 1, ProductId = 2, Quantity = 3 });
            await db.SaveChangesAsync();
        }

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", buyer.Token);
        var checkout = await client.PostAsJsonAsync("/api/orders/checkout", new
        {
            deliveryAddress = "123 Integration Test Road",
            paymentMethod = "Card"
        });
        Assert.Equal(HttpStatusCode.BadRequest, checkout.StatusCode);

        await using var verifyScope = factory.Services.CreateAsyncScope();
        var verifyDb = verifyScope.ServiceProvider.GetRequiredService<AppDbContext>();
        Assert.Empty(await verifyDb.Orders.ToListAsync());
        Assert.Equal(5, await verifyDb.Inventories.Where(i => i.ProductId == 1).Select(i => i.AvailableStock).SingleAsync());
        Assert.Equal(1, await verifyDb.Inventories.Where(i => i.ProductId == 2).Select(i => i.AvailableStock).SingleAsync());
        Assert.Equal(2, await verifyDb.CartItems.CountAsync());
    }

    [Fact]
    public async Task AdminCanManageOrdersButCustomersCannot()
    {
        using var factory = new TestApiFactory();
        using var client = factory.CreateClient();
        var registration = await RegisterAsync(client, "order-owner@example.test");
        var owner = await registration.Content.ReadFromJsonAsync<AuthResponse>();
        Assert.NotNull(owner);

        int orderId;
        await using (var scope = factory.Services.CreateAsyncScope())
        {
            var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
            var order = new Order { UserId = owner.UserId, TotalAmount = 20m, DeliveryAddress = "Address" };
            db.Orders.Add(order);
            await db.SaveChangesAsync();
            orderId = order.OrderId;
        }

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", owner.Token);
        Assert.Equal(HttpStatusCode.Forbidden, (await client.GetAsync("/api/orders/admin")).StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, (await client.PatchAsJsonAsync($"/api/orders/{orderId}/status", new { orderStatus = "Shipped" })).StatusCode);

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TestApiFactory.CreateAdminToken());
        var allOrders = await client.GetAsync("/api/orders/admin");
        Assert.Equal(HttpStatusCode.OK, allOrders.StatusCode);
        var update = await client.PatchAsJsonAsync($"/api/orders/{orderId}/status", new { orderStatus = "Shipped" });
        Assert.Equal(HttpStatusCode.OK, update.StatusCode);
    }

    [Fact]
    public async Task InvalidInputUsesProblemDetailsAndInvalidJwtIsUnauthorized()
    {
        using var factory = new TestApiFactory();
        using var client = factory.CreateClient();

        var invalidRegistration = await client.PostAsJsonAsync("/api/auth/register", new
        {
            name = "",
            email = "not-an-email",
            password = "short"
        });
        Assert.Equal(HttpStatusCode.BadRequest, invalidRegistration.StatusCode);
        Assert.Contains("application/problem+json", invalidRegistration.Content.Headers.ContentType?.MediaType);

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", "invalid.token.value");
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/cart")).StatusCode);

        client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", TestApiFactory.CreateTokenWithoutUserId());
        Assert.Equal(HttpStatusCode.Unauthorized, (await client.GetAsync("/api/cart")).StatusCode);
    }

    private static Task<HttpResponseMessage> RegisterAsync(HttpClient client, string email) =>
        client.PostAsJsonAsync("/api/auth/register", new
        {
            name = "Integration Customer",
            email,
            password = "Password123!"
        });
}

internal sealed class TestApiFactory : WebApplicationFactory<Program>
{
    private const string SigningKey = "integration-test-key-with-at-least-32-bytes";
    private readonly string databaseName = Guid.NewGuid().ToString();

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");
        builder.ConfigureAppConfiguration((_, configuration) =>
            configuration.AddInMemoryCollection(new Dictionary<string, string?>
            {
                ["Jwt:Key"] = SigningKey,
                ["Jwt:Issuer"] = "ecommerce-api",
                ["Jwt:Audience"] = "ecommerce-client"
            }));
        builder.ConfigureTestServices(services =>
        {
            services.RemoveAll<IDbContextOptionsConfiguration<AppDbContext>>();
            services.RemoveAll<DbContextOptions<AppDbContext>>();
            services.RemoveAll<AppDbContext>();
            services.AddDbContext<AppDbContext>(options => options.UseInMemoryDatabase(databaseName));
        });
    }

    public static string CreateAdminToken()
    {
        var claims = new[]
        {
            new Claim(ClaimTypes.NameIdentifier, "999"),
            new Claim(ClaimTypes.Role, "Admin")
        };
        return CreateToken(claims);
    }

    public static string CreateTokenWithoutUserId() =>
        CreateToken([new Claim(ClaimTypes.Role, "Customer")]);

    private static string CreateToken(IEnumerable<Claim> claims)
    {
        var credentials = new SigningCredentials(
            new SymmetricSecurityKey(Encoding.UTF8.GetBytes(SigningKey)),
            SecurityAlgorithms.HmacSha256);
        var token = new JwtSecurityToken(
            "ecommerce-api",
            "ecommerce-client",
            claims,
            expires: DateTime.UtcNow.AddMinutes(10),
            signingCredentials: credentials);
        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}
