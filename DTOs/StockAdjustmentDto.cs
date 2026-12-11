using System.ComponentModel.DataAnnotations;

namespace InventoryManagement.Api.DTOs;

public class StockAdjustmentDto
{
    [Required]
    public int QuantityDelta { get; set; }

    [Required]
    [MaxLength(200)]
    public string Reason { get; set; } = string.Empty;
}
