namespace ECommerce.Api.Models;

public class Order
{
    public int OrderId { get; set; }
    public int UserId { get; set; }
    public DateTimeOffset OrderDate { get; set; } = DateTimeOffset.UtcNow;
    public decimal TotalAmount { get; set; }
    public string OrderStatus { get; set; } = "Pending";
    public string DeliveryAddress { get; set; } = string.Empty;
    public User User { get; set; } = null!;
    public ICollection<OrderItem> Items { get; set; } = new List<OrderItem>();
    public Payment? Payment { get; set; }
}