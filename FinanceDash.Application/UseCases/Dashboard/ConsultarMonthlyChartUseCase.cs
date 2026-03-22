using FinanceDash.Application.Interfaces.UseCases.Dashboard;
using FinanceDash.Application.ViewModels.Dashboard;
using FinanceDash.Core.Interfaces.Database.Operations.Dashboard;

namespace FinanceDash.Application.UseCases.Dashboard;

public class ConsultarMonthlyChartUseCase : IConsultarMonthlyChartUseCase
{
    private readonly IDashboardOperation _operation;

    public ConsultarMonthlyChartUseCase(IDashboardOperation operation)
    {
        _operation = operation;
    }

    public async Task<List<MonthlyChartViewModel>> Execute(Guid userId, int year)
    {
        var totals = await _operation.GetMonthlyTotals(userId, year);

        return totals.Select(t => new MonthlyChartViewModel
        {
            Month = t.Month,
            Income = t.Income,
            Expenses = t.Expenses,
            Profit = t.Income - t.Expenses
        }).ToList();
    }
}
