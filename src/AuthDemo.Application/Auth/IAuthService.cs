using AuthDemo.Application.Common;

namespace AuthDemo.Application.Auth;

public interface IAuthService
{
    Task<Result> RegisterAsync(RegisterRequest request);
    Task<LoginStatus> LoginAsync(LoginRequest request);
    Task LogoutAsync();
}