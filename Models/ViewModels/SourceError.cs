namespace EcommerceFluxAnalyzer.Models.ViewModels;

/// <summary>
/// A failure of one data source, kept so the report can show what was skipped.
/// </summary>
public class SourceError
{
    public required string SourceName { get; set; }
    public required string ErrorType { get; set; }
    public required string Message { get; set; }
    public required DateTime OccurredAt { get; set; }
}
