namespace EcommerceFluxAnalyzer.Models.ViewModels;

/// <summary>
/// An order joined with its product, warehouse and carrier, ready to display.
/// </summary>
public sealed record EnrichedOrder
{
    public required string OrderId { get; init; }
    public required DateTime OrderDate { get; init; }
    public required string ProductName { get; init; }
    public required string Category { get; init; }
    public required string WarehouseName { get; init; }
    public string? CarrierName { get; init; }
    public required int Quantity { get; init; }
    public required decimal TotalAmount { get; init; }
    public required decimal Margin { get; init; }
    public required OrderStatus Status { get; init; }
}
