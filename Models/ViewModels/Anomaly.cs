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
public sealed record Anomaly(AnomalyType Type, string EntityId, string Description);
