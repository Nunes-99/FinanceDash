using FinanceDash.Core.Entities.Categories;

namespace FinanceDash.Core.Interfaces.Database.Repositories.Categories;

public interface ICategoryRepository
{
    Task<Category?> GetById(int id);
    void Create(Category category);
    void Update(Category category);
    void Delete(Category category);
}
