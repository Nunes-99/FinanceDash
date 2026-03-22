using FinanceDash.Application.InputModels.Transactions;
using FinanceDash.Application.Interfaces.UseCases.Transactions;
using FinanceDash.Core.Entities.Transactions;
using FinanceDash.Core.Interfaces.Database;
using FinanceDash.Core.Interfaces.Database.Repositories.Transactions;

namespace FinanceDash.Application.UseCases.Transactions;

public class CadastrarRecurringUseCase : ICadastrarRecurringUseCase
{
    private readonly IRecurringTransactionRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CadastrarRecurringUseCase(IRecurringTransactionRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<int> Execute(Guid userId, RecurringTransactionInputModel inputModel)
    {
        inputModel.Validar();
        var recurring = new RecurringTransaction(
            inputModel.Description, inputModel.Amount, inputModel.Type,
            inputModel.CategoryId, userId, inputModel.DayOfMonth);
        _repository.Create(recurring);
        await _unitOfWork.SaveChangesAsync();
        return recurring.Id;
    }
}
