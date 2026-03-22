using Dapper;
using FinanceDash.Core.DTOs.Budgets;
using FinanceDash.Core.Interfaces.Database.Operations.Budgets;
using FinanceDash.Infrastructure.Database.UnitOfWork;

namespace FinanceDash.Infrastructure.Database.Operations.Budgets;

public class BudgetOperation : IBudgetOperation
{
    private readonly DbSession _session;
    public BudgetOperation(DbSession session) => _session = session;

    public async Task<List<BudgetDTO>> GetAllWithSpent(Guid userId, int month, int year)
    {
        var sql = @"
            SELECT b.Id, b.CategoryId, c.Name AS CategoryName, c.Color AS CategoryColor,
                   b.MonthlyLimit,
                   COALESCE(SUM(CASE WHEN t.Type = 1 AND t.IsDeleted = 0
                       AND CAST(strftime('%m', t.Date) AS INTEGER) = @month
                       AND CAST(strftime('%Y', t.Date) AS INTEGER) = @year
                       THEN t.Amount END), 0) AS Spent
            FROM Budgets b
            INNER JOIN Categories c ON c.Id = b.CategoryId
            LEFT JOIN Transactions t ON t.CategoryId = b.CategoryId AND t.UserId = b.UserId
            WHERE b.UserId = @userId AND b.Month = @month AND b.Year = @year
            GROUP BY b.Id, b.CategoryId, c.Name, c.Color, b.MonthlyLimit";

        var result = await _session.Connection.QueryAsync<BudgetDTO>(
            sql, new { userId = userId.ToString(), month, year }, _session.Transaction);
        return result.ToList();
    }
}
