using FinanceDash.Application.Interfaces.UseCases.Transactions;
using FinanceDash.Core.Exceptions;
using FinanceDash.Core.Interfaces.Database;
using FinanceDash.Core.Interfaces.Database.Repositories.Transactions;

namespace FinanceDash.Application.UseCases.Transactions;

public class ExcluirTransactionUseCase : IExcluirTransactionUseCase
{
    private readonly ITransactionRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public ExcluirTransactionUseCase(ITransactionRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task Execute(Guid userId, int id)
    {
        var transaction = await _repository.GetById(id)
            ?? throw new NotFoundException("Transação não encontrada.");

        if (transaction.UserId != userId)
            throw new DomainException("Acesso negado.");

        transaction.SoftDelete();
        _repository.Update(transaction);
        await _unitOfWork.SaveChangesAsync();
    }
}
