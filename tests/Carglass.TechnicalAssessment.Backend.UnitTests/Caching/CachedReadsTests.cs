using Autofac;
using AutoMapper;
using Carglass.TechnicalAssessment.Backend.BL;
using Carglass.TechnicalAssessment.Backend.DL.Repositories;
using Carglass.TechnicalAssessment.Backend.Dtos;
using Carglass.TechnicalAssessment.Backend.Entities;
using Carglass.TechnicalAssessment.Backend.UnitTests.Clients;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using NSubstitute;

namespace Carglass.TechnicalAssessment.Backend.UnitTests.Caching;

public sealed class CachedReadsTests : IDisposable
{
    private readonly IClientRepository _clientRepository = Substitute.For<IClientRepository>();
    private readonly ICrudRepository<Product> _productRepository = Substitute.For<ICrudRepository<Product>>();
    private readonly IContainer _container;

    public CachedReadsTests()
    {
        var builder = new ContainerBuilder();
        builder.RegisterModule<BL.Module>();
        builder.RegisterModule<Dtos.Module>();
        builder.RegisterInstance(_clientRepository);
        builder.RegisterInstance(_productRepository);
        builder.RegisterInstance<IMapper>(TestMapper.Create());
        builder.RegisterInstance<IMemoryCache>(new MemoryCache(new MemoryCacheOptions()));
        builder.RegisterInstance(Options.Create(new CacheOptions { ExpirationSeconds = 60 }));
        builder.RegisterGeneric(typeof(NullLogger<>)).As(typeof(ILogger<>));
        _container = builder.Build();

        _clientRepository.GetById(1).Returns(ClientBuilder.Entity(1));
        _clientRepository.GetAll().Returns(new[] { ClientBuilder.Entity(1) });
        _productRepository.GetById(1).Returns(new Product { Id = 1, ProductName = "Luna" });
    }

    private IClientAppService Clients => _container.Resolve<IClientAppService>();

    private IProductAppService Products => _container.Resolve<IProductAppService>();

    public void Dispose() => _container.Dispose();

    [Fact]
    public void RepeatedReads_HitTheRepositoryOnce()
    {
        Clients.GetAll();
        Clients.GetAll();
        Clients.GetById(1);
        Clients.GetById(1);
        Products.GetById(1);
        Products.GetById(1);

        _clientRepository.Received(1).GetAll();
        _clientRepository.Received(1).GetById(1);
        _productRepository.Received(1).GetById(1);
    }

    public static TheoryData<Action<IClientAppService>> Writes => new()
    {
        x => x.Create(ClientBuilder.Dto(2)),
        x => x.Update(ClientBuilder.Dto(1)),
        x => x.Delete(ClientBuilder.Dto(1))
    };

    [Theory]
    [MemberData(nameof(Writes))]
    public void Write_InvalidatesCachedReads(Action<IClientAppService> write)
    {
        Clients.GetAll();

        write(Clients);
        Clients.GetAll();

        _clientRepository.Received(2).GetAll();
    }

    [Fact]
    public void Write_DoesNotInvalidateOtherEntities()
    {
        Products.GetById(1);

        Clients.Update(ClientBuilder.Dto(1));
        Products.GetById(1);

        _productRepository.Received(1).GetById(1);
    }

    [Fact]
    public void Write_DuringASlowRead_PreventsTheStaleValueFromBeingServedLater()
    {
        var stale = new[] { ClientBuilder.Entity(1, "00000000T") };
        var fresh = new[] { ClientBuilder.Entity(1) };
        _clientRepository.GetAll().Returns(
            _ =>
            {
                Clients.Update(ClientBuilder.Dto(1));
                return stale;
            },
            _ => fresh);

        Clients.GetAll();

        Assert.Equal(fresh[0].DocNum, Clients.GetAll().Single().DocNum);
    }

    [Fact]
    public void MissingEntity_IsNotCached()
    {
        Assert.Throws<EntityNotFoundException>(() => Clients.GetById(5));
        _clientRepository.GetById(5).Returns(ClientBuilder.Entity(5));

        Assert.Equal(5, Clients.GetById(5).Id);
    }
}
