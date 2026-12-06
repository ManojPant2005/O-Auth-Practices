namespace AuthDemo.Web.ViewModels.Dashboard;

public record ClaimRow(string Type, string Value);

public class DashboardViewModel
{
    public string DisplayName { get; init; } = string.Empty;
    public string Email { get; init; } = string.Empty;
    public IReadOnlyList<string> Roles { get; init; } = [];
    public IReadOnlyList<ClaimRow> Claims { get; init; } = [];
}