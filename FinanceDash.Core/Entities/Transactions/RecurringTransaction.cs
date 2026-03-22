using FinanceDash.Core.Enums;
using FinanceDash.Core.Exceptions;

namespace FinanceDash.Core.Entities.Transactions;

public class RecurringTransaction
{
    public int Id { get; private set; }
    public string Description { get; private set; } = string.Empty;
    public decimal Amount { get; private set; }
    public TransactionType Type { get; private set; }
    public int CategoryId { get; private set; }
    public Guid UserId { get; private set; }
    public int DayOfMonth { get; private set; }
    public bool IsActive { get; private set; } = true;
    public DateTime? LastGeneratedAt { get; private set; }
    public DateTime CreatedAt { get; private set; }

    private RecurringTransaction() { }

    public RecurringTransaction(string description, decimal amount, TransactionType type,
        int categoryId, Guid userId, int dayOfMonth)
    {
        Description = description;
        Amount = amount;
        Type = type;
        CategoryId = categoryId;
        UserId = userId;
        DayOfMonth = dayOfMonth;
        CreatedAt = DateTime.UtcNow;
        Validar();
    }

    public void SetProperties(string description, decimal amount, TransactionType type,
        int categoryId, int dayOfMonth)
    {
        Description = description;
        Amount = amount;
        Type = type;
        CategoryId = categoryId;
        DayOfMonth = dayOfMonth;
        Validar();
    }

    public void MarkGenerated() => LastGeneratedAt = DateTime.UtcNow;
    public void Deactivate() => IsActive = false;

    private void Validar()
    {
        if (string.IsNullOrWhiteSpace(Description) || Description.Length > 300)
            throw new DomainException("Descrição inválida (1-300 caracteres).");
        if (Amount <= 0)
            throw new DomainException("Valor deve ser maior que zero.");
        if (DayOfMonth < 1 || DayOfMonth > 28)
            throw new DomainException("Dia do mês deve ser entre 1 e 28.");
    }
}
