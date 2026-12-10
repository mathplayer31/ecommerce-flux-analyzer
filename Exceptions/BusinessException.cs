namespace EcommerceFluxAnalyzer.Exceptions;

/// <summary>
/// Base class for business rule violations (invalid order, missing stock...).
/// </summary>
public class BusinessException : Exception
{
    public BusinessException(string message, Exception? innerException = null)
        : base(message, innerException)
    {
    }
}
