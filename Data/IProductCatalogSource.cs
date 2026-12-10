using EcommerceFluxAnalyzer.Models;

namespace EcommerceFluxAnalyzer.Data;

/// <summary>
/// Remote central product catalog.
/// </summary>
public interface IProductCatalogSource
{
    string SourceName { get; }

    Task<List<Product>> GetProductsAsync(CancellationToken cancellationToken);
}
