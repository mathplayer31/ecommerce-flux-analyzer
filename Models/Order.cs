namespace EcommerceFluxAnalyzer.Models;

/// <summary>
/// A customer order received by a warehouse.
/// Kept simple on purpose: one product per order.
/// </summary>
public class Order
{
    public required string Id { get; set; }
    public required DateTime OrderDate { get; set; }
    public required string ProductId { get; set; }
    public required string WarehouseId { get; set; }
    public string? CarrierId { get; set; }
    public required int Quantity { get; set; }
    public OrderStatus Status { get; set; } = OrderStatus.Pending;
}
