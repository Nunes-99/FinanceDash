using Dapper;
using FinanceDash.Core.DTOs.Shared;
using FinanceDash.Core.DTOs.Transactions;
using FinanceDash.Core.Enums;
using FinanceDash.Core.Interfaces.Database.Operations.Transactions;
using FinanceDash.Infrastructure.Database.UnitOfWork;

namespace FinanceDash.Infrastructure.Database.Operations.Transactions;

public class TransactionOperation : ITransactionOperation
{
    private readonly DbSession _session;

    public TransactionOperation(DbSession session)
    {
        _session = session;
    }

    public async Task<PagedResultDTO<ConsultarListaTransactionDTO>> GetAll(
        Guid userId, int page, int pageSize, int? month, int? year,
        TransactionType? type, int? categoryId)
    {
        var where = "WHERE t.IsDeleted = 0 AND t.UserId = @userId";
        if (month.HasValue) where += " AND CAST(strftime('%m', t.Date) AS INTEGER) = @month";
        if (year.HasValue) where += " AND CAST(strftime('%Y', t.Date) AS INTEGER) = @year";
        if (type.HasValue) where += " AND t.Type = @type";
        if (categoryId.HasValue) where += " AND t.CategoryId = @categoryId";

        var countSql = $"SELECT COUNT(*) FROM Transactions t {where}";
        var totalCount = await _session.Connection.ExecuteScalarAsync<int>(
            countSql,
            new { userId = userId.ToString(), month, year, type = (int?)type, categoryId },
            _session.Transaction);

        var totalPages = (int)Math.Ceiling((double)totalCount / pageSize);

        var sql = $@"
            SELECT t.Id, t.Date, t.Description, t.Amount,
                   CASE WHEN t.Type = 0 THEN 'Income' ELSE 'Expense' END AS Type,
                   c.Name AS CategoryName, c.Color AS CategoryColor, c.Icon AS CategoryIcon
            FROM Transactions t
            INNER JOIN Categories c ON c.Id = t.CategoryId
            {where}
            ORDER BY t.Date DESC
            LIMIT @pageSize OFFSET @offset";

        var items = await _session.Connection.QueryAsync<ConsultarListaTransactionDTO>(
            sql,
            new { userId = userId.ToString(), month, year, type = (int?)type, categoryId, offset = (page - 1) * pageSize, pageSize },
            _session.Transaction);

        return new PagedResultDTO<ConsultarListaTransactionDTO>
        {
            Items = items.ToList(),
            TotalCount = totalCount,
            CurrentPage = page,
            TotalPages = totalPages
        };
    }
}
