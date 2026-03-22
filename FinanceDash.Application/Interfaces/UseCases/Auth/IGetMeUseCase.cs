using FinanceDash.Application.ViewModels.Auth;

namespace FinanceDash.Application.Interfaces.UseCases.Auth;

public interface IGetMeUseCase
{
    Task<UserViewModel> Execute(Guid userId);
}
