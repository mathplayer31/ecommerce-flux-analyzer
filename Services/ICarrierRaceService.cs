using EcommerceFluxAnalyzer.Models;

namespace EcommerceFluxAnalyzer.Services;

/// <summary>
/// Asks every carrier for a quote and keeps the first valid answer (Task.WhenAny).
/// </summary>
public interface ICarrierRaceService
{
    Task<ShippingQuote> GetFirstValidQuoteAsync(Order order, CancellationToken cancellationToken);
}
