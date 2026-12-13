using Microsoft.AspNetCore.Identity;
using MiniCrm.Application.Abstractions;

namespace MiniCrm.Infrastructure.Identity;

internal sealed class IdentityService(UserManager<ApplicationUser> users) : IIdentityService
{
    private static readonly ApplicationUser UnknownUser = new();
    private static string? _unknownUserHash;

    public async Task<UserAccount?> CheckCredentialsAsync(string email, string password)
    {
        var user = await users.FindByEmailAsync(email);

        if (user is null || await users.IsLockedOutAsync(user))
        {
            SpendPasswordCheckTime(password);
            return null;
        }

        if (!await users.CheckPasswordAsync(user, password))
        {
            await users.AccessFailedAsync(user);
            return null;
        }

        await users.ResetAccessFailedCountAsync(user);
        return await ToAccountAsync(user);
    }

    public async Task<UserAccount?> FindAsync(Guid id)
    {
        var user = await users.FindByIdAsync(id.ToString());
        return user is null ? null : await ToAccountAsync(user);
    }

    public async Task EndSessionsAsync(Guid id)
    {
        if (await users.FindByIdAsync(id.ToString()) is { } user)
            await users.UpdateSecurityStampAsync(user);
    }

    private void SpendPasswordCheckTime(string password)
    {
        _unknownUserHash ??= users.PasswordHasher.HashPassword(UnknownUser, Guid.NewGuid().ToString());
        users.PasswordHasher.VerifyHashedPassword(UnknownUser, _unknownUserHash, password);
    }

    private async Task<UserAccount> ToAccountAsync(ApplicationUser user)
    {
        var roles = await users.GetRolesAsync(user);
        var role = roles.Contains(Roles.Admin) ? Roles.Admin : Roles.User;

        return new UserAccount(user.Id, user.Email!, user.FullName, role, user.SecurityStamp!);
    }
}
