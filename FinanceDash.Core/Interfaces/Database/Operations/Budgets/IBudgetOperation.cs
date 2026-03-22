using FinanceDash.Core.DTOs.Budgets;

namespace FinanceDash.Core.Interfaces.Database.Operations.Budgets;

public interface IBudgetOperation
{
    Task<List<BudgetDTO>> GetAllWithSpent(Guid userId, int month, int year);
}
