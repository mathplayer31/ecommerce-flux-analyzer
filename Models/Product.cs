namespace EcommerceFluxAnalyzer.Models;

/// <summary>
/// A product from the central catalog.
/// </summary>
public class Product
{
    public required string Id { get; set; }
    public required string Name { get; set; }
    public required string Category { get; set; }

    /// <summary>Selling price for one unit.</summary>
    public required decimal UnitPrice { get; set; }

    /// <summary>Purchase cost for one unit, used to compute profitability.</summary>
    public required decimal UnitCost { get; set; }
}
