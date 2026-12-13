using System.ComponentModel;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;
using MiniCrm.Api.Auth;
using MiniCrm.Api.Errors;
using MiniCrm.Api.Setup;
using MiniCrm.Application.Abstractions;
using MiniCrm.Application.Auth;

namespace MiniCrm.Api.Controllers;

[Description("The signed-in user.")]
public sealed record CurrentUserResponse(
    [property: Description("User identifier.")] Guid Id,
    [property: Description("E-mail of the user.")] string Email,
    [property: Description("Name of the user.")] string FullName,
    [property: Description("Role of the user: Admin or User.")] string Role);

[ApiController]
[Tags("Authentication")]
[Route("api/auth")]
public sealed class AuthController(IConfiguration configuration) : ControllerBase
{
    [HttpPost("login")]
    [AllowAnonymous]
    [EnableRateLimiting(RateLimits.Login)]
    [EndpointSummary("Sign in")]
    [EndpointDescription("Checks the credentials and stores a 30-minute session token in an HttpOnly cookie. The token is never returned in the body. Five wrong passwords lock the account for 15 minutes.")]
    [ProducesResponseType<SessionDto>(StatusCodes.Status200OK, Description = "Signed in. The session cookie is in the Set-Cookie header.")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status400BadRequest, Description = "One or more fields are invalid.")]
    [ProducesResponseType<ProblemDetails>(StatusCodes.Status401Unauthorized, Description = "The e-mail or password is wrong, or the account is locked.")]
    public async Task<ActionResult<SessionDto>> Login(LoginRequest request, [FromServices] Login login, CancellationToken ct)
    {
        var result = await login.HandleAsync(request, ct);

        if (!result.IsSuccess)
            return result.Error!.ToProblem();

        var secure = AuthCookie.IsSecure(configuration);

        Response.Cookies.Append(
            AuthCookie.Name(secure),
            result.Value.Token,
            AuthCookie.Options(secure, result.Value.Session.ExpiresAt));

        return result.Value.Session;
    }

    [HttpPost("logout")]
    [EndpointSummary("Sign out")]
    [EndpointDescription("Ends all sessions of the current user and removes the cookie.")]
    [ProducesResponseType(StatusCodes.Status204NoContent, Description = "Signed out.")]
    public async Task<IActionResult> Logout([FromServices] Logout logout, CancellationToken ct)
    {
        await logout.HandleAsync(ct);
        var secure = AuthCookie.IsSecure(configuration);
        Response.Cookies.Delete(AuthCookie.Name(secure), AuthCookie.Options(secure));
        return NoContent();
    }

    [HttpGet("me")]
    [EndpointSummary("Get the current user")]
    [EndpointDescription("Returns the user who owns the session cookie.")]
    [ProducesResponseType<CurrentUserResponse>(StatusCodes.Status200OK, Description = "The signed-in user.")]
    public async Task<ActionResult<CurrentUserResponse>> Me(
        [FromServices] IIdentityService identity, [FromServices] ICurrentUser currentUser)
    {
        var user = await identity.FindAsync(currentUser.Id);

        return user is null ? Unauthorized() : new CurrentUserResponse(user.Id, user.Email, user.FullName, user.Role);
    }
}
