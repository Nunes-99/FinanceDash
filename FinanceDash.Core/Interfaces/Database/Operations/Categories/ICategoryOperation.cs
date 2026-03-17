using FinanceDash.Core.Entities.Categories;

namespace FinanceDash.Core.Interfaces.Database.Operations.Categories;

public interface ICategoryOperation
{
    Task<List<Category>> GetAll();
    Task<bool> Exists(int id);
}
