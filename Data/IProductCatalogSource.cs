using EcommerceFluxAnalyzer.Models;

namespace EcommerceFluxAnalyzer.Data;

/// <summary>
/// Remote central product catalog.
/// </summary>
public interface IProductCatalogSource
{
    string SourceName { get; }

    Task<IReadOnlyList<Product>> GetProductsAsync(CancellationToken cancellationToken);
}
