using InventoryManagement.Api.Models;

namespace InventoryManagement.Api.IRepository;

/// <summary>
/// Repository interface abstracting inventory item persistence operations.
/// </summary>
public interface IInventoryRepository
{
    IReadOnlyList<InventoryItem> GetAll();
    InventoryItem? GetById(int id);
    InventoryItem? GetBySku(string sku);
    InventoryItem Add(InventoryItem item);
    void Update(InventoryItem item);
    bool Remove(int id);
}
