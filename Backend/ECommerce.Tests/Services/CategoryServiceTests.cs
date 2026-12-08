using ECommerce.Api.DTOs.Categories;
using ECommerce.Api.Models;
using ECommerce.Api.Repositories.Interfaces;
using ECommerce.Api.Services;
using Moq;

namespace ECommerce.Tests.Services;

public class CategoryServiceTests
{
    [Fact]
    public async Task GetAllAsyncReturnsActiveCategoryDtos()
    {
        var repository = new Mock<ICategoryRepository>();
        repository.Setup(r => r.GetAllAsync()).ReturnsAsync(
            new List<Category>
            {
                new() { CategoryId = 1, CategoryName = "Electronics", Description = "Devices", IsActive = true }
            });

        var service = new CategoryService(repository.Object);

        var result = await service.GetAllAsync();

        Assert.Single(result);
        Assert.Equal("Electronics", result[0].CategoryName);
    }

    [Fact]
    public async Task GetByIdAsyncReturnsCategoryOrNull()
    {
        var repository = new Mock<ICategoryRepository>();
        repository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(
            new Category { CategoryId = 1, CategoryName = "Electronics", IsActive = true });
        repository.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((Category?)null);

        var service = new CategoryService(repository.Object);

        Assert.NotNull(await service.GetByIdAsync(1));
        Assert.Null(await service.GetByIdAsync(999));
    }

    [Fact]
    public async Task CreateAsyncCreatesTrimmedCategory()
    {
        var repository = new Mock<ICategoryRepository>();
        repository.Setup(r => r.ExistsByNameAsync("Electronics")).ReturnsAsync(false);

        var service = new CategoryService(repository.Object);

        var result = await service.CreateAsync(
            new CreateCategoryDto { CategoryName = " Electronics ", Description = " Devices " });

        Assert.Equal("Electronics", result.CategoryName);
        Assert.Equal("Devices", result.Description);
        repository.Verify(r => r.AddAsync(It.Is<Category>(
            c => c.CategoryName == "Electronics" && c.Description == "Devices")), Times.Once);
    }

    [Fact]
    public async Task CreateAsyncRejectsBlankAndDuplicateNames()
    {
        var repository = new Mock<ICategoryRepository>();
        repository.Setup(r => r.ExistsByNameAsync("Electronics")).ReturnsAsync(true);
        var service = new CategoryService(repository.Object);

        await Assert.ThrowsAsync<ArgumentException>(
            () => service.CreateAsync(new CreateCategoryDto { CategoryName = " " }));
        await Assert.ThrowsAsync<ArgumentException>(
            () => service.CreateAsync(new CreateCategoryDto { CategoryName = "Electronics" }));
    }

    [Fact]
    public async Task UpdateAndDeletePerformRepositoryOperations()
    {
        var category = new Category
        {
            CategoryId = 1,
            CategoryName = "Electronics",
            Description = "Old",
            IsActive = true
        };
        var repository = new Mock<ICategoryRepository>();
        repository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(category);
        repository.Setup(r => r.ExistsByNameAsync("Appliances")).ReturnsAsync(false);
        var service = new CategoryService(repository.Object);

        Assert.True(await service.UpdateAsync(1, new UpdateCategoryDto
        {
            CategoryName = " Appliances ",
            Description = " New ",
            IsActive = true
        }));
        Assert.True(await service.DeleteAsync(1));

        Assert.Equal("Appliances", category.CategoryName);
        Assert.Equal("New", category.Description);
        repository.Verify(r => r.UpdateAsync(category), Times.Once);
        repository.Verify(r => r.DeleteAsync(category), Times.Once);
    }
}
