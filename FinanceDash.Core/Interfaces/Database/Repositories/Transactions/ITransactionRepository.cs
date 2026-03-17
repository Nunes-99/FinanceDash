using FinanceDash.Core.Entities.Transactions;

namespace FinanceDash.Core.Interfaces.Database.Repositories.Transactions;

public interface ITransactionRepository
{
    Task<Transaction?> GetById(int id);
    void Create(Transaction transaction);
    void Update(Transaction transaction);
    void Delete(Transaction transaction);
}
