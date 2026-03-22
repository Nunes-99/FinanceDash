namespace FinanceDash.Application.ViewModels.Auth;

public class AuthResponseViewModel
{
    public string AccessToken { get; set; } = string.Empty;
    public string RefreshToken { get; set; } = string.Empty;
    public UserViewModel User { get; set; } = null!;
}
