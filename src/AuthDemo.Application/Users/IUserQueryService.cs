namespace AuthDemo.Application.Users;

public record UserSummary(
    string Email,
    string DisplayName,
    IReadOnlyList<string> Roles,
    DateTime CreatedAtUtc);

public interface IUserQueryService
{
    Task<IReadOnlyList<UserSummary>> GetUsersAsync();
}