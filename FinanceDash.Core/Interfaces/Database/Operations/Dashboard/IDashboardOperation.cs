using FinanceDash.Core.DTOs.Dashboard;

namespace FinanceDash.Core.Interfaces.Database.Operations.Dashboard;

public interface IDashboardOperation
{
    Task<DashboardSummaryDTO> GetSummary(Guid userId, int month, int year);
    Task<List<CategoryTotalDTO>> GetExpensesByCategory(Guid userId, int month, int year);
    Task<List<MonthlyTotalDTO>> GetMonthlyTotals(Guid userId, int year);
}
