namespace EcommerceFluxAnalyzer.Models;

/// <summary>
/// A price returned by a carrier for shipping a given order.
/// </summary>
public sealed record ShippingQuote(string CarrierId, string OrderId, decimal Price, int EstimatedDays);
