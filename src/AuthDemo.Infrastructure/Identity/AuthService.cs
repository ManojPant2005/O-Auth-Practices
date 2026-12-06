using AuthDemo.Application.Auth;
using AuthDemo.Application.Common;
using AuthDemo.Domain.Constants;
using Microsoft.AspNetCore.Identity;

namespace AuthDemo.Infrastructure.Identity;

public class AuthService(
    UserManager<ApplicationUser> userManager,
    SignInManager<ApplicationUser> signInManager) : IAuthService
{
    public async Task<Result> RegisterAsync(RegisterRequest request)
    {
        var user = new ApplicationUser
        {
            UserName = request.Email,
            Email = request.Email,
            DisplayName = request.DisplayName
        };

        var created = await userManager.CreateAsync(user, request.Password);
        if (!created.Succeeded)
            return Result.Failure(created.Errors.Select(e => e.Description));

        var roleResult = await userManager.AddToRoleAsync(user, Roles.User);
        if (!roleResult.Succeeded)
            return Result.Failure(roleResult.Errors.Select(e => e.Description));

        await signInManager.SignInAsync(user, isPersistent: false);
        return Result.Success();
    }

    public async Task<LoginStatus> LoginAsync(LoginRequest request)
    {
        var user = await userManager.FindByEmailAsync(request.Email);
        if (user is null)
            return LoginStatus.InvalidCredentials;

        var result = await signInManager.PasswordSignInAsync(
            user, request.Password, isPersistent: false, lockoutOnFailure: true);

        if (result.Succeeded) return LoginStatus.Succeeded;
        if (result.IsLockedOut) return LoginStatus.LockedOut;
        return LoginStatus.InvalidCredentials;
    }

    public Task LogoutAsync() => signInManager.SignOutAsync();
}