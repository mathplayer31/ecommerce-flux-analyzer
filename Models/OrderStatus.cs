namespace EcommerceFluxAnalyzer.Models;

/// <summary>
/// Lifecycle status of a customer order.
/// </summary>
public enum OrderStatus
{
    Pending,
    Validated,
    Shipped,
    Delivered,
    Cancelled
}
