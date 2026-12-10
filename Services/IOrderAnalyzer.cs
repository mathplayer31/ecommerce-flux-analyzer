using EcommerceFluxAnalyzer.Models.ViewModels;

namespace EcommerceFluxAnalyzer.Services;

/// <summary>
/// LINQ analyses on the collected data.
/// </summary>
public interface IOrderAnalyzer
{
    IReadOnlyList<EnrichedOrder> BuildEnrichedOrders(CollectionResult data);

    IReadOnlyList<EnrichedOrder> Filter(IEnumerable<EnrichedOrder> orders, OrderFilter filter);

    SalesStatistics ComputeStatistics(IReadOnlyList<EnrichedOrder> orders);

    IReadOnlyList<Anomaly> DetectAnomalies(CollectionResult data);
}
