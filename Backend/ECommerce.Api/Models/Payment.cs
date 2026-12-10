namespace ECommerce.Api.Models;

public class Payment
{
    public int PaymentId { get; set; }
    public int OrderId { get; set; }
    public string PaymentMethod { get; set; } = "Simulated";
    public decimal Amount { get; set; }
    public string PaymentStatus { get; set; } = "Pending";
    public Order Order { get; set; } = null!;
}