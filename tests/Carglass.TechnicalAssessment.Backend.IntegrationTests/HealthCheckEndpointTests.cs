using System.Net;

namespace Carglass.TechnicalAssessment.Backend.IntegrationTests;

public sealed class HealthCheckEndpointTests : IDisposable
{
    private readonly ApiFactory _factory = new();

    public void Dispose() => _factory.Dispose();

    [Fact]
    public async Task KeepAlive_WithoutCredentials_ReturnsOk()
    {
        var response = await _factory.CreateClient().GetAsync("/HealthCheck/KeepAlive");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
