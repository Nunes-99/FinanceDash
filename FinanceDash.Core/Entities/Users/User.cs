using System.Security.Cryptography;
using FinanceDash.Core.Exceptions;

namespace FinanceDash.Core.Entities.Users;

public class User
{
    public Guid Id { get; private set; }
    public string Name { get; private set; } = string.Empty;
    public string Email { get; private set; } = string.Empty;
    public string PasswordHash { get; private set; } = string.Empty;
    public bool IsActive { get; private set; } = true;
    public DateTime? LastLoginAt { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public string? PasswordResetToken { get; private set; }
    public DateTime? PasswordResetTokenExpiresAt { get; private set; }

    private User() { }

    public User(string name, string email, string passwordHash)
    {
        Id = Guid.NewGuid();
        Name = name;
        Email = email;
        PasswordHash = passwordHash;
        IsActive = true;
        CreatedAt = DateTime.UtcNow;
        Validar();
    }

    public void UpdateLastLogin()
    {
        LastLoginAt = DateTime.UtcNow;
    }

    public string GeneratePasswordResetToken()
    {
        PasswordResetToken = Convert.ToBase64String(RandomNumberGenerator.GetBytes(32));
        PasswordResetTokenExpiresAt = DateTime.UtcNow.AddHours(1);
        return PasswordResetToken;
    }

    public bool ValidatePasswordResetToken(string token)
    {
        return PasswordResetToken == token
            && PasswordResetTokenExpiresAt.HasValue
            && PasswordResetTokenExpiresAt.Value > DateTime.UtcNow;
    }

    public void ResetPassword(string newPasswordHash)
    {
        PasswordHash = newPasswordHash;
        PasswordResetToken = null;
        PasswordResetTokenExpiresAt = null;
    }

    private void Validar()
    {
        if (string.IsNullOrWhiteSpace(Name) || Name.Length > 200)
            throw new DomainException("Nome inválido (1-200 caracteres).");
        if (string.IsNullOrWhiteSpace(Email) || Email.Length > 300)
            throw new DomainException("Email inválido.");
    }
}
