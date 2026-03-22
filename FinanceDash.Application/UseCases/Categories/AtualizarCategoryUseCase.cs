using FinanceDash.Application.InputModels.Categories;
using FinanceDash.Application.Interfaces.UseCases.Categories;
using FinanceDash.Core.Exceptions;
using FinanceDash.Core.Interfaces.Database;
using FinanceDash.Core.Interfaces.Database.Repositories.Categories;

namespace FinanceDash.Application.UseCases.Categories;

public class AtualizarCategoryUseCase : IAtualizarCategoryUseCase
{
    private readonly ICategoryRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public AtualizarCategoryUseCase(ICategoryRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task Execute(int id, CategoryInputModel inputModel)
    {
        inputModel.Validar();

        var category = await _repository.GetById(id)
            ?? throw new NotFoundException("Categoria não encontrada.");

        category.SetProperties(inputModel.Name, inputModel.Color, inputModel.Icon);

        _repository.Update(category);
        await _unitOfWork.SaveChangesAsync();
    }
}
