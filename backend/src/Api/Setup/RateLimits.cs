using System.Threading.RateLimiting;

namespace MiniCrm.Api.Setup;

public static class RateLimits
{
    public const string Login = "login";
    public const string Uploads = "uploads";

    public static IServiceCollection AddApiRateLimits(this IServiceCollection services, IConfiguration configuration)
    {
        var global = configuration.GetValue("RateLimits:GlobalPerMinute", 300);
        var login = configuration.GetValue("RateLimits:LoginPerMinute", 5);
        var uploads = configuration.GetValue("RateLimits:UploadsPerMinute", 20);

        return services.AddRateLimiter(options =>
        {
            options.RejectionStatusCode = StatusCodes.Status429TooManyRequests;
            options.GlobalLimiter = PartitionedRateLimiter.Create<HttpContext, string>(c => PerClient(c, global));
            options.AddPolicy(Login, c => PerClient(c, login));
            options.AddPolicy(Uploads, c => PerClient(c, uploads));
        });
    }

    private static RateLimitPartition<string> PerClient(HttpContext context, int permitsPerMinute) =>
        RateLimitPartition.GetFixedWindowLimiter(
            context.Connection.RemoteIpAddress?.ToString() ?? "unknown",
            _ => new FixedWindowRateLimiterOptions { PermitLimit = permitsPerMinute, Window = TimeSpan.FromMinutes(1) });
}
