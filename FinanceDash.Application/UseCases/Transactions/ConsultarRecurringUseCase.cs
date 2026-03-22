using FinanceDash.Application.Interfaces.UseCases.Transactions;
using FinanceDash.Core.Entities.Transactions;
using FinanceDash.Core.Interfaces.Database.Repositories.Transactions;

namespace FinanceDash.Application.UseCases.Transactions;

public class ConsultarRecurringUseCase : IConsultarRecurringUseCase
{
    private readonly IRecurringTransactionRepository _repository;
    public ConsultarRecurringUseCase(IRecurringTransactionRepository repository) => _repository = repository;

    public async Task<List<RecurringTransaction>> Execute(Guid userId) =>
        await _repository.GetActiveByUser(userId);
}
