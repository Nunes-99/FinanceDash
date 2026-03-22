using FinanceDash.Application.InputModels.Budgets;

namespace FinanceDash.Application.Interfaces.UseCases.Budgets;

public interface ISalvarBudgetUseCase
{
    Task Execute(Guid userId, BudgetInputModel inputModel);
}
