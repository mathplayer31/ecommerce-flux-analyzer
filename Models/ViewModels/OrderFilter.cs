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
public class OrderFilter
{
    public OrderStatus? Status { get; set; }
    public decimal? MinAmount { get; set; }
    public decimal? MaxAmount { get; set; }
    public string? WarehouseName { get; set; }
    public string? Category { get; set; }
    public OrderSortField SortBy { get; set; } = OrderSortField.Date;
    public bool Descending { get; set; }
}
