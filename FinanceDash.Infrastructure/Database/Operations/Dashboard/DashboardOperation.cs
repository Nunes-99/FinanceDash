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

    public async Task<DashboardSummaryDTO> GetSummary(int month, int year)
    {
        var prevMonth = month == 1 ? 12 : month - 1;
        var prevYear = month == 1 ? year - 1 : year;

        var sql = @"
            SELECT
                ISNULL(SUM(CASE WHEN Type = 0 AND MONTH(Date) = @month AND YEAR(Date) = @year THEN Amount END), 0) AS TotalIncome,
                ISNULL(SUM(CASE WHEN Type = 1 AND MONTH(Date) = @month AND YEAR(Date) = @year THEN Amount END), 0) AS TotalExpenses,
                ISNULL(SUM(CASE WHEN Type = 0 AND MONTH(Date) = @prevMonth AND YEAR(Date) = @prevYear THEN Amount END), 0) AS PrevMonthIncome,
                COUNT(CASE WHEN MONTH(Date) = @month AND YEAR(Date) = @year THEN 1 END) AS TransactionCount
            FROM Transactions
            WHERE IsDeleted = 0";

        return await _session.Connection.QueryFirstAsync<DashboardSummaryDTO>(
            sql, new { month, year, prevMonth, prevYear }, _session.Transaction);
    }

    public async Task<List<CategoryTotalDTO>> GetExpensesByCategory(int month, int year)
    {
        var sql = @"
            SELECT c.Name AS CategoryName, c.Color AS CategoryColor, SUM(t.Amount) AS Total
            FROM Transactions t
            INNER JOIN Categories c ON c.Id = t.CategoryId
            WHERE t.IsDeleted = 0 AND t.Type = 1
              AND MONTH(t.Date) = @month AND YEAR(t.Date) = @year
            GROUP BY c.Name, c.Color
            ORDER BY Total DESC";

        var result = await _session.Connection.QueryAsync<CategoryTotalDTO>(
            sql, new { month, year }, _session.Transaction);
        return result.ToList();
    }

    public async Task<List<MonthlyTotalDTO>> GetMonthlyTotals(int year)
    {
        var sql = @"
            SELECT m.Month,
                ISNULL(SUM(CASE WHEN t.Type = 0 THEN t.Amount END), 0) AS Income,
                ISNULL(SUM(CASE WHEN t.Type = 1 THEN t.Amount END), 0) AS Expenses
            FROM (VALUES (1),(2),(3),(4),(5),(6),(7),(8),(9),(10),(11),(12)) m(Month)
            LEFT JOIN Transactions t ON MONTH(t.Date) = m.Month
                AND YEAR(t.Date) = @year AND t.IsDeleted = 0
            GROUP BY m.Month ORDER BY m.Month";

        var result = await _session.Connection.QueryAsync<MonthlyTotalDTO>(
            sql, new { year }, _session.Transaction);
        return result.ToList();
    }
}
