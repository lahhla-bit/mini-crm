using Microsoft.AspNetCore.Mvc;

namespace MiniCrm.Api.Setup;

public static class OriginCheck
{
    public static IApplicationBuilder UseOriginCheck(this IApplicationBuilder app, string allowedOrigin) =>
        app.Use(async (context, next) =>
        {
            if (IsReadOnly(context.Request.Method) || IsTrusted(context.Request, allowedOrigin))
            {
                await next(context);
                return;
            }

            var problem = new ProblemDetails
            {
                Status = StatusCodes.Status403Forbidden,
                Title = "The request comes from an origin that is not allowed.",
            };
            problem.Extensions["code"] = "request.origin.forbidden";

            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            await context.RequestServices.GetRequiredService<IProblemDetailsService>()
                .WriteAsync(new ProblemDetailsContext { HttpContext = context, ProblemDetails = problem });
        });

    private static bool IsReadOnly(string method) =>
        HttpMethods.IsGet(method) || HttpMethods.IsHead(method) || HttpMethods.IsOptions(method);

    private static bool IsTrusted(HttpRequest request, string allowedOrigin)
    {
        if (request.Headers.Origin.Count == 0)
            return true;

        var origin = request.Headers.Origin.ToString();

        return string.Equals(origin, $"{request.Scheme}://{request.Host}", StringComparison.OrdinalIgnoreCase)
            || string.Equals(origin, allowedOrigin, StringComparison.OrdinalIgnoreCase);
    }
}
