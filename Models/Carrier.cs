namespace EcommerceFluxAnalyzer.Models;

/// <summary>
/// A shipping carrier that can deliver orders.
/// </summary>
public sealed record Carrier
{
    public required string Id { get; init; }
    public required string Name { get; init; }

    /// <summary>Base shipping price for one order.</summary>
    public required decimal BaseRate { get; init; }

    public required int AverageDeliveryDays { get; init; }
}
