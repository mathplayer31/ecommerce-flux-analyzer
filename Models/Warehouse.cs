namespace EcommerceFluxAnalyzer.Models;

/// <summary>
/// A regional warehouse (Paris, Lyon, Bordeaux, Lille...) and its current stock.
/// </summary>
public class Warehouse
{
    public required string Id { get; set; }
    public required string Name { get; set; }
    public required string City { get; set; }

    /// <summary>Available quantity per product id.</summary>
    public Dictionary<string, int> Stock { get; set; } = new Dictionary<string, int>();
}
