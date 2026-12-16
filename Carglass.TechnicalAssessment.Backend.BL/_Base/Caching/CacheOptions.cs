using System.ComponentModel.DataAnnotations;

namespace Carglass.TechnicalAssessment.Backend.BL;

public class CacheOptions
{
    public const string SectionName = "Cache";

    [Range(1, 86400)]
    public int ExpirationSeconds { get; set; }
}
