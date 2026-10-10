using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RouteBridge.Application.Operations;
using RouteBridge.Domain.Common;

namespace RouteBridge.Api.ErrorHandling;

public sealed class ApiExceptionHandler(
    IProblemDetailsService problemDetailsService,
    ILogger<ApiExceptionHandler> logger) : IExceptionHandler
{
    private static readonly Action<ILogger, string, Exception?> LogUnhandledException =
        LoggerMessage.Define<string>(
            LogLevel.Error,
            new EventId(1, nameof(LogUnhandledException)),
            "Unhandled API exception for trace {TraceIdentifier}.");

    public async ValueTask<bool> TryHandleAsync(
        HttpContext httpContext,
        Exception exception,
        CancellationToken cancellationToken)
    {
        var (code, message, status) = exception switch
        {
            DbUpdateConcurrencyException =>
                ("ShipmentConflict", "This shipment changed. Refresh before trying again.", StatusCodes.Status409Conflict),
            ApplicationRuleException conflict when conflict.Code == "ShipmentConflict" =>
                (conflict.Code, conflict.Message, StatusCodes.Status409Conflict),
            ApplicationRuleException application when application.Code.EndsWith(
                "NotFound", StringComparison.Ordinal) =>
                (application.Code, application.Message, StatusCodes.Status404NotFound),
            ApplicationRuleException application =>
                (application.Code, application.Message, StatusCodes.Status400BadRequest),
            DomainRuleException domain =>
                (domain.Code, domain.Message, StatusCodes.Status400BadRequest),
            _ => (string.Empty, string.Empty, StatusCodes.Status500InternalServerError),
        };

        if (status == StatusCodes.Status500InternalServerError)
        {
            LogUnhandledException(logger, httpContext.TraceIdentifier, exception);
            return false;
        }

        httpContext.Response.StatusCode = status;
        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = new ProblemDetails
            {
                Status = status,
                Title = status == StatusCodes.Status404NotFound
                    ? "Resource not found"
                    : "The request could not be completed",
                Detail = message,
                Extensions =
                {
                    ["errors"] = new Dictionary<string, string[]> { [code] = [message] },
                    ["traceId"] = httpContext.TraceIdentifier,
                },
            },
            Exception = exception,
        });
    }
}
