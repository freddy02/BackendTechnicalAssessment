using System.Net;
using System.Net.Http.Json;
using System.Text;
using System.Text.Json;

namespace Carglass.TechnicalAssessment.Backend.IntegrationTests;

internal static class HttpClientExtensions
{
    public static Task<HttpResponseMessage> DeleteAsJsonAsync<T>(this HttpClient client, string uri, T body) =>
        client.SendAsync(new HttpRequestMessage(HttpMethod.Delete, uri) { Content = JsonContent.Create(body) });

    public static Task<HttpResponseMessage> PostRawJsonAsync(this HttpClient client, string uri, string json) =>
        client.PostAsync(uri, new StringContent(json, Encoding.UTF8, "application/json"));

    public static Task<HttpResponseMessage> PutRawJsonAsync(this HttpClient client, string uri, string json) =>
        client.PutAsync(uri, new StringContent(json, Encoding.UTF8, "application/json"));

    public static async Task<JsonElement> AssertProblemAsync(this HttpResponseMessage response, HttpStatusCode expectedStatus)
    {
        Assert.Equal(expectedStatus, response.StatusCode);
        Assert.Equal("application/problem+json", response.Content.Headers.ContentType?.MediaType);

        using var document = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
        Assert.Equal((int)expectedStatus, document.RootElement.GetProperty("status").GetInt32());
        return document.RootElement.Clone();
    }
}
