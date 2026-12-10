namespace EcommerceFluxAnalyzer.Models.ViewModels;

/// <summary>
/// An order joined with its product, warehouse and carrier, ready to display.
/// </summary>
public class EnrichedOrder
{
    public required string OrderId { get; set; }
    public required DateTime OrderDate { get; set; }
    public required string ProductName { get; set; }
    public required string Category { get; set; }
    public required string WarehouseName { get; set; }
    public string? CarrierName { get; set; }
    public required int Quantity { get; set; }
    public required decimal TotalAmount { get; set; }
    public required decimal Margin { get; set; }
    public required OrderStatus Status { get; set; }
}
