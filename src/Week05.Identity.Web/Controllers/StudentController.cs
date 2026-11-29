using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Week05.Identity.Web.Models;

namespace Week05.Identity.Web.Controllers;

[Authorize(Roles = "Student,Admin")]
public sealed class StudentController(UserManager<ApplicationUser> userManager) : Controller
{
    [HttpGet]
    public async Task<IActionResult> Index()
    {
        var user = await userManager.GetUserAsync(User);
        if (user is null) return Challenge();
        return View(user);
    }
}
