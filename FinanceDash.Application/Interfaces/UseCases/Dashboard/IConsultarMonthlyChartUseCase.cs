using FinanceDash.Application.ViewModels.Dashboard;

namespace FinanceDash.Application.Interfaces.UseCases.Dashboard;

public interface IConsultarMonthlyChartUseCase
{
    Task<List<MonthlyChartViewModel>> Execute(int year);
}
