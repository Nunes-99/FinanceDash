using FinanceDash.Application.InputModels.Transactions;
using FinanceDash.Application.Interfaces.UseCases.Transactions;
using FinanceDash.Core.Entities.Transactions;
using FinanceDash.Core.Exceptions;
using FinanceDash.Core.Interfaces.Database;
using FinanceDash.Core.Interfaces.Database.Operations.Categories;
using FinanceDash.Core.Interfaces.Database.Repositories.Transactions;

namespace FinanceDash.Application.UseCases.Transactions;

public class CadastrarTransactionUseCase : ICadastrarTransactionUseCase
{
    private readonly ITransactionRepository _repository;
    private readonly ICategoryOperation _categoryOperation;
    private readonly IUnitOfWork _unitOfWork;

    public CadastrarTransactionUseCase(
        ITransactionRepository repository,
        ICategoryOperation categoryOperation,
        IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _categoryOperation = categoryOperation;
        _unitOfWork = unitOfWork;
    }

    public async Task<int> Execute(Guid userId, TransactionInputModel inputModel)
    {
        inputModel.Validar();

        if (!await _categoryOperation.Exists(inputModel.CategoryId))
            throw new NotFoundException("Categoria não encontrada.");

        var transaction = new Transaction(
            inputModel.Date, inputModel.Description,
            inputModel.Amount, inputModel.Type, inputModel.CategoryId, userId);

        _repository.Create(transaction);
        await _unitOfWork.SaveChangesAsync();

        return transaction.Id;
    }
}
