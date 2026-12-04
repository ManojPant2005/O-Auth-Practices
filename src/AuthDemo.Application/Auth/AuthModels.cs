namespace AuthDemo.Application.Auth;

public record RegisterRequest(string Email, string Password, string? DisplayName);

public record LoginRequest(string Email, string Password);

public enum LoginStatus
{
    Succeeded,
    InvalidCredentials,
    LockedOut
}