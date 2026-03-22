using FinanceDash.Core.DTOs.Budgets;

namespace FinanceDash.Application.Interfaces.UseCases.Budgets;

public interface IConsultarBudgetsUseCase
{
    Task<List<BudgetDTO>> Execute(Guid userId, int month, int year);
}
