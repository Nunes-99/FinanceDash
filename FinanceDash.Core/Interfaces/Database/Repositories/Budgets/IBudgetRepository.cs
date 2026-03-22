using FinanceDash.Core.Entities.Budgets;

namespace FinanceDash.Core.Interfaces.Database.Repositories.Budgets;

public interface IBudgetRepository
{
    Task<Budget?> GetById(int id);
    Task<Budget?> GetByUserCategoryMonth(Guid userId, int categoryId, int month, int year);
    void Create(Budget budget);
    void Update(Budget budget);
    void Delete(Budget budget);
}
