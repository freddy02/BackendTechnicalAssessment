using System.IdentityModel.Tokens.Jwt;
using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using Microsoft.IdentityModel.Tokens;

namespace Carglass.TechnicalAssessment.Backend.IntegrationTests.Authentication;

public sealed class AuthenticationTests : IDisposable
{
    private readonly ApiFactory _factory = new();
    private readonly HttpClient _httpClient;

    public AuthenticationTests()
    {
        _httpClient = _factory.CreateClient();
    }

    public void Dispose() => _factory.Dispose();

    [Theory]
    [InlineData("GET", "/clients")]
    [InlineData("GET", "/clients/1")]
    [InlineData("POST", "/clients")]
    [InlineData("PUT", "/clients")]
    [InlineData("DELETE", "/clients")]
    [InlineData("GET", "/products")]
    [InlineData("GET", "/products/1111111")]
    [InlineData("POST", "/products")]
    [InlineData("PUT", "/products")]
    [InlineData("DELETE", "/products")]
    public async Task ProtectedEndpoint_WithoutCredentials_ReturnsUnauthorized(string method, string uri)
    {
        var response = await _httpClient.SendAsync(new HttpRequestMessage(new HttpMethod(method), uri));

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Login_WithValidCredentials_ReturnsTokenAcceptedByTheApi()
    {
        var login = await LoginAsync(ApiFactory.Username, ApiFactory.Password);
        Assert.Equal(HttpStatusCode.OK, login.StatusCode);

        var body = await login.Content.ReadFromJsonAsync<JsonElement>();
        Assert.Equal("Bearer", body.GetProperty("tokenType").GetString());
        Assert.Equal(300, body.GetProperty("expiresIn").GetInt32());

        Assert.Equal(HttpStatusCode.OK, await GetClientsWithTokenAsync(body.GetProperty("accessToken").GetString()!));
    }

    [Theory]
    [InlineData(ApiFactory.Username, "wrong-password")]
    [InlineData("unknown", ApiFactory.Password)]
    public async Task Login_WithWrongCredentials_ReturnsTheSameUnauthorizedProblem(string username, string password)
    {
        var response = await LoginAsync(username, password);

        var problem = await response.AssertProblemAsync(HttpStatusCode.Unauthorized);
        Assert.Equal("Usuario o contraseña incorrectos.", problem.GetProperty("title").GetString());
    }

    [Fact]
    public async Task Login_WithoutPassword_ReturnsBadRequestProblem()
    {
        var response = await LoginAsync(ApiFactory.Username, "");

        await response.AssertProblemAsync(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task ApiKey_WhenValid_IsAccepted()
    {
        var response = await _factory.CreateAuthenticatedClient().GetAsync("/clients");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    [Theory]
    [InlineData("wrong")]
    [InlineData("INTEGRATION-TESTS-API-KEY")]
    [InlineData("")]
    public async Task ApiKey_WhenInvalid_ReturnsUnauthorized(string apiKey)
    {
        _httpClient.DefaultRequestHeaders.Add(ApiFactory.ApiKeyHeader, apiKey);

        var response = await _httpClient.GetAsync("/clients");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Token_WhenCorrectlySigned_IsAccepted()
    {
        Assert.Equal(HttpStatusCode.OK, await GetClientsWithTokenAsync(CreateToken()));
    }

    [Fact]
    public async Task Token_WhenExpired_ReturnsUnauthorized()
    {
        var token = CreateToken(expires: DateTime.UtcNow.AddMinutes(-10));

        Assert.Equal(HttpStatusCode.Unauthorized, await GetClientsWithTokenAsync(token));
    }

    [Fact]
    public async Task Token_WhenSignedWithAnotherKey_ReturnsUnauthorized()
    {
        var token = CreateToken(signingKey: "another-signing-key-that-has-32-chars-or-more");

        Assert.Equal(HttpStatusCode.Unauthorized, await GetClientsWithTokenAsync(token));
    }

    [Fact]
    public async Task Token_WhenIssuedForAnotherAudience_ReturnsUnauthorized()
    {
        Assert.Equal(HttpStatusCode.Unauthorized, await GetClientsWithTokenAsync(CreateToken(audience: "another")));
    }

    private Task<HttpResponseMessage> LoginAsync(string username, string password) =>
        _httpClient.PostAsJsonAsync("/auth/login", new { username, password });

    private async Task<HttpStatusCode> GetClientsWithTokenAsync(string token)
    {
        var request = new HttpRequestMessage(HttpMethod.Get, "/clients");
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return (await _httpClient.SendAsync(request)).StatusCode;
    }

    private static string CreateToken(
        string signingKey = ApiFactory.SigningKey, string audience = ApiFactory.Audience, DateTime? expires = null)
    {
        var expiration = expires ?? DateTime.UtcNow.AddMinutes(5);
        return new JwtSecurityTokenHandler().WriteToken(new JwtSecurityToken(
            ApiFactory.Issuer,
            audience,
            notBefore: expiration.AddMinutes(-10),
            expires: expiration,
            signingCredentials: new SigningCredentials(
                new SymmetricSecurityKey(Encoding.UTF8.GetBytes(signingKey)), SecurityAlgorithms.HmacSha256)));
    }
}
