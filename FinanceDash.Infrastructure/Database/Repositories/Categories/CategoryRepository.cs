using Microsoft.EntityFrameworkCore;
using FinanceDash.Core.Entities.Categories;
using FinanceDash.Core.Interfaces.Database.Repositories.Categories;
using FinanceDash.Infrastructure.Database.Context;

namespace FinanceDash.Infrastructure.Database.Repositories.Categories;

public class CategoryRepository : ICategoryRepository
{
    private readonly AppDbContext _context;

    public CategoryRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<Category?> GetById(int id)
        => await _context.Categories.FirstOrDefaultAsync(c => c.Id == id);

    public void Create(Category category)
        => _context.Categories.Add(category);

    public void Update(Category category)
        => _context.Categories.Update(category);

    public void Delete(Category category)
        => _context.Categories.Remove(category);
}
