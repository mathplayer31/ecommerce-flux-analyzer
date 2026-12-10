namespace EcommerceFluxAnalyzer.Exceptions;

/// <summary>
/// Thrown when a warehouse does not have enough units to fulfil an order.
/// </summary>
public sealed class InsufficientStockException : BusinessException
{
    public string ProductId { get; }
    public string WarehouseId { get; }
    public int Requested { get; }
    public int Available { get; }

    public InsufficientStockException(string productId, string warehouseId, int requested, int available)
        : base($"Not enough stock for '{productId}' in '{warehouseId}': requested {requested}, available {available}.")
    {
        ProductId = productId;
        WarehouseId = warehouseId;
        Requested = requested;
        Available = available;
    }
}
