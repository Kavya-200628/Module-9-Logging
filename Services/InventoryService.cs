using InventoryManagement.Api.DTOs;
using InventoryManagement.Api.Exceptions;
using InventoryManagement.Api.IRepository;
using InventoryManagement.Api.Models;

namespace InventoryManagement.Api.Services;

/// <summary>
/// Implements inventory operations with structured Serilog logging across Debug, Information, Warning, and Error levels.
/// </summary>
public class InventoryService : IInventoryService
{
    private readonly IInventoryRepository _repository;
    private readonly ILogger<InventoryService> _logger;

    public InventoryService(IInventoryRepository repository, ILogger<InventoryService> logger)
    {
        _repository = repository;
        _logger = logger;
    }

    public IReadOnlyList<InventoryItem> GetAllItems(bool lowStockOnly = false)
    {
        _logger.LogInformation("Fetching inventory items. Filter LowStockOnly={LowStockOnly}", lowStockOnly);

        var items = _repository.GetAll();
        if (lowStockOnly)
        {
            items = items.Where(i => i.IsLowStock).ToList();
        }

        _logger.LogDebug("Returned {ItemCount} inventory item(s)", items.Count);
        return items;
    }

    public InventoryItem? GetItemById(int id)
    {
        var item = _repository.GetById(id);
        if (item is null)
        {
            _logger.LogWarning("Inventory lookup failed: Item with ID {ItemId} does not exist", id);
            return null;
        }

        return item;
    }

    public InventoryItem CreateItem(CreateInventoryItemDto dto)
    {
        string normalizedSku = dto.Sku.Trim().ToUpperInvariant();
        if (_repository.GetBySku(normalizedSku) is not null)
        {
            _logger.LogWarning("Duplicate SKU rejected during item creation: {Sku}", normalizedSku);
            throw new InventoryException($"An inventory item with SKU '{normalizedSku}' already exists.");
        }

        var item = new InventoryItem
        {
            Sku = normalizedSku,
            Name = dto.Name.Trim(),
            Category = dto.Category.Trim(),
            QuantityInStock = dto.QuantityInStock,
            ReorderLevel = dto.ReorderLevel,
            UnitPrice = dto.UnitPrice
        };

        var created = _repository.Add(item);
        _logger.LogInformation(
            "Created new inventory item {ItemId} ({Sku} - {ItemName}) with initial stock {Quantity}",
            created.Id, created.Sku, created.Name, created.QuantityInStock);

        if (created.IsLowStock)
        {
            _logger.LogWarning(
                "Low stock alert on newly created item {Sku}: Stock={Quantity}, ReorderLevel={ReorderLevel}",
                created.Sku, created.QuantityInStock, created.ReorderLevel);
        }

        return created;
    }

    public InventoryItem? AdjustStock(int id, StockAdjustmentDto dto)
    {
        var item = _repository.GetById(id);
        if (item is null)
        {
            _logger.LogWarning("Stock adjustment failed: Item ID {ItemId} not found", id);
            return null;
        }

        int previousStock = item.QuantityInStock;
        int updatedStock = previousStock + dto.QuantityDelta;

        if (updatedStock < 0)
        {
            _logger.LogError(
                "Insufficient stock for item {Sku} (ID {ItemId}). Current={CurrentStock}, RequestedDelta={Delta}",
                item.Sku, item.Id, previousStock, dto.QuantityDelta);

            throw new InventoryException(
                $"Cannot deduct {Math.Abs(dto.QuantityDelta)} units from '{item.Name}'. Only {previousStock} unit(s) available.");
        }

        item.QuantityInStock = updatedStock;
        _repository.Update(item);

        _logger.LogInformation(
            "Stock adjusted for {Sku} (ID {ItemId}): {PreviousStock} -> {UpdatedStock} (Delta: {Delta}, Reason: {Reason})",
            item.Sku, item.Id, previousStock, updatedStock, dto.QuantityDelta, dto.Reason);

        if (item.IsLowStock)
        {
            _logger.LogWarning(
                "LOW STOCK THRESHOLD BREACHED for {Sku}: CurrentStock={UpdatedStock}, ReorderLevel={ReorderLevel}",
                item.Sku, updatedStock, item.ReorderLevel);
        }

        return item;
    }

    public bool DeleteItem(int id)
    {
        bool removed = _repository.Remove(id);
        if (!removed)
        {
            _logger.LogWarning("Delete skipped: Inventory item ID {ItemId} was not found", id);
            return false;
        }

        _logger.LogInformation("Deleted inventory item ID {ItemId}", id);
        return true;
    }
}
