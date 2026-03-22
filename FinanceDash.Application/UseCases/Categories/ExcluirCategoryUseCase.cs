using FinanceDash.Application.Interfaces.UseCases.Categories;
using FinanceDash.Core.Exceptions;
using FinanceDash.Core.Interfaces.Database;
using FinanceDash.Core.Interfaces.Database.Repositories.Categories;

namespace FinanceDash.Application.UseCases.Categories;

public class ExcluirCategoryUseCase : IExcluirCategoryUseCase
{
    private readonly ICategoryRepository _repository;
    private readonly IUnitOfWork _unitOfWork;

    public ExcluirCategoryUseCase(ICategoryRepository repository, IUnitOfWork unitOfWork)
    {
        _repository = repository;
        _unitOfWork = unitOfWork;
    }

    public async Task Execute(int id)
    {
        var category = await _repository.GetById(id)
            ?? throw new NotFoundException("Categoria não encontrada.");

        _repository.Delete(category);
        await _unitOfWork.SaveChangesAsync();
    }
}
