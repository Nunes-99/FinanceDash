using Dapper;
using FinanceDash.Core.DTOs.Dashboard;
using FinanceDash.Core.Interfaces.Database.Operations.Dashboard;
using FinanceDash.Infrastructure.Database.UnitOfWork;

namespace FinanceDash.Infrastructure.Database.Operations.Dashboard;

public class DashboardOperation : IDashboardOperation
{
    private readonly DbSession _session;

    public DashboardOperation(DbSession session)
    {
        _session = session;
    }

    public async Task<DashboardSummaryDTO> GetSummary(Guid userId, int month, int year)
    {
        var prevMonth = month == 1 ? 12 : month - 1;
        var prevYear = month == 1 ? year - 1 : year;

        var sql = @"
            SELECT
                COALESCE(SUM(CASE WHEN Type = 0 AND CAST(strftime('%m', Date) AS INTEGER) = @month AND CAST(strftime('%Y', Date) AS INTEGER) = @year THEN Amount END), 0) AS TotalIncome,
                COALESCE(SUM(CASE WHEN Type = 1 AND CAST(strftime('%m', Date) AS INTEGER) = @month AND CAST(strftime('%Y', Date) AS INTEGER) = @year THEN Amount END), 0) AS TotalExpenses,
                COALESCE(SUM(CASE WHEN Type = 0 AND CAST(strftime('%m', Date) AS INTEGER) = @prevMonth AND CAST(strftime('%Y', Date) AS INTEGER) = @prevYear THEN Amount END), 0) AS PrevMonthIncome,
                COUNT(CASE WHEN CAST(strftime('%m', Date) AS INTEGER) = @month AND CAST(strftime('%Y', Date) AS INTEGER) = @year THEN 1 END) AS TransactionCount
            FROM Transactions
            WHERE IsDeleted = 0 AND UserId = @userId";

        return await _session.Connection.QueryFirstAsync<DashboardSummaryDTO>(
            sql, new { userId = userId.ToString(), month, year, prevMonth, prevYear }, _session.Transaction);
    }

    public async Task<List<CategoryTotalDTO>> GetExpensesByCategory(Guid userId, int month, int year)
    {
        var sql = @"
            SELECT c.Name AS CategoryName, c.Color AS CategoryColor, SUM(t.Amount) AS Total
            FROM Transactions t
            INNER JOIN Categories c ON c.Id = t.CategoryId
            WHERE t.IsDeleted = 0 AND t.Type = 1 AND t.UserId = @userId
              AND CAST(strftime('%m', t.Date) AS INTEGER) = @month
              AND CAST(strftime('%Y', t.Date) AS INTEGER) = @year
            GROUP BY c.Name, c.Color
            ORDER BY Total DESC";

        var result = await _session.Connection.QueryAsync<CategoryTotalDTO>(
            sql, new { userId = userId.ToString(), month, year }, _session.Transaction);
        return result.ToList();
    }

    public async Task<List<MonthlyTotalDTO>> GetMonthlyTotals(Guid userId, int year)
    {
        var sql = @"
            SELECT CAST(strftime('%m', t.Date) AS INTEGER) AS Month,
                COALESCE(SUM(CASE WHEN t.Type = 0 THEN t.Amount END), 0) AS Income,
                COALESCE(SUM(CASE WHEN t.Type = 1 THEN t.Amount END), 0) AS Expenses
            FROM Transactions t
            WHERE t.IsDeleted = 0 AND t.UserId = @userId
                AND CAST(strftime('%Y', t.Date) AS INTEGER) = @year
            GROUP BY CAST(strftime('%m', t.Date) AS INTEGER)
            ORDER BY Month";

        var dbResult = await _session.Connection.QueryAsync<MonthlyTotalDTO>(
            sql, new { userId = userId.ToString(), year }, _session.Transaction);

        var monthsMap = dbResult.ToDictionary(x => x.Month);
        var result = new List<MonthlyTotalDTO>();
        for (int m = 1; m <= 12; m++)
        {
            result.Add(monthsMap.TryGetValue(m, out var dto) ? dto : new MonthlyTotalDTO { Month = m });
        }
        return result;
    }
}
