using EcommerceFluxAnalyzer.Models;

namespace EcommerceFluxAnalyzer.Data;

/// <summary>
/// Remote carrier directory.
/// </summary>
public interface ICarrierSource
{
    string SourceName { get; }

    Task<IReadOnlyList<Carrier>> GetCarriersAsync(CancellationToken cancellationToken);
}
