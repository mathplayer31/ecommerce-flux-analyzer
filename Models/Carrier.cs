namespace EcommerceFluxAnalyzer.Models;

/// <summary>
/// A shipping carrier that can deliver orders.
/// </summary>
public class Carrier
{
    public required string Id { get; set; }
    public required string Name { get; set; }

    /// <summary>Base shipping price for one order.</summary>
    public required decimal BaseRate { get; set; }

    public required int AverageDeliveryDays { get; set; }
}
