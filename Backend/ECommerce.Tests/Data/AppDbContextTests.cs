using ECommerce.Api.Data;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace ECommerce.Tests.Data;

public class AppDbContextTests
{
    [Fact]
    public void Products_DbSet_Should_Not_Be_Null()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
            .Options;

        using var context = new AppDbContext(options);

        Assert.NotNull(context.Products);
    }
}