using ECommerce.Api.Data;
using ECommerce.Api.DTOs.Orders;
using ECommerce.Api.Models;
using ECommerce.Api.Exceptions;
using ECommerce.Api.Services.Interfaces;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace ECommerce.Api.Services;

public sealed class OrderService(AppDbContext dbContext) : IOrderService
{
    public async Task<OrderResponse> CheckoutAsync(int userId, CheckoutRequest request, CancellationToken cancellationToken)
    {
        await using var transaction = dbContext.Database.IsRelational()
            ? await dbContext.Database.BeginTransactionAsync(IsolationLevel.ReadCommitted, cancellationToken)
            : null;
        try
        {
            var cart = await dbContext.Carts.Include(c => c.Items).ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(c => c.UserId == userId, cancellationToken);
            if (cart is null || cart.Items.Count == 0)
                throw new BusinessRuleException("Cart is empty.");

            var order = new Order
            {
                UserId = userId,
                DeliveryAddress = request.DeliveryAddress.Trim(),
                OrderStatus = "Pending",
                OrderDate = DateTimeOffset.UtcNow
            };
            decimal total = 0m;

            foreach (var cartItem in cart.Items)
            {
                if (cartItem.Quantity <= 0) throw new ArgumentException("Invalid cart quantity.");
                var product = cartItem.Product;
                if (product is null)
                    throw new BusinessRuleException("A cart product is no longer available.");

                if (dbContext.Database.IsRelational())
                {
                    var updated = await dbContext.Inventories
                        .Where(i => i.ProductId == cartItem.ProductId && i.AvailableStock >= cartItem.Quantity)
                        .ExecuteUpdateAsync(setters => setters
                            .SetProperty(i => i.AvailableStock, i => i.AvailableStock - cartItem.Quantity)
                            .SetProperty(i => i.LastUpdated, DateTimeOffset.UtcNow), cancellationToken);
                    if (updated == 0)
                        throw new BusinessRuleException($"Insufficient stock for product '{product.ProductName}'.");
                }
                else
                {
                    var inventory = await dbContext.Inventories.FirstOrDefaultAsync(i => i.ProductId == cartItem.ProductId, cancellationToken);
                    if (inventory is null || inventory.AvailableStock < cartItem.Quantity)
                        throw new BusinessRuleException($"Insufficient stock for product '{product.ProductName}'.");
                    inventory.AvailableStock -= cartItem.Quantity;
                    inventory.LastUpdated = DateTimeOffset.UtcNow;
                }

                var lineTotal = product.Price * cartItem.Quantity;
                total += lineTotal;
                order.Items.Add(new OrderItem
                {
                    ProductId = product.ProductId,
                    Quantity = cartItem.Quantity,
                    UnitPrice = product.Price
                });
            }

            order.TotalAmount = total;
            dbContext.Orders.Add(order);
            await dbContext.SaveChangesAsync(cancellationToken);

            var payment = new Payment
            {
                OrderId = order.OrderId,
                PaymentMethod = request.PaymentMethod,
                Amount = total,
                PaymentStatus = "Paid"
            };
            dbContext.Payments.Add(payment);
            order.OrderStatus = "Confirmed";

            dbContext.CartItems.RemoveRange(cart.Items);
            await dbContext.SaveChangesAsync(cancellationToken);
            if (transaction is not null) await transaction.CommitAsync(cancellationToken);
            return await MapOrderAsync(order, payment, cancellationToken);
        }
        catch
        {
            if (transaction is not null) await transaction.RollbackAsync(CancellationToken.None);
            throw;
        }
    }

    public async Task<IReadOnlyList<OrderResponse>> GetHistoryAsync(int userId, CancellationToken cancellationToken)
    {
        var orders = await dbContext.Orders.AsNoTracking().Where(o => o.UserId == userId)
            .Include(o => o.Items).ThenInclude(i => i.Product).Include(o => o.Payment)
            .OrderByDescending(o => o.OrderDate).ToListAsync(cancellationToken);
        return orders.Select(o => MapOrder(o, o.Payment)).ToList();
    }

