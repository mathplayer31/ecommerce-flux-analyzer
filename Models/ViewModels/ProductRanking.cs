namespace EcommerceFluxAnalyzer.Models.ViewModels;

/// <summary>
/// A line of a "top products" ranking.
/// </summary>
public class ProductRanking
{
    public required string ProductName { get; set; }
    public required int QuantitySold { get; set; }
    public required decimal Revenue { get; set; }
    public required decimal Margin { get; set; }
}
