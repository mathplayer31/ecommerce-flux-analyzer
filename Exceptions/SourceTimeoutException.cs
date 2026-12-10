namespace EcommerceFluxAnalyzer.Exceptions;

/// <summary>
/// Thrown when a source takes longer than the allowed timeout.
/// </summary>
public sealed class SourceTimeoutException : DataSourceException
{
    public TimeSpan Timeout { get; }

    public SourceTimeoutException(string sourceName, TimeSpan timeout, Exception? innerException = null)
        : base(sourceName, $"Service '{sourceName}' did not answer within {timeout.TotalSeconds:0.#} s.", innerException)
    {
        Timeout = timeout;
    }
}
