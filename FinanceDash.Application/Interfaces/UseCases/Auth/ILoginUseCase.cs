using FinanceDash.Application.InputModels.Auth;
using FinanceDash.Application.ViewModels.Auth;

namespace FinanceDash.Application.Interfaces.UseCases.Auth;

public interface ILoginUseCase
{
    Task<AuthResponseViewModel> Execute(LoginInputModel inputModel);
}
