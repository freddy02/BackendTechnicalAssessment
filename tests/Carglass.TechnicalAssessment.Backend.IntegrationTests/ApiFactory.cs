using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc.Testing;

namespace Carglass.TechnicalAssessment.Backend.IntegrationTests;

public class ApiFactory : WebApplicationFactory<Program>
{
    public const string ApiKeyHeader = "X-Api-Key";
    public const string ApiKey = "integration-tests-api-key";
    public const string Username = "tester";
    public const string Password = "integration-tests-password";
    public const string SigningKey = "integration-tests-signing-key-of-32-chars-or-more";
    public const string Issuer = "tests-issuer";
    public const string Audience = "tests-audience";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder
            .UseEnvironment("Testing")
            .UseSetting("Authentication:Jwt:SigningKey", SigningKey)
            .UseSetting("Authentication:Jwt:Issuer", Issuer)
            .UseSetting("Authentication:Jwt:Audience", Audience)
            .UseSetting("Authentication:Jwt:ExpirationMinutes", "5")
            .UseSetting("Authentication:ApiKeys:0:Name", "tests")
            .UseSetting("Authentication:ApiKeys:0:Key", ApiKey)
            .UseSetting("Authentication:Users:0:Username", Username)
            .UseSetting("Authentication:Users:0:PasswordHash", new PasswordHasher<object>().HashPassword(new object(), Password));
    }

    public HttpClient CreateAuthenticatedClient()
    {
        var client = CreateClient();
        client.DefaultRequestHeaders.Add(ApiKeyHeader, ApiKey);
        return client;
    }
}
