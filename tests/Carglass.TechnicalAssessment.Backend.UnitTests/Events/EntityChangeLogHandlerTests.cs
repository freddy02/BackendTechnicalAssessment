using Autofac;
using Carglass.TechnicalAssessment.Backend.BL;
using Carglass.TechnicalAssessment.Backend.Entities;
using Carglass.TechnicalAssessment.Backend.UnitTests.Builders;
using Carglass.TechnicalAssessment.Backend.UnitTests.Support;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;

namespace Carglass.TechnicalAssessment.Backend.UnitTests.Events;

public class EntityChangeLogHandlerTests
{
    private readonly RecordingLogger<EntityChangeLogHandler<Client>> _logger = new();
    private readonly EntityChangeLogHandler<Client> _handler;
    private readonly Client _client = new ClientBuilder().WithId(7).BuildEntity();

    public EntityChangeLogHandlerTests()
    {
        _handler = new EntityChangeLogHandler<Client>(_logger);
    }

    [Fact]
    public void Handle_WhenEntityIsCreated_LogsIt()
    {
        _handler.Handle(new EntityCreated<Client>(_client));

        AssertLogged("Client 7 created");
    }

    [Fact]
    public void Handle_WhenEntityIsUpdated_LogsIt()
    {
        _handler.Handle(new EntityUpdated<Client>(_client));

        AssertLogged("Client 7 updated");
    }

    [Fact]
    public void Handle_WhenEntityIsDeleted_LogsIt()
    {
        _handler.Handle(new EntityDeleted<Client>(_client));

        AssertLogged("Client 7 deleted");
    }

    [Fact]
    public void Container_SubscribesTheHandlerToEveryChangeOfEveryEntity()
    {
        var builder = new ContainerBuilder();
        builder.RegisterModule<BL.Module>();
        builder.RegisterGeneric(typeof(NullLogger<>)).As(typeof(ILogger<>));
        using var container = builder.Build();

        Assert.IsType<EntityChangeLogHandler<Client>>(
            Assert.Single(container.Resolve<IEnumerable<IDomainEventHandler<EntityCreated<Client>>>>()));
        Assert.IsType<EntityChangeLogHandler<Product>>(
            Assert.Single(container.Resolve<IEnumerable<IDomainEventHandler<EntityDeleted<Product>>>>()));
    }

    private void AssertLogged(string message)
    {
        var entry = Assert.Single(_logger.Entries);
        Assert.Equal(LogLevel.Information, entry.Level);
        Assert.Equal(message, entry.Message);
    }
}
