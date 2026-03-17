using FinanceDash.Core.DTOs.Dashboard;

namespace FinanceDash.Core.Interfaces.Database.Operations.Dashboard;

public interface IDashboardOperation
{
    Task<DashboardSummaryDTO> GetSummary(int month, int year);
    Task<List<CategoryTotalDTO>> GetExpensesByCategory(int month, int year);
    Task<List<MonthlyTotalDTO>> GetMonthlyTotals(int year);
}
