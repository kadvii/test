using QiSalfa.DTOs.Auth;

namespace QiSalfa.Services.Interfaces;

public interface IAuthService
{
    Task<AuthResponse?> LoginAsync(LoginRequest request, string requiredRole);
    Task<(AuthResponse? Response, string[] Errors)> RegisterAsync(RegisterRequest request);
}
