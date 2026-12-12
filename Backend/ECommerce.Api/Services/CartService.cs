using ECommerce.Api.Data;
using ECommerce.Api.DTOs.Cart;
using ECommerce.Api.Exceptions;
using ECommerce.Api.Models;
using ECommerce.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace ECommerce.Api.Services;

public sealed class CartService(AppDbContext dbContext) : ICartService
{
    public async Task<CartResponse> GetAsync(int userId, CancellationToken cancellationToken)
    {
        var cart = await GetOrCreateCartAsync(userId, cancellationToken);
        return await MapCartAsync(cart, cancellationToken);
    }

    public async Task<CartResponse> AddOrUpdateAsync(int userId, UpdateCartItemRequest request, CancellationToken cancellationToken)
    {
        if (request.Quantity <= 0) throw new ArgumentException("Quantity must be greater than zero.");
        var product = await dbContext.Products.Include(p => p.Category).FirstOrDefaultAsync(p => p.ProductId == request.ProductId, cancellationToken)
            ?? throw new KeyNotFoundException("Product not found.");
        var inventory = await dbContext.Inventories.FirstOrDefaultAsync(i => i.ProductId == request.ProductId, cancellationToken);
        if (inventory is null || inventory.AvailableStock < request.Quantity)
            throw new BusinessRuleException("Insufficient stock.");

        var cart = await GetOrCreateCartAsync(userId, cancellationToken);
        var item = await dbContext.CartItems.FirstOrDefaultAsync(i => i.CartId == cart.CartId && i.ProductId == request.ProductId, cancellationToken);
        if (item is null)
        {
            item = new CartItem { CartId = cart.CartId, ProductId = request.ProductId, Quantity = request.Quantity };
            dbContext.CartItems.Add(item);
        }
        else
        {
            item.Quantity = request.Quantity;
        }
        await dbContext.SaveChangesAsync(cancellationToken);
        return await MapCartAsync(cart, cancellationToken);
    }

    public async Task<CartResponse> RemoveAsync(int userId, int productId, CancellationToken cancellationToken)
    {
        var cart = await GetOrCreateCartAsync(userId, cancellationToken);
        var item = await dbContext.CartItems.FirstOrDefaultAsync(i => i.CartId == cart.CartId && i.ProductId == productId, cancellationToken);
        if (item is not null)
        {
            dbContext.CartItems.Remove(item);
            await dbContext.SaveChangesAsync(cancellationToken);
        }
        return await MapCartAsync(cart, cancellationToken);
    }

    private async Task<Cart> GetOrCreateCartAsync(int userId, CancellationToken cancellationToken)
    {
        var cart = await dbContext.Carts.Include(c => c.Items).FirstOrDefaultAsync(c => c.UserId == userId, cancellationToken);
        if (cart is not null) return cart;
        cart = new Cart { UserId = userId };
        dbContext.Carts.Add(cart);
        await dbContext.SaveChangesAsync(cancellationToken);
        return cart;
    }

    private async Task<CartResponse> MapCartAsync(Cart cart, CancellationToken cancellationToken)
    {
        var items = await dbContext.CartItems
            .AsNoTracking()
            .Where(i => i.CartId == cart.CartId)
            .Include(i => i.Product)
            .ToListAsync(cancellationToken);
        var mapped = items.Select(i => new CartItemResponse(i.CartItemId, i.ProductId, i.Product.ProductName, i.Product.Price, i.Quantity, i.Product.Price * i.Quantity)).ToList();
        return new CartResponse(cart.CartId, mapped, mapped.Sum(i => i.LineTotal));
    }
}
