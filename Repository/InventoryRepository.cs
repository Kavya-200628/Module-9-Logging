using InventoryManagement.Api.DAL;
using InventoryManagement.Api.IRepository;
using InventoryManagement.Api.Models;

namespace InventoryManagement.Api.Repository;

/// <summary>
/// Repository implementation backed by <see cref="InMemoryInventoryDataStore"/>.
/// </summary>
public class InventoryRepository : IInventoryRepository
{
    private readonly InMemoryInventoryDataStore _dataStore;

    public InventoryRepository(InMemoryInventoryDataStore dataStore)
    {
        _dataStore = dataStore;
    }

    public IReadOnlyList<InventoryItem> GetAll() =>
        _dataStore.Items.Values.OrderBy(i => i.Id).ToList();

    public InventoryItem? GetById(int id) =>
        _dataStore.Items.TryGetValue(id, out var item) ? item : null;

    public InventoryItem? GetBySku(string sku) =>
        _dataStore.Items.Values.FirstOrDefault(i => i.Sku.Equals(sku, StringComparison.OrdinalIgnoreCase));

    public InventoryItem Add(InventoryItem item)
    {
        item.Id = _dataStore.GetNextId();
        item.LastUpdatedUtc = DateTime.UtcNow;
        _dataStore.Items[item.Id] = item;
        return item;
    }

    public void Update(InventoryItem item)
    {
        item.LastUpdatedUtc = DateTime.UtcNow;
        _dataStore.Items[item.Id] = item;
    }

    public bool Remove(int id) =>
        _dataStore.Items.TryRemove(id, out _);
}
