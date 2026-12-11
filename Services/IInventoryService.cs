using InventoryManagement.Api.DTOs;
using InventoryManagement.Api.Models;

namespace InventoryManagement.Api.Services;

public interface IInventoryService
{
    IReadOnlyList<InventoryItem> GetAllItems(bool lowStockOnly = false);
    InventoryItem? GetItemById(int id);
    InventoryItem CreateItem(CreateInventoryItemDto dto);
    InventoryItem? AdjustStock(int id, StockAdjustmentDto dto);
    bool DeleteItem(int id);
}
