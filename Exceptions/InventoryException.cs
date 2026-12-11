namespace InventoryManagement.Api.Exceptions;

/// <summary>
/// Custom domain exception for inventory business rule violations (duplicate SKU, insufficient stock).
/// </summary>
public class InventoryException : Exception
{
    public InventoryException(string message) : base(message)
    {
    }
}
