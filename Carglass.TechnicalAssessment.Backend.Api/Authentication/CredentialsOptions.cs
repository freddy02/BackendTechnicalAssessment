using Carglass.TechnicalAssessment.Backend.Entities;

namespace Carglass.TechnicalAssessment.Backend.Api.Authentication;

public class CredentialsOptions
{
    public const string SectionName = "Authentication";
    public const int MinimumApiKeyLength = 16;

    public List<ApiKeyCredential> ApiKeys { get; set; } = new();

    public List<User> Users { get; set; } = new();
}

public class ApiKeyCredential
{
    public string Name { get; set; } = string.Empty;

    public string Key { get; set; } = string.Empty;
}
