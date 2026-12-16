using System.ComponentModel.DataAnnotations;

namespace Carglass.TechnicalAssessment.Backend.Api.Authentication;

public class JwtOptions
{
    public const string SectionName = "Authentication:Jwt";

    [Required, MinLength(32)]
    public string SigningKey { get; set; } = string.Empty;

    [Required]
    public string Issuer { get; set; } = string.Empty;

    [Required]
    public string Audience { get; set; } = string.Empty;

    [Range(1, 1440)]
    public int ExpirationMinutes { get; set; }
}
