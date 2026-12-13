using System.ComponentModel;
using FluentValidation;
using MiniCrm.Application.Abstractions;
using MiniCrm.Application.Auditing;
using MiniCrm.Application.Common;
using MiniCrm.Domain.Auditing;

namespace MiniCrm.Application.Auth;

[Description("Credentials used to sign in.")]
public sealed record LoginRequest(
    [property: Description("E-mail of the account.")] string Email,
    [property: Description("Password of the account.")] string Password);

[Description("The session that was started.")]
public sealed record SessionDto(
    [property: Description("User identifier.")] Guid Id,
    [property: Description("E-mail of the user.")] string Email,
    [property: Description("Name of the user.")] string FullName,
    [property: Description("Role of the user: Admin or User.")] string Role,
    [property: Description("When the session expires, in UTC.")] DateTime ExpiresAt);

public sealed record LoginResult(SessionDto Session, string Token);

public sealed class LoginRequestValidator : AbstractValidator<LoginRequest>
{
    public LoginRequestValidator()
    {
        RuleFor(r => r.Email).NotEmpty().MaximumLength(254).NoNullCharacters();
        RuleFor(r => r.Password).NotEmpty().MaximumLength(128);
    }
}

public sealed class Login(
    IValidator<LoginRequest> validator,
    IIdentityService identity,
    ITokenIssuer tokens,
    AuditTrail audit,
    IUnitOfWork unitOfWork)
{
    public async Task<Result<LoginResult>> HandleAsync(LoginRequest request, CancellationToken ct)
    {
        if (await validator.CheckAsync(request, ct) is { } invalid)
            return invalid;

        var user = await identity.CheckCredentialsAsync(request.Email, request.Password);

        if (user is null)
        {
            audit.RecordFor(AuditAction.LoginFailed, null, request.Email);
            await unitOfWork.SaveChangesAsync(ct);
            return new Error(ErrorType.Unauthorized, "auth.invalidCredentials", "Invalid e-mail or password.");
        }

        var token = tokens.Issue(user);
        audit.RecordFor(AuditAction.LoginSucceeded, user.Id, user.Email);
        await unitOfWork.SaveChangesAsync(ct);

        return new LoginResult(
            new SessionDto(user.Id, user.Email, user.FullName, user.Role, token.ExpiresAt),
            token.Value);
    }
}
