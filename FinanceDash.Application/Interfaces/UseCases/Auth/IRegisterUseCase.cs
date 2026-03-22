using FinanceDash.Application.InputModels.Auth;
using FinanceDash.Application.ViewModels.Auth;

namespace FinanceDash.Application.Interfaces.UseCases.Auth;

public interface IRegisterUseCase
{
    Task<AuthResponseViewModel> Execute(RegisterInputModel inputModel);
}
