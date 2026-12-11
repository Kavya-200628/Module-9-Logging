using System.Collections.Concurrent;
using InventoryManagement.Api.Models;

namespace InventoryManagement.Api.DAL;

/// <summary>
/// Data Access Layer (DAL) thread-safe storage context pre-populated with warehouse items.
/// </summary>
public class InMemoryInventoryDataStore
{
    public ConcurrentDictionary<int, InventoryItem> Items { get; } = new();
    private int _nextId = 3;

    public InMemoryInventoryDataStore()
    {
        Seed(new InventoryItem
        {
            Id = 1,
            Sku = "SKU-MON-27",
            Name = "27-Inch 4K IPS Monitor",
            Category = "Displays",
            QuantityInStock = 18,
            ReorderLevel = 5,
            UnitPrice = 320.00m,
            LastUpdatedUtc = DateTime.UtcNow
        });

        Seed(new InventoryItem
        {
            Id = 2,
            Sku = "SKU-KEY-MECH",
            Name = "Wireless Mechanical Keyboard",
            Category = "Peripherals",
            QuantityInStock = 6,
            ReorderLevel = 5,
            UnitPrice = 89.50m,
            LastUpdatedUtc = DateTime.UtcNow
        });

        Seed(new InventoryItem
        {
            Id = 3,
            Sku = "SKU-DOCK-USBC",
            Name = "USB-C Docking Station",
            Category = "Accessories",
            QuantityInStock = 3,
            ReorderLevel = 5,
            UnitPrice = 145.00m,
            LastUpdatedUtc = DateTime.UtcNow
        });
    }

    private void Seed(InventoryItem item) => Items[item.Id] = item;

    public int GetNextId() => Interlocked.Increment(ref _nextId);
}
