using Dapper;
using FinanceDash.Core.Entities.Categories;
using FinanceDash.Core.Interfaces.Database.Operations.Categories;
using FinanceDash.Infrastructure.Database.UnitOfWork;

namespace FinanceDash.Infrastructure.Database.Operations.Categories;

public class CategoryOperation : ICategoryOperation
{
    private readonly DbSession _session;

    public CategoryOperation(DbSession session)
    {
        _session = session;
    }

    public async Task<List<Category>> GetAll()
    {
        var sql = "SELECT Id, Name, Color, Icon FROM Categories ORDER BY Name";
        var result = await _session.Connection.QueryAsync<Category>(sql, transaction: _session.Transaction);
        return result.ToList();
    }

    public async Task<bool> Exists(int id)
    {
        var sql = "SELECT COUNT(1) FROM Categories WHERE Id = @id";
        var count = await _session.Connection.ExecuteScalarAsync<int>(sql, new { id }, _session.Transaction);
        return count > 0;
    }
}
