using FinanceDash.Application.InputModels.Auth;
using FinanceDash.Application.ViewModels.Auth;

namespace FinanceDash.Application.Interfaces.UseCases.Auth;

public interface IRefreshTokenUseCase
{
    Task<AuthResponseViewModel> Execute(RefreshInputModel inputModel);
}
