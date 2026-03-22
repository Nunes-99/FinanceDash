using FinanceDash.Core.Enums;
using FinanceDash.Core.Exceptions;

namespace FinanceDash.Application.InputModels.Transactions;

public class RecurringTransactionInputModel
{
    public string Description { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public TransactionType Type { get; set; }
    public int CategoryId { get; set; }
    public int DayOfMonth { get; set; } = 1;

    public void Validar()
    {
        if (string.IsNullOrWhiteSpace(Description))
            throw new DomainException("Descrição é obrigatória.");
        if (Amount <= 0)
            throw new DomainException("Valor deve ser maior que zero.");
        if (DayOfMonth < 1 || DayOfMonth > 28)
            throw new DomainException("Dia do mês deve ser entre 1 e 28.");
    }
}
