using Carglass.TechnicalAssessment.Backend.Api.Middlewares;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;

namespace Carglass.TechnicalAssessment.Backend.UnitTests.Middlewares;

public class RequestLoggingMiddlewareTests
{
    [Fact]
    public async Task Invoke_WhenCallerSendsCorrelationId_ReturnsTheSameOne()
    {
        Assert.Equal("order-42", await InvokeAsync("order-42"));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("forged\nlog entry")]
    public async Task Invoke_WhenCorrelationIdIsMissingOrUnsafe_GeneratesOne(string? requested)
    {
        Assert.True(Guid.TryParse(await InvokeAsync(requested), out _));
    }

    private static async Task<string> InvokeAsync(string? correlationId)
    {
        var context = new DefaultHttpContext();
        context.Request.Headers[RequestLoggingMiddleware.CorrelationIdHeader] = correlationId;

        await new RequestLoggingMiddleware(_ => Task.CompletedTask, NullLogger<RequestLoggingMiddleware>.Instance)
            .InvokeAsync(context);

        return context.Response.Headers[RequestLoggingMiddleware.CorrelationIdHeader].ToString();
    }
}
