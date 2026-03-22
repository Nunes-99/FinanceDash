using FinanceDash.Core.Enums;
using FinanceDash.Core.Exceptions;

namespace FinanceDash.Core.Entities.Transactions;

public class Transaction
{
    public int Id { get; private set; }
    public DateTime Date { get; private set; }
    public string Description { get; private set; } = string.Empty;
    public decimal Amount { get; private set; }
    public TransactionType Type { get; private set; }
    public int CategoryId { get; private set; }
    public Guid UserId { get; private set; }
    public bool IsDeleted { get; private set; } = false;

    private Transaction() { }

    public Transaction(DateTime date, string description, decimal amount,
        TransactionType type, int categoryId, Guid userId)
    {
        Date = date;
        Description = description;
        Amount = amount;
        Type = type;
        CategoryId = categoryId;
        UserId = userId;
        Validar();
    }

    public void SetProperties(DateTime date, string description, decimal amount,
        TransactionType type, int categoryId)
    {
        Date = date;
        Description = description;
        Amount = amount;
        Type = type;
        CategoryId = categoryId;
        Validar();
    }

    public void SoftDelete() => IsDeleted = true;

    private void Validar()
    {
        if (string.IsNullOrWhiteSpace(Description) || Description.Length > 300)
            throw new DomainException("Descrição inválida (1-300 caracteres).");
        if (Amount <= 0)
            throw new DomainException("Valor deve ser maior que zero.");
    }
}
