using System.Net;
using System.Text.Json;

namespace Carglass.TechnicalAssessment.Backend.IntegrationTests.Products;

public sealed class ProductsEndpointsTests : IDisposable
{
    private const string ProductsUri = "/products";
    private const int SeededProductId = 1111111;

    private readonly ApiFactory _factory = new();
    private readonly HttpClient _httpClient;

    public ProductsEndpointsTests()
    {
        _httpClient = _factory.CreateAuthenticatedClient();
    }

    public void Dispose() => _factory.Dispose();

    [Fact]
    public async Task GetAll_ReturnsSeededProductWithReadmeFormat()
    {
        var json = await _httpClient.GetStringAsync(ProductsUri);

        Assert.Equal(
            @"[{""id"":1111111,""productName"":""Cristal ventanilla delantera"",""productType"":25,""numTerminal"":933933933,""soldAt"":""2019-01-09 14:26:17""}]",
            json);
    }

    [Fact]
    public async Task CompleteLifecycle_CreatesReadsUpdatesAndDeletesProduct()
    {
        var created = await _httpClient.PostRawJsonAsync(ProductsUri, ProductJson(2, "Luna trasera"));
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.EndsWith("/products/2", created.Headers.Location!.ToString(), StringComparison.OrdinalIgnoreCase);
        Assert.Equal(ProductJson(2, "Luna trasera"), await _httpClient.GetStringAsync($"{ProductsUri}/2"));

        var updated = await _httpClient.PutRawJsonAsync(ProductsUri, ProductJson(2, "Parabrisas"));
        Assert.Equal(HttpStatusCode.OK, updated.StatusCode);
        Assert.Equal(ProductJson(2, "Parabrisas"), await _httpClient.GetStringAsync($"{ProductsUri}/2"));

        var deleted = await _httpClient.DeleteAsJsonAsync(ProductsUri, new { id = 2 });
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await _httpClient.GetAsync($"{ProductsUri}/2")).StatusCode);

        using var remaining = JsonDocument.Parse(await _httpClient.GetStringAsync(ProductsUri));
        Assert.Equal(1, remaining.RootElement.GetArrayLength());
    }

    [Fact]
    public async Task Create_WhenIdAlreadyExists_ReturnsConflictProblem()
    {
        var response = await _httpClient.PostRawJsonAsync(ProductsUri, ProductJson(SeededProductId, "Parabrisas"));

        await response.AssertProblemAsync(HttpStatusCode.Conflict);
    }

    [Theory]
    [InlineData(0, "Parabrisas", "Id")]
    [InlineData(2, "", "ProductName")]
    public async Task Create_WhenRequiredFieldIsMissing_ReturnsBadRequestNamingTheField(int id, string name, string field)
    {
        var response = await _httpClient.PostRawJsonAsync(ProductsUri, ProductJson(id, name));

        var problem = await response.AssertProblemAsync(HttpStatusCode.BadRequest);
        Assert.True(problem.GetProperty("errors").TryGetProperty(field, out _));
    }

    [Fact]
    public async Task Create_WhenSoldAtIsNotADate_ReturnsBadRequestProblem()
    {
        var json = ProductJson(2, "Parabrisas").Replace("2019-01-09 14:26:17", "yesterday");

        var response = await _httpClient.PostRawJsonAsync(ProductsUri, json);

        await response.AssertProblemAsync(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task UnknownProduct_ReturnsNotFoundProblemOnEveryOperation()
    {
        var read = await _httpClient.GetAsync($"{ProductsUri}/999");
        var updated = await _httpClient.PutRawJsonAsync(ProductsUri, ProductJson(999, "Parabrisas"));
        var deleted = await _httpClient.DeleteAsJsonAsync(ProductsUri, new { id = 999 });

        await read.AssertProblemAsync(HttpStatusCode.NotFound);
        await updated.AssertProblemAsync(HttpStatusCode.NotFound);
        await deleted.AssertProblemAsync(HttpStatusCode.NotFound);
    }

    private static string ProductJson(int id, string name) =>
        $@"{{""id"":{id},""productName"":""{name}"",""productType"":25,""numTerminal"":933933933,""soldAt"":""2019-01-09 14:26:17""}}";
}
