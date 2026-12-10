namespace EcommerceFluxAnalyzer.Exceptions;

/// <summary>
/// Thrown when no carrier returns a valid shipping quote for an order.
/// </summary>
public sealed class NoValidQuoteException : BusinessException
{
    public string OrderId { get; }

    public NoValidQuoteException(string orderId, Exception? innerException = null)
        : base($"No carrier returned a valid quote for order '{orderId}'.", innerException)
    {
        OrderId = orderId;
    }
}
