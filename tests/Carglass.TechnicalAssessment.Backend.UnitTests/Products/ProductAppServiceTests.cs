using Carglass.TechnicalAssessment.Backend.BL;
using Carglass.TechnicalAssessment.Backend.DL.Repositories;
using Carglass.TechnicalAssessment.Backend.Dtos;
using Carglass.TechnicalAssessment.Backend.Entities;
using Carglass.TechnicalAssessment.Backend.UnitTests.Builders;
using NSubstitute;

namespace Carglass.TechnicalAssessment.Backend.UnitTests.Products;

public class ProductAppServiceTests
{
    private readonly ICrudRepository<Product> _productRepository = Substitute.For<ICrudRepository<Product>>();
    private readonly IDomainEventPublisher _events = Substitute.For<IDomainEventPublisher>();
    private readonly ProductAppService _productAppService;

    public ProductAppServiceTests()
    {
        _productAppService = new ProductAppService(
            _productRepository, TestMapper.Create(), new ProductDtoValidator(), _events);
    }

    [Fact]
    public void GetAll_ReturnsEveryProductMapped()
    {
        _productRepository.GetAll().Returns(new[]
        {
            new ProductBuilder().WithId(1).BuildEntity(),
            new ProductBuilder().WithId(2).BuildEntity()
        });

        Assert.Equal(new[] { 1, 2 }, _productAppService.GetAll().Select(x => x.Id));
    }

    [Fact]
    public void GetById_WhenProductExists_ReturnsItMapped()
    {
        _productRepository.GetById(1).Returns(new ProductBuilder().WithId(1).BuildEntity());

        Assert.Equivalent(new ProductBuilder().WithId(1).BuildDto(), _productAppService.GetById(1), strict: true);
    }

    [Fact]
    public void GetById_WhenProductDoesNotExist_ThrowsNotFound()
    {
        var exception = Assert.Throws<EntityNotFoundException>(() => _productAppService.GetById(1));

        Assert.Equal("No existe ningún producto con este Id", exception.Message);
    }

    [Fact]
    public void Create_WhenProductIsValid_StoresIt()
    {
        _productAppService.Create(new ProductBuilder().WithId(1).BuildDto());

        _productRepository.Received(1).Create(Arg.Is<Product>(x => x.Id == 1 && x.SoldAt == ProductBuilder.DefaultSoldAt));
        _events.Received(1).Publish(Arg.Is<EntityCreated<Product>>(x => x.Entity.Id == 1));
    }

    [Fact]
    public void Create_WhenIdExists_ThrowsConflictAndDoesNotStore()
    {
        _productRepository.GetById(1).Returns(new ProductBuilder().WithId(1).BuildEntity());

        Assert.Throws<EntityConflictException>(() => _productAppService.Create(new ProductBuilder().WithId(1).BuildDto()));

        _productRepository.DidNotReceive().Create(Arg.Any<Product>());
    }

    [Fact]
    public void Update_WhenProductExists_StoresIt()
    {
        _productRepository.GetById(1).Returns(new ProductBuilder().WithId(1).BuildEntity());

        _productAppService.Update(new ProductBuilder().WithId(1).WithProductName("Parabrisas").BuildDto());

        _productRepository.Received(1).Update(Arg.Is<Product>(x => x.ProductName == "Parabrisas"));
        _events.Received(1).Publish(Arg.Is<EntityUpdated<Product>>(x => x.Entity.ProductName == "Parabrisas"));
    }

    [Fact]
    public void Delete_WhenProductExists_RemovesIt()
    {
        _productRepository.GetById(1).Returns(new ProductBuilder().WithId(1).BuildEntity());

        _productAppService.Delete(new ProductBuilder().WithId(1).BuildDto());

        _productRepository.Received(1).Delete(Arg.Is<Product>(x => x.Id == 1));
        _events.Received(1).Publish(Arg.Is<EntityDeleted<Product>>(x => x.Entity.Id == 1));
    }
}
