using System.Text.Json;
using Carglass.TechnicalAssessment.Backend.Api.Middlewares;
using Carglass.TechnicalAssessment.Backend.BL;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging.Abstractions;

namespace Carglass.TechnicalAssessment.Backend.UnitTests.Middlewares;

public class ExceptionHandlingMiddlewareTests
{
    public static TheoryData<Exception, int> KnownExceptions => new()
    {
        { new EntityNotFoundException("missing"), StatusCodes.Status404NotFound },
        { new EntityConflictException("duplicated"), StatusCodes.Status409Conflict },
        { new EntityValidationException("invalid", new Dictionary<string, string[]>()), StatusCodes.Status400BadRequest }
    };

    [Theory]
    [MemberData(nameof(KnownExceptions))]
    public async Task Invoke_WhenBusinessExceptionIsThrown_WritesMatchingProblem(Exception exception, int expectedStatus)
    {
        var (status, problem) = await InvokeAsync(exception);

        Assert.Equal(expectedStatus, status);
        Assert.Equal(exception.Message, problem.GetProperty("title").GetString());
    }

    [Fact]
    public async Task Invoke_WhenValidationFails_IncludesErrorsByField()
    {
        var errors = new Dictionary<string, string[]> { ["Email"] = new[] { "required" } };

        var (_, problem) = await InvokeAsync(new EntityValidationException("invalid", errors));

        Assert.Equal("required", problem.GetProperty("errors").GetProperty("Email")[0].GetString());
    }

    [Fact]
    public async Task Invoke_WhenUnexpectedExceptionIsThrown_HidesItsDetails()
    {
        var (status, problem) = await InvokeAsync(new InvalidOperationException("secret connection string"));

        Assert.Equal(StatusCodes.Status500InternalServerError, status);
        Assert.DoesNotContain("secret", problem.GetRawText());
    }

    [Fact]
    public async Task Invoke_WhenNothingFails_LeavesResponseUntouched()
    {
        var context = new DefaultHttpContext();

        await new ExceptionHandlingMiddleware(_ => Task.CompletedTask, NullLogger<ExceptionHandlingMiddleware>.Instance)
            .InvokeAsync(context);

        Assert.Equal(StatusCodes.Status200OK, context.Response.StatusCode);
    }

    private static async Task<(int Status, JsonElement Problem)> InvokeAsync(Exception exception)
    {
        var context = new DefaultHttpContext();
        context.Response.Body = new MemoryStream();

        await new ExceptionHandlingMiddleware(_ => throw exception, NullLogger<ExceptionHandlingMiddleware>.Instance)
            .InvokeAsync(context);

        context.Response.Body.Position = 0;
        using var document = await JsonDocument.ParseAsync(context.Response.Body);
        return (context.Response.StatusCode, document.RootElement.Clone());
    }
}
