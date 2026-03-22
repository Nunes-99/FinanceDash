using FinanceDash.Core.Entities.Users;

namespace FinanceDash.Core.Interfaces.Database.Repositories.Users;

public interface IRefreshTokenRepository
{
    Task<RefreshToken?> GetByToken(string token);
    void Create(RefreshToken refreshToken);
    void Update(RefreshToken refreshToken);
    Task DeleteExpiredAndRevokedAsync();
}