    public async Task<IReadOnlyList<OrderResponse>> GetAllAsync(CancellationToken cancellationToken)
    {
        var orders = await dbContext.Orders.AsNoTracking()
            .Include(o => o.Items).ThenInclude(i => i.Product)
            .Include(o => o.Payment)
            .OrderByDescending(o => o.OrderDate)
            .ToListAsync(cancellationToken);
        return orders.Select(o => MapOrder(o, o.Payment)).ToList();
    }

    public async Task<OrderResponse?> GetDetailsAsync(int userId, int orderId, CancellationToken cancellationToken)
    {
        var order = await dbContext.Orders.AsNoTracking().Where(o => o.UserId == userId && o.OrderId == orderId)
            .Include(o => o.Items).ThenInclude(i => i.Product).Include(o => o.Payment)
            .FirstOrDefaultAsync(cancellationToken);
        return order is null ? null : MapOrder(order, order.Payment);
    }

    public async Task<OrderResponse?> UpdateStatusAsync(int orderId, UpdateOrderStatusRequest request, CancellationToken cancellationToken)
    {
        var order = await dbContext.Orders.Include(o => o.Items).ThenInclude(i => i.Product).Include(o => o.Payment)
            .FirstOrDefaultAsync(o => o.OrderId == orderId, cancellationToken);
        if (order is null) return null;
        if (!IsValidStatus(request.OrderStatus) || request.OrderStatus == "Cancelled")
            throw new ArgumentException("Invalid order status. Use the cancellation operation to cancel an order.");
        order.OrderStatus = request.OrderStatus;
        await dbContext.SaveChangesAsync(cancellationToken);
        return MapOrder(order, order.Payment);
    }

    public async Task<OrderResponse?> CancelAsync(int userId, int orderId, CancellationToken cancellationToken)
    {
        await using var transaction = dbContext.Database.IsRelational()
            ? await dbContext.Database.BeginTransactionAsync(IsolationLevel.Serializable, cancellationToken)
            : null;
        try
        {
            var order = await dbContext.Orders.Include(o => o.Items).Include(o => o.Payment)
                .FirstOrDefaultAsync(o => o.OrderId == orderId, cancellationToken);
            if (order is null) return null;
            if (order.UserId != userId) throw new UnauthorizedAccessException("You cannot cancel another customer's order.");
            if (order.OrderStatus is "Shipped" or "Delivered" or "Cancelled")
                throw new BusinessRuleException("This order can no longer be cancelled.");

            foreach (var item in order.Items)
            {
                var inventory = await dbContext.Inventories.FirstAsync(i => i.ProductId == item.ProductId, cancellationToken);
                inventory.AvailableStock += item.Quantity;
                inventory.LastUpdated = DateTimeOffset.UtcNow;
            }
            order.OrderStatus = "Cancelled";
            if (order.Payment is not null) order.Payment.PaymentStatus = "Refunded";
            await dbContext.SaveChangesAsync(cancellationToken);
            if (transaction is not null) await transaction.CommitAsync(cancellationToken);
            return await MapOrderAsync(order, order.Payment, cancellationToken);
        }
        catch
        {
            if (transaction is not null) await transaction.RollbackAsync(CancellationToken.None);
            throw;
        }
    }

    private static bool IsValidStatus(string status) =>
        status is "Pending" or "Confirmed" or "Processing" or "Shipped" or "Delivered" or "Cancelled";

    private async Task<OrderResponse> MapOrderAsync(Order order, Payment? payment, CancellationToken cancellationToken)
    {
        await dbContext.Entry(order).Collection(o => o.Items).LoadAsync(cancellationToken);
        foreach (var item in order.Items)
            await dbContext.Entry(item).Reference(i => i.Product).LoadAsync(cancellationToken);
        return MapOrder(order, payment);
    }

    private static OrderResponse MapOrder(Order order, Payment? payment) =>
        new(order.OrderId, order.OrderDate, order.TotalAmount, order.OrderStatus, order.DeliveryAddress,
            order.Items.Select(i => new OrderItemResponse(i.OrderItemId, i.ProductId,
                i.Product?.ProductName ?? string.Empty, i.Quantity, i.UnitPrice, i.UnitPrice * i.Quantity)).ToList(),
            payment is null ? null : new PaymentResponse(payment.PaymentId, payment.PaymentMethod, payment.Amount, payment.PaymentStatus));
}
