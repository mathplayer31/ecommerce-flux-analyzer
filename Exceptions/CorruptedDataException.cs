namespace EcommerceFluxAnalyzer.Exceptions;

/// <summary>
/// Thrown when a source returns data that cannot be used (missing fields, invalid values...).
/// </summary>
public sealed class CorruptedDataException : DataSourceException
{
    public CorruptedDataException(string sourceName, string details)
        : base(sourceName, $"Corrupted data received from '{sourceName}': {details}")
    {
    }
}
