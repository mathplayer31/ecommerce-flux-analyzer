namespace EcommerceFluxAnalyzer.Models;

/// <summary>
/// A customer order received by a warehouse.
/// Kept simple on purpose: one product per order.
/// </summary>
public sealed record Order
{
    public required string Id { get; init; }
    public required DateTime OrderDate { get; init; }
    public required string ProductId { get; init; }
    public required string WarehouseId { get; init; }
    public string? CarrierId { get; init; }
    public required int Quantity { get; init; }
    public OrderStatus Status { get; init; } = OrderStatus.Pending;
}
