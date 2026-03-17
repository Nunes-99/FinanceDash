using FinanceDash.Application.ViewModels.Categories;

namespace FinanceDash.Application.Interfaces.UseCases.Categories;

public interface IConsultarListaCategoriesUseCase
{
    Task<List<CategoryViewModel>> Execute();
}
