
using ECommerce.Api.Data;
using ECommerce.Api.Models;
using ECommerce.Api.Repositories.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Api.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly AppDbContext _context;

    public ProductRepository(AppDbContext context)
    {
        _context = context;
    }

    // Get all products
    public async Task<List<Product>> GetAllAsync()
    {
        return await _context.Products
            .Include(p => p.Category)
            .Where(p => p.IsActive)
            .ToListAsync();
    }

    // Get product by ID
    public async Task<Product?> GetByIdAsync(int id)
    {
        return await _context.Products
            .FirstOrDefaultAsync(p => p.ProductId == id && p.IsActive);
    }

    // Get product by ID with category
    public async Task<Product?> GetByIdWithCategoryAsync(int id)
    {
        return await _context.Products
            .Include(p => p.Category)
            .FirstOrDefaultAsync(p => p.ProductId == id && p.IsActive);
    }

    // Add product
    public async Task AddAsync(Product product)
    {
        await _context.Products.AddAsync(product);
        await _context.SaveChangesAsync();
        await _context.Inventories.AddAsync(new Inventory
        {
            ProductId = product.ProductId,
            AvailableStock = 0,
            ReorderLevel = 0,
            LastUpdated = DateTimeOffset.UtcNow
        });
        await _context.SaveChangesAsync();
    }

    // Update product
    public async Task UpdateAsync(Product product)
    {
        _context.Products.Update(product);
        await _context.SaveChangesAsync();
    }

    // Delete product
    public async Task DeleteAsync(Product product)
    {
        product.IsActive = false;
        await _context.SaveChangesAsync();
    }

    // Check whether category exists
    public async Task<bool> CategoryExistsAsync(int categoryId)
    {
        return await _context.Categories
            .AnyAsync(c => c.CategoryId == categoryId && c.IsActive);
    }

    public async Task<bool> BrandExistsAsync(int brandId)
    {
        return await _context.Brands
            .AnyAsync(b => b.BrandId == brandId && b.IsActive);
    }
}
