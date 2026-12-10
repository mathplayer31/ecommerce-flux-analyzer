namespace EcommerceFluxAnalyzer.Models.ViewModels;

/// <summary>
/// A failure of one data source, kept so the report can show what was skipped.
/// </summary>
public sealed record SourceError(string SourceName, string ErrorType, string Message, DateTime OccurredAt);
