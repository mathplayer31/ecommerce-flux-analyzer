namespace EcommerceFluxAnalyzer.Exceptions;

/// <summary>
/// Thrown when a warehouse reports an impossible stock value (for example a negative quantity).
/// </summary>
public sealed class InconsistentStockException : DataSourceException
{
    public string ProductId { get; }
    public int ReportedQuantity { get; }

    public InconsistentStockException(string warehouseName, string productId, int reportedQuantity)
        : base(warehouseName, $"Inconsistent stock in '{warehouseName}' for product '{productId}': {reportedQuantity}.")
    {
        ProductId = productId;
        ReportedQuantity = reportedQuantity;
    }
}
