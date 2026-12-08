using ECommerce.Api.DTOs.Products;
using ECommerce.Api.Models;
using ECommerce.Api.Repositories.Interfaces;
using ECommerce.Api.Services;
using Moq;

namespace ECommerce.Tests.Services;

public class ProductServiceTests
{
    [Fact]
    public async Task GetAllAndGetByIdReturnProductDtos()
    {
        var category = new Category { CategoryId = 1, CategoryName = "Electronics" };
        var product = new Product
        {
            ProductId = 1,
            ProductName = "Laptop",
            Price = 55000,
            CategoryId = 1,
            Category = category,
            IsActive = true
        };
        var repository = new Mock<IProductRepository>();
        repository.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Product> { product });
        repository.Setup(r => r.GetByIdWithCategoryAsync(1)).ReturnsAsync(product);
        repository.Setup(r => r.GetByIdWithCategoryAsync(999)).ReturnsAsync((Product?)null);
        var service = new ProductService(repository.Object);

        Assert.Single(await service.GetAllAsync());
        Assert.NotNull(await service.GetByIdAsync(1));
        Assert.Null(await service.GetByIdAsync(999));
    }

    [Fact]
    public async Task CreateRejectsInvalidNamePriceCategoryAndBrand()
    {
        var repository = new Mock<IProductRepository>();
        repository.Setup(r => r.CategoryExistsAsync(1)).ReturnsAsync(true);
        repository.Setup(r => r.CategoryExistsAsync(999)).ReturnsAsync(false);
        repository.Setup(r => r.BrandExistsAsync(999)).ReturnsAsync(false);
        var service = new ProductService(repository.Object);

        await Assert.ThrowsAsync<ArgumentException>(
            () => service.CreateAsync(new CreateProductDto { ProductName = " ", Price = 10, CategoryId = 1 }));
        await Assert.ThrowsAsync<ArgumentException>(
            () => service.CreateAsync(new CreateProductDto { ProductName = "Laptop", Price = 0, CategoryId = 1 }));
        await Assert.ThrowsAsync<ArgumentException>(
            () => service.CreateAsync(new CreateProductDto { ProductName = "Laptop", Price = 10, CategoryId = 999 }));
        await Assert.ThrowsAsync<ArgumentException>(
            () => service.CreateAsync(new CreateProductDto { ProductName = "Laptop", Price = 10, CategoryId = 1, BrandId = 999 }));
    }

    [Fact]
    public async Task CreateUpdateAndDeleteWork()
    {
        var category = new Category { CategoryId = 1, CategoryName = "Electronics" };
        var product = new Product
        {
            ProductId = 1,
            ProductName = "Laptop",
            Price = 55000,
            CategoryId = 1,
            Category = category,
            IsActive = true
        };
        var repository = new Mock<IProductRepository>();
        Product? createdProduct = null;
        repository.Setup(r => r.CategoryExistsAsync(1)).ReturnsAsync(true);
        repository.Setup(r => r.BrandExistsAsync(1)).ReturnsAsync(true);
        repository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(product);
        repository.Setup(r => r.AddAsync(It.IsAny<Product>()))
            .Callback<Product>(p =>
            {
                p.Category = category;
                p.ProductId = 2;
                createdProduct = p;
            })
            .Returns(Task.CompletedTask);
        repository.Setup(r => r.GetByIdWithCategoryAsync(It.IsAny<int>()))
            .ReturnsAsync(() => createdProduct ?? product);
        var service = new ProductService(repository.Object);

        var created = await service.CreateAsync(new CreateProductDto
        {
            ProductName = " Phone ",
            Price = 1000,
            CategoryId = 1,
            BrandId = 1
        });
        var updated = await service.UpdateAsync(1, new UpdateProductDto
        {
            ProductName = " Laptop Updated ",
            Price = 60000,
            CategoryId = 1,
            BrandId = 1,
            IsActive = true
        });

        Assert.Equal("Phone", created.ProductName);
        Assert.True(updated);
        Assert.True(await service.DeleteAsync(1));
        repository.Verify(r => r.AddAsync(It.IsAny<Product>()), Times.Once);
        repository.Verify(r => r.UpdateAsync(product), Times.Once);
        repository.Verify(r => r.DeleteAsync(product), Times.Once);
    }
}
