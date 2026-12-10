namespace EcommerceFluxAnalyzer.Models.ViewModels;

/// <summary>
/// Outcome of processing a batch of orders.
/// </summary>
public class BatchProcessingResult
{
    public List<Order> ProcessedOrders { get; set; } = new List<Order>();
    /// <summary>Rejection reason per order id.</summary>
    public Dictionary<string, string> RejectedOrders { get; set; } = new Dictionary<string, string>();
}
