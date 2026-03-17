using FinanceDash.Application.Interfaces.UseCases.Categories;
using FinanceDash.Application.ViewModels.Categories;
using FinanceDash.Core.Interfaces.Database.Operations.Categories;

namespace FinanceDash.Application.UseCases.Categories;

public class ConsultarListaCategoriesUseCase : IConsultarListaCategoriesUseCase
{
    private readonly ICategoryOperation _operation;

    public ConsultarListaCategoriesUseCase(ICategoryOperation operation)
    {
        _operation = operation;
    }

    public async Task<List<CategoryViewModel>> Execute()
    {
        var categories = await _operation.GetAll();

        return categories.Select(c => new CategoryViewModel
        {
            Id = c.Id,
            Name = c.Name,
            Color = c.Color,
            Icon = c.Icon
        }).ToList();
    }
}
