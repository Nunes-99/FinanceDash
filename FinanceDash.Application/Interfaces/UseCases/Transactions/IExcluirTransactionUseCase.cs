namespace FinanceDash.Application.Interfaces.UseCases.Transactions;

public interface IExcluirTransactionUseCase
{
    Task Execute(int id);
}
