using FinanceDash.Application.InputModels.Budgets;
using FinanceDash.Application.Interfaces.UseCases.Budgets;
using FinanceDash.Core.Entities.Budgets;
using FinanceDash.Core.Interfaces.Database;
using FinanceDash.Core.Interfaces.Database.Repositories.Budgets;

namespace FinanceDash.Application.UseCases.Budgets;

public class SalvarBudgetUseCase : ISalvarBudgetUseCase
{
    private readonly IBudgetRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public SalvarBudgetUseCase(IBudgetRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task Execute(Guid userId, BudgetInputModel inputModel)
    {
        inputModel.Validar();

        var existing = await _repository.GetByUserCategoryMonth(
            userId, inputModel.CategoryId, inputModel.Month, inputModel.Year);

        if (existing != null)
        {
            existing.SetLimit(inputModel.MonthlyLimit);
            _repository.Update(existing);
        }
        else
        {
            var budget = new Budget(inputModel.CategoryId, userId, inputModel.MonthlyLimit,
                inputModel.Month, inputModel.Year);
            _repository.Create(budget);
        }

        await _unitOfWork.SaveChangesAsync();
    }
}
