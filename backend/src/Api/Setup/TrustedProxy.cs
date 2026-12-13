using Microsoft.AspNetCore.HttpOverrides;

namespace MiniCrm.Api.Setup;

public static class TrustedProxy
{
    public static IServiceCollection AddTrustedProxy(this IServiceCollection services, IConfiguration configuration)
    {
        var network = configuration["Proxy:KnownNetwork"];

        return services.Configure<ForwardedHeadersOptions>(options =>
        {
            if (string.IsNullOrEmpty(network))
                return;

            options.ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto;
            options.KnownIPNetworks.Add(System.Net.IPNetwork.Parse(network));
        });
    }
}
