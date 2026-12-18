using System.Net;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.ModelBinding;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using TichuCounter.Middleware;

namespace TichuCounterTest.Middleware;

[TestFixture]
[Parallelizable(ParallelScope.All)]
public class DbUpdateExceptionFilterTest
{
    [Test]
    public void OnActionExecuted_WhenThrowsNotDbUpdateException_Returns()
    {
        // Arrange
        var problemDetailsFactory = Mock.Of<ProblemDetailsFactory>();
        var dbUpdateExceptionFilter = new DbUpdateExceptionFilter(problemDetailsFactory);
        var httpContext = new DefaultHttpContext();
        var actionContext = new ActionContext(httpContext, new RouteData(), new ActionDescriptor(), new ModelStateDictionary());
        var actionExecutedContext = new ActionExecutedContext(actionContext, [], controller: null!);

        // Act
        dbUpdateExceptionFilter.OnActionExecuted(actionExecutedContext);

        // Verify
        Assert.That(actionExecutedContext.Result, Is.Null);
    }

    [Test]
    public void OnActionExecuted_WhenThrowsDbUpdateException_Returns()
    {
        // Arrange
        var problemDetailsFactory = Mock.Of<ProblemDetailsFactory>();
        Mock.Get(problemDetailsFactory)
            .Setup(x => x.CreateProblemDetails(
                    It.IsAny<HttpContext>(),
                    It.IsAny<int?>(),
                    It.IsAny<string?>(),
                    It.IsAny<string?>(),
                    It.IsAny<string?>(),
                    It.IsAny<string?>()
                )
            ).Returns(new ProblemDetails { Status = (int) HttpStatusCode.InternalServerError, Detail = "Internal Server Error" });
        var dbUpdateExceptionFilter = new DbUpdateExceptionFilter(problemDetailsFactory);
        var httpContext = new DefaultHttpContext();
        var actionContext = new ActionContext(httpContext, new RouteData(), new ActionDescriptor(), new ModelStateDictionary());
        var actionExecutedContext = new ActionExecutedContext(
            actionContext,
            [],
            controller: null!
        )
        {
            Exception = new DbUpdateException()
        };

        // Act
        dbUpdateExceptionFilter.OnActionExecuted(actionExecutedContext);

        // Verify
        Assert.That(actionExecutedContext.Result, Is.Not.Null);
        Mock.Get(problemDetailsFactory).Verify(f => f.CreateProblemDetails(
                It.IsAny<HttpContext>(),
                400,
                "Db Update Exception",
                null,
                "Exception of type 'Microsoft.EntityFrameworkCore.DbUpdateException' was thrown.",
                null
            )
        );

        var objectResult = actionExecutedContext.Result as ObjectResult;
        Assert.That(objectResult, Is.Not.Null);

        var problem = objectResult.Value as ProblemDetails;
        Assert.That(problem, Is.Not.Null);

        Assert.That(problem.Extensions["customErrorCode"], Is.EqualTo("DB_UPDATE_EXCEPTION"));
    }

    [Test]
    public void OnActionExecuted_WhenThrowsDbUpdateConcurrencyException_Returns409()
    {
        // Arrange
        var problemDetailsFactory = Mock.Of<ProblemDetailsFactory>();
        Mock.Get(problemDetailsFactory)
            .Setup(x => x.CreateProblemDetails(
                    It.IsAny<HttpContext>(),
                    It.IsAny<int?>(),
                    It.IsAny<string?>(),
                    It.IsAny<string?>(),
                    It.IsAny<string?>(),
                    It.IsAny<string?>()
                )
            ).Returns(new ProblemDetails { Status = (int) HttpStatusCode.InternalServerError, Detail = "Internal Server Error" });
        var dbUpdateExceptionFilter = new DbUpdateExceptionFilter(problemDetailsFactory);
        var httpContext = new DefaultHttpContext();
        var actionContext = new ActionContext(httpContext, new RouteData(), new ActionDescriptor(), new ModelStateDictionary());
        var actionExecutedContext = new ActionExecutedContext(actionContext, [], controller: null!)
        {
            Exception = new DbUpdateConcurrencyException()
        };

        // Act
        dbUpdateExceptionFilter.OnActionExecuted(actionExecutedContext);

        // Verify
        Assert.That(actionExecutedContext.Result, Is.Not.Null);
        Mock.Get(problemDetailsFactory).Verify(f => f.CreateProblemDetails(
                It.IsAny<HttpContext>(),
                409,
                "Db Update Concurrency Exception",
                null,
                "Exception of type 'Microsoft.EntityFrameworkCore.DbUpdateConcurrencyException' was thrown.",
                null
            )
        );

        var objectResult = actionExecutedContext.Result as ObjectResult;
        Assert.That(objectResult, Is.Not.Null);

        var problem = objectResult.Value as ProblemDetails;
        Assert.That(problem, Is.Not.Null);

        Assert.That(problem.Extensions["customErrorCode"], Is.EqualTo("DB_UPDATE_CONCURRENCY_EXCEPTION"));
    }
}
