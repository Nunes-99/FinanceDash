using FinanceDash.Core.Enums;
using FinanceDash.Core.Exceptions;

namespace FinanceDash.Application.InputModels.Transactions;

public class TransactionInputModel
{
    public DateTime Date { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public TransactionType Type { get; set; }
    public int CategoryId { get; set; }

    public void Validar()
    {
        if (string.IsNullOrWhiteSpace(Description))
            throw new DomainException("Descrição é obrigatória.");
        if (Amount <= 0)
            throw new DomainException("Valor deve ser maior que zero.");
    }
}
