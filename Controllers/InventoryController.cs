using InventoryManagement.Api.DTOs;
using InventoryManagement.Api.Exceptions;
using InventoryManagement.Api.Models;
using InventoryManagement.Api.Services;
using Microsoft.AspNetCore.Mvc;

namespace InventoryManagement.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class InventoryController : ControllerBase
{
    private readonly IInventoryService _inventoryService;
    private readonly ILogger<InventoryController> _logger;

    public InventoryController(IInventoryService inventoryService, ILogger<InventoryController> logger)
    {
        _inventoryService = inventoryService;
        _logger = logger;
    }

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<InventoryItem>), StatusCodes.Status200OK)]
    public ActionResult<IReadOnlyList<InventoryItem>> GetAll([FromQuery] bool lowStockOnly = false)
    {
        return Ok(_inventoryService.GetAllItems(lowStockOnly));
    }

    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(InventoryItem), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<InventoryItem> GetById(int id)
    {
        var item = _inventoryService.GetItemById(id);
        return item is null
            ? NotFound(new { message = $"Inventory item with ID {id} was not found." })
            : Ok(item);
    }

    [HttpPost]
    [ProducesResponseType(typeof(InventoryItem), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public ActionResult<InventoryItem> Create([FromBody] CreateInventoryItemDto dto)
    {
        try
        {
            var created = _inventoryService.CreateItem(dto);
            return CreatedAtAction(nameof(GetById), new { id = created.Id }, created);
        }
        catch (InventoryException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpPatch("{id:int}/stock")]
    [ProducesResponseType(typeof(InventoryItem), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public ActionResult<InventoryItem> AdjustStock(int id, [FromBody] StockAdjustmentDto dto)
    {
        try
        {
            var updated = _inventoryService.AdjustStock(id, dto);
            return updated is null
                ? NotFound(new { message = $"Inventory item with ID {id} was not found." })
                : Ok(updated);
        }
        catch (InventoryException ex)
        {
            return BadRequest(new { message = ex.Message });
        }
    }

    [HttpDelete("{id:int}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public IActionResult Delete(int id)
    {
        return _inventoryService.DeleteItem(id)
            ? NoContent()
            : NotFound(new { message = $"Inventory item with ID {id} was not found." });
    }

    [HttpGet("diagnostics/test-error")]
    [ProducesResponseType(StatusCodes.Status500InternalServerError)]
    public IActionResult SimulateHandledException()
    {
        try
        {
            throw new InventoryException("Simulated warehouse scanner timeout exception.");
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "Handled diagnostic exception triggered on {Endpoint}", "/api/inventory/diagnostics/test-error");
            return StatusCode(StatusCodes.Status500InternalServerError, new
            {
                message = "A simulated error occurred and was logged by Serilog."
            });
        }
    }
}
