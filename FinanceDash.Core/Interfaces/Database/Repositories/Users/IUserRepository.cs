using FinanceDash.Core.Entities.Users;

namespace FinanceDash.Core.Interfaces.Database.Repositories.Users;

public interface IUserRepository
{
    Task<User?> GetById(Guid id);
    Task<User?> GetByEmail(string email);
    Task<User?> GetByPasswordResetToken(string token);
    void Create(User user);
    void Update(User user);
}
