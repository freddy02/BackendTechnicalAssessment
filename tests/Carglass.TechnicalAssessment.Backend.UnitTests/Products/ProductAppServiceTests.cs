using Carglass.TechnicalAssessment.Backend.BL;
using Carglass.TechnicalAssessment.Backend.DL.Repositories;
using Carglass.TechnicalAssessment.Backend.Dtos;
using Carglass.TechnicalAssessment.Backend.Entities;
using Microsoft.Extensions.Logging.Abstractions;
using NSubstitute;

namespace Carglass.TechnicalAssessment.Backend.UnitTests.Products;

public class ProductAppServiceTests
{
    private static readonly DateTime SoldAt = new(2019, 1, 9, 14, 26, 17);

    private readonly ICrudRepository<Product> _productRepository = Substitute.For<ICrudRepository<Product>>();
    private readonly ProductAppService _productAppService;

    public ProductAppServiceTests()
    {
        _productAppService = new ProductAppService(
            _productRepository, TestMapper.Create(), new ProductDtoValidator(), NullLogger<ProductAppService>.Instance);
    }

    [Fact]
    public void GetAll_ReturnsEveryProductMapped()
    {
        _productRepository.GetAll().Returns(new[] { NewEntity(1), NewEntity(2) });

        Assert.Equal(new[] { 1, 2 }, _productAppService.GetAll().Select(x => x.Id));
    }

    [Fact]
    public void GetById_WhenProductExists_ReturnsItMapped()
    {
        _productRepository.GetById(1).Returns(NewEntity(1));

        Assert.Equivalent(NewDto(1), _productAppService.GetById(1), strict: true);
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
        _productAppService.Create(NewDto(1));

        _productRepository.Received(1).Create(Arg.Is<Product>(x => x.Id == 1 && x.SoldAt == SoldAt));
    }

    [Fact]
    public void Create_WhenIdExists_ThrowsConflictAndDoesNotStore()
    {
        _productRepository.GetById(1).Returns(NewEntity(1));

        Assert.Throws<EntityConflictException>(() => _productAppService.Create(NewDto(1)));

        _productRepository.DidNotReceive().Create(Arg.Any<Product>());
    }

    [Fact]
    public void Update_WhenProductExists_StoresIt()
    {
        _productRepository.GetById(1).Returns(NewEntity(1));
        var product = NewDto(1);
        product.ProductName = "Parabrisas";

        _productAppService.Update(product);

        _productRepository.Received(1).Update(Arg.Is<Product>(x => x.ProductName == "Parabrisas"));
    }

    [Fact]
    public void Delete_WhenProductExists_RemovesIt()
    {
        _productRepository.GetById(1).Returns(NewEntity(1));

        _productAppService.Delete(NewDto(1));

        _productRepository.Received(1).Delete(Arg.Is<Product>(x => x.Id == 1));
    }

    private static ProductDto NewDto(int id) => new()
    {
        Id = id, ProductName = "Luna", ProductType = 25, NumTerminal = 933933933, SoldAt = SoldAt
    };

    private static Product NewEntity(int id) => new()
    {
        Id = id, ProductName = "Luna", ProductType = 25, NumTerminal = 933933933, SoldAt = SoldAt
    };
}
