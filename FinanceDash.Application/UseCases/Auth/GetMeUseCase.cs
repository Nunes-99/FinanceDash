using FinanceDash.Application.Interfaces.UseCases.Auth;
using FinanceDash.Application.ViewModels.Auth;
using FinanceDash.Core.Exceptions;
using FinanceDash.Core.Interfaces.Database.Repositories.Users;

namespace FinanceDash.Application.UseCases.Auth;

public class GetMeUseCase : IGetMeUseCase
{
    private readonly IUserRepository _userRepository;

    public GetMeUseCase(IUserRepository userRepository)
    {
        _userRepository = userRepository;
    }

    public async Task<UserViewModel> Execute(Guid userId)
    {
        var user = await _userRepository.GetById(userId)
            ?? throw new NotFoundException("Usuário não encontrado.");

        return new UserViewModel
        {
            Id = user.Id,
            Name = user.Name,
            Email = user.Email,
            IsActive = user.IsActive
        };
    }
}
