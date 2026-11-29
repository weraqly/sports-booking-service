using Microsoft.AspNetCore.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using SportsBooking.Application.Abstractions.Persistence;
using SportsBooking.Application.Common.Exceptions;
using SportsBooking.Domain.Common;

namespace SportsBooking.Api.Errors;

public class AppExceptionHandler(IProblemDetailsService problemDetailsService, ILogger<AppExceptionHandler> logger) : IExceptionHandler
{
    public async ValueTask<bool> TryHandleAsync(HttpContext httpContext, Exception exception, CancellationToken cancellationToken)
    {
        var problem = exception switch
        {
            ValidationException validation => new ValidationProblemDetails(validation.Errors.ToDictionary(e => e.Key, e => e.Value))
            {
                Status = StatusCodes.Status400BadRequest,
                Title = validation.Message
            },
            BookingRejectedException rejected => WithCode(Create(StatusCodes.Status409Conflict, "Booking rejected", rejected.Message), rejected.Code),
            PaymentDeclinedException declined => WithCode(Create(StatusCodes.Status402PaymentRequired, "Payment declined", declined.Message), declined.Code),
            DomainException => Create(StatusCodes.Status400BadRequest, "Business rule violated", exception.Message),
            NotFoundException => Create(StatusCodes.Status404NotFound, "Not found", exception.Message),
            ConflictException => Create(StatusCodes.Status409Conflict, "Conflict", exception.Message),
            ConcurrencyConflictException => Create(StatusCodes.Status409Conflict, "Conflict", exception.Message),
            UnauthorizedException => Create(StatusCodes.Status401Unauthorized, "Unauthorized", exception.Message),
            ForbiddenException => Create(StatusCodes.Status403Forbidden, "Forbidden", exception.Message),
            _ => Create(StatusCodes.Status500InternalServerError, "Server error", "An unexpected error occurred.")
        };

        if (problem.Status == StatusCodes.Status500InternalServerError)
        {
            logger.LogError(exception, "Unhandled exception");
        }

        httpContext.Response.StatusCode = problem.Status!.Value;

        return await problemDetailsService.TryWriteAsync(new ProblemDetailsContext
        {
            HttpContext = httpContext,
            ProblemDetails = problem,
            Exception = exception
        });
    }

    private static ProblemDetails WithCode(ProblemDetails problem, string code)
    {
        problem.Extensions["code"] = code;
        return problem;
    }

    private static ProblemDetails Create(int status, string title, string detail) => new()
    {
        Status = status,
        Title = title,
        Detail = detail
    };
}
