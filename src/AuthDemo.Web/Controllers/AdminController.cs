using AuthDemo.Application.Users;
using AuthDemo.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace AuthDemo.Web.Controllers;

[Authorize(Roles = Roles.Admin)]
public class AdminController(IUserQueryService users) : Controller
{
    public async Task<IActionResult> Index() => View(await users.GetUsersAsync());
}