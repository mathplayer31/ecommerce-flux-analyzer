namespace EcommerceFluxAnalyzer.Models.ViewModels;

/// <summary>
/// Field used to sort enriched orders.
/// </summary>
public enum OrderSortField
{
    Date,
    Amount,
    ProductName
}

/// <summary>
/// Combinable filter and sort criteria. A null criterion means "no filter".
/// </summary>
public sealed record OrderFilter
{
    public OrderStatus? Status { get; init; }
    public decimal? MinAmount { get; init; }
    public decimal? MaxAmount { get; init; }
    public string? WarehouseName { get; init; }
    public string? Category { get; init; }
    public OrderSortField SortBy { get; init; } = OrderSortField.Date;
    public bool Descending { get; init; }
}
