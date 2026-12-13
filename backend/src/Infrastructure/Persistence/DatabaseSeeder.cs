using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using MiniCrm.Domain.Clients;
using MiniCrm.Infrastructure.Identity;

namespace MiniCrm.Infrastructure.Persistence;

public sealed class DatabaseSeeder(
    UserManager<ApplicationUser> users,
    RoleManager<IdentityRole<Guid>> roles,
    IConfiguration configuration,
    AppDbContext db,
    TimeProvider clock)
{
    private const string AdminEmail = "admin@example.com";

    public async Task SeedUsersAsync()
    {
        await EnsureRoleAsync(Roles.Admin);
        await EnsureRoleAsync(Roles.User);
        await EnsureUserAsync(AdminEmail, "Demo Admin", Roles.Admin, "Seed:AdminPassword");
        await EnsureUserAsync("user@example.com", "Demo User", Roles.User, "Seed:UserPassword");
    }

    public async Task SeedClientsAsync()
    {
        if (await db.Clients.IgnoreQueryFilters().AnyAsync())
            return;

        var admin = await users.FindByEmailAsync(AdminEmail)
            ?? throw new InvalidOperationException("The demo users must be created before the demo clients.");

        var now = clock.GetUtcNow().UtcDateTime;

        db.Clients.AddRange(DemoClients.All.Select((details, index) =>
            Client.Create(details, admin.Id, now.AddDays(index - DemoClients.All.Count))));

        await db.SaveChangesAsync();
    }

    private async Task EnsureRoleAsync(string role)
    {
        if (!await roles.RoleExistsAsync(role))
            Ensure(await roles.CreateAsync(new IdentityRole<Guid>(role)));
    }

    private async Task EnsureUserAsync(string email, string fullName, string role, string passwordKey)
    {
        if (await users.FindByEmailAsync(email) is not null)
            return;

        var password = configuration[passwordKey]
            ?? throw new InvalidOperationException($"Missing configuration value {passwordKey}.");

        var user = new ApplicationUser { UserName = email, Email = email, FullName = fullName };

        Ensure(await users.CreateAsync(user, password));
        Ensure(await users.AddToRoleAsync(user, role));
    }

    private static void Ensure(IdentityResult result)
    {
        if (!result.Succeeded)
            throw new InvalidOperationException(string.Join(' ', result.Errors.Select(e => e.Description)));
    }
}
