using Microsoft.EntityFrameworkCore;
using FinanceDash.Core.Entities.Budgets;
using FinanceDash.Core.Interfaces.Database.Repositories.Budgets;
using FinanceDash.Infrastructure.Database.Context;

namespace FinanceDash.Infrastructure.Database.Repositories.Budgets;

public class BudgetRepository : IBudgetRepository
{
    private readonly AppDbContext _context;
    public BudgetRepository(AppDbContext context) => _context = context;

    public async Task<Budget?> GetById(int id) =>
        await _context.Set<Budget>().FirstOrDefaultAsync(b => b.Id == id);

    public async Task<Budget?> GetByUserCategoryMonth(Guid userId, int categoryId, int month, int year) =>
        await _context.Set<Budget>().FirstOrDefaultAsync(b =>
            b.UserId == userId && b.CategoryId == categoryId && b.Month == month && b.Year == year);

    public void Create(Budget budget) => _context.Set<Budget>().Add(budget);
    public void Update(Budget budget) => _context.Set<Budget>().Update(budget);
    public void Delete(Budget budget) => _context.Set<Budget>().Remove(budget);
}
