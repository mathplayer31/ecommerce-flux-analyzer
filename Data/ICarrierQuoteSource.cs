using EcommerceFluxAnalyzer.Models;

namespace EcommerceFluxAnalyzer.Data;

/// <summary>
/// Pricing API of a single carrier, used for the carrier race (Task.WhenAny).
/// </summary>
public interface ICarrierQuoteSource
{
    string CarrierId { get; }

    Task<ShippingQuote> GetQuoteAsync(Order order, CancellationToken cancellationToken);
}
