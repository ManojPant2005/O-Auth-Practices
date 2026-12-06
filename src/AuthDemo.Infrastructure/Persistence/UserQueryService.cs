using AuthDemo.Application.Users;
using Microsoft.EntityFrameworkCore;

namespace AuthDemo.Infrastructure.Persistence;

public class UserQueryService(AppDbContext db) : IUserQueryService
{
    public async Task<IReadOnlyList<UserSummary>> GetUsersAsync()
    {
        var users = await db.Users
            .AsNoTracking()
            .OrderBy(u => u.CreatedAtUtc)
            .ToListAsync();

        var userRoles = await (
            from ur in db.UserRoles
            join r in db.Roles on ur.RoleId equals r.Id
            select new { ur.UserId, r.Name })
            .ToListAsync();

        var rolesByUser = userRoles.ToLookup(x => x.UserId, x => x.Name);

        return users
            .Select(u => new UserSummary(
                u.Email ?? string.Empty,
                u.DisplayName ?? u.Email ?? string.Empty,
                rolesByUser[u.Id].OfType<string>().OrderBy(r => r).ToList(),
                u.CreatedAtUtc))
            .ToList();
    }
}