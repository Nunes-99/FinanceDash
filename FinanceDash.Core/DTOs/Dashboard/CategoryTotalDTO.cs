namespace FinanceDash.Core.DTOs.Dashboard;

public class CategoryTotalDTO
{
    public string CategoryName { get; set; } = string.Empty;
    public string CategoryColor { get; set; } = string.Empty;
    public decimal Total { get; set; }
}
