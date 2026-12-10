namespace EcommerceFluxAnalyzer.Models.ViewModels;

/// <summary>
/// Everything gathered from the remote sources: valid data plus the errors that were isolated.
/// </summary>
public sealed record CollectionResult
{
    public IReadOnlyList<Product> Products { get; init; } = [];
    public IReadOnlyList<Warehouse> Warehouses { get; init; } = [];
    public IReadOnlyList<Carrier> Carriers { get; init; } = [];
    public IReadOnlyList<Order> Orders { get; init; } = [];
    public IReadOnlyList<SourceError> Errors { get; init; } = [];
    public bool WasCancelled { get; init; }
    public TimeSpan Duration { get; init; }
}
