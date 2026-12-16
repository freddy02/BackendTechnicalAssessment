using Carglass.TechnicalAssessment.Backend.Dtos;
using Carglass.TechnicalAssessment.Backend.Entities;

namespace Carglass.TechnicalAssessment.Backend.UnitTests.Clients;

internal static class ClientBuilder
{
    public static ClientDto Dto(int id = 1, string docType = "nif", string? docNum = "12345678Z", string? email = "client@sample.com") => new()
    {
        Id = id,
        DocType = docType,
        DocNum = docNum,
        Email = email,
        GivenName = "Ada",
        FamilyName1 = "Lovelace",
        Phone = "600600600"
    };

    public static Client Entity(int id = 1, string docNum = "12345678Z") => new()
    {
        Id = id,
        DocType = "nif",
        DocNum = docNum,
        Email = "client@sample.com",
        GivenName = "Ada",
        FamilyName1 = "Lovelace",
        Phone = "600600600"
    };
}
