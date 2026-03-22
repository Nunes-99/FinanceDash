using Microsoft.EntityFrameworkCore;
using FinanceDash.Core.Entities.Users;
using FinanceDash.Core.Interfaces.Database.Repositories.Users;
using FinanceDash.Infrastructure.Database.Context;

namespace FinanceDash.Infrastructure.Database.Repositories.Users;

public class RefreshTokenRepository : IRefreshTokenRepository
{
    private readonly AppDbContext _context;

    public RefreshTokenRepository(AppDbContext context)
    {
        _context = context;
    }

    public async Task<RefreshToken?> GetByToken(string token)
        => await _context.RefreshTokens.FirstOrDefaultAsync(rt => rt.Token == token);

    public void Create(RefreshToken refreshToken)
        => _context.RefreshTokens.Add(refreshToken);

    public void Update(RefreshToken refreshToken)
        => _context.RefreshTokens.Update(refreshToken);

    public async Task DeleteExpiredAndRevokedAsync()
    {
        var tokens = await _context.RefreshTokens
            .Where(rt => rt.IsRevoked || rt.ExpiresAt <= DateTime.UtcNow)
            .ToListAsync();

        _context.RefreshTokens.RemoveRange(tokens);
    }
}
