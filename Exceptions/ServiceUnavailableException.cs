namespace EcommerceFluxAnalyzer.Exceptions;

/// <summary>
/// Thrown when a remote service does not answer (simulated network failure).
/// </summary>
public sealed class ServiceUnavailableException : DataSourceException
{
    public ServiceUnavailableException(string sourceName, Exception? innerException = null)
        : base(sourceName, $"Service '{sourceName}' is unavailable.", innerException)
    {
    }
}
