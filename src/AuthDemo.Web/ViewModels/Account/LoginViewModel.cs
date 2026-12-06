using AuthDemo.Application.Auth;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using System.ComponentModel.DataAnnotations;

namespace AuthDemo.Web.ViewModels.Account;

public class LoginViewModel
{
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;

    [Required, DataType(DataType.Password)]
    public string Password { get; set; } = string.Empty;

    public string? ReturnUrl { get; set; }

    [BindNever]
    public IReadOnlyList<ExternalProvider> ExternalProviders { get; set; } = [];
}

