using FinanceDash.Core.Exceptions;

namespace FinanceDash.Application.InputModels.Budgets;

public class BudgetInputModel
{
    public int CategoryId { get; set; }
    public decimal MonthlyLimit { get; set; }
    public int Month { get; set; }
    public int Year { get; set; }

    public void Validar()
    {
        if (MonthlyLimit <= 0)
            throw new DomainException("Limite deve ser maior que zero.");
        if (Month < 1 || Month > 12)
            throw new DomainException("Mês inválido.");
    }
}
