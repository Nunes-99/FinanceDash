namespace FinanceDash.Application.Interfaces.UseCases.Auth;

public interface ILogoutUseCase
{
    Task Execute(string refreshToken);
}
