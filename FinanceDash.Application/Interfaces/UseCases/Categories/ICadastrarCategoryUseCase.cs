using FinanceDash.Application.InputModels.Categories;

namespace FinanceDash.Application.Interfaces.UseCases.Categories;

public interface ICadastrarCategoryUseCase
{
    Task<int> Execute(CategoryInputModel inputModel);
}
