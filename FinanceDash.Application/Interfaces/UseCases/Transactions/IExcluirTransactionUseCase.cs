namespace FinanceDash.Application.Interfaces.UseCases.Transactions;

public interface IExcluirTransactionUseCase
{
    Task Execute(Guid userId, int id);
}
