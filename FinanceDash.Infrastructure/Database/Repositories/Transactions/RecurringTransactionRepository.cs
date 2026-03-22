using Microsoft.EntityFrameworkCore;
using FinanceDash.Core.Entities.Transactions;
using FinanceDash.Core.Interfaces.Database.Repositories.Transactions;
using FinanceDash.Infrastructure.Database.Context;

namespace FinanceDash.Infrastructure.Database.Repositories.Transactions;

public class RecurringTransactionRepository : IRecurringTransactionRepository
{
    private readonly AppDbContext _context;
    public RecurringTransactionRepository(AppDbContext context) => _context = context;

    public async Task<List<RecurringTransaction>> GetActiveByUser(Guid userId) =>
        await _context.Set<RecurringTransaction>().Where(r => r.UserId == userId && r.IsActive).ToListAsync();

    public async Task<List<RecurringTransaction>> GetAllActive() =>
        await _context.Set<RecurringTransaction>().Where(r => r.IsActive).ToListAsync();

    public async Task<RecurringTransaction?> GetById(int id) =>
        await _context.Set<RecurringTransaction>().FirstOrDefaultAsync(r => r.Id == id);

    public void Create(RecurringTransaction recurring) => _context.Set<RecurringTransaction>().Add(recurring);
    public void Update(RecurringTransaction recurring) => _context.Set<RecurringTransaction>().Update(recurring);
}
