namespace AuthDemo.Application.Auth;

public record RegisterRequest(string Email, string Password, string? DisplayName);

public record LoginRequest(string Email, string Password);

public enum LoginStatus
{
    Succeeded,
    InvalidCredentials,
    LockedOut
}

public record ExternalProvider(string Name, string DisplayName);

public record ExternalLoginChallenge(string Provider, IReadOnlyDictionary<string, string?> Items);

public enum ExternalLoginStatus
{
    Succeeded,
    LockedOut,
    EmailAlreadyRegistered,
    Failed
}