using System.Security.Claims;
using AuthDemo.Domain.Constants;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;

namespace AuthDemo.Infrastructure.Identity;

public class AppClaimsPrincipalFactory(
    UserManager<ApplicationUser> userManager,
    RoleManager<IdentityRole> roleManager,
    IOptions<IdentityOptions> options)
    : UserClaimsPrincipalFactory<ApplicationUser, IdentityRole>(userManager, roleManager, options)
{
    protected override async Task<ClaimsIdentity> GenerateClaimsAsync(ApplicationUser user)
    {
        var identity = await base.GenerateClaimsAsync(user);

        var name = user.DisplayName ?? user.Email ?? user.UserName ?? string.Empty;
        identity.AddClaim(new Claim(AppClaimTypes.DisplayName, name));

        return identity;
    }
}