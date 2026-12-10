namespace EcommerceFluxAnalyzer.Models.ViewModels;

public enum AnomalyType
{
    UnknownProduct,
    UnknownWarehouse,
    UnknownCarrier,
    OutOfStock,
    InconsistentStock
}

/// <summary>
/// A data quality or business problem detected during analysis.
/// </summary>
public class Anomaly
{
    public required AnomalyType Type { get; set; }
    public required string EntityId { get; set; }
    public required string Description { get; set; }
}
