namespace EcommerceFluxAnalyzer.Models.ViewModels;

/// <summary>
/// Outcome of processing a batch of orders.
/// </summary>
public sealed record BatchProcessingResult
{
    public IReadOnlyList<Order> ProcessedOrders { get; init; } = [];
    public IReadOnlyList<(string OrderId, string Reason)> RejectedOrders { get; init; } = [];
}
