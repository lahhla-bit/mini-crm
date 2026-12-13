using MiniCrm.Application.Abstractions;
using MiniCrm.Infrastructure.Identity;

namespace MiniCrm.Api.Auth;

public sealed class CurrentUser(IHttpContextAccessor accessor) : ICurrentUser
{
    public Guid Id => Guid.Parse(Claim(AppClaims.UserId));

    public string Email => Claim(AppClaims.Email);

    public bool IsAdmin => accessor.HttpContext?.User.IsInRole(Roles.Admin) ?? false;

    private string Claim(string type) =>
        accessor.HttpContext?.User.FindFirst(type)?.Value
        ?? throw new InvalidOperationException("There is no authenticated user.");
}
