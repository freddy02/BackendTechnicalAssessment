using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.AspNetCore.Hosting;

namespace Carglass.TechnicalAssessment.Backend.IntegrationTests;

public sealed class SwaggerTests : IDisposable
{
    private const string DocumentUri = "/swagger/v1/swagger.json";

    private readonly ApiFactory _factory = new();

    public void Dispose() => _factory.Dispose();

    [Fact]
    public async Task Document_InDevelopment_DescribesEveryEndpointAndSecurityScheme()
    {
        using var factory = _factory.WithWebHostBuilder(x => x.UseEnvironment("Development"));

        var document = await factory.CreateClient().GetFromJsonAsync<JsonElement>(DocumentUri);

        Assert.Equal(
            new[] { "/auth/login", "/clients", "/clients/{id}", "/HealthCheck/KeepAlive", "/products", "/products/{id}" },
            SortedNames(document.GetProperty("paths")));
        Assert.Equal(
            new[] { "ApiKey", "Bearer" },
            SortedNames(document.GetProperty("components").GetProperty("securitySchemes")));
    }

    [Fact]
    public async Task Document_OutsideDevelopment_IsNotExposed()
    {
        var response = await _factory.CreateAuthenticatedClient().GetAsync(DocumentUri);

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    private static IEnumerable<string> SortedNames(JsonElement element) =>
        element.EnumerateObject().Select(x => x.Name).OrderBy(x => x, StringComparer.OrdinalIgnoreCase);
}
