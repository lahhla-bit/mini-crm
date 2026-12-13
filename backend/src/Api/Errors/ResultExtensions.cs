using Microsoft.AspNetCore.Mvc;
using MiniCrm.Application.Common;

namespace MiniCrm.Api.Errors;

public static class ResultExtensions
{
    public static ActionResult ToProblem(this Error error)
    {
        var status = error.Type switch
        {
            ErrorType.Validation => StatusCodes.Status400BadRequest,
            ErrorType.Unauthorized => StatusCodes.Status401Unauthorized,
            ErrorType.Forbidden => StatusCodes.Status403Forbidden,
            ErrorType.NotFound => StatusCodes.Status404NotFound,
            ErrorType.Conflict => StatusCodes.Status409Conflict,
            _ => StatusCodes.Status500InternalServerError,
        };

        var problem = new ProblemDetails { Status = status, Title = error.Message };
        problem.Extensions["code"] = error.Code;

        if (error.Details is not null)
            problem.Extensions["errors"] = error.Details;

        return new ObjectResult(problem) { StatusCode = status };
    }
}
