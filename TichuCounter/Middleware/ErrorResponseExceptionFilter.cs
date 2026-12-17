using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using TichuCounter.Model;

namespace TichuCounter.Middleware;

public class ErrorResponseExceptionFilter : IActionFilter, IOrderedFilter
{
    private readonly ProblemDetailsFactory _problemDetailsFactory;

    public int Order => int.MaxValue - 10;

    public ErrorResponseExceptionFilter(ProblemDetailsFactory problemDetailsFactory)
    {
        _problemDetailsFactory = problemDetailsFactory;
    }

    public void OnActionExecuting(ActionExecutingContext context) { }

    public void OnActionExecuted(ActionExecutedContext context)
    {
        if (context.Exception is not ErrorResponseException errorResponseException)
        {
            return;
        }

        var problemDetails = _problemDetailsFactory.CreateProblemDetails(
            context.HttpContext,
            statusCode: errorResponseException.StatusCode,
            title: errorResponseException.Title,
            detail: errorResponseException.Detail
        );
        problemDetails.Extensions.Add("customErrorCode", errorResponseException.CustomErrorCode);

        context.Result = new ObjectResult(problemDetails) { StatusCode = errorResponseException.StatusCode };
        context.ExceptionHandled = true;
    }
}
