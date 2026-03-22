using FinanceDash.Core.Entities.Transactions;

namespace FinanceDash.Application.Interfaces.UseCases.Transactions;

public interface IConsultarRecurringUseCase
{
    Task<List<RecurringTransaction>> Execute(Guid userId);
}
