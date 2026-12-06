using System.Security.Claims;
using AuthDemo.Domain.Constants;
using AuthDemo.Web.ViewModels.Dashboard;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthDemo.Web.Controllers;

[Authorize]
public class DashboardController : Controller
{
    public IActionResult Index()
    {
        var model = new DashboardViewModel
        {
            DisplayName = User.FindFirstValue(AppClaimTypes.DisplayName) ?? User.Identity?.Name ?? string.Empty,
            Email = User.FindFirstValue(ClaimTypes.Email) ?? string.Empty,
            Roles = User.FindAll(ClaimTypes.Role).Select(c => c.Value).OrderBy(r => r).ToList(),
            Claims = User.Claims.Select(c => new ClaimRow(c.Type, c.Value)).ToList()
        };

        return View(model);
    }
}