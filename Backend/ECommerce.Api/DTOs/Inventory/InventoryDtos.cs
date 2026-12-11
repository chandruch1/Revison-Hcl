using System.ComponentModel.DataAnnotations;

namespace ECommerce.Api.DTOs.Inventory;

public sealed record InventoryResponse(
    int InventoryId,
    int ProductId,
    string ProductName,
    int AvailableStock,
    int ReorderLevel,
    DateTimeOffset LastUpdated);

public sealed class UpdateInventoryRequest
{
    [Range(0, int.MaxValue)]
    public int AvailableStock { get; set; }

    [Range(0, int.MaxValue)]
    public int ReorderLevel { get; set; }
}

public sealed class AdjustInventoryRequest
{
    [Range(-int.MaxValue, int.MaxValue)]
    public int Adjustment { get; set; }
}
