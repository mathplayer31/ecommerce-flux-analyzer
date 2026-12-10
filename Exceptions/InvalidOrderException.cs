namespace EcommerceFluxAnalyzer.Exceptions;

/// <summary>
/// Thrown when an order fails validation (quantity, unknown product, unknown warehouse...).
/// </summary>
public sealed class InvalidOrderException : BusinessException
{
    public string OrderId { get; }

    public InvalidOrderException(string orderId, string reason)
        : base($"Order '{orderId}' is invalid: {reason}")
    {
        OrderId = orderId;
    }
}
