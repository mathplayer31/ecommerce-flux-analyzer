namespace EcommerceFluxAnalyzer.Models;

/// <summary>
/// A regional warehouse (Paris, Lyon, Bordeaux, Lille...) and its current stock.
/// </summary>
public sealed record Warehouse
{
    public required string Id { get; init; }
    public required string Name { get; init; }
    public required string City { get; init; }

    /// <summary>Available quantity per product id.</summary>
    public IReadOnlyDictionary<string, int> Stock { get; init; } = new Dictionary<string, int>();
}
