using System.ComponentModel.DataAnnotations;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using MiniCrm.Application.Abstractions;

namespace MiniCrm.Infrastructure.Identity;

public sealed class JwtOptions
{
    public const string SectionName = "Jwt";

    [Required]
    public string Issuer { get; set; } = "mini-crm";

    [Required]
    public string Audience { get; set; } = "mini-crm-web";

    [Required, MinLength(32)]
    public string SigningKey { get; set; } = string.Empty;

    [Range(1, 60)]
    public int LifetimeMinutes { get; set; } = 30;

    public SymmetricSecurityKey SecurityKey() => new(Encoding.UTF8.GetBytes(SigningKey));
}

public static class AppClaims
{
    public const string UserId = "sub";
    public const string Email = "email";
    public const string Role = "role";
    public const string SecurityStamp = "stamp";
}

internal sealed class JwtTokenIssuer(IOptions<JwtOptions> options, TimeProvider clock) : ITokenIssuer
{
    public IssuedToken Issue(UserAccount user)
    {
        var settings = options.Value;
        var now = clock.GetUtcNow().UtcDateTime;

        var token = new JwtSecurityToken(
            settings.Issuer,
            settings.Audience,
            [
                new Claim(AppClaims.UserId, user.Id.ToString()),
                new Claim(AppClaims.Email, user.Email),
                new Claim(AppClaims.Role, user.Role),
                new Claim(AppClaims.SecurityStamp, user.SecurityStamp),
            ],
            notBefore: now,
            expires: now.AddMinutes(settings.LifetimeMinutes),
            signingCredentials: new SigningCredentials(settings.SecurityKey(), SecurityAlgorithms.HmacSha256));

        return new IssuedToken(new JwtSecurityTokenHandler().WriteToken(token), token.ValidTo);
    }
}
