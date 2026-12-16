using System.Net;
using System.Net.Http.Json;
using Carglass.TechnicalAssessment.Backend.Dtos;

namespace Carglass.TechnicalAssessment.Backend.IntegrationTests.Clients;

public sealed class ClientsEndpointsTests : IDisposable
{
    private const string ClientsUri = "/clients";
    private const int SeededClientId = 1;
    private const string SeededDocNum = "11223344E";

    private readonly ApiFactory _factory = new();
    private readonly HttpClient _httpClient;

    public ClientsEndpointsTests()
    {
        _httpClient = _factory.CreateAuthenticatedClient();
    }

    public void Dispose() => _factory.Dispose();

    [Fact]
    public async Task GetAll_ReturnsSeededClient()
    {
        var clients = await _httpClient.GetFromJsonAsync<List<ClientDto>>(ClientsUri);

        var client = Assert.Single(clients!);
        Assert.Equal(SeededClientId, client.Id);
        Assert.Equal(SeededDocNum, client.DocNum);
    }

    [Fact]
    public async Task CompleteLifecycle_CreatesReadsUpdatesAndDeletesClient()
    {
        var client = NewClient();

        var created = await _httpClient.PostAsJsonAsync(ClientsUri, client);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.EndsWith($"{ClientsUri}/{client.Id}", created.Headers.Location!.ToString(), StringComparison.OrdinalIgnoreCase);
        Assert.Equal(client.Email, (await GetClient(client.Id)).Email);

        client.Email = "updated@sample.com";
        var updated = await _httpClient.PutAsJsonAsync(ClientsUri, client);
        Assert.Equal(HttpStatusCode.OK, updated.StatusCode);
        Assert.Equal("updated@sample.com", (await GetClient(client.Id)).Email);
        Assert.Equal(2, (await _httpClient.GetFromJsonAsync<List<ClientDto>>(ClientsUri))!.Count);

        var deleted = await _httpClient.DeleteAsJsonAsync(ClientsUri, client);
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, (await _httpClient.GetAsync($"{ClientsUri}/{client.Id}")).StatusCode);
    }

    [Fact]
    public async Task Create_WithReadmePayload_RoundTripsTheSameJson()
    {
        await _httpClient.DeleteAsJsonAsync(ClientsUri, new { id = SeededClientId });

        var response = await _httpClient.PostRawJsonAsync(ClientsUri, @"{
            ""id"" : 12345,
            ""docType"" : ""nif"",
            ""docNum"" : ""11223344E"",
            ""email"" : ""eromani@sample.com"",
            ""givenName"" : ""Enriqueta"",
            ""familyName1"" : ""Romani"",
            ""phone"" : ""668668668""
        }");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(
            @"{""id"":12345,""docType"":""nif"",""docNum"":""11223344E"",""email"":""eromani@sample.com"",""givenName"":""Enriqueta"",""familyName1"":""Romani"",""phone"":""668668668""}",
            await _httpClient.GetStringAsync($"{ClientsUri}/12345"));
    }

    [Fact]
    public async Task GetById_WhenClientDoesNotExist_ReturnsNotFoundProblem()
    {
        var response = await _httpClient.GetAsync($"{ClientsUri}/999");

        await response.AssertProblemAsync(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Create_WhenIdAlreadyExists_ReturnsConflictProblem()
    {
        var client = NewClient();
        client.Id = SeededClientId;

        var response = await _httpClient.PostAsJsonAsync(ClientsUri, client);

        await response.AssertProblemAsync(HttpStatusCode.Conflict);
    }

    [Theory]
    [InlineData("11223344E")]
    [InlineData("11223344e")]
    public async Task Create_WhenDocNumAlreadyExists_ReturnsConflictProblem(string docNum)
    {
        var client = NewClient();
        client.DocNum = docNum;

        var response = await _httpClient.PostAsJsonAsync(ClientsUri, client);

        await response.AssertProblemAsync(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task Create_WhenNifHasInvalidFormat_ReturnsBadRequestNamingTheField()
    {
        var client = NewClient();
        client.DocNum = "1234";

        var response = await _httpClient.PostAsJsonAsync(ClientsUri, client);

        var problem = await response.AssertProblemAsync(HttpStatusCode.BadRequest);
        Assert.True(problem.GetProperty("errors").TryGetProperty("DocNum", out _));
    }

    [Fact]
    public async Task Update_WhenClientDoesNotExist_ReturnsNotFoundProblem()
    {
        var response = await _httpClient.PutAsJsonAsync(ClientsUri, NewClient());

        await response.AssertProblemAsync(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Update_WhenDocNumBelongsToAnotherClient_ReturnsConflictProblem()
    {
        var client = NewClient();
        await _httpClient.PostAsJsonAsync(ClientsUri, client);
        client.DocNum = SeededDocNum;

        var response = await _httpClient.PutAsJsonAsync(ClientsUri, client);

        await response.AssertProblemAsync(HttpStatusCode.Conflict);
    }

    [Fact]
    public async Task Delete_WhenClientDoesNotExist_ReturnsNotFoundProblem()
    {
        var response = await _httpClient.DeleteAsJsonAsync(ClientsUri, NewClient());

        await response.AssertProblemAsync(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Create_WhenManyRequestsShareDocNum_OnlyOneSucceeds()
    {
        var requests = Enumerable.Range(100, 30).Select(id =>
        {
            var client = NewClient();
            client.Id = id;
            return Task.Run(() => _httpClient.PostAsJsonAsync(ClientsUri, client));
        });

        var responses = await Task.WhenAll(requests);

        Assert.Single(responses, x => x.StatusCode == HttpStatusCode.Created);
        Assert.Equal(29, responses.Count(x => x.StatusCode == HttpStatusCode.Conflict));
    }

    private async Task<ClientDto> GetClient(int id) =>
        (await _httpClient.GetFromJsonAsync<ClientDto>($"{ClientsUri}/{id}"))!;

    private static ClientDto NewClient() => new()
    {
        Id = 2,
        DocType = "nif",
        DocNum = "12345678Z",
        Email = "client@sample.com",
        GivenName = "Ada",
        FamilyName1 = "Lovelace",
        Phone = "600600600"
    };
}
