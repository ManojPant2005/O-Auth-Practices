using AuthDemo.Application.Auth;
using AuthDemo.Web.ViewModels.Account;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;

namespace AuthDemo.Web.Controllers;

public class AccountController(IAuthService authService) : Controller
{
    // ---------- Email and password ----------

    [HttpGet]
    public async Task<IActionResult> Login(string? returnUrl = null)
        => View(await WithProvidersAsync(new LoginViewModel { ReturnUrl = returnUrl }));

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Login(LoginViewModel model)
    {
        if (!ModelState.IsValid)
            return View(await WithProvidersAsync(model));

        var status = await authService.LoginAsync(new LoginRequest(model.Email, model.Password));

        if (status == LoginStatus.Succeeded)
            return RedirectToLocal(model.ReturnUrl);

        ModelState.AddModelError(string.Empty, status == LoginStatus.LockedOut
            ? "Too many failed attempts. Please try again in a few minutes."
            : "Invalid email or password.");

        return View(await WithProvidersAsync(model));
    }

    [HttpGet]
    public IActionResult Register() => View(new RegisterViewModel());

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Register(RegisterViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var result = await authService.RegisterAsync(
            new RegisterRequest(model.Email, model.Password, model.DisplayName));

        if (result.Succeeded)
            return RedirectToAction("Index", "Dashboard");

        foreach (var error in result.Errors)
            ModelState.AddModelError(string.Empty, error);

        return View(model);
    }

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await authService.LogoutAsync();
        return RedirectToAction("Index", "Home");
    }

    [HttpGet]
    public IActionResult AccessDenied() => View();

    // ---------- External login (Google) ----------

    [HttpPost, ValidateAntiForgeryToken]
    public async Task<IActionResult> ExternalLogin(string provider, string? returnUrl = null)
    {
        // Only allow providers that are actually registered.
        var providers = await authService.GetExternalProvidersAsync();
        if (providers.All(p => p.Name != provider))
            return BadRequest("Unknown sign-in provider.");

        var callbackUrl = Url.Action(nameof(ExternalLoginCallback), "Account", new { returnUrl });
        var challenge = authService.CreateExternalLoginChallenge(provider, callbackUrl!);

        var properties = new AuthenticationProperties(
            challenge.Items.ToDictionary(i => i.Key, i => i.Value));

        // Sends the browser to Google.
        return Challenge(properties, challenge.Provider);
    }

    [HttpGet]
    public async Task<IActionResult> ExternalLoginCallback(string? returnUrl = null)
    {
        var status = await authService.ExternalLoginAsync();

        return status switch
        {
            ExternalLoginStatus.Succeeded => RedirectToLocal(returnUrl),
            ExternalLoginStatus.LockedOut => LoginWithError(
                "This account is temporarily locked. Please try again later."),
            ExternalLoginStatus.EmailAlreadyRegistered => LoginWithError(
                "An account with this email already exists. Please sign in with your password."),
            _ => LoginWithError("We couldn't complete the Google sign-in. Please try again.")
        };
    }

    [HttpGet]
    public IActionResult ExternalLoginFailed()
        => LoginWithError("Google sign-in was cancelled or failed. Please try again.");

    // ---------- Helpers ----------

    private async Task<LoginViewModel> WithProvidersAsync(LoginViewModel model)
    {
        model.ExternalProviders = await authService.GetExternalProvidersAsync();
        return model;
    }

    private IActionResult LoginWithError(string message)
    {
        TempData["LoginError"] = message;
        return RedirectToAction(nameof(Login));
    }

    private IActionResult RedirectToLocal(string? returnUrl)
        => !string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl)
            ? LocalRedirect(returnUrl)
            : RedirectToAction("Index", "Dashboard");
}