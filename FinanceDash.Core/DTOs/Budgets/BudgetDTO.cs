namespace FinanceDash.Core.DTOs.Budgets;

public class BudgetDTO
{
    public int Id { get; set; }
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
    public string CategoryColor { get; set; } = string.Empty;
    public decimal MonthlyLimit { get; set; }
    public decimal Spent { get; set; }
    public decimal Percentage => MonthlyLimit > 0 ? (Spent / MonthlyLimit) * 100 : 0;
}
