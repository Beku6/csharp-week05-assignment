using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Week05.Identity.Web.Models;
using Week05.Identity.Web.ViewModels;

namespace Week05.Identity.Web.Controllers;

public sealed class HomeController(UserManager<ApplicationUser> userManager) : Controller
{
    [AllowAnonymous]
    [HttpGet]
    public IActionResult Index() => View();

    [AllowAnonymous]
    [HttpGet]
    public IActionResult Error() => View();

    [Authorize]
    [HttpGet]
    public async Task<IActionResult> Dashboard()
    {
        var user = await userManager.GetUserAsync(User);
        if (user is null) return Challenge();
        var roles = await userManager.GetRolesAsync(user);
        return View(new DashboardViewModel($"{user.FirstName} {user.LastName}", roles.ToList()));
    }
}
