using AuthDemo.Application.Common;

namespace AuthDemo.Application.Auth;

public interface IAuthService
{
    Task<Result> RegisterAsync(RegisterRequest request);
    Task<LoginStatus> LoginAsync(LoginRequest request);
    Task LogoutAsync();

    Task<IReadOnlyList<ExternalProvider>> GetExternalProvidersAsync();
    ExternalLoginChallenge CreateExternalLoginChallenge(string provider, string callbackUrl);
    Task<ExternalLoginStatus> ExternalLoginAsync();
}