using BCrypt.Net;
using FinanceDash.Application.InputModels.Auth;
using FinanceDash.Application.Interfaces.Services;
using FinanceDash.Application.Interfaces.UseCases.Auth;
using FinanceDash.Application.ViewModels.Auth;
using FinanceDash.Core.Entities.Users;
using FinanceDash.Core.Exceptions;
using FinanceDash.Core.Interfaces.Database;
using FinanceDash.Core.Interfaces.Database.Repositories.Users;

namespace FinanceDash.Application.UseCases.Auth;

public class RegisterUseCase : IRegisterUseCase
{
    private readonly IUserRepository _userRepository;
    private readonly IRefreshTokenRepository _refreshTokenRepository;
    private readonly ITokenService _tokenService;
    private readonly IUnitOfWork _unitOfWork;

    public RegisterUseCase(
        IUserRepository userRepository,
        IRefreshTokenRepository refreshTokenRepository,
        ITokenService tokenService,
        IUnitOfWork unitOfWork)
    {
        _userRepository = userRepository;
        _refreshTokenRepository = refreshTokenRepository;
        _tokenService = tokenService;
        _unitOfWork = unitOfWork;
    }

    public async Task<AuthResponseViewModel> Execute(RegisterInputModel inputModel)
    {
        inputModel.Validar();

        var existingUser = await _userRepository.GetByEmail(inputModel.Email);
        if (existingUser != null)
            throw new DomainException("Email já cadastrado.");

        var passwordHash = BCrypt.Net.BCrypt.HashPassword(inputModel.Password);
        var user = new User(inputModel.Name, inputModel.Email, passwordHash);

        _userRepository.Create(user);

        var accessToken = _tokenService.GenerateAccessToken(user);
        var refreshTokenValue = _tokenService.GenerateRefreshToken();

        var refreshToken = new RefreshToken(user.Id, refreshTokenValue, DateTime.UtcNow.AddDays(7));
        _refreshTokenRepository.Create(refreshToken);

        await _unitOfWork.SaveChangesAsync();

        return new AuthResponseViewModel
        {
            AccessToken = accessToken,
            RefreshToken = refreshTokenValue,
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
