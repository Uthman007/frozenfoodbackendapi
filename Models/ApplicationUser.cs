using Microsoft.AspNetCore.Identity;

namespace Sabel.Api.Models;

public sealed class ApplicationUser : IdentityUser
{
    public string FullName { get; set; } = string.Empty;
}
