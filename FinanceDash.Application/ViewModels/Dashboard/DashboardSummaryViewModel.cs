namespace FinanceDash.Application.ViewModels.Dashboard;

public class DashboardSummaryViewModel
{
    public decimal TotalIncome { get; set; }
    public decimal TotalExpenses { get; set; }
    public decimal NetProfit { get; set; }
    public int TransactionCount { get; set; }
    public decimal? CompareLastMonthPercent { get; set; }
    public List<CategoryTotalViewModel> ExpensesByCategory { get; set; } = [];
}
