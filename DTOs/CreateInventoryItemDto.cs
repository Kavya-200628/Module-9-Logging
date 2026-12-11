using System.ComponentModel.DataAnnotations;

namespace InventoryManagement.Api.DTOs;

public class CreateInventoryItemDto
{
    [Required]
    [MaxLength(30)]
    public string Sku { get; set; } = string.Empty;

    [Required]
    [MaxLength(120)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [MaxLength(60)]
    public string Category { get; set; } = string.Empty;

    [Range(0, 100000)]
    public int QuantityInStock { get; set; }

    [Range(1, 10000)]
    public int ReorderLevel { get; set; }

    [Range(0.01, 1000000)]
    public decimal UnitPrice { get; set; }
}
