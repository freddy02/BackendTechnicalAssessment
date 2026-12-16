using Carglass.TechnicalAssessment.Backend.Dtos;

namespace Carglass.TechnicalAssessment.Backend.BL;

internal class ProductAppServiceCacheDecorator : CrudAppServiceCacheDecorator<ProductDto>, IProductAppService
{
    public ProductAppServiceCacheDecorator(IProductAppService inner, EntityCache<ProductDto> cache) : base(inner, cache)
    { }
}
