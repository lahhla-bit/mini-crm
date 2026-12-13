using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Authorization;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using MiniCrm.Api.Auth;
using MiniCrm.Application.Abstractions;
using MiniCrm.Infrastructure.Identity;

namespace MiniCrm.Api.Setup;

public static class Authentication
{
    public static IServiceCollection AddCookieJwtAuthentication(this IServiceCollection services)
    {
        services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer();

        services.AddOptions<JwtBearerOptions>(JwtBearerDefaults.AuthenticationScheme)
            .Configure<IOptions<JwtOptions>, IConfiguration>((bearer, jwt, configuration) =>
            {
                var cookieName = AuthCookie.Name(AuthCookie.IsSecure(configuration));

                bearer.MapInboundClaims = false;
                bearer.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidIssuer = jwt.Value.Issuer,
                    ValidAudience = jwt.Value.Audience,
                    IssuerSigningKey = jwt.Value.SecurityKey(),
                    ValidAlgorithms = [SecurityAlgorithms.HmacSha256],
                    ClockSkew = TimeSpan.FromSeconds(30),
                    NameClaimType = AppClaims.Email,
                    RoleClaimType = AppClaims.Role,
                };
                bearer.Events = new JwtBearerEvents
                {
                    OnMessageReceived = context =>
                    {
                        context.Token = context.Request.Cookies[cookieName];
                        return Task.CompletedTask;
                    },
                    OnTokenValidated = RejectEndedSessions,
                };
            });

        services.AddAuthorizationBuilder()
            .SetFallbackPolicy(new AuthorizationPolicyBuilder().RequireAuthenticatedUser().Build());

        return services;
    }

    private static async Task RejectEndedSessions(TokenValidatedContext context)
    {
        var identity = context.HttpContext.RequestServices.GetRequiredService<IIdentityService>();
        var id = context.Principal?.FindFirst(AppClaims.UserId)?.Value;
        var stamp = context.Principal?.FindFirst(AppClaims.SecurityStamp)?.Value;

        var user = Guid.TryParse(id, out var userId) ? await identity.FindAsync(userId) : null;

        if (user is null || user.SecurityStamp != stamp)
            context.Fail("The session has ended.");
    }
}
