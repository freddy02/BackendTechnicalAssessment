using Carglass.TechnicalAssessment.Backend.Entities;
using Microsoft.Extensions.Logging;

namespace Carglass.TechnicalAssessment.Backend.BL;

internal sealed class EntityChangeLogHandler<TEntity> :
    IDomainEventHandler<EntityCreated<TEntity>>,
    IDomainEventHandler<EntityUpdated<TEntity>>,
    IDomainEventHandler<EntityDeleted<TEntity>>
    where TEntity : IEntity
{
    private readonly ILogger<EntityChangeLogHandler<TEntity>> _logger;

    public EntityChangeLogHandler(ILogger<EntityChangeLogHandler<TEntity>> logger)
    {
        _logger = logger;
    }

    public void Handle(EntityCreated<TEntity> domainEvent) => Log(domainEvent.Entity, "created");

    public void Handle(EntityUpdated<TEntity> domainEvent) => Log(domainEvent.Entity, "updated");

    public void Handle(EntityDeleted<TEntity> domainEvent) => Log(domainEvent.Entity, "deleted");

    private void Log(TEntity entity, string change)
    {
        _logger.LogInformation("{EntityType} {EntityId} {Change}", typeof(TEntity).Name, entity.Id, change);
    }
}
