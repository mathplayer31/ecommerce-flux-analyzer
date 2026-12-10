namespace EcommerceFluxAnalyzer.Exceptions;

/// <summary>
/// Base class for every failure coming from a remote (simulated) data source.
/// </summary>
public class DataSourceException : Exception
{
    public string SourceName { get; }

    public DataSourceException(string sourceName, string message, Exception? innerException = null)
        : base(message, innerException)
    {
        SourceName = sourceName;
    }
}
