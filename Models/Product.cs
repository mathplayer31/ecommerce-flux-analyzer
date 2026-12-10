namespace EcommerceFluxAnalyzer.Models;

/// <summary>
/// A product from the central catalog.
/// </summary>
public sealed record Product
{
    public required string Id { get; init; }
    public required string Name { get; init; }
    public required string Category { get; init; }

    /// <summary>Selling price for one unit.</summary>
    public required decimal UnitPrice { get; init; }

    /// <summary>Purchase cost for one unit, used to compute profitability.</summary>
    public required decimal UnitCost { get; init; }
}
