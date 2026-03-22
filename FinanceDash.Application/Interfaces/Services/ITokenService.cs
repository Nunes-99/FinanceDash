using FinanceDash.Core.Entities.Users;

namespace FinanceDash.Application.Interfaces.Services;

public interface ITokenService
{
    string GenerateAccessToken(User user);
    string GenerateRefreshToken();
}
