using AppCore.Exceptions;
using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc.Infrastructure;

namespace WebApi.Exceptions;

public class ProblemDetailsExceptionHandler(
    ProblemDetailsFactory factory,
    ILogger<ProblemDetailsExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var (status, title) = exception switch
        {
            GateNotFoundException => (StatusCodes.Status400BadRequest, "Gate not found"),
            KeyNotFoundException => (StatusCodes.Status404NotFound, "Resource not found"),
            ForbiddenOperationException => (StatusCodes.Status403Forbidden, "Forbidden"),
            AuthenticationFailedException => (StatusCodes.Status401Unauthorized, "Authentication failed"),
            InvalidReportRangeException => (StatusCodes.Status400BadRequest, "Invalid report range"),
            _ => (0, string.Empty)
        };

        if (status == 0) return false;

        logger.LogInformation(exception, "Handled domain exception {Type}", exception.GetType().Name);

        var problem = factory.CreateProblemDetails(
            httpContext,
            statusCode: status,
            title: title,
            detail: exception.Message);
        httpContext.Response.StatusCode = status;
        await httpContext.Response.WriteAsJsonAsync(problem, cancellationToken);
        return true;
    }
}
