using EcommerceFluxAnalyzer.Models;

namespace EcommerceFluxAnalyzer.Data;

/// <summary>
/// Remote service of one regional warehouse: its stock and the orders it received.
/// </summary>
public interface IWarehouseSource
{
    string SourceName { get; }

    Task<Warehouse> GetWarehouseAsync(CancellationToken cancellationToken);

    Task<IReadOnlyList<Order>> GetOrdersAsync(CancellationToken cancellationToken);
}
