namespace EcommerceFluxAnalyzer.Models.ViewModels;

/// <summary>
/// A line of a "top products" ranking.
/// </summary>
public sealed record ProductRanking(string ProductName, int QuantitySold, decimal Revenue, decimal Margin);
