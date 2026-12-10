using EcommerceFluxAnalyzer.Models.ViewModels;

namespace EcommerceFluxAnalyzer.Services;

/// <summary>
/// Queries every source in parallel and returns the valid data plus the isolated errors.
/// </summary>
public interface IDataCollector
{
    Task<CollectionResult> CollectAsync(TimeSpan globalTimeout, IProgress<string>? progress, CancellationToken cancellationToken);
}
