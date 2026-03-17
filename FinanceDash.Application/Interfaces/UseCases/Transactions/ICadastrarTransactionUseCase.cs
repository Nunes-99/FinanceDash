using FinanceDash.Application.InputModels.Transactions;

namespace FinanceDash.Application.Interfaces.UseCases.Transactions;

public interface ICadastrarTransactionUseCase
{
    Task<int> Execute(TransactionInputModel inputModel);
}
