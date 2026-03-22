using FinanceDash.Core.Exceptions;

namespace FinanceDash.Core.Entities.Budgets;

public class Budget
{
    public int Id { get; private set; }
    public int CategoryId { get; private set; }
    public Guid UserId { get; private set; }
    public decimal MonthlyLimit { get; private set; }
    public int Month { get; private set; }
    public int Year { get; private set; }

    private Budget() { }

    public Budget(int categoryId, Guid userId, decimal monthlyLimit, int month, int year)
    {
        CategoryId = categoryId;
        UserId = userId;
        MonthlyLimit = monthlyLimit;
        Month = month;
        Year = year;
        Validar();
    }

    public void SetLimit(decimal monthlyLimit)
    {
        MonthlyLimit = monthlyLimit;
        Validar();
    }

    private void Validar()
    {
        if (MonthlyLimit <= 0)
            throw new DomainException("Limite deve ser maior que zero.");
        if (Month < 1 || Month > 12)
            throw new DomainException("Mês inválido.");
    }
}
