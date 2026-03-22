using FinanceDash.Application.Interfaces.UseCases.Auth;
using FinanceDash.Core.Interfaces.Database;
using FinanceDash.Core.Interfaces.Database.Repositories.Users;

namespace FinanceDash.Application.UseCases.Auth;

public class LogoutUseCase : ILogoutUseCase
{
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IUnitOfWork _unitOfWork;

    public LogoutUseCase(IRefreshTokenRepository refreshTokenRepository, IUnitOfWork unitOfWork)
    {
        _refreshTokenRepository = refreshTokenRepository;
        _unitOfWork = unitOfWork;
    }

    public async Task Execute(string refreshToken)
    {
        var storedToken = await _refreshTokenRepository.GetByToken(refreshToken);
        if (storedToken != null && storedToken.IsValid)
        {
            storedToken.Revoke();
            _refreshTokenRepository.Update(storedToken);
            await _unitOfWork.SaveChangesAsync();
        }
    }
}
