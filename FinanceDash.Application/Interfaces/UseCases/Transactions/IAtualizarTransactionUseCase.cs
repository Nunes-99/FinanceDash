using FinanceDash.Application.InputModels.Transactions;

namespace FinanceDash.Application.Interfaces.UseCases.Transactions;

public interface IAtualizarTransactionUseCase
{
    Task Execute(Guid userId, int id, TransactionInputModel inputModel);
}
