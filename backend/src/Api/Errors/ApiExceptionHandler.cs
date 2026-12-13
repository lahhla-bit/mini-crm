using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using MiniCrm.Application.Common;
using MiniCrm.Domain.Common;

namespace MiniCrm.Api.Errors;

public sealed class ApiExceptionHandler(IProblemDetailsService problems, ILogger<ApiExceptionHandler> logger)
    : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext context, Exception exception, CancellationToken ct)
    {
        var (status, code, title) = exception switch
        {
            DomainException domain => (StatusCodes.Status400BadRequest, domain.Code, domain.Message),
            DuplicateRecordException duplicate => (StatusCodes.Status409Conflict, "record.duplicate", duplicate.Message),
            ConcurrentChangeException changed => (StatusCodes.Status409Conflict, "record.changed", changed.Message),
            BadHttpRequestException bad => (bad.StatusCode, "request.invalid", "The request is invalid."),
            _ => (StatusCodes.Status500InternalServerError, "server.error", "An unexpected error occurred."),
        };

        if (status == StatusCodes.Status500InternalServerError)
            logger.LogError(exception, "Unhandled exception");

        context.Response.StatusCode = status;

        var problem = new ProblemDetails { Status = status, Title = title };
        problem.Extensions["code"] = code;

        return await problems.TryWriteAsync(new ProblemDetailsContext { HttpContext = context, ProblemDetails = problem });
    }
}
