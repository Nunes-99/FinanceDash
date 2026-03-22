using FinanceDash.Application.ViewModels.Dashboard;

namespace FinanceDash.Application.Interfaces.UseCases.Dashboard;

public interface IConsultarDashboardSummaryUseCase
{
    Task<DashboardSummaryViewModel> Execute(Guid userId, int month, int year);
}
