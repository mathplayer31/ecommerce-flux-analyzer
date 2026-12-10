namespace EcommerceFluxAnalyzer.Models.ViewModels;

/// <summary>
/// Everything gathered from the remote sources: valid data plus the errors that were isolated.
/// </summary>
public class CollectionResult
{
    public List<Product> Products { get; set; } = new List<Product>();
    public List<Warehouse> Warehouses { get; set; } = new List<Warehouse>();
    public List<Carrier> Carriers { get; set; } = new List<Carrier>();
    public List<Order> Orders { get; set; } = new List<Order>();
    public List<SourceError> Errors { get; set; } = new List<SourceError>();
    public bool WasCancelled { get; set; }
    public TimeSpan Duration { get; set; }
}
