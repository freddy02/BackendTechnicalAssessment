using AutoMapper;
using Carglass.TechnicalAssessment.Backend.DL.Repositories;
using Carglass.TechnicalAssessment.Backend.Dtos;
using Carglass.TechnicalAssessment.Backend.Entities;
using FluentValidation;

namespace Carglass.TechnicalAssessment.Backend.BL;

internal class ProductAppService : CrudAppService<ProductDto, Product>, IProductAppService
{
    public ProductAppService(
        ICrudRepository<Product> productRepository,
        IMapper mapper,
        IValidator<ProductDto> productValidator,
        IDomainEventPublisher events)
        : base(productRepository, mapper, productValidator, events)
    { }

    protected override string EntityDisplayName => "producto";
}
