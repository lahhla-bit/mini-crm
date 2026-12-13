using Microsoft.AspNetCore.Identity;

namespace MiniCrm.Infrastructure.Identity;

public sealed class ApplicationUser : IdentityUser<Guid>
{
    public string FullName { get; set; } = string.Empty;
}

public static class Roles
{
    public const string Admin = "Admin";
    public const string User = "User";
}
