using EcommerceFluxAnalyzer.Models.ViewModels;

namespace EcommerceFluxAnalyzer.Services;

/// <summary>
/// LINQ analyses on the collected data.
/// </summary>
public interface IOrderAnalyzer
{
    List<EnrichedOrder> BuildEnrichedOrders(CollectionResult data);

    List<EnrichedOrder> Filter(IEnumerable<EnrichedOrder> orders, OrderFilter filter);

    SalesStatistics ComputeStatistics(List<EnrichedOrder> orders);

    List<Anomaly> DetectAnomalies(CollectionResult data);
}
