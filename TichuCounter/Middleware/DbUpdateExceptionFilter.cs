using System.Net;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace TichuCounter.Middleware;

public class DbUpdateExceptionFilter : IActionFilter, IOrderedFilter
{
    private readonly ProblemDetailsFactory _problemDetailsFactory;

    public int Order => int.MaxValue - 20;

    public DbUpdateExceptionFilter(ProblemDetailsFactory problemDetailsFactory)
    {
        _problemDetailsFactory = problemDetailsFactory;
    }

    public void OnActionExecuting(ActionExecutingContext context) { }

    public void OnActionExecuted(ActionExecutedContext context)
    {
        if (context.Exception is not DbUpdateException dbUpdateException)
        {
            return;
        }

        var isConcurrencyException = dbUpdateException is DbUpdateConcurrencyException;

        var statusCode = (int) (isConcurrencyException ? HttpStatusCode.Conflict : HttpStatusCode.BadRequest);
        var problemDetails = _problemDetailsFactory.CreateProblemDetails(
            context.HttpContext,
            statusCode: statusCode,
            title: isConcurrencyException ? "Db Update Concurrency Exception" : "Db Update Exception",
            detail: dbUpdateException.InnerException?.Message ?? dbUpdateException.Message
        );
        problemDetails.Extensions.Add("customErrorCode", isConcurrencyException ? "DB_UPDATE_CONCURRENCY_EXCEPTION" : "DB_UPDATE_EXCEPTION");

        context.Result = new ObjectResult(problemDetails) { StatusCode = statusCode };

        context.ExceptionHandled = true;
    }
}
