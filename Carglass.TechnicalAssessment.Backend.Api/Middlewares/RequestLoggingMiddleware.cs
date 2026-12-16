using System.Diagnostics;
using System.Text.RegularExpressions;

namespace Carglass.TechnicalAssessment.Backend.Api.Middlewares;

public class RequestLoggingMiddleware
{
    public const string CorrelationIdHeader = "X-Correlation-Id";

    private static readonly Regex SafeCorrelationId = new(@"\A[A-Za-z0-9\-]{1,64}\z", RegexOptions.Compiled);

    private readonly RequestDelegate _next;
    private readonly ILogger<RequestLoggingMiddleware> _logger;

    public RequestLoggingMiddleware(RequestDelegate next, ILogger<RequestLoggingMiddleware> logger)
    {
        _next = next;
        _logger = logger;
    }

    public async Task InvokeAsync(HttpContext context)
    {
        var correlationId = ResolveCorrelationId(context.Request);
        context.Response.Headers[CorrelationIdHeader] = correlationId;

        using var scope = _logger.BeginScope(new Dictionary<string, object> { ["CorrelationId"] = correlationId });
        var stopwatch = Stopwatch.StartNew();

        await _next(context);

        _logger.LogInformation(
            "{Method} {Path} responded {StatusCode} in {ElapsedMilliseconds} ms",
            context.Request.Method,
            context.Request.Path,
            context.Response.StatusCode,
            stopwatch.ElapsedMilliseconds);
    }

    private static string ResolveCorrelationId(HttpRequest request)
    {
        var requested = request.Headers[CorrelationIdHeader].ToString();
        return SafeCorrelationId.IsMatch(requested) ? requested : Guid.NewGuid().ToString();
    }
}
