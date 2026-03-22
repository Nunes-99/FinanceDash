using FinanceDash.Application.InputModels.Auth;
using FinanceDash.Application.Interfaces.Services;
using FinanceDash.Application.Interfaces.UseCases.Auth;
using FinanceDash.Application.ViewModels.Auth;
using FinanceDash.Core.Entities.Users;
using FinanceDash.Core.Exceptions;
using FinanceDash.Core.Interfaces.Database;
using FinanceDash.Core.Interfaces.Database.Repositories.Users;

namespace FinanceDash.Application.UseCases.Auth;

public class RefreshTokenUseCase : IRefreshTokenUseCase
{
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly IUserRepository _userRepository;
    private readonly ITokenService _tokenService;
    private readonly IUnitOfWork _unitOfWork;

    public RefreshTokenUseCase(
        IRefreshTokenRepository refreshTokenRepository,
        IUserRepository userRepository,
        ITokenService tokenService,
        IUnitOfWork unitOfWork)
    {
        _refreshTokenRepository = refreshTokenRepository;
        _userRepository = userRepository;
        _tokenService = tokenService;
        _unitOfWork = unitOfWork;
    }

    public async Task<AuthResponseViewModel> Execute(RefreshInputModel inputModel)
    {
        var storedToken = await _refreshTokenRepository.GetByToken(inputModel.RefreshToken)
            ?? throw new DomainException("Token inválido.");

        if (!storedToken.IsValid)
            throw new DomainException("Token expirado ou revogado.");

        var user = await _userRepository.GetById(storedToken.UserId)
            ?? throw new DomainException("Usuário não encontrado.");

        storedToken.Revoke();
        _refreshTokenRepository.Update(storedToken);

        var accessToken = _tokenService.GenerateAccessToken(user);
        var newRefreshTokenValue = _tokenService.GenerateRefreshToken();

        var newRefreshToken = new RefreshToken(user.Id, newRefreshTokenValue, DateTime.UtcNow.AddDays(7));
        _refreshTokenRepository.Create(newRefreshToken);

        await _unitOfWork.SaveChangesAsync();

        return new AuthResponseViewModel
        {
            AccessToken = accessToken,
            RefreshToken = newRefreshTokenValue,
            User = new UserViewModel
            {
                Id = user.Id,
                Name = user.Name,
                Email = user.Email,
                IsActive = user.IsActive
            }
        };
    }
}
