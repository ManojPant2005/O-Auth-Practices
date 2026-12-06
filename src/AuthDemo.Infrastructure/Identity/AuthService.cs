using AuthDemo.Application.Auth;
using AuthDemo.Application.Common;
using AuthDemo.Domain.Constants;
using Microsoft.AspNetCore.Identity;
using System.Security.Claims;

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


    public async Task<IReadOnlyList<ExternalProvider>> GetExternalProvidersAsync()
    {
        var schemes = await signInManager.GetExternalAuthenticationSchemesAsync();
        return schemes.Select(s => new ExternalProvider(s.Name, s.DisplayName ?? s.Name)).ToList();
    }

    public ExternalLoginChallenge CreateExternalLoginChallenge(string provider, string callbackUrl)
    {
        var properties = signInManager.ConfigureExternalAuthenticationProperties(provider, callbackUrl);
        return new ExternalLoginChallenge(provider, new Dictionary<string, string?>(properties.Items));
    }

    public async Task<ExternalLoginStatus> ExternalLoginAsync()
    {
        var info = await signInManager.GetExternalLoginInfoAsync();
        if (info is null)
            return ExternalLoginStatus.Failed;

        // Returning user: this Google account is already linked to a local user.
        var signIn = await signInManager.ExternalLoginSignInAsync(
            info.LoginProvider, info.ProviderKey, isPersistent: false, bypassTwoFactor: true);

        if (signIn.Succeeded) return ExternalLoginStatus.Succeeded;
        if (signIn.IsLockedOut) return ExternalLoginStatus.LockedOut;

        // First time with this Google account: we need an email to create a user.
        var email = info.Principal.FindFirstValue(ClaimTypes.Email);
        if (string.IsNullOrWhiteSpace(email))
            return ExternalLoginStatus.Failed;

        // A local account with this email exists but isn't linked to Google.
        // We deliberately don't merge automatically (see the note below).
        if (await userManager.FindByEmailAsync(email) is not null)
            return ExternalLoginStatus.EmailAlreadyRegistered;

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            DisplayName = info.Principal.FindFirstValue(ClaimTypes.Name)
        };

        var result = await userManager.CreateAsync(user);
        if (!result.Succeeded)
            return ExternalLoginStatus.Failed;

        // Role and link must exist before sign-in, because the cookie is built at sign-in.
        result = await userManager.AddToRoleAsync(user, Roles.User);
        if (result.Succeeded)
            result = await userManager.AddLoginAsync(user, info);

        if (!result.Succeeded)
        {
            await userManager.DeleteAsync(user);   // don't leave a half-created account behind
            return ExternalLoginStatus.Failed;
        }

        signIn = await signInManager.ExternalLoginSignInAsync(
            info.LoginProvider, info.ProviderKey, isPersistent: false, bypassTwoFactor: true);

        return signIn.Succeeded ? ExternalLoginStatus.Succeeded : ExternalLoginStatus.Failed;
    }
}