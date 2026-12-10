namespace EcommerceFluxAnalyzer.Models;

/// <summary>
/// A price returned by a carrier for shipping a given order.
/// </summary>
public class ShippingQuote
{
    public required string CarrierId { get; set; }
    public required string OrderId { get; set; }
    public required decimal Price { get; set; }
    public required int EstimatedDays { get; set; }
}
