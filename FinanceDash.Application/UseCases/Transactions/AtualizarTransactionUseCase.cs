using FinanceDash.Application.InputModels.Transactions;
using FinanceDash.Application.Interfaces.UseCases.Transactions;
using FinanceDash.Core.Exceptions;
using FinanceDash.Core.Interfaces.Database;
using FinanceDash.Core.Interfaces.Database.Operations.Categories;
using FinanceDash.Core.Interfaces.Database.Repositories.Transactions;

namespace FinanceDash.Application.UseCases.Transactions;

public class AtualizarTransactionUseCase : IAtualizarTransactionUseCase
{
    private readonly ITransactionRepository _repository;
    private readonly ICategoryOperation _categoryOperation;
    private readonly IUnitOfWork _unitOfWork;

    public AtualizarTransactionUseCase(
        ITransactionRepository repository,
        ICategoryOperation categoryOperation,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _categoryOperation = categoryOperation;
        _unitOfWork = unitOfWork;
    }

    public async Task Execute(Guid userId, int id, TransactionInputModel inputModel)
    {
        inputModel.Validar();

        var transaction = await _repository.GetById(id)
            ?? throw new NotFoundException("Transação não encontrada.");

        if (transaction.UserId != userId)
            throw new DomainException("Acesso negado.");

        if (!await _categoryOperation.Exists(inputModel.CategoryId))
            throw new NotFoundException("Categoria não encontrada.");

        transaction.SetProperties(
            inputModel.Date, inputModel.Description,
            inputModel.Amount, inputModel.Type, inputModel.CategoryId);

        _repository.Update(transaction);
        await _unitOfWork.SaveChangesAsync();
    }
}
