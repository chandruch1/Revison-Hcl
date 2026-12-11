namespace ECommerce.Api.Models;

public class Inventory
{
    public int InventoryId { get; set; }
    public int ProductId { get; set; }
    public int AvailableStock { get; set; }
    public int ReorderLevel { get; set; }
    public DateTimeOffset LastUpdated { get; set; } = DateTimeOffset.UtcNow;
    public Product Product { get; set; } = null!;
}