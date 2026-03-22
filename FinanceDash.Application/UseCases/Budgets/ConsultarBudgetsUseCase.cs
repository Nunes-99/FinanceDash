using FinanceDash.Application.Interfaces.UseCases.Budgets;
using FinanceDash.Core.DTOs.Budgets;
using FinanceDash.Core.Interfaces.Database.Operations.Budgets;

namespace FinanceDash.Application.UseCases.Budgets;

public class ConsultarBudgetsUseCase : IConsultarBudgetsUseCase
{
    private readonly IBudgetOperation _operation;
    public ConsultarBudgetsUseCase(IBudgetOperation operation) => _operation = operation;

    public async Task<List<BudgetDTO>> Execute(Guid userId, int month, int year)
    {
        return await _operation.GetAllWithSpent(userId, month, year);
    }
}
