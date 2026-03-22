using FinanceDash.Application.InputModels.Transactions;

namespace FinanceDash.Application.Interfaces.UseCases.Transactions;

public interface ICadastrarRecurringUseCase
{
    Task<int> Execute(Guid userId, RecurringTransactionInputModel inputModel);
}
