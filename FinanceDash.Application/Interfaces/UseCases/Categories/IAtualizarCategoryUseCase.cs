using FinanceDash.Application.InputModels.Categories;

namespace FinanceDash.Application.Interfaces.UseCases.Categories;

public interface IAtualizarCategoryUseCase
{
    Task Execute(int id, CategoryInputModel inputModel);
}
