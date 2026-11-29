using Microsoft.AspNetCore.Identity;

namespace Week05.Identity.Web.Models;

public sealed class ApplicationUser : IdentityUser
{
    public required string FirstName { get; set; }
    public required string LastName { get; set; }
}
