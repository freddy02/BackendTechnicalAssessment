using Carglass.TechnicalAssessment.Backend.Dtos;

namespace Carglass.TechnicalAssessment.Backend.BL;

public interface ITokenGenerator
{
    AccessTokenDto Generate(string username);
}
