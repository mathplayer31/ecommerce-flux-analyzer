using EcommerceFluxAnalyzer.Models;
using EcommerceFluxAnalyzer.Models.ViewModels;

namespace EcommerceFluxAnalyzer.Services;

/// <summary>
/// Validates and processes a batch of orders against the available stock.
/// </summary>
public interface IOrderProcessor
{
    Task<BatchProcessingResult> ProcessBatchAsync(IEnumerable<Order> orders, CollectionResult data, CancellationToken cancellationToken);
}
