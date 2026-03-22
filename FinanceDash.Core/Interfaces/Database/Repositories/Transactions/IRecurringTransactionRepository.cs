using FinanceDash.Core.Entities.Transactions;

namespace FinanceDash.Core.Interfaces.Database.Repositories.Transactions;

public interface IRecurringTransactionRepository
{
    Task<List<RecurringTransaction>> GetActiveByUser(Guid userId);
    Task<List<RecurringTransaction>> GetAllActive();
    Task<RecurringTransaction?> GetById(int id);
    void Create(RecurringTransaction recurring);
    void Update(RecurringTransaction recurring);
}
