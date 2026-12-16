using Carglass.TechnicalAssessment.Backend.Dtos;

namespace Carglass.TechnicalAssessment.Backend.BL;

internal class ClientAppServiceCacheDecorator : CrudAppServiceCacheDecorator<ClientDto>, IClientAppService
{
    public ClientAppServiceCacheDecorator(IClientAppService inner, EntityCache<ClientDto> cache) : base(inner, cache)
    { }
}
