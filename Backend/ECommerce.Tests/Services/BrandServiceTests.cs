using ECommerce.Api.DTOs.Brands;
using ECommerce.Api.Exceptions;
using ECommerce.Api.Models;
using ECommerce.Api.Repositories.Interfaces;
using ECommerce.Api.Services;
using Moq;

namespace ECommerce.Tests.Services;

public class BrandServiceTests
{
    [Fact]
    public async Task GetAllAndGetByIdReturnBrandDtos()
    {
        var repository = new Mock<IBrandRepository>();
        repository.Setup(r => r.GetAllAsync()).ReturnsAsync(
            new List<Brand> { new() { BrandId = 1, BrandName = "Samsung", IsActive = true } });
        repository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(
            new Brand { BrandId = 1, BrandName = "Samsung", IsActive = true });
        repository.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((Brand?)null);

        var service = new BrandService(repository.Object);

        Assert.Single(await service.GetAllAsync());
        Assert.NotNull(await service.GetByIdAsync(1));
        Assert.Null(await service.GetByIdAsync(999));
    }

    [Fact]
    public async Task CreateRejectsBlankName()
    {
        var repository = new Mock<IBrandRepository>();
        var service = new BrandService(repository.Object);

        await Assert.ThrowsAsync<ArgumentException>(
            () => service.CreateAsync(new CreateBrandDto { BrandName = " " }));
    }

    [Fact]
    public async Task CreateRejectsDuplicateName()
    {
        var repository = new Mock<IBrandRepository>();
        repository.Setup(r => r.ExistsByNameAsync("Samsung")).ReturnsAsync(true);
        var service = new BrandService(repository.Object);

        await Assert.ThrowsAsync<ConflictException>(
            () => service.CreateAsync(new CreateBrandDto { BrandName = "Samsung" }));
    }

    [Fact]
    public async Task CreateUpdateAndDeleteWork()
    {
        var brand = new Brand { BrandId = 1, BrandName = "Samsung", IsActive = true };
        var repository = new Mock<IBrandRepository>();
        repository.Setup(r => r.ExistsByNameAsync(It.IsAny<string>())).ReturnsAsync(false);
        repository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(brand);
        var service = new BrandService(repository.Object);

        var created = await service.CreateAsync(
            new CreateBrandDto { BrandName = "LG", Description = " Electronics " });
        var updated = await service.UpdateAsync(1, new UpdateBrandDto
        {
            BrandName = "Samsung Updated",
            Description = "Updated",
            IsActive = true
        });

        Assert.Equal("LG", created.BrandName);
        Assert.NotNull(updated);
        Assert.True(await service.DeleteAsync(1));
        repository.Verify(r => r.AddAsync(It.IsAny<Brand>()), Times.Once);
        repository.Verify(r => r.UpdateAsync(brand), Times.Once);
        repository.Verify(r => r.DeleteAsync(brand), Times.Once);
    }
}
