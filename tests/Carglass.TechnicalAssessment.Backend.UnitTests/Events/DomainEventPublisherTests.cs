using Autofac;
using Carglass.TechnicalAssessment.Backend.BL;
using Carglass.TechnicalAssessment.Backend.Entities;
using Carglass.TechnicalAssessment.Backend.UnitTests.Builders;
using Carglass.TechnicalAssessment.Backend.UnitTests.Support;
using Microsoft.Extensions.Logging;
using NSubstitute;

namespace Carglass.TechnicalAssessment.Backend.UnitTests.Events;

public sealed class DomainEventPublisherTests : IDisposable
{
    private readonly IDomainEventHandler<EntityCreated<Client>> _firstHandler =
        Substitute.For<IDomainEventHandler<EntityCreated<Client>>>();
    private readonly IDomainEventHandler<EntityCreated<Client>> _secondHandler =
        Substitute.For<IDomainEventHandler<EntityCreated<Client>>>();
    private readonly IDomainEventHandler<EntityDeleted<Client>> _deletedHandler =
        Substitute.For<IDomainEventHandler<EntityDeleted<Client>>>();
    private readonly RecordingLogger<DomainEventPublisher> _logger = new();
    private readonly IContainer _container;
    private readonly DomainEventPublisher _publisher;

    public DomainEventPublisherTests()
    {
        var builder = new ContainerBuilder();
        builder.RegisterInstance(_firstHandler);
        builder.RegisterInstance(_secondHandler);
        builder.RegisterInstance(_deletedHandler);
        _container = builder.Build();
        _publisher = new DomainEventPublisher(_container, _logger);
    }

    public void Dispose() => _container.Dispose();

    [Fact]
    public void Publish_DeliversTheEventOnlyToTheHandlersSubscribedToIt()
    {
        var created = new EntityCreated<Client>(new ClientBuilder().WithId(7).BuildEntity());

        _publisher.Publish(created);

        _firstHandler.Received(1).Handle(created);
        _secondHandler.Received(1).Handle(created);
        _deletedHandler.DidNotReceiveWithAnyArgs().Handle(default!);
    }

    [Fact]
    public void Publish_WhenAHandlerFails_LogsTheErrorAndStillNotifiesTheRest()
    {
        var failure = new InvalidOperationException("boom");
        _firstHandler.When(x => x.Handle(Arg.Any<EntityCreated<Client>>())).Do(_ => throw failure);
        var created = new EntityCreated<Client>(new ClientBuilder().BuildEntity());

        _publisher.Publish(created);

        _secondHandler.Received(1).Handle(created);
        var entry = Assert.Single(_logger.Entries);
        Assert.Equal(LogLevel.Error, entry.Level);
        Assert.Same(failure, entry.Exception);
    }

    [Fact]
    public void Publish_WhenNobodyIsSubscribed_DoesNothing()
    {
        _publisher.Publish(new EntityUpdated<Product>(new ProductBuilder().BuildEntity()));

        Assert.Empty(_logger.Entries);
    }
}
