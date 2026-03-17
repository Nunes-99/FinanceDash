using Microsoft.EntityFrameworkCore;
using FinanceDash.Core.Entities.Transactions;
using FinanceDash.Core.Interfaces.Database.Repositories.Transactions;
using FinanceDash.Infrastructure.Database.Context;

namespace FinanceDash.Infrastructure.Database.Repositories.Transactions;

public class TransactionRepository : ITransactionRepository
{
    private readonly AppDbContext _context;

    public TransactionRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Transaction?> GetById(int id)
        => await _context.Transactions.FirstOrDefaultAsync(t => t.Id == id);

    public void Create(Transaction transaction)
        => _context.Transactions.Add(transaction);

    public void Update(Transaction transaction)
        => _context.Transactions.Update(transaction);

    public void Delete(Transaction transaction)
        => _context.Transactions.Remove(transaction);
}
