namespace EcommerceFluxAnalyzer.Models.ViewModels;

/// <summary>
/// Global sales indicators computed from enriched orders.
/// </summary>
public class SalesStatistics
{
    public required decimal TotalRevenue { get; set; }
    public required decimal AverageBasket { get; set; }
    public required Dictionary<string, int> OrdersByWarehouse { get; set; }
    public required Dictionary<string, int> OrdersByCategory { get; set; }
    public required List<ProductRanking> TopSellingProducts { get; set; }
    public required List<ProductRanking> TopProfitableProducts { get; set; }
}
