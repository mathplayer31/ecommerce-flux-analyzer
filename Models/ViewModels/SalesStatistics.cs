namespace EcommerceFluxAnalyzer.Models.ViewModels;

/// <summary>
/// Global sales indicators computed from enriched orders.
/// </summary>
public sealed record SalesStatistics
{
    public required decimal TotalRevenue { get; init; }
    public required decimal AverageBasket { get; init; }
    public required IReadOnlyDictionary<string, int> OrdersByWarehouse { get; init; }
    public required IReadOnlyDictionary<string, int> OrdersByCategory { get; init; }
    public required IReadOnlyList<ProductRanking> TopSellingProducts { get; init; }
    public required IReadOnlyList<ProductRanking> TopProfitableProducts { get; init; }
}
