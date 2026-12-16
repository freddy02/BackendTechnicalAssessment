using Carglass.TechnicalAssessment.Backend.Dtos;

namespace Carglass.TechnicalAssessment.Backend.BL;

public interface IAuthAppService
{
    AccessTokenDto Login(LoginRequestDto request);
}
