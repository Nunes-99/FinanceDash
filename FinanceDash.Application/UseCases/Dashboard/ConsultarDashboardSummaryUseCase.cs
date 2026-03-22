using FinanceDash.Application.Interfaces.UseCases.Dashboard;
using FinanceDash.Application.ViewModels.Dashboard;
using FinanceDash.Core.Interfaces.Database.Operations.Dashboard;

namespace FinanceDash.Application.UseCases.Dashboard;

public class ConsultarDashboardSummaryUseCase : IConsultarDashboardSummaryUseCase
{
    private readonly IDashboardOperation _operation;

    public ConsultarDashboardSummaryUseCase(IDashboardOperation operation)
    {
        _operation = operation;
    }

    public async Task<DashboardSummaryViewModel> Execute(Guid userId, int month, int year)
    {
        var summary = await _operation.GetSummary(userId, month, year);
        var categories = await _operation.GetExpensesByCategory(userId, month, year);

        decimal? comparePercent = summary.PrevMonthIncome == 0 ? null
            : Math.Round((summary.TotalIncome - summary.PrevMonthIncome)
                / summary.PrevMonthIncome * 100, 1);

        return new DashboardSummaryViewModel
        {
            TotalIncome = summary.TotalIncome,
            TotalExpenses = summary.TotalExpenses,
            NetProfit = summary.TotalIncome - summary.TotalExpenses,
            TransactionCount = summary.TransactionCount,
            CompareLastMonthPercent = comparePercent,
            ExpensesByCategory = categories.Select(c => new CategoryTotalViewModel
            {
                CategoryName = c.CategoryName,
                CategoryColor = c.CategoryColor,
                Total = c.Total
            }).ToList()
        };
    }
}
