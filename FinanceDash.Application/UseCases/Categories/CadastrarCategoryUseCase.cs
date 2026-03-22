using FinanceDash.Application.InputModels.Categories;
using FinanceDash.Application.Interfaces.UseCases.Categories;
using FinanceDash.Core.Entities.Categories;
using FinanceDash.Core.Interfaces.Database;
using FinanceDash.Core.Interfaces.Database.Repositories.Categories;

namespace FinanceDash.Application.UseCases.Categories;

public class CadastrarCategoryUseCase : ICadastrarCategoryUseCase
{
    private readonly ICategoryRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public CadastrarCategoryUseCase(ICategoryRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task<int> Execute(CategoryInputModel inputModel)
    {
        inputModel.Validar();

        var category = new Category(inputModel.Name, inputModel.Color, inputModel.Icon);

        _repository.Create(category);
        await _unitOfWork.SaveChangesAsync();

        return category.Id;
    }
}
