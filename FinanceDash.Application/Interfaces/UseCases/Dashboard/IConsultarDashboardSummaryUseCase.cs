using FinanceDash.Application.ViewModels.Dashboard;

namespace FinanceDash.Application.Interfaces.UseCases.Dashboard;

public interface IConsultarDashboardSummaryUseCase
{
    Task<DashboardSummaryViewModel> Execute(int month, int year);
}
