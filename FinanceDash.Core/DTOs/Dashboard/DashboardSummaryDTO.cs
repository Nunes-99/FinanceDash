namespace FinanceDash.Core.DTOs.Dashboard;

public class DashboardSummaryDTO
{
    public decimal TotalIncome { get; set; }
    public decimal TotalExpenses { get; set; }
    public decimal PrevMonthIncome { get; set; }
    public int TransactionCount { get; set; }
}
