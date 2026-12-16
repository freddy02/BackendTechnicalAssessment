using Carglass.TechnicalAssessment.Backend.BL;
using Microsoft.AspNetCore.Mvc;

namespace Carglass.TechnicalAssessment.Backend.Api.Middlewares;

public class ExceptionHandlingMiddleware
{
    private const string ProblemContentType = "application/problem+json";

    private readonly RequestDelegate _next;
    private readonly ILogger<ExceptionHandlingMiddleware> _logger;

    public ExceptionHandlingMiddleware(RequestDelegate next, ILogger<ExceptionHandlingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        try
        {
            await _next(context);
        }
        catch (BusinessException exception) when (!context.Response.HasStarted)
        {
            _logger.LogWarning("Request rejected by {ExceptionType}: {Reason}", exception.GetType().Name, exception.Message);
            await WriteProblemAsync(context, ToProblemDetails(exception));
        }
        catch (Exception exception) when (!context.Response.HasStarted && !context.RequestAborted.IsCancellationRequested)
        {
            _logger.LogError(exception, "Unhandled exception");
            await WriteProblemAsync(context, new ProblemDetails
            {
                Status = StatusCodes.Status500InternalServerError,
                Title = "Se ha producido un error inesperado."
            });
        }
    }

    private static ProblemDetails ToProblemDetails(BusinessException exception) => exception switch
    {
        EntityValidationException validation => new ValidationProblemDetails(validation.Errors)
        {
            Status = StatusCodes.Status400BadRequest,
            Title = validation.Message
        },
        InvalidCredentialsException => new ProblemDetails
        {
            Status = StatusCodes.Status401Unauthorized,
            Title = exception.Message
        },
        EntityNotFoundException => new ProblemDetails
        {
            Status = StatusCodes.Status404NotFound,
            Title = exception.Message
        },
        EntityConflictException => new ProblemDetails
        {
            Status = StatusCodes.Status409Conflict,
            Title = exception.Message
        },
        _ => new ProblemDetails
        {
            Status = StatusCodes.Status422UnprocessableEntity,
            Title = exception.Message
        }
    };

    private static Task WriteProblemAsync(HttpContext context, ProblemDetails problem)
    {
        context.Response.StatusCode = problem.Status!.Value;
        return context.Response.WriteAsJsonAsync(problem, problem.GetType(), options: null, ProblemContentType);
    }
}
